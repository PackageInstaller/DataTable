using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HpBar : UIBaseNode
{
	protected class UIB_UIHpPrefabItem
	{
		public ExCanvas uIN_HpBar { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExCanvas>("uIN_HpBar", out var value);
			uIN_HpBar = value;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private UIN_PlayerHpBar _player;

	private UIN_MonsterHpBar _monster;

	private UIN_BossHpBar _boss;

	private bool _isBossBar;

	private int _initializeVersion;

	private bool _isInitializing;

	private static Vector2 _defaultPos = new Vector2(-10000f, -10000f);

	private int _weaknessPoint;

	private bool _posFollow = true;

	private Action<UnitView, int> _onActiveSkillClicked;

	private Action<UnitView> _onPassiveSkillClicked;

	public UnitView unit { get; private set; }

	protected UIB_UIHpPrefabItem ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIHpPrefabItem();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		isLateUpdate = true;
	}

	protected override void OnShow()
	{
		if (unit != null)
		{
			if (unit.teamIndex == 0)
			{
				_player?.Show();
			}
			else if (unit.IsBoss() && _isBossBar)
			{
				_boss?.Show();
			}
			else
			{
				_monster?.Show();
			}
		}
	}

	protected override void OnHide()
	{
		_player?.Hide();
		_monster?.Hide();
		_boss?.Hide();
	}

	protected override void OnDispose()
	{
		_initializeVersion++;
		unit = null;
		_player = null;
		_monster = null;
		_boss = null;
		_onActiveSkillClicked = null;
		_onPassiveSkillClicked = null;
	}

	public void Clear()
	{
		ClearData();
		_player?.Hide();
		_monster?.Hide();
		_boss?.Hide();
	}

	public void SetHp(LFloat hp, LFloat maxHp, LFloat shield)
	{
		if (_player != null)
		{
			_player.SetHp(hp, maxHp, shield);
		}
		if (_monster != null)
		{
			_monster.SetHp(hp, maxHp, shield);
		}
		if (_boss != null)
		{
			_boss.SetHp(hp, maxHp, shield);
		}
	}

	public async UniTaskVoid Initialize(UnitView unit, bool isBoss)
	{
		ClearData();
		_player?.Hide();
		_monster?.Hide();
		_boss?.Hide();
		this.unit = unit;
		_isBossBar = isBoss;
		_weaknessPoint = unit.weaknessPoint;
		BuffViewComponent component = unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (component != null)
		{
			SyncBuff(component.buffs);
		}
		_posFollow = unit.teamIndex == 0 || !isBoss;
		if (_isInitializing)
		{
			return;
		}
		_isInitializing = true;
		try
		{
			while (this.unit != null && !isDisposed)
			{
				int initializeVersion = _initializeVersion;
				if (this.unit.teamIndex == 0)
				{
					UIN_PlayerHpBar uIN_PlayerHpBar = _player;
					if (uIN_PlayerHpBar == null)
					{
						uIN_PlayerHpBar = await InitChildNodeAsync<UIN_PlayerHpBar>("Res/03_Prefabs/UI/Battle/UIN_PlayerHpBar.prefab", transform);
					}
					UIN_PlayerHpBar uIN_PlayerHpBar2 = uIN_PlayerHpBar;
					if (isDisposed)
					{
						break;
					}
					_player = uIN_PlayerHpBar2;
					if (initializeVersion != _initializeVersion)
					{
						continue;
					}
					if (uIN_PlayerHpBar2 != null)
					{
						BuffViewComponent component2 = this.unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
						if (component2 != null)
						{
							uIN_PlayerHpBar2.SyncBuff(component2.buffs);
						}
						if (isActive)
						{
							uIN_PlayerHpBar2.Show();
						}
					}
					break;
				}
				if (_isBossBar)
				{
					UIN_BossHpBar uIN_BossHpBar = _boss;
					if (uIN_BossHpBar == null)
					{
						uIN_BossHpBar = await InitChildNodeAsync<UIN_BossHpBar>("Res/03_Prefabs/UI/Battle/UIN_BossHpBar.prefab", transform);
					}
					UIN_BossHpBar uIN_BossHpBar2 = uIN_BossHpBar;
					if (isDisposed)
					{
						break;
					}
					_boss = uIN_BossHpBar2;
					if (initializeVersion != _initializeVersion)
					{
						continue;
					}
					if (uIN_BossHpBar2 != null)
					{
						uIN_BossHpBar2.Initialize(this.unit, OnActiveSkillClick, OnPassiveSkillClick);
						uIN_BossHpBar2.SetWeaknessPoint(_weaknessPoint);
						BuffViewComponent component3 = this.unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
						if (component3 != null)
						{
							uIN_BossHpBar2.SyncBuff(component3.buffs);
						}
						if (isActive)
						{
							uIN_BossHpBar2.Show();
						}
					}
					break;
				}
				UIN_MonsterHpBar uIN_MonsterHpBar = _monster;
				if (uIN_MonsterHpBar == null)
				{
					uIN_MonsterHpBar = await InitChildNodeAsync<UIN_MonsterHpBar>("Res/03_Prefabs/UI/Battle/UIN_MonsterHpBar.prefab", transform);
				}
				UIN_MonsterHpBar uIN_MonsterHpBar2 = uIN_MonsterHpBar;
				if (isDisposed)
				{
					break;
				}
				_monster = uIN_MonsterHpBar2;
				if (initializeVersion != _initializeVersion)
				{
					continue;
				}
				if (uIN_MonsterHpBar2 != null)
				{
					uIN_MonsterHpBar2.Initialize(this.unit.weaknessTypeList);
					uIN_MonsterHpBar2.SetWeaknessPoint(_weaknessPoint);
					BuffViewComponent component4 = this.unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
					if (component4 != null)
					{
						uIN_MonsterHpBar2.SyncBuff(component4.buffs);
					}
					if (isActive)
					{
						uIN_MonsterHpBar2.Show();
					}
				}
				break;
			}
		}
		finally
		{
			_isInitializing = false;
		}
	}

	public void ClearData()
	{
		_initializeVersion++;
		_player?.ClearData();
		_monster?.ClearData();
		_boss?.ClearData();
		unit = null;
	}

	public void SyncPos(RectTransform parentRect, Camera mainCamera)
	{
		if (!isActive || !_posFollow || unit == null)
		{
			return;
		}
		BattleViewBindPointComponent component = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
		if (component == null)
		{
			return;
		}
		Transform bindPoint = component.GetBindPoint(3);
		Vector3 position;
		if (!bindPoint)
		{
			position = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).position;
			position.y += 1.5f;
		}
		else
		{
			position = bindPoint.position;
		}
		Vector2 anchoredPosition = _defaultPos;
		float z = mainCamera.WorldToViewportPoint(position).z;
		if (z > 0f)
		{
			anchoredPosition = ManagerCenter.UI.World2UIPosition(position, parentRect);
			int sortingOrder = Mathf.RoundToInt((0f - z) * 100f);
			ui.uIN_HpBar.currCav.sortingOrder = sortingOrder;
			float num;
			if (z <= 0.5f)
			{
				num = 1.5f;
			}
			else if (z >= 10f)
			{
				num = 0.5f;
			}
			else
			{
				float t = (10f - z) / 9.7f;
				num = Mathf.Lerp(0.5f, 1.5f, t);
			}
			transform.localScale = new Vector3(num, num, num);
		}
		transform.anchoredPosition = anchoredPosition;
	}

	public void ShowWeaknessBreakHud()
	{
		(belongWindow as UIBattlePad)?.AddHudText(unit, EHUDNumberRenderType.WeaknessBreak);
	}

	public void SetWeaknessPoint(int point)
	{
		_weaknessPoint = point;
		_monster?.SetWeaknessPoint(point);
		_boss?.SetWeaknessPoint(point);
	}

	public void LightWeakness(EWeaknessType weaknessType)
	{
		_monster?.LightWeakness(weaknessType).Forget();
		_boss?.LightWeakness(weaknessType).Forget();
	}

	public void ResetWeakness()
	{
		if (_monster != null)
		{
			_monster.ResetWeakness();
		}
		if (_boss != null)
		{
			_boss.ResetWeakness();
		}
	}

	public void SyncBuff(List<BuffView> buffs)
	{
		if (_player != null)
		{
			_player.SyncBuff(buffs);
		}
		if (_monster != null)
		{
			_monster.SyncBuff(buffs);
		}
		if (_boss != null)
		{
			_boss.SyncBuff(buffs);
		}
	}

	public void SyncSkillOrder(List<int> order)
	{
		if (_boss != null)
		{
			_boss.SyncSkillOrder(order);
		}
	}

	public void RegisterActiveSkillClicked(Action<UnitView, int> onActiveSkillClicked)
	{
		_onActiveSkillClicked = onActiveSkillClicked;
	}

	public void RegisterPassiveSkillClicked(Action<UnitView> onPassiveSkillClicked)
	{
		_onPassiveSkillClicked = onPassiveSkillClicked;
	}

	private void OnActiveSkillClick(int skillID)
	{
		_onActiveSkillClicked?.Invoke(unit, skillID);
	}

	private void OnPassiveSkillClick()
	{
		_onPassiveSkillClicked?.Invoke(unit);
	}
}
