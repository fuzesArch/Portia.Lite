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
   public class BagrationStructureComponent : GenericBase
   {
      public BagrationStructureComponent() : base(nameof(BagrationStructure),
         Docs.BagrationStructure,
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
         InManager.AddCurveParameter(nameof(BagrationStructure.Curves),
            nameof(BagrationStructure.Curves),
            Docs.BagrationStructureCurves.Add(Prefix.CurveList),
            GH_ParamAccess.list);

         InEnum(nameof(Host),
                  Docs.BagrationHost + typeof(Host).ToEnumString(),
                  default(Host).ToString())
              .InEnum(nameof(Hierarchy),
                  Docs.BagrationHierarchy + typeof(Hierarchy).ToEnumString(),
                  default(Hierarchy).ToString())
              .InEnum(nameof(Part),
                  Docs.BagrationPart + typeof(Part).ToEnumString(),
                  default(Part).ToString())
              .InEnum(nameof(StructuralType),
                  Docs.BagrationStructuralType + typeof(StructuralType).ToEnumString(),
                  default(StructuralType).ToString())
              .InDouble(nameof(BagrationStructureFeature.CrossSectionRadius),
                  Docs.CrossSectionRadius)
              .InString(nameof(BagrationStructureFeature.Tag),
                  Docs.BagrationTag,
                  "")
              .InString(nameof(BagrationStructureFeature.Name),
                  Docs.Name,
                  BagrationStructureFeature.FeatureName);

         SetInputParameterOptionality(new[] { 1, 2, 3, 4, 6, 7 });
      }

      protected override void AddOutputFields()
      {
         OutJson(nameof(BagrationStructure),
            Docs.BagrationStructure);
      }

      public override void AddedToDocument(
         GH_Document document)
      {
         base.AddedToDocument(document);

         HostValueList.Create()
                      .AddAsSource(this,
                          1);

         HierarchyValueList.Create()
                           .AddAsSource(this,
                               2);

         PartValueList.Create()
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

         string name = da.GetOptionalItem(7,
            BagrationStructureFeature.FeatureName);

         BagrationStructure structure = new()
         {
            Curves = curves.Where(x => x != null)
                           .ToList(),
            BagrationStructureFeature = new BagrationStructureFeature
            {
               Name = string.IsNullOrWhiteSpace(name)
                     ? BagrationStructureFeature.FeatureName
                     : name,
               Host = (Host)da.GetOptionalItem(1,
                  0),
               Hierarchy = (Hierarchy)da.GetOptionalItem(2,
                  0),
               Part = (Part)da.GetOptionalItem(3,
                  0),
               StructuralType = (StructuralType)da.GetOptionalItem(4,
                  0),
               CrossSectionRadius = radius,
               Tag = da.GetOptionalItem(6,
                  "")
            }
         };

         structure.Guard();

         Message = $"{structure.Curves.Count} curves · {structure.BagrationStructureFeature.Part}";

         da.SetData(0,
            structure.ToJson());
      }
   }
}
