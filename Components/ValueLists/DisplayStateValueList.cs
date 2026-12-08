using Portia.Infrastructure.Components.ValueLists;
using System;

namespace Portia.Lite.Components.ValueLists
{
   public class DisplayStateValueList : AbsDisplayStateValueList
   {
      public DisplayStateValueList() : base(Naming.Tab,
         Naming.Primitives)
      { }

      public override Guid ComponentGuid =>
            new("d25e229d-db7b-455c-aba6-1abe3e68b435");

      public static DisplayStateValueList Create() => new();
   }
}
