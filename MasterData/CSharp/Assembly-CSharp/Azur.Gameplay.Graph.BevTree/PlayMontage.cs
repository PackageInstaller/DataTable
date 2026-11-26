using Lens.Gameplay.Modules.Azur.Montage;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("播放Montage", 0)]
[Description("播放指定物体身上的MontagePlayer")]
public class PlayMontage : CommonUpdateBaseAction
{
	[Name("名字", 0)]
	public BBParameter<string> montageName;

	private MontageSubPlayer m_subPlayer;

	protected override EStartStatus OnStart()
	{
		MontagePlayer montagePlayer = GetMontagePlayer();
		if ((bool)montagePlayer)
		{
			MontageSubPlayer subPlayer = montagePlayer.GetSubPlayer(montageName.GetValue());
			if (subPlayer != null)
			{
				montagePlayer.Play(subPlayer);
				m_subPlayer = subPlayer;
				entity.GetEntity<AliveEntity>().MarkManualSystemDirty<WorldItemControlSystem>(resetTime: true);
				return EStartStatus.Running;
			}
			return EStartStatus.Failure;
		}
		return EStartStatus.Failure;
	}

	protected override bool OnPlay()
	{
		if (m_subPlayer == null)
		{
			return false;
		}
		if (m_subPlayer != null && m_subPlayer.State != EMontagePlayerState.Playing)
		{
			OnEndPlay();
		}
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		m_subPlayer = null;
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
