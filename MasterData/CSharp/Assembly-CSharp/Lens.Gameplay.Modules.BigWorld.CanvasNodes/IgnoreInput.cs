using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Name("屏蔽输入", 0)]
public class IgnoreInput : ActionTask
{
	[Name("是否屏蔽输入", 0)]
	public BBParameter<bool> pauseInput = false;

	public BBParameter<Dictionary<EPlayerInputType, int>> Handlers = new BBParameter<Dictionary<EPlayerInputType, int>>();

	public List<EPlayerInputType> IgnoreInputs = new List<EPlayerInputType>();

	protected override string info
	{
		get
		{
			if (!pauseInput.value)
			{
				return "解除屏蔽";
			}
			return "屏蔽输入";
		}
	}

	protected override void OnExecute()
	{
		if (pauseInput.value)
		{
			Handlers.value.Clear();
			foreach (EPlayerInputType ignoreInput in IgnoreInputs)
			{
				Handlers.value.Add(ignoreInput, EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(ignoreInput));
			}
		}
		else
		{
			foreach (KeyValuePair<EPlayerInputType, int> item in Handlers.value)
			{
				EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(item.Key, item.Value);
			}
		}
		EndAction();
	}
}
