// ARID_Foundation_API.Controllers/SectionsController.cs
using ARID.Models;
using ARID_Foundation_API.Data;
using ARID_Foundation_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ARID_Foundation_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SectionsController : ControllerBase
    {
        private readonly ISectionService _sectionService;
        private readonly ApplicationDbContext _context;
        private readonly ValidationService _validationService;

        public SectionsController(ISectionService sectionService,
                                ApplicationDbContext context,
                                ValidationService validationService)
        {
            _sectionService = sectionService;
            _context = context;
            _validationService = validationService;
        }

        // -------- Endpoints --------

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SectionDto>>> GetAllSections()
        {
            var sections = await _sectionService.GetAllSections();
            return Ok(sections);
        }

        [HttpGet("menu")]
        public async Task<ActionResult<IEnumerable<SectionDto>>> GetMenuSections()
        {
            var sections = await _sectionService.GetMenuSections();
            return Ok(sections);
        }

        [HttpGet("home")]
        public async Task<ActionResult<IEnumerable<SectionDto>>> GetHomePageSections()
        {
            var sections = await _sectionService.GetHomePageSections();
            return Ok(sections);
        }

        [HttpGet("footer")]
        public async Task<ActionResult<IEnumerable<SectionDto>>> GetFooterSections()
        {
            var sections = await _sectionService.GetFooterSections();
            return Ok(sections);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SectionDto>> GetSection(int id)
        {
            var section = await _sectionService.GetSectionById(id);
            if (section == null) return NotFound();
            return Ok(section);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SectionDto>> AddSection(SectionDto dto)
        {
            try
            {
                // التحقق من صحة البيانات
                if (!await _validationService.IsValidLanguageId(dto.LanguageId))
                    return BadRequest("Language ID is not valid");

                if (!await _validationService.IsSectionNameUnique(dto.Name))
                    return BadRequest("Section name must be unique");

                if (!await _validationService.IsSectionIndexUnique(dto.Indx))
                    return BadRequest("Section index must be unique");

                var newSection = await _sectionService.AddSection(dto);
                return CreatedAtAction(nameof(GetSection), new { id = newSection.Id }, newSection);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ApplicationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SectionDto>> UpdateSection(int id, SectionDto dto)
        {
            try
            {
                if (id != dto.Id) return BadRequest("ID mismatch");

                // التحقق من صحة البيانات
                if (!await _validationService.IsValidLanguageId(dto.LanguageId))
                    return BadRequest("Language ID is not valid");

                if (!await _validationService.IsSectionNameUnique(dto.Name, id))
                    return BadRequest("Section name must be unique");

                if (!await _validationService.IsSectionIndexUnique(dto.Indx, id))
                    return BadRequest("Section index must be unique");

                var updated = await _sectionService.UpdateSection(id, dto);
                if (updated == null) return NotFound();

                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ApplicationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSection(int id)
        {
            var result = await _sectionService.DeleteSection(id);
            if (!result) return NotFound();
            return NoContent();
        }

        // ---- محتوى Section ----

        [HttpPost("content")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SectionContentDto>> AddSectionContent(SectionContentDto dto)
        {
            try
            {
                var newContent = await _sectionService.AddSectionContent(dto);
                return Ok(newContent);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        // SectionsController.cs - إضافة endpoint جديد
        // SectionsController.cs - تصحيح endpoint المحتويات
        [HttpGet("{id}/contents")]
        public async Task<ActionResult<List<SectionContentDto>>> GetSectionContents(int id)
        {
            try
            {
                var contents = await _sectionService.GetSectionContents(id);
                return Ok(contents);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("content/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SectionContentDto>> UpdateSectionContent(int id, SectionContentDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");

            var updated = await _sectionService.UpdateSectionContent(id, dto);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("content/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSectionContent(int id)
        {
            var result = await _sectionService.DeleteSectionContent(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}