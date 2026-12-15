using Grasshopper.Kernel;
using Grasshopper.Kernel.Parameters;
using Portia.Infrastructure.Components;
using Portia.Infrastructure.Components.ValueLists;
using Portia.Infrastructure.DocStrings;
using Portia.Infrastructure.Features.Bagration;
using Portia.Infrastructure.Features.Base;
using Portia.Infrastructure.Graphs;
using Portia.Infrastructure.Helps;
using Portia.Infrastructure.Rules.Base;
using Portia.Infrastructure.Tasks.AI;
using Portia.Infrastructure.Tasks.Base;
using Portia.Infrastructure.Tasks.RuleBased;
using Portia.Infrastructure.Tasks.RuleBased.Filtering;
using Portia.Infrastructure.Tasks.RuleBased.Setting.
      FeatureSetting;
using Portia.Infrastructure.Tasks.RuleBased.Setting.
      IndexSetting;
using Portia.Infrastructure.Tasks.RuleBased.Setting.
      TypeSetting;
using Portia.Infrastructure.Tasks.RuleBased.Verification;
using Portia.Infrastructure.Tasks.RuleBased.Addition;
using Portia.Infrastructure.Tasks.RuleBased.Blossom;
using Portia.Infrastructure.Tasks.RuleBased.Removal;
using Portia.Infrastructure.Tasks.TypeSettingByIndex;
using Portia.Infrastructure.Primitives.Dtos;
using Portia.Infrastructure.Tasks.FeatureSetting;
using Portia.Infrastructure.Validators;
using Portia.Infrastructure.Tasks.Querying;
using Portia.Lite.Components.ValueLists;
using Portia.Lite.Core.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;

#if INTERNAL
using Portia.Infrastructure.Tasks.Solving;
using Portia.Infrastructure.Solvers.Base;
#endif

