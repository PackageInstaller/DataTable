using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("设置GameObject显隐", 0)]
[Description("设置GameObject显隐")]
public class SetActiveAction : EntityOneBaseAction
{
	[Name("节点路径", 0)]
	public BBParameter<string> nodePath;

	[Name("是否显示", 0)]
	public BBParameter<bool> isShow;

	protected override string info => $"设置<b><color=#FF6C6C>[{nodePath}]</color></b>显示为{isShow}";

	protected override bool OnPlay()
	{
		Transform rawTransform = entity.GetEntity<AliveEntity>().transform.GetRawTransform();
		if ((bool)rawTransform)
		{
			Transform transform = rawTransform.Find(nodePath.GetValue());
			if ((bool)transform)
			{
				transform.gameObject.SetActive(isShow.GetValue());
			}
		}
		return true;
	}
}
