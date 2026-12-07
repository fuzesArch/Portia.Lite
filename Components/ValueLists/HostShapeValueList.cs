using Portia.Infrastructure.Components.ValueLists;
using System;

namespace Portia.Lite.Components.ValueLists
{
   public class HostShapeValueList : AbsHostShapeValueList
   {
      public HostShapeValueList() : base(Naming.Tab,
         Naming.Primitives)
      { }

      public override Guid ComponentGuid =>
            new("26a642ec-a213-48db-b7f4-474faa850f78");

      public static HostShapeValueList Create() => new();
   }
}