namespace Portia.Lite.Components.DropDowns
{
   public class
         TaskDropDown : AbsDropDownComponent<TaskMode>
   {
      public TaskDropDown() : base(nameof(TaskDropDown)
              .Substring(0,
                  4),
         Docs.Task,
         Naming.Tab,
         Naming.Logic,
         addTabToName: true)
      { }

      public override Guid ComponentGuid =>
            new("700c752f-a51e-4a2e-944a-a8941d1fc518");

      protected override System.Drawing.Bitmap Icon =>
            Properties.Resources.BaseLogo;

      private AbsTask _task;
      private List<IRule> _rules;

      protected override void AddOutputFields()
      {
         OutString(nameof(AbsTask)
                 .Substring(3),
            Docs.Task);
      }

      protected override void CommonOutputSetting(
         IGH_DataAccess da)
      {
         // an empty answer input leaves no task
         if (_task == null) return;

         _task.Guard();
         Message = _task.ComponentMessage();

         da.SetData(0,
            _task.ToJson());
      }

      protected void SetRules(
         IGH_DataAccess da)
      {
         if (!da.GetItems(0,
            out List<string> jsons))
         {
            return;
         }

         _rules = jsons.FromJson<IRule>()
                       .ToList();
      }

      protected void BySetIndices<T>(
         IGH_DataAccess da)
            where T : AbsSetIndicesTask, new()
      {
         SetRules(da);

         if (_rules == null)
         {
            return;
         }

         if (!da.GetItems(1,
            out List<int> indices))
         {
            return;
         }

         _task = new T
               { Rules = _rules, Indices = indices };
      }


      protected void BySetTypes<T>(
         IGH_DataAccess da) where T : AbsSetTypesTask, new()
      {
         SetRules(da);

         if (_rules == null)
         {
            return;
         }

         if (!da.GetItems(1,
            out List<string> types))
         {
            return;
         }

         _task = new T { Rules = _rules, Types = types };
      }

      protected void BySetFeatures<T>(
         IGH_DataAccess da)
            where T : AbsSetFeaturesTask, new()
      {
         SetRules(da);

         if (_rules == null)
         {
            return;
         }

         if (!da.GetItems(1,
            out List<string> jsons))
         {
            return;
         }

         _task = new T
         {
            Rules = _rules,
            Features = jsons.FromJson<IFeature>()
                            .ToList()
         };
      }

      protected void ByGetByRules<T>(
         IGH_DataAccess da)
            where T : AbsGetByRulesTask, new()
      {
         SetRules(da);

         if (_rules == null)
         {
            return;
         }

         _task = new T { Rules = _rules };
      }

      protected void ByVerify<T>(
         IGH_DataAccess da) where T : AbsVerifyTask, new()
      {
         SetRules(da);

         if (_rules == null)
         {
            return;
         }

         if (!da.GetItems(1,
            out List<string> rulesToVerifyJsons))
         {
            return;
         }

         _task = new T
         {
            Rules = _rules,
            RulesToVerify = rulesToVerifyJsons
                           .FromJson<IRule>()
                           .ToList()
         };
      }

      protected void ByAddNodesToEdges(
         IGH_DataAccess da)
      {
         SetRules(da);

         if (_rules == null)
         {
            return;
         }

         if (!da.GetItems(1,
            out List<double> parameters))
         {
            return;
         }

         string nodeType = da.GetOptionalItem(2,
            GraphIdentity.DefType);

         _task = new AddNodesToEdges
         {
            Rules = _rules,
            Parameters = parameters.OrderBy(x => x)
                                   .ToList(),
            NodeType = nodeType
         };
      }

      protected void ByAddEdges(
         IGH_DataAccess da)
      {
         if (!da.GetItem(0,
            out string startRuleJson))
         {
            return;
         }

         if (!da.GetItem(1,
            out string endRuleJson))
         {
            return;
         }

         string edgeType = da.GetOptionalItem(2,
            GraphIdentity.DefType);

         _task = new AddEdges
         {
            StartNodeRule =
                  startRuleJson.FromJson<INodeEvaluator>(),
            EndNodeRule =
                  endRuleJson.FromJson<INodeEvaluator>(),
            EdgeType = edgeType
         };
      }


      #if INTERNAL
      protected void BySolve(
         IGH_DataAccess da)
      {
         if (!da.GetItems(0,
            out List<string> solverJsons))
         {
            return;
         }

         _task = new Solve
         {
            Solvers = solverJsons.FromJson<ISolver>()
                                 .ToList()
         };
      }
      #endif

      protected void BySetEdgeTypesInOrder(
         IGH_DataAccess da)
      {
         if (!da.GetItems(0,
            out List<string> types))
         {
            return;
         }

         _task = new SetEdgeTypesInOrder { Types = types };
      }

      protected void BySetFeaturesInOrder<T>(
         IGH_DataAccess da)
            where T : AbsSetFeaturesInOrderTask, new()
      {
         if (!da.GetItems(0,
            out List<string> jsons))
         {
            return;
         }

         _task = new T
         {
            Features = jsons.FromJson<IFeature>()
                            .ToList()
         };
      }

      protected void ByAiResponse(
         IGH_DataAccess da)
      {
         if (!da.GetItem(0,
            out string aiResponse))
         {
            return;
         }

         _task = new AiResponseTask
               { AiResponse = aiResponse };
      }

      protected void ByBlossom(
         IGH_DataAccess da)
      {
         SetRules(da);

         if (_rules == null)
         {
            return;
         }

         if (!da.GetItem(1,
            out double radius))
         {
            return;
         }

         string edgeType = da.GetOptionalItem(2,
            GraphIdentity.DefType);

         _task = new BlossomTask
         {
            Rules = _rules, Radius = radius,
            EdgeType = edgeType
         };
      }


      protected static ParameterConfig NodeRulesParam() =>
            JsonsParam(nameof(Docs.NodeRules),
               Docs.NodeRules);

      protected static ParameterConfig EdgeRulesParam() =>
            JsonsParam(nameof(Docs.EdgeRules),
               Docs.EdgeRules);

      protected static ParameterConfig IndicesParam() =>
            new(() => new Param_Integer(),
               nameof(AbsSetIndicesTask.Indices),
               Docs.Indices.Add(Prefix.IntegerList),
               GH_ParamAccess.list);

      protected static ParameterConfig TypesParam() =>
            new(() => new Param_String(),
               nameof(AbsSetTypesTask.Types),
               Docs.Types.Add(Prefix.StringList),
               GH_ParamAccess.list);

      protected static ParameterConfig ParametersParam() =>
            new(() => new Param_Number(),
               nameof(AddNodesToEdges.Parameters),
               Docs.EdgeParameters.Add(Prefix.DoubleList),
               GH_ParamAccess.list);

      protected static ParameterConfig OptionalTypeParam(
         string name) =>
            new(() => new Param_String(),
               name,
               Docs.Type.Add(Prefix.String)
                   .ByDefault(GraphIdentity.DefType),
               GH_ParamAccess.item,
               isOptional: true);

      protected static ParameterConfig NodeRuleParam(
         string name,
         string description) =>
            new(() => new Param_String(),
               name,
               description.Add(Prefix.Json),
               GH_ParamAccess.item);

      protected static ParameterConfig AiResponseParam() =>
            new(() => new Param_String(),
               nameof(AiResponseTask.AiResponse),
               "AI response to translate into tasks.",
               GH_ParamAccess.item);

      protected override
            Dictionary<TaskMode, ParameterSetup>
            DefineSetup()
      {
         return new Dictionary<TaskMode, ParameterSetup>
         {
            {
               TaskMode.SetNodeTypes, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     NodeRulesParam(), TypesParam()
                  },
                  BySetTypes<SetNodeTypes>,
                  Docs.SetNodeTypes)
            },
            {
               TaskMode.SetEdgeTypes, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     EdgeRulesParam(),
                     TypesParam()
                  },
                  BySetTypes<SetEdgeTypes>,
                  Docs.SetEdgeTypes)
            },
            {
               TaskMode.SetEdgeTypesInOrder,
               new ParameterSetup(new List<ParameterConfig>
                        { TypesParam() },
                  BySetEdgeTypesInOrder,
                  Docs.SetEdgeTypesByIndex)
            },
            {
               TaskMode.SetNodeFeaturesInOrder,
               new ParameterSetup(new List<ParameterConfig>
                  {
                     JsonsParam(nameof(Docs.NodeFeatures),
                        Docs.SetNodeFeaturesInOrder)
                  },
                  BySetFeaturesInOrder<SetNodeFeaturesInOrder>,
                  Docs.SetNodeFeaturesInOrder)
            },
            {
               TaskMode.SetEdgeFeaturesInOrder,
               new ParameterSetup(new List<ParameterConfig>
                  {
                     JsonsParam(nameof(Docs.EdgeFeatures),
                        Docs.SetEdgeFeaturesInOrder)
                  },
                  BySetFeaturesInOrder<SetEdgeFeaturesInOrder>,
                  Docs.SetEdgeFeaturesInOrder)
            },
            {
               TaskMode.FilterNodes, new ParameterSetup(
                  new List<ParameterConfig>
                        { NodeRulesParam(), },
                  ByGetByRules<FilterNodes>,
                  Docs.FilterNodes)
            },
            {
               TaskMode.FilterEdges, new ParameterSetup(
                  new List<ParameterConfig>
                        { EdgeRulesParam(), },
                  ByGetByRules<FilterEdges>,
                  Docs.FilterEdges)
            },
            #if INTERNAL
            {
               TaskMode.SetNodeIndices, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     NodeRulesParam(), IndicesParam()
                  },
                  BySetIndices<SetNodeIndices>,
                  Docs.SetNodeIndices)
            },
            {
               TaskMode.SetEdgeIndices, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     EdgeRulesParam(), IndicesParam()
                  },
                  BySetIndices<SetEdgeIndices>,
                  Docs.SetEdgeIndices)
            },
            {
               TaskMode.SetNodeFeatures, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     NodeRulesParam(),
                     JsonsParam(nameof(Docs.NodeFeatures),
                        Docs.SetNodeFeatures)
                  },
                  BySetFeatures<SetNodeFeatures>,
                  Docs.SetNodeFeatures)
            },
            {
               TaskMode.VerifyNodes, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     NodeRulesParam(),
                     JsonsParam(
                        nameof(Docs.NodeRulesToVerify),
                        Docs.NodeRulesToVerify),
                  },
                  ByVerify<VerifyNodes>,
                  Docs.VerifyNodes)
            },

            {
               TaskMode.SetEdgeFeatures, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     EdgeRulesParam(),
                     JsonsParam(nameof(Docs.EdgeFeatures),
                        Docs.SetEdgeFeatures)
                  },
                  BySetFeatures<SetEdgeFeatures>,
                  Docs.SetEdgeFeatures)
            },

            {
               TaskMode.VerifyEdges, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     EdgeRulesParam(),
                     JsonsParam(
                        nameof(Docs.EdgeRulesToVerify),
                        Docs.EdgeRulesToVerify)
                  },
                  ByVerify<VerifyEdges>,
                  Docs.VerifyEdges)
            },
            {
               TaskMode.RemoveNodes, new ParameterSetup(
                  new List<ParameterConfig>
                        { NodeRulesParam(), },
                  ByGetByRules<RemoveNodes>,
                  Docs.RemoveNodes)
            },
            {
               TaskMode.RemoveEdges, new ParameterSetup(
                  new List<ParameterConfig>
                        { EdgeRulesParam(), },
                  ByGetByRules<RemoveEdges>,
                  Docs.RemoveEdges)
            },
            {
               TaskMode.Solve, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     JsonsParam(nameof(Docs.Solvers),
                        Docs.Solvers),
                  },
                  BySolve,
                  Docs.Solve)
            },
            {
               TaskMode.AddNodesToEdges, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     EdgeRulesParam(),
                     ParametersParam(),
                     OptionalTypeParam(
                        nameof(AddNodesToEdges.NodeType)),
                  },
                  ByAddNodesToEdges,
                  Docs.AddNodesToEdges)
            },
            {
               TaskMode.AddEdges, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     NodeRuleParam(
                        nameof(AddEdges.StartNodeRule),
                        Docs.Rule),
                     NodeRuleParam(
                        nameof(AddEdges.EndNodeRule),
                        Docs.Rule),
                     OptionalTypeParam(
                        nameof(AddEdges.EdgeType))
                  },
                  ByAddEdges,
                  Docs.AddEdges)
            },
            {
               TaskMode.AiResponse, new ParameterSetup(
                  new List<ParameterConfig>
                        { AiResponseParam() },
                  ByAiResponse,
                  Docs.AiResponseTask)
            },
            {
               TaskMode.Blossom, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     NodeRulesParam(),
                     new(() => new Param_Number(),
                        nameof(BlossomTask.Radius),
                        Docs.Blossom.Add(Prefix.Double),
                        GH_ParamAccess.item),
                     OptionalTypeParam(
                        nameof(BlossomTask.EdgeType))
                  },
                  ByBlossom,
                  Docs.Blossom)
            },
            #endif
            {
               TaskMode.BuildGridFeatures,
               new ParameterSetup(
                  new List<ParameterConfig>(),
                  ByGridFeatures,
                  Docs.SetupGrid)
            },
            {
               TaskMode.BuildPattern, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     StringParam(nameof(PatternDto),
                        Docs.PatternJson)
                  },
                  ByBuildPattern,
                  Docs.BuildPattern)
            },
            {
               TaskMode.BuildModels, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     StringParam(nameof(ModelDto),
                        Docs.ModelJson)
                  },
                  ByBuildModels,
                  Docs.BuildModels)
            },
            {
               TaskMode.GetBagrations, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     SelectionParam(nameof(GetBagrations.HostShapes),
                        Docs.BagrationHostShape,
                        () => HostShapeValueList.Create()
                                                .AsCheckList()),
                     SelectionParam(nameof(GetBagrations.Hierarchies),
                        Docs.BagrationHierarchy,
                        () => HierarchyValueList.Create()
                                                .AsCheckList()),
                     SelectionParam(nameof(GetBagrations.SubZones),
                        Docs.BagrationSubZone,
                        () => SubZoneValueList.Create()
                                              .AsCheckList()),
                     SelectionParam(nameof(GetBagrations.StructuralTypes),
                        Docs.BagrationStructuralType,
                        () => StructuralTypeValueList.Create()
                                                     .AsCheckList())
                  }.Concat(BagrationOutputParams())
                   .ToList(),
                  ByGetBagrations,
                  Docs.GetBagrations)
            },
            {
               TaskMode.GetBagrationsFromState, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     new(() => new Param_Integer(),
                        nameof(GetBagrationsFromState.DisplayStates),
                        Docs.BagrationDisplayStates.Add(Prefix.IntegerList),
                        GH_ParamAccess.list,
                        listFactory: DisplayStateValueList.Create)
                  }.Concat(BagrationOutputParams())
                   .ToList(),
                  ByGetBagrationsFromState,
                  Docs.GetBagrationsFromState)
            },
            {
               TaskMode.GetBagrationScene, new ParameterSetup(
                  new List<ParameterConfig>
                  {
                     new(() => new Param_String(),
                        nameof(GetBagrationScene.Title),
                        Docs.BagrationReportTitle.Add(Prefix.String),
                        GH_ParamAccess.item,
                        isOptional: true),
                     JsonsParam(nameof(GetBagrationScene.BagrationMeshes),
                        Docs.BagrationMeshGroups,
                        true),
                     JsonsParam(nameof(GetBagrationScene.BagrationClippers),
                        Docs.BagrationClippers,
                        true)
                  },
                  ByGetBagrationScene,
                  Docs.GetBagrationScene)
            },
         };
      }

      private static ParameterConfig SelectionParam(
         string name,
         string description,
         Func<IAbsValueList> listFactory) =>
            new(() => new Param_Integer(),
               name,
               (description + " " + Docs.BagrationSelection)
                    .Add(Prefix.IntegerList),
               GH_ParamAccess.list,
               isOptional: true,
               listFactory: listFactory);

      private static IEnumerable<ParameterConfig> BagrationOutputParams() =>
            new List<ParameterConfig>
            {
               new(() => new Param_Number(),
                  nameof(GetBagrations.Transparency),
                  Docs.BagrationTransparency.Add(Prefix.Double),
                  GH_ParamAccess.item,
                  isOptional: true),
               new(() => new Param_String(),
                  nameof(GetBagrations.Title),
                  Docs.BagrationReportTitle.Add(Prefix.String),
                  GH_ParamAccess.item,
                  isOptional: true),
               new(() => new Param_String(),
                  nameof(GetBagrations.FirstColumnValues),
                  Docs.FirstColumnValues.Add(Prefix.StringList),
                  GH_ParamAccess.list,
                  isOptional: true),
               new(() => new Param_String(),
                  nameof(GetBagrations.SecondColumnValues),
                  Docs.SecondColumnValues.Add(Prefix.StringList),
                  GH_ParamAccess.list,
                  isOptional: true)
            };

      private static T WithBagrationOutputs<T>(
         T task,
         IGH_DataAccess da,
         int first) where T : GetBagrations
      {
         task.Transparency = da.GetOptionalItem(first,
            50.0);

         task.Title = da.GetOptionalItem(first + 1,
            "");

         task.FirstColumnValues = da.GetOptionalItems<string>(first + 2);
         task.SecondColumnValues = da.GetOptionalItems<string>(first + 3);

         return task;
      }

      private void ByGetBagrations(
         IGH_DataAccess da) =>
            _task = WithBagrationOutputs(new GetBagrations
               {
                  HostShapes = da.GetOptionalItems<int>(0),
                  Hierarchies = da.GetOptionalItems<int>(1),
                  SubZones = da.GetOptionalItems<int>(2),
                  StructuralTypes = da.GetOptionalItems<int>(3)
               },
               da,
               4);

      private void ByGetBagrationScene(
         IGH_DataAccess da) =>
            _task = new GetBagrationScene
            {
               Title = da.GetOptionalItem(0,
                  "Bagration"),
               BagrationMeshes = da.GetOptionalItems<string>(1)
                                   .Where(x => !string.IsNullOrWhiteSpace(x))
                                   .FromJson<BagrationMesh>()
                                   .ToList(),
               BagrationClippers = da.GetOptionalItems<string>(2)
                                     .Where(x => !string.IsNullOrWhiteSpace(x))
                                     .FromJson<BagrationClipper>()
                                     .ToList()
            };

      private void ByGetBagrationsFromState(
         IGH_DataAccess da) =>
            _task = da.GetItems(0,
               out List<int> states)
                  ? WithBagrationOutputs(new GetBagrationsFromState
                     {
                        DisplayStates = states.Select(x => (DisplayState)x)
                                              .ToList()
                     },
                     da,
                     1)
                  : null;

      // ---------------------------------------------------------------- layers

      private void ByGridFeatures(
         IGH_DataAccess da) =>
            _task = new BuildGridFeatures();

      private void ByBuildPattern(
         IGH_DataAccess da) =>
            _task = ReadAnswer<PatternDto>(da) is { } answer
                  ? new BuildPatternFeatures
                        { Dto = answer }
                  : null;

      private void ByBuildModels(
         IGH_DataAccess da) =>
            _task = ReadAnswer<ModelDto>(da) is { } answer
                  ? new BuildModelAssetFeatures
                        { Dto = answer }
                  : null;

      // a model's JSON answer from the first input; null when empty or unreadable
      private T ReadAnswer<T>(
         IGH_DataAccess da) where T : class
      {
         if (!da.GetItem(0,
               out string json) ||
            string.IsNullOrWhiteSpace(json))
         {
            return null;
         }

         try
         {
            return json.FromAiJson<T>();
         }
         catch (Exception ex)
         {
            AddRuntimeMessage(GH_RuntimeMessageLevel.Error,
               $"The answer could not be read: {ex.Message}");

            return null;
         }
      }
   }
}
