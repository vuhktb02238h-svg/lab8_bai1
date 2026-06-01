using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using bai1.Models;

[Route("api/Reservation")]
[ApiController]
public class ReservationsController : ControllerBase
{
    private readonly AppDbContext _context;
    public ReservationsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Reservation
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Reservation>>> GetReservation()
    {
        return await _context.Reservations.ToListAsync();
    }

    // GET: api/Reservation/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Reservation>> GetReservation(int id)
    {
        var reservation = await _context.Reservations.FindAsync(id);

        if (reservation == null)
        {
            return NotFound();
        }

        return reservation;
    }

    // PUT: api/Reservation/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReservation(int? id, Reservation reservation)
    {
        if (id != reservation.Id)
        {
            return BadRequest();
        }

        _context.Entry(reservation).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ReservationExists(id))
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

    // POST: api/Reservation
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Reservation>> PostReservation(Reservation reservation)
    {
        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetReservation", new { id = reservation.Id }, reservation);
    }

    // DELETE: api/Reservation/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReservation(int? id)
    {
        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation == null)
        {
            return NotFound();
        }

        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ReservationExists(int? id)
    {
        return _context.Reservations.Any(e => e.Id == id);
    }
}
