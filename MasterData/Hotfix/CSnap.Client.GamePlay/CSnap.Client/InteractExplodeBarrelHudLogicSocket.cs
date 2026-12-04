using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class InteractExplodeBarrelHudLogicSocket : InteractBaseLogicSocket
{
	public bool HasShownHud;

	public bool HasShownBattleStateHud;

	protected override void OnInit()
	{
		ShowAllHud();
	}

	protected override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnMonoUpdate(float dt)
	{
		base.OnMonoUpdate(dt);
		if (!PawnUtil.IsDead(Entity) && HasShownHud)
		{
			Entity localPlayerEntity = PawnUtil.GetLocalPlayerEntity(World);
			if (localPlayerEntity != null && localPlayerEntity.GetEntityActor<IEntityActor>() is ITransformView transformView && Vector3.Distance(transformView.GetPosition().ToVector3(), interactEntityActor.transform.position) <= 30f)
			{
				ShowAllHud();
			}
		}
	}

	public void OnTakenDamage()
	{
		if (HasShownHud)
		{
			ShowAllHud();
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

	public void OnKilled()
	{
		HideAllHud();
	}

	private void RecycleAllHud()
	{
		HideAllHud();
	}

	protected override void OnShutDown()
	{
		RecycleAllHud();
	}
}
