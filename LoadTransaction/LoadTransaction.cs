using System;
using System.Collections.Generic;
using System.Text;
using LoadTransactionNetwork;
using LoadTransactionService;

namespace LoadTransaction
{
    internal class LoadTransaction
    {
        static void Main(string[] args)
        {
            LoadService service = new LoadService();
            service.Start();
        }
    }
}