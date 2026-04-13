using System;
using MyGeneric = System.Collections.Generic;
using static System.Console;

namespace HelloWorldApp
{
    public class TestAliases
    {
        public void TestMethod()
        {
            MyGeneric.List<string> items = new MyGeneric.List<string>();
            WriteLine("Testing aliases");
        }
    }
}