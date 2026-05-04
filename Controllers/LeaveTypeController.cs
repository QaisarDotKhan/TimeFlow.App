using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TimeFlow.Web.Data;
using TimeFlow.Web.Models.LeaveTypes;
using TimeFlow.Web.Services;

namespace TimeFlow.Web.Controllers
{
    public class LeaveTypeController : Controller
    {
        private readonly ILeaveTypesService _service;

        public LeaveTypeController(ILeaveTypesService service)
        {
            _service = service;
        }

        // GET: LeaveType
        public async Task<IActionResult> Index()
        {
            var viewData = await _service.GetAllLeaveTypesAsync();
            return View(viewData);
        }

        // GET: LeaveType/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if(id is null)
            {
                return NotFound();
            }
            var viewData = await _service.GetLeaveTypeByIdAsync<LeaveTypeReadOnly_VM>(id ?? 0);
            if(viewData is null)
            {
                return NotFound();
            }
            return View(viewData);
        }

        // GET: LeaveType/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: LeaveType/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LeaveTypeCreate_VM vm)
        {
            if (await _service.CheckLeaveTypeExist(vm.LeaveTypeName ?? ""))
            {
                ModelState.AddModelError(nameof(vm.LeaveTypeName), "Leave Type Name already exists.");
            }
            if (ModelState.IsValid)
            {
                await _service.CreateLeaveTypeAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        // GET: LeaveType/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var viewData = await _service.GetLeaveTypeByIdAsync<LeaveTypeEdit_VM>(id.Value);

            if(viewData == null)
            {
                return NotFound();
            }
            return View(viewData);
        }

        // POST: LeaveType/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LeaveTypeEdit_VM vm)
        {
            if (id != vm.Id)
            {
                return NotFound();
            }
            if (await _service.CheckLeaveTypeEditExist(vm))
            {
                ModelState.AddModelError(nameof(vm.LeaveTypeName), "Leave Type Name already exists.");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    await _service.UpdateLeaveTypeAsync(vm);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if(!await _service.LeaveTypeExists(vm.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }            
            }
            return View(vm);
        }

        // GET: LeaveType/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var viewData = await _service.GetLeaveTypeByIdAsync<LeaveTypeReadOnly_VM>(id.Value);

            if (viewData == null)
            {
                return NotFound();
            }
            return View(viewData);
        }

        // POST: LeaveType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var leaveType = await _service.LeaveTypeExists(id);
            if (leaveType != null)
            {
                await _service.DeleteLeaveTypeAsync(id);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
