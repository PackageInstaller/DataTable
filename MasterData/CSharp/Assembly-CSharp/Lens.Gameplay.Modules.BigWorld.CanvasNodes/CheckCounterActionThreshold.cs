using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("检测反击值", 0)]
[Description("根据反击值是否达到反击阈值返回成功或失败")]
public class CheckCounterActionThreshold : ConditionTask
{
	protected override string info
	{
		get
		{
			if (entity?.GetEntity<AliveEntity>() == null)
			{
				return "检测达到反击阈值";
			}
			return $"存在阈值({entity.GetEntity<AliveEntity>().data.aiProperty.counterActionThreshold} > 0) && 反击值[{entity.GetEntity<AliveEntity>().data.aiProperty.counterActionValue}] > 阈值[{entity.GetEntity<AliveEntity>().data.aiProperty.counterActionThreshold}]";
		}
	}

	protected override bool OnCheck()
	{
		if (entity.GetEntity<AliveEntity>().data.aiProperty.counterActionThreshold > 0f)
		{
			return entity.GetEntity<AliveEntity>().data.aiProperty.counterActionValue >= entity.GetEntity<AliveEntity>().data.aiProperty.counterActionThreshold;
		}
		return false;
	}

	[ContextMenu("关联文档")]
	private void Document()
	{
		Application.OpenURL("https://ooia5293gn.feishu.cn/wiki/wikcnWMb2kvazTZOnhb2048vbGg");
	}
}
