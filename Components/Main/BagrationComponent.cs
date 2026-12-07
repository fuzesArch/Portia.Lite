using Grasshopper.Kernel;
using Portia.Infrastructure.Components;
using Portia.Infrastructure.DocStrings;
using Portia.Infrastructure.Features.Bagration;
using Portia.Infrastructure.Helps;
using Portia.Infrastructure.Validators;
using Portia.Lite.Components.ValueLists;
using Rhino.Geometry;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Portia.Lite.Components.Main
{
   public class BagrationComponent : GenericBase
   {
      public BagrationComponent() : base(nameof(Bagration),
         Docs.Bagration,
         Naming.Tab,
         Naming.Logic,
         addTabToName: true)
      { }

      public override Guid ComponentGuid =>
            new("c53ebc51-2a71-4eb6-aafa-b6fa4f14020f");

      protected override Bitmap Icon =>
            Properties.Resources.BaseLogo;

      protected override void AddInputFields()
      {
         InManager.AddCurveParameter(nameof(Bagration.Curves),
            nameof(Bagration.Curves),
            Docs.BagrationCurves.Add(Prefix.CurveList),
            GH_ParamAccess.list);

         InEnum(nameof(HostShape),
                  Docs.BagrationHostShape + typeof(HostShape).ToEnumString(),
                  default(HostShape).ToString())
              .InEnum(nameof(Hierarchy),
                  Docs.BagrationHierarchy + typeof(Hierarchy).ToEnumString(),
                  default(Hierarchy).ToString())
              .InEnum(nameof(SubZone),
                  Docs.BagrationSubZone + typeof(SubZone).ToEnumString(),
                  default(SubZone).ToString())
              .InEnum(nameof(StructuralType),
                  Docs.BagrationStructuralType + typeof(StructuralType).ToEnumString(),
                  default(StructuralType).ToString())
              .InDouble(nameof(BagrationFeature.CrossSectionRadius),
                  Docs.CrossSectionRadius)
              .InString(nameof(BagrationFeature.Tag),
                  Docs.BagrationTag,
                  "");

         SetInputParameterOptionality(new[] { 1, 2, 3, 4, 6 });
      }

      protected override void AddOutputFields()
      {
         OutJson(nameof(Bagration),
            Docs.Bagration);

         OutManager.AddCurveParameter(nameof(Bagration.Curves),
            nameof(Bagration.Curves),
            Docs.BagrationCurves,
            GH_ParamAccess.list);
      }

      public override void AddedToDocument(
         GH_Document document)
      {
         base.AddedToDocument(document);

         HostShapeValueList.Create()
                      .AddAsSource(this,
                          1);

         HierarchyValueList.Create()
                           .AddAsSource(this,
                               2);

         SubZoneValueList.Create()
                      .AddAsSource(this,
                          3);

         StructuralTypeValueList.Create()
                                .AddAsSource(this,
                                    4);
      }

      protected override void Solve(
         IGH_DataAccess da)
      {
         List<Curve> curves = new();

         if (!da.GetDataList(0,
                curves) ||
            !da.GetItem(5,
               out double radius))
         {
            return;
         }

         Bagration bagration = new()
         {
            Curves = curves.Where(x => x != null)
                           .ToList(),
            BagrationFeature = new BagrationFeature
            {
               HostShape = (HostShape)da.GetOptionalItem(1,
                  0),
               Hierarchy = (Hierarchy)da.GetOptionalItem(2,
                  0),
               SubZone = (SubZone)da.GetOptionalItem(3,
                  0),
               StructuralType = (StructuralType)da.GetOptionalItem(4,
                  0),
               CrossSectionRadius = radius,
               Tag = da.GetOptionalItem(6,
                  "")
            }
         };

         bagration.Guard();

         Message = $"{bagration.Curves.Count} curves · {bagration.BagrationFeature.SubZone}";

         da.SetData(0,
            bagration.ToJson());

         da.SetDataList(1,
            bagration.Curves);
      }
   }
}
