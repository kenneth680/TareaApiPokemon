using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Personaje.Modelos;

class Pokemon
{
    public string name { get; set; }
    public List<TipoWrapper> types { get; set; }
}

class TipoWrapper
{
    public TipoInfo type { get; set; }
}

class TipoInfo
{
    public string name { get; set; }
}