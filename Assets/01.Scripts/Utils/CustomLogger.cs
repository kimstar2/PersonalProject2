using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets._01.Scripts.Utils
{
    public static class CustomLogger
    {
        public static void Assert(params (bool condition,string msg)[] args)
        {
            foreach (var arg in args) 
                Assert(arg.condition, arg.msg);
        }


        public static void Assert(params bool[] conditions)
        {
            foreach (var con in conditions)
                Assert(con);
        }

        public static void Assert(bool condition)
        {
            Debug.Assert(condition);
        }

        public static void Assert(bool condition, string message)
        {
            Debug.Assert(condition,message);
        }

        public static void AssertArray(string msg, params bool[] conditions)
        {
            foreach (var condition in conditions)
                Assert(condition, msg);
        }

        public static void Log(string message)
        {
            Debug.Log(message);
        }
    }
}
