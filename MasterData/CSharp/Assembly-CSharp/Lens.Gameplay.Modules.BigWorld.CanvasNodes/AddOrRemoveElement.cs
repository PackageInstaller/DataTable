using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/元素")]
[Description("给指定的Entity注入或清楚元素")]
[Name("注入或清除元素", 0)]
[Icon("WheelchairMove", false, "")]
public class AddOrRemoveElement : ActionTask
{
	public enum OperateType
	{
		[InspectorName("注入")]
		Inject,
		[InspectorName("清除")]
		Clear
	}

	public struct operateElementDataBase
	{
		public int elementId;

		public int layers;
	}

	public struct clearElementData
	{
		public operateElementDataBase baseData;

		public bool clearAll;
	}

	[Name("选择模式", 0)]
	public OperateType operateType = OperateType.Clear;

	[Name("Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[ShowIf("operateType", 0, false)]
	public List<operateElementDataBase> AddElements;

	[ShowIf("operateType", 1, false)]
	public List<clearElementData> RemoveElements;

	protected override void OnExecute()
	{
		EntityHandle entityHandle = targetEntity.value.entity;
		if (entityHandle != null && entityHandle.IsValid())
		{
			if (operateType == OperateType.Clear)
			{
				if (RemoveElements != null)
				{
					for (int i = 0; i < RemoveElements.Count; i++)
					{
						bool clearAll = RemoveElements.get_Item(i).clearAll;
						int elementId = RemoveElements.get_Item(i).baseData.elementId;
						using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
						filterElementTransmitArgs.configId = elementId;
						if (!clearAll)
						{
							filterElementTransmitArgs.layers = RemoveElements.get_Item(i).baseData.layers;
						}
						entityHandle.entity.Transmit(ETransmitType.FreeElementByConfigId, filterElementTransmitArgs);
					}
				}
			}
			else if (AddElements != null)
			{
				for (int j = 0; j < AddElements.Count; j++)
				{
					int elementId2 = AddElements.get_Item(j).elementId;
					int layers = AddElements.get_Item(j).layers;
					for (int k = 0; k < layers; k++)
					{
						ConfigObject element = SkillConfigManager.GetElement(elementId2);
						IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
						element2.SetExecutor(entityHandle, entityHandle, entityHandle);
						element2.Parse(element, SkillSourceStruct.s_default, new CustomBattleVerifyInfo
						{
							battleIndex = 0uL,
							relatedIndex = 0uL,
							skillVerifyType = SkillVerifyType.SkillVerifyTypeBehavior,
							source_id = (uint)entityHandle.GetEntity<AliveEntity>().data.behaviorTreeID,
							opTime = (ulong)TimeUtility.NowMillisecond
						});
						entityHandle.entity.Execute(element2);
					}
				}
			}
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}
}
