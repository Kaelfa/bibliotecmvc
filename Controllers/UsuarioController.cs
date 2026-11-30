using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Projeto_Bibliotec_MVC_tarde.Data;
using Projeto_Bibliotec_MVC_tarde.Models;

namespace Projeto_Bibliotec_MVC_tarde;

[Authorize(Roles = "Administrador")]
public class UsuarioController : Controller
{
    private readonly AppDbContext _context;

    //Permite acessar as informações do ambiente da aplicação com o caminho com da pasta wwwroot
    private readonly IWebHostEnvironment _enviroment;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioController(AppDbContext context, IWebHostEnvironment enviroment, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _enviroment = enviroment;
        _passwordHasher = passwordHasher;
    }

    // Carrega os cursos cadastrados no banco de dados
    // ViewBag -> Ultiliza tipagem dinâmica, permitindo criar e acessar propriedades sem precisar realizar uma conversão explicita de tipo.
    private async Task CarregarCursos()
    {
        ViewBag.Cursos = await _context.Curso
        .OrderBy(c => c.Nome)
        .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        // Carrega os cursos cadastrados
        await CarregarCursos();

        // Boa pratica retornar a viewmodel instanciado

        return View(new CadastrarUsuarioViewModel());
    }
    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
    {
        if (model.TipoUsuario != "Aluno" && model.TipoUsuario != "Administrador")
        {
            ModelState.AddModelError("TipoUsuario", "Tipo de usuário inválido");
        }

        bool emailExiste = await _context.Usuario.AnyAsync(U => U.Email == model.Email);
        if (emailExiste)
        {
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado");
        }
        // valida campos especificos de aluno

        if (model.TipoUsuario == "Aluno")
        {
            if (string.IsNullOrWhiteSpace(model.Matricula))
                ModelState.AddModelError("Matricula", "Mátricula inválida");
            else
                await _context.Aluno.AnyAsync(U => U.Matricula == model.Matricula) ? ModelState.AddModelError("Matricula", "Matricula duplicada");

            if (!model.DataNascimento.HasValue)
                ModelState.AddModelError("DataNascimento", "Informe a data de nascimento.");
            else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Today))
                ModelState.AddModelError("DataNascimento", "Data de nascimento inválida");

            bool cursoExiste = await _context.Curso.AnyAsync(C => C.IdCurso == model.IdCurso);
            if (!cursoExiste)
            ModelState.AddModelError("IdCurso", "Selecione um curso válido");
        }
    }
}