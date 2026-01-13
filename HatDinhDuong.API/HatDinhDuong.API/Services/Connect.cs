using HatDinhDuong.API.Data;
using System;

namespace HatDinhDuong.API.Services
{
    public class Connect : IConnect
    {
        private readonly ApplicationDbContext _context;

        public Connect(ApplicationDbContext context)
        {
            _context = context;
        }

        public string Ping()
        {
            return "Service connected successfully";
        }

    }
}
