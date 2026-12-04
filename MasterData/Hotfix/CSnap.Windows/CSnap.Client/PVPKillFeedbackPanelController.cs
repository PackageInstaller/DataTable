using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class PVPKillFeedbackPanelController : APanelController
{
	private MonoPVPKillFeedbackPanelController monoData;

	private WeaponSkinKillFeedbackManager _killFeedbackManager;

	protected override void OnOpen()
	{
		_killFeedbackManager = GenericPool<WeaponSkinKillFeedbackManager>.Get();
		_killFeedbackManager.OnInit();
		Signals.Get<PVPKillFeedBackSignal>().AddListener(OnPVPKillFeedbackSignal);
		AddUpdate();
	}

	protected override void OnClose()
	{
		if (_killFeedbackManager != null)
		{
			_killFeedbackManager.OnRelease();
			_killFeedbackManager = null;
		}
		Signals.Get<PVPKillFeedBackSignal>().RemoveListener(OnPVPKillFeedbackSignal);
		RemoveUpdate();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		float deltaTime = Time.deltaTime;
		_killFeedbackManager.OnUpdate(deltaTime);
	}

	private void OnPVPKillFeedbackSignal(uint playerEntityId, uint killStreak)
	{
		Entity? playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(MonoSingleton<UIViewManager>.Instance.GetWorld(), playerEntityId);
		RoleAndWeaponSkinComponent roleAndWeaponSkinComponent = ((playerControlRole != null) ? playerControlRole.GetComponent<RoleAndWeaponSkinComponent>() : null);
		if (roleAndWeaponSkinComponent != null)
		{
			_killFeedbackManager.PlayKillFeedback(roleAndWeaponSkinComponent.WeaponSkinId, killStreak, monoData.Root as RectTransform);
		}
		else
		{
			_killFeedbackManager.PlayKillFeedback(0, killStreak, monoData.Root as RectTransform);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPVPKillFeedbackPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
