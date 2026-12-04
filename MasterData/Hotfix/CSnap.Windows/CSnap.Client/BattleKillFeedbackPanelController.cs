using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.AI;

namespace CSnap.Client;

public class BattleKillFeedbackPanelController : APanelController
{
	private MonoBattleKillFeedbackPanelController monoData;

	private WeaponSkinKillFeedbackManager _killFeedbackManager;

	protected override void OnOpen()
	{
		_killFeedbackManager = GenericPool<WeaponSkinKillFeedbackManager>.Get();
		_killFeedbackManager.OnInit();
		AddUpdate();
	}

	protected override void OnClose()
	{
		if (_killFeedbackManager != null)
		{
			_killFeedbackManager.OnRelease();
			GenericPool<WeaponSkinKillFeedbackManager>.Release(_killFeedbackManager);
		}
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

	private void OnKillFeedBackSignal(LevelType monsterLevelType)
	{
		if (monsterLevelType == LevelType.Elite)
		{
			Entity? entity = PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
			RoleAndWeaponSkinComponent roleAndWeaponSkinComponent = ((entity != null) ? entity.GetComponent<RoleAndWeaponSkinComponent>() : null);
			if (roleAndWeaponSkinComponent != null)
			{
				_killFeedbackManager.PlayKillElit(roleAndWeaponSkinComponent.WeaponSkinId, monoData.transRoot as RectTransform);
			}
			else
			{
				_killFeedbackManager.PlayKillElit(0, monoData.transRoot as RectTransform);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleKillFeedbackPanelController>();
		}
	}

	protected override void AddListeners()
	{
		Signals.Get<PVEKillFeedBackSignal>().AddListener(OnKillFeedBackSignal);
	}

	protected override void RemoveListeners()
	{
		Signals.Get<PVEKillFeedBackSignal>().RemoveListener(OnKillFeedBackSignal);
	}
}
