using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("世界/玩法")]
[Description("根据tag获取玩法子模块id到黑板变量中,如果找不到,设置为-1;如果子对象有entity,保存entity到指定黑板值")]
[Name("获取玩法子模块", 0)]
public class SelectPlayableObject : ActionTask
{
	[Name("子模块tag", 0)]
	public BBParameter<string> tag;

	[BlackboardOnly]
	[Name("Entity", 0)]
	public BBParameter<EntityWrap> entityParam;

	[Name("选取结果", 0)]
	[BlackboardOnly]
	public BBParameter<int> result;

	protected override string info
	{
		get
		{
			BBParameter<int> bBParameter = result;
			if (bBParameter != null && bBParameter.isDefined)
			{
				return $"保存玩法子模块id至[{result}]";
			}
			BBParameter<EntityWrap> bBParameter2 = entityParam;
			if (bBParameter2 != null && bBParameter2.isDefined)
			{
				return $"保存玩法子模块entity至[{entityParam}]";
			}
			return "保存玩法子模块信息";
		}
	}

	protected override void OnExecute()
	{
		if (entityParam == null && result == null)
		{
			EndAction(success: false);
			return;
		}
		if (result != null)
		{
			result.value = -1;
		}
		if (entityParam != null)
		{
			entityParam.value = default;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			EndAction(success: false);
			return;
		}
		List<PlayableObject> list = playableUnit.FindPlayableObjects(tag.value);
		if (list != null && list.Count > 0)
		{
			PlayableObject playableObject2 = list.get_Item(0);
			if (result != null)
			{
				result.value = playableObject2.id;
			}
			if (entityParam != null)
			{
				EntityWrap value = entityParam.value;
				value.entity = playableObject2.entityHandle;
				entityParam.value = value;
			}
			EndAction(success: true);
		}
		EndAction(success: false);
	}
}
