using Lens.Gameplay.Modules.Azur.Montage;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("停止Montage", 0)]
[Description("停止指定物体身上的MontagePlayer")]
public class StopMontage : CommonOneBaseAction
{
	[Name("名字", 0)]
	public BBParameter<string> montageName;

	[Name("是否暂停到指定时间", 0)]
	public float pauseTime = -1f;

	protected override bool OnPlay()
	{
		MontagePlayer montagePlayer = GetMontagePlayer();
		if ((bool)montagePlayer)
		{
			MontageSubPlayer subPlayer = montagePlayer.GetSubPlayer(montageName.value);
			if (pauseTime >= 0f && (subPlayer.State != EMontagePlayerState.Paused || Mathf.Abs((float)subPlayer.CurTime - pauseTime) > 0.01f))
			{
				entity.GetEntity<AliveEntity>().MarkManualSystemDirty<WorldItemControlSystem>(resetTime: true);
				montagePlayer.Play(subPlayer);
				subPlayer.Pause();
				subPlayer.CurTime = pauseTime;
				montagePlayer.SetForceTickDirty();
			}
			else
			{
				subPlayer.Stop();
			}
		}
		return true;
	}

	public MontagePlayer GetMontagePlayer()
	{
		Transform rawTransform = entity.GetEntity<AliveEntity>().data.transform.GetRawTransform();
		if (!rawTransform)
		{
			return null;
		}
		return rawTransform.GetComponent<MontagePlayer>();
	}
}
