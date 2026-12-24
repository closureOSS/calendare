
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Calendare.Server.Middleware;



public class CaldavOptions
{
    public Dictionary<string, Type> Handlers { get; } = [with(global::System.StringComparer.Ordinal)];
    public HashSet<string> UnsupportedMethods { get; } = [with(global::System.StringComparer.Ordinal)];
    public Dictionary<XName, Type> Reports { get; } = [];
}
