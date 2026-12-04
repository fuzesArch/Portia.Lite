using Portia.Infrastructure.Components.ValueLists;
using System;

namespace Portia.Lite.Components.ValueLists
{
   public class HierarchyValueList : AbsHierarchyValueList
   {
      public HierarchyValueList() : base(Naming.Tab,
         Naming.Primitives)
      { }

      public override Guid ComponentGuid =>
            new("aeb57f13-e1f3-41db-912e-d1055e488d45");

      public static HierarchyValueList Create() => new();
   }
}
