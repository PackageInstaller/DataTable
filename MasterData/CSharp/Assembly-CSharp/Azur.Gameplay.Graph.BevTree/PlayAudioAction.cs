using AK.Wwise;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("播放音频", 0)]
[Description("播放音频")]
public class PlayAudioAction : CommonOneBaseAction
{
	[Name("播放音频", 0)]
	public BBParameter<string> audioName;

	[Name("播放实体", 0)]
	public BBParameter<EntityWrap> playEntity;

	protected override string info => $"播放音频<b><color=#FF6C6C>[{audioName}]</color></b>";

	protected override bool OnPlay()
	{
		GameObject positionTarget = null;
		if (playEntity != null)
		{
			_ = playEntity.value;
			WorldEntity worldEntity = playEntity.value.entity?.GetEntity<WorldEntity>();
			if (worldEntity != null && worldEntity.IsValid())
			{
				positionTarget = worldEntity.transform.gameObject;
			}
		}
		AudioManager.Play(audioName.value, positionTarget);
		return true;
	}
}
