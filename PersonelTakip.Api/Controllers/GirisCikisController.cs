using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonelTakip.Api.Data;
using PersonelTakip.Api.Models;

namespace PersonelTakip.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GirisCikisController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GirisCikisController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/GirisCikis
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GirisCikis>>> GetGirisCikislari()
        {
            return await _context.GirisCikislari.ToListAsync();
        }

        // GET: api/GirisCikis/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GirisCikis>> GetGirisCikis(int id)
        {
            var girisCikis = await _context.GirisCikislari.FindAsync(id);

            if (girisCikis == null)
            {
                return NotFound();
            }

            return girisCikis;
        }

        // PUT: api/GirisCikis/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGirisCikis(int id, GirisCikis girisCikis)
        {
            if (id != girisCikis.Id)
            {
                return BadRequest();
            }

            _context.Entry(girisCikis).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GirisCikisExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/GirisCikis
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<GirisCikis>> PostGirisCikis(GirisCikis girisCikis)
        {
            _context.GirisCikislari.Add(girisCikis);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetGirisCikis", new { id = girisCikis.Id }, girisCikis);
        }

        // DELETE: api/GirisCikis/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGirisCikis(int id)
        {
            var girisCikis = await _context.GirisCikislari.FindAsync(id);
            if (girisCikis == null)
            {
                return NotFound();
            }

            _context.GirisCikislari.Remove(girisCikis);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool GirisCikisExists(int id)
        {
            return _context.GirisCikislari.Any(e => e.Id == id);
        }
    }
}
