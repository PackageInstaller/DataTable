using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HudLogicSocket : EntityActorLogicSocket
{
	private bool HasShownHud;

	[Header("Boss UI显示距离")]
	private float m_BossHudShowDistance = 30f;

	protected override void OnInit()
	{
	}

	protected override void OnShutDown()
	{
		HideAllHud();
	}

	protected override void OnMonoUpdate(float dt)
	{
		base.OnMonoUpdate(dt);
		if (!PawnUtil.IsDead(Entity) && !HasShownHud)
		{
			Entity localPlayerEntity = PawnUtil.GetLocalPlayerEntity(World);
			if (localPlayerEntity != null && localPlayerEntity.GetEntityActor<IEntityActor>() is ITransformView transformView && Vector3.Distance(transformView.GetPosition().ToVector3(), transform.position) <= m_BossHudShowDistance)
			{
				ShowAllHud();
			}
		}
	}

	public void ShowAllHud()
	{
		if (!HasShownHud)
		{
			HasShownHud = MonoSingleton<UIViewManager>.Instance.ShowAIHud(Entity);
		}
	}

	public void HideAllHud()
	{
		MonoSingleton<UIViewManager>.Instance.CloseAIHud(Entity);
		HasShownHud = false;
	}
}
