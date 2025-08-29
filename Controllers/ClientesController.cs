using System.Linq;
using Microsoft.AspNetCore.Mvc;
using CrudMvcPostgres.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudMvcPostgres.Controllers
{
    public class ClientesController : Controller
    {
        private readonly AppDbContext _context;
        
        public ClientesController(AppDbContext context)
        {
            _context = context;
        }
        
        // READ: Listar todos os clientes
        
        public async Task<IActionResult> Index()
        {
            var Clientes = await _context.Clientes.ToListAsync();
            return View(Clientes);
        }
        
        // READ: Listagem dos clientes, de maneira menos garantida
        /*public IActionResult Index()
        {
            var clientes = _context.Clientes.ToList();
            return View(clientes);
        }*/
        

        // CREATE: Formulário
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _context.Clientes.Add(cliente);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cliente);
        }

        // UPDATE: Editar
        public IActionResult Edit(int id)
        {
            var cliente = _context.Clientes.Find(id);
            return View(cliente);
        }
        
        [HttpPost]
        public IActionResult Edit(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _context.Clientes.Update(cliente);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cliente);
        }

        // DELETE
        //[HttpPost]
        public IActionResult Delete(int id)
        {
            var cliente = _context.Clientes.Find(id);
            _context.Clientes.Remove(cliente);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
