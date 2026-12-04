using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class OverheatBarPanel : APanelController
{
	[Header("初始阶段")]
	public Color color0 = Color.yellow;

	[Header("中间阶段")]
	public Color color33 = Color.white;

	[Header("中间阶段百分比")]
	public float percent33 = 0.33f;

	[Header("过热阶段")]
	public Color color100 = Color.red;

	private Entity roleEntity;

	private Entity _weaponEntity;

	private CombatActorWeapon _combatActorWeapon;

	private WeaponAdditionOverheatComponent _overheatComponent;

	private MonoOverheatBarPanel monoData;

	private World _world;

	private EOverheatState lastOverheatState;

	private const string Overheat = "Overheat";

	private World GetWorld
	{
		get
		{
			if (_world == null)
			{
				_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			}
			return _world;
		}
	}

	protected override void OnOpen()
	{
		AddUpdate();
	}

	private void UpdatePlayerAndWeaponAndOverheatComp()
	{
		roleEntity = PawnUtil.LocalRoleEntity(GetWorld);
		if (roleEntity == null)
		{
			return;
		}
		_weaponEntity = PawnUtil.GetCurrentWeaponEntity(roleEntity, GetWorld);
		if (_weaponEntity != null)
		{
			_combatActorWeapon = _weaponEntity.GetComponent<BaseCombatActorComponent>().BaseCombatActor as CombatActorWeapon;
			if (_combatActorWeapon != null)
			{
				_overheatComponent = _combatActorWeapon.GetWeaponAdditionOverheatComponent();
			}
		}
	}

	private void UpdateSliderOverheatBarRange()
	{
		if (_overheatComponent != null && _overheatComponent.OverheatConfigData != null)
		{
			monoData.sliderOverheatBarLeft.minValue = 0f;
			monoData.sliderOverheatBarLeft.maxValue = _overheatComponent.OverheatPointsTotalAmount;
			monoData.sliderOverheatBarRight.minValue = 0f;
			monoData.sliderOverheatBarRight.maxValue = _overheatComponent.OverheatPointsTotalAmount;
		}
	}

	protected override void OnClose()
	{
	}

	protected override void OnUpdate()
	{
		UpdatePlayerAndWeaponAndOverheatComp();
		if (_overheatComponent != null)
		{
			UpdateSliderOverheatBarRange();
			UpdateOverheatPoint();
			CheckOverheat();
		}
	}

	private void CheckOverheat()
	{
		if (_overheatComponent != null)
		{
			if (lastOverheatState == EOverheatState.Normal && _overheatComponent.OverheatState == EOverheatState.CompletelyOverheat)
			{
				TriggerAnim(isOverheat: true);
			}
			if (lastOverheatState == EOverheatState.CompletelyOverheat && _overheatComponent.OverheatState == EOverheatState.Normal)
			{
				TriggerAnim(isOverheat: false);
			}
			lastOverheatState = _overheatComponent.OverheatState;
		}
	}

	private void TriggerAnim(bool isOverheat)
	{
	}

	private void UpdateOverheatPoint()
	{
		if (_overheatComponent != null)
		{
			monoData.sliderOverheatBarLeft.value = _overheatComponent.CurrentOverheatPoint;
			monoData.sliderOverheatBarRight.value = _overheatComponent.CurrentOverheatPoint;
			UpdateColor();
		}
	}

	private void UpdateColor()
	{
		UpdateColorInternal(monoData.imgFillLeft);
		UpdateColorInternal(monoData.imgFillRight);
	}

	private void UpdateColorInternal(Image img)
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoOverheatBarPanel>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
