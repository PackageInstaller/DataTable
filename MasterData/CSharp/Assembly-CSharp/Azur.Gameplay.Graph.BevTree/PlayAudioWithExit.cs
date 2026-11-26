using AK.Wwise;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("播放音频_有退出音频", 0)]
[Description("进入节点时播放音效，如果音效已在播放则返回running，直到外部指定的bool值或退出节点时播放退出音效")]
public class PlayAudioWithExit : UpdateBaseActionTask
{
	[Name("进入音效", 0)]
	public BBParameter<string> enterSoundName;

	[Name("退出音效", 0)]
	public BBParameter<string> exitSoundName;

	[Name("播放实体", 0)]
	public BBParameter<EntityWrap> playEntity;

	[Name("false时停止播放", 0)]
	public BBParameter<bool> stopParameter;

	[Name("out: 是否播放了进入音效", 0)]
	public bool isEnterSoundPlay;

	protected override EStartStatus OnStart()
	{
		if (isEnterSoundPlay)
		{
			return EStartStatus.Running;
		}
		if (enterSoundName == null || string.IsNullOrEmpty(enterSoundName.value))
		{
			return EStartStatus.Failure;
		}
		PlayAudio(enterSoundName.value);
		isEnterSoundPlay = true;
		if (exitSoundName == null || string.IsNullOrEmpty(exitSoundName.value))
		{
			return EStartStatus.Success;
		}
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		if (stopParameter.value)
		{
			return true;
		}
		return false;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (isEnterSoundPlay)
		{
			isEnterSoundPlay = false;
			PlayAudio(exitSoundName.value);
		}
	}

	private void PlayAudio(string audioName)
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
		AudioManager.Play(audioName, positionTarget);
	}
}
