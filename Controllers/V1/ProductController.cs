using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using WebAPI_Versioning.Model;


namespace WebAPI_Versioning.Controllers.V1
{
    /// <summary>
    /// Hämtar olika produkter i olika API-versioner.
    /// </summary>

    //[Route("api/[controller]")]
    [Route("api/v{version:apiVersion}/products")]  // https://localhost:7259/api/v1/products
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [ApiController]

    public class ProductController : ControllerBase
    {
        /// <summary>
        /// Logger used for writing controller diagnostics and errors.
        /// </summary>
        private readonly ILogger<ProductController> _logger;
        

        public ProductController(ILogger<ProductController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Hämtar alla produkter i version 1.
        /// </summary>
        // GET: api/<ProductController>
        [HttpGet]
        [MapToApiVersion("1.0")]
        //        public IEnumerable<string> Get()
        //        {
        //#pragma warning disable IDE0300 // Simplify collection initialization
        //            //return new string[] { "Id=1", "Name=Keyboard", "Price=499", "Currency=SEK" };
        //#pragma warning restore IDE0300 // Simplify collection initialization

        //            return ["Id=1", "Name=Keyboard", "Price=499", "Currency=SEK"];
        //        }


        public IActionResult GetV1()
        {
            // Visas i Console fönstret under körning
            _logger.LogInformation("Hämtar alla produkter i API version 1.");
            _logger.LogDebug("Försöker hämta alla produkter i API version 1");
            var products = new List<Product>
            {
                new Product { ProdId = 1, Name = "Keyboard", Price=300, Currency="SEK" },
                new Product { ProdId = 2, Name = "Mouse", Price=300, Currency="SEK"},
                new Product { ProdId = 3, Name = "Monitor", Price=2000, Currency="SEK" }
            };
            _logger.LogDebug("Produkt hittades framgångsrikt!");
            return Ok(products);
        }

        /// <summary>
        /// Hämtar alla produkter i version 2.
        /// </summary>
        /// <remarks>
        /// Används för att visa en lista med produkter i API:t.
        /// </remarks>
        /// <response code="200">Produkten hittades.</response>
        /// <response code="404">Produkten hittades inte.</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        public IActionResult GetV2()
        {
            _logger.LogInformation("Hämtar alla produkter i API version 2.");
            var products = new List<Product>
            {
                new Product { ProdId = 1, Name = "Mouse - Standard", Price=300, Currency="SEK" },
                new Product { ProdId = 2, Name = "Mouse - Wireless", Price=600, Currency="SEK"},
                new Product { ProdId = 3, Name = "Mouse - Game", Price=2000, Currency="SEK" }
            };

            return Ok(products);
        }
     }
   }
