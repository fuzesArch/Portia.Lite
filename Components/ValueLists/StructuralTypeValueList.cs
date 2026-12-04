using Portia.Infrastructure.Components.ValueLists;
using System;

namespace Portia.Lite.Components.ValueLists
{
   public class StructuralTypeValueList : AbsStructuralTypeValueList
   {
      public StructuralTypeValueList() : base(Naming.Tab,
         Naming.Primitives)
      { }

      public override Guid ComponentGuid =>
            new("48004dde-87ce-4ec5-ad9a-3de2a31f2f05");

      public static StructuralTypeValueList Create() => new();
   }
}
