using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PF_LAB3_BSIT31A1_Jerome_Mendoza.Models
{
    public class PaginatedList<T> : List<T>
    {
        public int PageIndex { get; private set; }
        public int TotalPages { get; private set; }
        public int TotalItems { get; private set; }

        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            TotalItems = count;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            // Ensure TotalPages is always at least 1
            if (TotalPages < 1) TotalPages = 1;

            // Clamp PageIndex so it’s within range
            if (pageIndex < 1) pageIndex = 1;
            if (pageIndex > TotalPages) pageIndex = TotalPages;

            PageIndex = pageIndex;

            this.AddRange(items);
        }

        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();

            // Make sure totalPages is at least 1
            var totalPages = (int)Math.Ceiling(count / (double)pageSize);
            if (totalPages < 1) totalPages = 1;

            // Clamp pageIndex so it is always valid
            if (pageIndex < 1) pageIndex = 1;
            if (pageIndex > totalPages) pageIndex = totalPages;

            var items = await source
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
    }
}
