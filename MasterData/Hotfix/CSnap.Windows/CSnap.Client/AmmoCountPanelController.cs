using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using TMPro;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class AmmoCountPanelController : InputBattleBasePanelController
{
	private Entity roleEntity;

	private Entity weaponEntity;

	private World world;

	[SerializeField]
	[Header("当前弹匣内子弹数量")]
	private TextMeshProUGUI currentAmmoCount;

	[SerializeField]
	[Header("当前弹匣最大容量")]
	private TextMeshProUGUI ammoSize;

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI;

	protected override EPropertyEnum Property => EPropertyEnum.None;

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		AddUpdate();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		RemoveUpdate();
	}

	protected void SetCurrentAmmoCount(uint inCurrentAmmoCount)
	{
		currentAmmoCount.text = IntToStringCache.ToStringCached((int)inCurrentAmmoCount);
	}

	protected void SetAmmoSize(uint inAmmoSize)
	{
		ammoSize.text = IntToStringCache.ToStringCached((int)inAmmoSize);
	}

	protected override void OnBattleUpdate()
	{
		roleEntity = PawnUtil.LocalRoleEntity(world);
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = roleEntity?.GetComponent<PlayerCurrentWeaponComponent, Game>();
		if (playerCurrentWeaponComponent != null)
		{
			weaponEntity = world.GetEntity(playerCurrentWeaponComponent.CurrentWeaponEntityId);
			if (weaponEntity != null)
			{
				SetCurrentAmmoCount(weaponEntity.GetComponent<ClipDataComponent>().FirstAmmoCount);
				SetAmmoSize(weaponEntity.GetComponent<ClipDataComponent>().FirstCarriedAmmoCount);
			}
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}
}
