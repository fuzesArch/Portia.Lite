using Grasshopper.Kernel;
using Portia.Infrastructure.Components;
using Portia.Infrastructure.DocStrings;
using Portia.Infrastructure.Features.Bagration;
using Portia.Infrastructure.Helps;
using Portia.Infrastructure.Validators;
using Rhino.Geometry;
using System;
using System.Drawing;

namespace Portia.Lite.Components.Main
{
   public class BagrationClipperComponent : GenericBase
   {
      public BagrationClipperComponent() : base(nameof(BagrationClipper),
         Docs.BagrationClipper,
         Naming.Tab,
         Naming.Logic,
         addTabToName: true)
      { }

      public override Guid ComponentGuid =>
            new("b6f1d0a4-5c83-4e2b-9a7d-2e41c8f3a915");

      protected override Bitmap Icon =>
            Properties.Resources.BaseLogo;

      protected override void AddInputFields()
      {
         InString(nameof(BagrationClipper.Name),
                  Docs.BagrationClipperName);

         InManager.AddLineParameter(nameof(Line),
            nameof(Line),
            Docs.BagrationClipperLine,
            GH_ParamAccess.item);
      }

      protected override void AddOutputFields()
      {
         OutJson(nameof(BagrationClipper),
            Docs.BagrationClipper);
      }

      protected override void Solve(
         IGH_DataAccess da)
      {
         Line line = Line.Unset;

         if (!da.GetItem(0,
                out string name) ||
             !da.GetData(1,
                ref line))
         {
            return;
         }

         BagrationClipper bagrationClipper = new()
         {
            Name = name.Trim(),
            Start = line.From,
            End = line.To
         };

         bagrationClipper.Guard();

         Message = $"{bagrationClipper.Name} · {line.Length:0.##}";

         da.SetData(0,
            bagrationClipper.ToJson());
      }
   }
}
