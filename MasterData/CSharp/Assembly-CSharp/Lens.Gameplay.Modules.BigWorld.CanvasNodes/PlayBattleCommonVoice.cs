using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Description("")]
[Name("调用战斗中的通用台词", 0)]
[Icon("Skill", false, "")]
public class PlayBattleCommonVoice : ActionTask
{
	[Name("音效ID", 0)]
	[Tooltip("参考battle_message_unitrule表")]
	public int voiceId;

	protected override void OnExecute()
	{
		base.OnExecute();
		if (entity == null)
		{
			EndAction(success: false);
			return;
		}
		PresentationUtility.SyncPlayVoice(entity, voiceId);
		EndAction(success: true);
	}
}
