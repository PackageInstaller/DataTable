using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Description("")]
[Name("调用指定战斗台词", 0)]
public class PlayVoice : ActionTask
{
	[Name("音效ID", 0)]
	[Tooltip("参考battle_message表")]
	public int voiceId;

	protected override void OnExecute()
	{
		base.OnExecute();
		if (entity == null)
		{
			EndAction(success: false);
			return;
		}
		AliveVoiceManager.PlayVoice(voiceId, entity.entity.transform.gameObject);
		EndAction(success: true);
	}
}
