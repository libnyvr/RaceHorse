using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using RaceHorse.Models;
using System.Web.Http.Cors;

namespace RaceHorse.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class AAtTsController : ApiController
    {
        private RacehorseEntities db = new RacehorseEntities();

        // GET: api/AAtTs (Carga la tabla de caballos)
        public IQueryable<AAtT> GetAAtT()
        {
            return db.AAtT;
        }

        // GET: api/AAtTs/5
        [ResponseType(typeof(AAtT))]
        public IHttpActionResult GetAAtT(string id)
        {
            AAtT aAtT = db.AAtT.Find(id);
            if (aAtT == null) return NotFound();
            return Ok(aAtT);
        }

        // PUT: api/AAtTs/5
        public IHttpActionResult PutAAtT(string id, AAtT aAtT)
        {
            if (!ModelState.IsValid || id != aAtT.AA13A) return BadRequest();
            db.Entry(aAtT).State = EntityState.Modified;
            try { db.SaveChanges(); }
            catch (DbUpdateConcurrencyException) { if (!AAtTExists(id)) return NotFound(); else throw; }
            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST: api/AAtTs
        public IHttpActionResult PostAAtT(AAtT aAtT)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            db.AAtT.Add(aAtT);
            try { db.SaveChanges(); }
            catch (DbUpdateException) { if (AAtTExists(aAtT.AA13A)) return Conflict(); else throw; }
            return CreatedAtRoute("DefaultApi", new { id = aAtT.AA13A }, aAtT);
        }

        // DELETE: api/AAtTs/5
        public IHttpActionResult DeleteAAtT(string id)
        {
            AAtT aAtT = db.AAtT.Find(id);
            if (aAtT == null) return NotFound();
            db.AAtT.Remove(aAtT);
            db.SaveChanges();
            return Ok(aAtT);
        }

       


        // login//

        [HttpPost]
        [Route("api/AAtTs/Login")]
        public IHttpActionResult Login(usuarios_ loginData)
        {
            if (loginData == null || string.IsNullOrEmpty(loginData.Cuenta) || string.IsNullOrEmpty(loginData.Clave))
            {
                return BadRequest("Usuario y clave son requeridos.");
            }

           
            var usuarioValido = db.usuarios_.FirstOrDefault(u => u.Cuenta == loginData.Cuenta && u.Clave == loginData.Clave);

            if (usuarioValido == null)
            {
                return Unauthorized();
            }

            return Ok(usuarioValido);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }

        private bool AAtTExists(string id)
        {
            return db.AAtT.Count(e => e.AA13A == id) > 0;
        }
    }
}