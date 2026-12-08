using Grasshopper.Kernel;
using Portia.Infrastructure.Components;
using Portia.Infrastructure.DocStrings;
using Portia.Infrastructure.Features.Bagration;
using Portia.Infrastructure.Helps;
using Portia.Infrastructure.Validators;
using Rhino.Geometry;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Portia.Lite.Components.Main
{
   public class BagrationMeshComponent : GenericBase
   {
      public BagrationMeshComponent() : base(nameof(BagrationMesh),
         Docs.BagrationMesh,
         Naming.Tab,
         Naming.Logic,
         addTabToName: true)
      { }

      public override Guid ComponentGuid =>
            new("3979cc40-e73d-4c36-bae5-46d5f1d02387");

      protected override Bitmap Icon =>
            Properties.Resources.BaseLogo;

      protected override void AddInputFields()
      {
         InString(nameof(BagrationMesh.Name),
                  Docs.BagrationMeshName)
              .InColor("Color",
                  Docs.BagrationMeshColor,
                  Color.FromArgb(190, 190, 190));

         InManager.AddMeshParameter(nameof(BagrationMesh.Meshes),
            nameof(BagrationMesh.Meshes),
            Docs.BagrationMeshes,
            GH_ParamAccess.list);

         SetInputParameterOptionality(new[] { 1 });
      }

      protected override void AddOutputFields()
      {
         OutJson(nameof(BagrationMesh),
            Docs.BagrationMesh);
      }

      protected override void Solve(
         IGH_DataAccess da)
      {
         List<Mesh> meshes = new();

         if (!da.GetItem(0,
                out string name) ||
             !da.GetDataList(2,
                meshes))
         {
            return;
         }

         Color color = da.GetOptionalItem(1,
            Color.FromArgb(190, 190, 190));

         BagrationMesh bagrationMesh = new()
         {
            Name = name.Trim(),
            Red = color.R,
            Green = color.G,
            Blue = color.B,
            Meshes = meshes.Where(x => x != null)
                           .ToList()
         };

         bagrationMesh.Guard();

         Message = $"{bagrationMesh.Name} · {bagrationMesh.Meshes.Count} meshes";

         da.SetData(0,
            bagrationMesh.ToJson());
      }
   }
}
