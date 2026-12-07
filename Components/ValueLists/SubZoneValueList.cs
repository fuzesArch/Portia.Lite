using Portia.Infrastructure.Components.ValueLists;
using System;

namespace Portia.Lite.Components.ValueLists
{
   public class SubZoneValueList : AbsSubZoneValueList
   {
      public SubZoneValueList() : base(Naming.Tab,
         Naming.Primitives)
      { }

      public override Guid ComponentGuid =>
            new("ff544c56-05df-4ad9-983c-d1858b8f0649");

      public static SubZoneValueList Create() => new();
   }
}
