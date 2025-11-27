using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

interface ILoader
{
    string Load(string path);
}

