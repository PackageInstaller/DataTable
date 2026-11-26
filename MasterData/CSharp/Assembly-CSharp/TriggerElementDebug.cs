using System.Collections.Generic;
using System.Text;
using Gameplay.Utility;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

public class TriggerElementDebug
{
	public class TriggerDebugItem
	{
		public string triggerDes = "";

		public List<string> triggerDebugList = new List<string>();
	}

	public static bool triggerDebug;

	public static Dictionary<int, TriggerDebugItem> triggerDebugItemDic { get; private set; }

	public static void TriggerDebugLog(ElementTriggerDataBase triggerData, TriggerElement triggerElement, List<EntityHandle> triggerTargetList)
	{
		if (!triggerDebug)
		{
			return;
		}
		using (new ProfilerScopeName("TriggerElementDebug TriggerDebugLog"))
		{
			if (triggerDebugItemDic == null)
			{
				triggerDebugItemDic = new Dictionary<int, TriggerDebugItem>();
			}
			if (!triggerDebugItemDic.TryGetValue(triggerElement.GetHashCode(), out var value))
			{
				value = new TriggerDebugItem();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("ElementId:");
				stringBuilder.Append(triggerElement.elementId.ToString());
				stringBuilder.Append("+");
				stringBuilder.Append("事件主体目标:");
				stringBuilder.Append("|");
				foreach (EntityHandle triggerTarget in triggerTargetList)
				{
					stringBuilder.Append(triggerTarget.entity.data.configName);
					stringBuilder.Append("|");
				}
				value.triggerDes = stringBuilder.ToString();
				triggerDebugItemDic.Add(triggerElement.GetHashCode(), value);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("事件类型:");
			stringBuilder2.Append(triggerData.triggerEventType.ToString());
			stringBuilder2.Append("+");
			stringBuilder2.Append("自身:");
			stringBuilder2.Append(triggerData.self.entity.data.configName);
			if (triggerData.target != null)
			{
				stringBuilder2.Append("+");
				stringBuilder2.Append("事件对应目标:");
				stringBuilder2.Append(triggerData.target.entity.data.configName);
			}
			if (triggerData.source != null)
			{
				stringBuilder2.Append("+");
				stringBuilder2.Append("元素来源:");
				stringBuilder2.Append(triggerData.source.entity.data.configName);
			}
			value.triggerDebugList.Add(stringBuilder2.ToString());
			Debug.LogError(value.triggerDes + stringBuilder2);
		}
	}
}
