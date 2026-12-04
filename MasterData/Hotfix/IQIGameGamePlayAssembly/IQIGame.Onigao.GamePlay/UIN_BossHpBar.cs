using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BossHpBar : UIBaseNode
{
	protected class UIB_UIN_BossHpBar
	{
		public ExImage imageHp1 { get; protected set; }

		public ExImage imageHp2 { get; protected set; }

		public ExImage imageDamage1 { get; protected set; }

		public ExImage imageDamage2 { get; protected set; }

		public ExImage[] weaknessTypeList { get; protected set; }

		public GameObject weaknessPoint { get; protected set; }

		public GameObject weaknessBreak { get; protected set; }

		public ExText pointNum { get; protected set; }

		public ExCanvas canvas { get; protected set; }

		public ExImage[] bossIcon { get; protected set; }

		public ExText text_Hp { get; protected set; }

		public GameObject normal { get; protected set; }

		public GameObject buffItem { get; protected set; }

		public GameObject skillOrderItem { get; protected set; }

		public ExImage passiveSkill_Icon { get; protected set; }

		public ExButton passiveSkill { get; protected set; }

		public GameObject spBuffBG { get; protected set; }

		public ExImage imageBrokenHp1 { get; protected set; }

		public ExImage imageBrokenHp2 { get; protected set; }

		public ExImage imageShield1 { get; protected set; }

		public ExImage imageShield2 { get; protected set; }

		public ExImage imageHpEffect1 { get; protected set; }

		public ExImage imageHpEffect2 { get; protected set; }

		public ExText text_Name { get; protected set; }

		public RectTransform bGFX { get; protected set; }

		public ExButton headButton { get; protected set; }

		public GameObject weaknessBreakEffect { get; protected set; }

		public GameObject odd { get; protected set; }

		public GameObject skill { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imageHp1", out var value);
			imageHp1 = value;
			__binding.TryGetVariableValue<ExImage>("imageHp2", out var value2);
			imageHp2 = value2;
			__binding.TryGetVariableValue<ExImage>("imageDamage1", out var value3);
			imageDamage1 = value3;
			__binding.TryGetVariableValue<ExImage>("imageDamage2", out var value4);
			imageDamage2 = value4;
			Variable variableByName = __binding.GetVariableByName("weaknessTypeList");
			weaknessTypeList = new ExImage[variableByName?.arrayValueCount ?? 0];
			for (int i = 0; i < weaknessTypeList.Length; i++)
			{
				weaknessTypeList[i] = variableByName.variableArray.GetValue<ExImage>(i);
			}
			__binding.TryGetVariableValue<GameObject>("weaknessPoint", out var value5);
			weaknessPoint = value5;
			__binding.TryGetVariableValue<GameObject>("weaknessBreak", out var value6);
			weaknessBreak = value6;
			__binding.TryGetVariableValue<ExText>("pointNum", out var value7);
			pointNum = value7;
			__binding.TryGetVariableValue<ExCanvas>("canvas", out var value8);
			canvas = value8;
			Variable variableByName2 = __binding.GetVariableByName("bossIcon");
			bossIcon = new ExImage[variableByName2?.arrayValueCount ?? 0];
			for (int j = 0; j < bossIcon.Length; j++)
			{
				bossIcon[j] = variableByName2.variableArray.GetValue<ExImage>(j);
			}
			__binding.TryGetVariableValue<ExText>("text_Hp", out var value9);
			text_Hp = value9;
			__binding.TryGetVariableValue<GameObject>("normal", out var value10);
			normal = value10;
			__binding.TryGetVariableValue<GameObject>("buffItem", out var value11);
			buffItem = value11;
			__binding.TryGetVariableValue<GameObject>("skillOrderItem", out var value12);
			skillOrderItem = value12;
			__binding.TryGetVariableValue<ExImage>("passiveSkill_Icon", out var value13);
			passiveSkill_Icon = value13;
			__binding.TryGetVariableValue<ExButton>("passiveSkill", out var value14);
			passiveSkill = value14;
			__binding.TryGetVariableValue<GameObject>("spBuffBG", out var value15);
			spBuffBG = value15;
			__binding.TryGetVariableValue<ExImage>("imageBrokenHp1", out var value16);
			imageBrokenHp1 = value16;
			__binding.TryGetVariableValue<ExImage>("imageBrokenHp2", out var value17);
			imageBrokenHp2 = value17;
			__binding.TryGetVariableValue<ExImage>("imageShield1", out var value18);
			imageShield1 = value18;
			__binding.TryGetVariableValue<ExImage>("imageShield2", out var value19);
			imageShield2 = value19;
			__binding.TryGetVariableValue<ExImage>("imageHpEffect1", out var value20);
			imageHpEffect1 = value20;
			__binding.TryGetVariableValue<ExImage>("imageHpEffect2", out var value21);
			imageHpEffect2 = value21;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value22);
			text_Name = value22;
			__binding.TryGetVariableValue<RectTransform>("bGFX", out var value23);
			bGFX = value23;
			__binding.TryGetVariableValue<ExButton>("headButton", out var value24);
			headButton = value24;
			__binding.TryGetVariableValue<GameObject>("weaknessBreakEffect", out var value25);
			weaknessBreakEffect = value25;
			__binding.TryGetVariableValue<GameObject>("odd", out var value26);
			odd = value26;
			__binding.TryGetVariableValue<GameObject>("skill", out var value27);
			skill = value27;
		}
	}

	private UIEffectEntityView _weaknessEffect;

	private List<EWeaknessType> _weaknessTypeList = new List<EWeaknessType>();

	private EWeaknessType _lightWeaknessType;

	private ListScrollAdapter<UIN_BattleBuffItem> _buffList;

	private ListScrollAdapter<UIN_BattleBuffItem> _spBuffList;

	private UIItemPool<UIN_BossSkillItem> _skillPool;

	private List<UIN_BossSkillItem> _skillItems = new List<UIN_BossSkillItem>();

	private UnitView _unit;

	private List<(int buffGuid, int previewCid)> _buffs = new List<(int, int)>();

	private List<(int buffGuid, int previewCid)> _spBuffs = new List<(int, int)>();

	private float _realRate;

	private float _damageFollow;

	private Action<int> _onActiveSkillClicked;

	private Action _onPassiveSkillClicked;

	private uint _breakEffectTimer;

	private bool _showSkillList;

	protected UIB_UIN_BossHpBar ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BossHpBar();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_buffList = InitListScroll<UIN_BattleBuffItem>(ui.buffItem, OnBuffChange);
		_spBuffList = InitListScroll<UIN_BattleBuffItem>(ui.spBuffBG, OnSpBuffChange);
		_skillPool = InitPool<UIN_BossSkillItem>(ui.skillOrderItem);
		isLateUpdate = true;
	}

	protected override void OnShow()
	{
		if (_unit != null)
		{
			ui.text_Name.text = _unit.name;
		}
		Renderer[] componentsInChildren = ui.weaknessBreak.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer obj in componentsInChildren)
		{
			obj.sortingLayerName = belongWindow.createConfig.layer.ToString();
			obj.sortingOrder = ui.canvas.sortingOrder + 1;
		}
		componentsInChildren = ui.bGFX.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer obj2 in componentsInChildren)
		{
			obj2.sortingLayerName = belongWindow.createConfig.layer.ToString();
			obj2.sortingOrder = ui.canvas.sortingOrder;
		}
		_showSkillList = false;
		ui.skill.SetActive(_showSkillList);
	}

	protected override void OnHide()
	{
		if (_breakEffectTimer != 0)
		{
			uint breakEffectTimer = _breakEffectTimer;
			_breakEffectTimer = 0u;
			Singleton<TimerManager>.Instance.StopTimer(breakEffectTimer);
		}
	}

	protected override void AddUGUIListener()
	{
		ui.passiveSkill.onClick.AddListener(OnPassiveSkillClicked);
		ui.headButton.onClick.AddListener(OnHeadClicked);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_buffs.Clear();
		_spBuffs.Clear();
		_unit = null;
	}

	protected override void OnLateUpdate()
	{
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		if (_damageFollow > _realRate)
		{
			_damageFollow = Mathf.Lerp(_damageFollow, _realRate, 0.1f);
			var (fillAmount, fillAmount2) = GetFillRate(_damageFollow);
			ui.imageDamage1.fillAmount = fillAmount;
			ui.imageDamage2.fillAmount = fillAmount2;
		}
		else
		{
			_damageFollow = _realRate;
			ui.imageDamage1.fillAmount = ui.imageHp1.fillAmount;
			ui.imageDamage2.fillAmount = ui.imageHp2.fillAmount;
		}
		for (int num = _skillPool.listItems.Count - 1; num >= 0; num--)
		{
			UIN_BossSkillItem uIN_BossSkillItem = _skillPool.listItems.get_Item(num);
			uIN_BossSkillItem.LateUpdate();
			if (uIN_BossSkillItem.CanRecycle())
			{
				_skillPool.HideOne(uIN_BossSkillItem);
			}
		}
	}

	public void Initialize(UnitView unit, Action<int> onActiveSkillClicked, Action onPassiveSkillClicked)
	{
		if (unit.unitType == EUnitType.Hero)
		{
			LogGame.LogError("英雄不可作为boss");
			return;
		}
		_unit = unit;
		IReadOnlyList<int> weaknessTypeList = unit.weaknessTypeList;
		_weaknessTypeList.Clear();
		for (int i = 0; i < ui.weaknessTypeList.Length; i++)
		{
			ExImage exImage = ui.weaknessTypeList[i];
			bool flag = weaknessTypeList != null && weaknessTypeList.Count > i;
			exImage.gameObject.SetActive(flag);
			if (flag)
			{
				EWeaknessType eWeaknessType = (EWeaknessType)weaknessTypeList.get_Item(i);
				_weaknessTypeList.Add(eWeaknessType);
				string weakNessShieldIcon = APIUIBattle.GetWeakNessShieldIcon(eWeaknessType);
				if (!string.IsNullOrEmpty(weakNessShieldIcon))
				{
					SetImageSprite(exImage, weakNessShieldIcon);
				}
				exImage.color = Color.white;
			}
		}
		CfgMonster cfgMonster = TableCenter.monster.Get(unit.configID);
		ExImage[] bossIcon = ui.bossIcon;
		foreach (ExImage img in bossIcon)
		{
			SetImageSprite(img, cfgMonster.MonsterHeadIcon_fullPath);
		}
		ui.passiveSkill.SetActive(isActive: false);
		SkillViewComponent component = unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		for (int k = 0; k < component.allSkills.Count; k++)
		{
			SkillViewComponent.SkillView skillView = component.allSkills.get_Item(k);
			if (skillView.skillType == ESkillType.Passive)
			{
				CfgSkill cfgSkill = TableCenter.skill.Get(skillView.skillID);
				if (!string.IsNullOrEmpty(cfgSkill.Icon))
				{
					ui.passiveSkill.SetActive(isActive: true);
					SetImageSprite(ui.passiveSkill_Icon, cfgSkill.Icon_fullPath);
					break;
				}
			}
		}
		_onActiveSkillClicked = onActiveSkillClicked;
		_onPassiveSkillClicked = onPassiveSkillClicked;
	}

	public void ClearData()
	{
		_buffs.Clear();
		_spBuffs.Clear();
		_skillItems.Clear();
		_skillPool.HideAll();
	}

	public void SetHp(LFloat hp, LFloat maxHp, LFloat shield)
	{
		LFloat lFloat = hp / maxHp;
		LFloat lFloat2 = LMath.Clamp01(shield / maxHp);
		_realRate = lFloat.ToFloat();
		var (num, num2) = GetFillRate(_realRate);
		var (fillAmount, fillAmount2) = GetFillRate(lFloat2.ToFloat());
		ui.imageHp1.fillAmount = num;
		ui.imageHp2.fillAmount = num2;
		ui.imageBrokenHp1.fillAmount = num;
		ui.imageBrokenHp2.fillAmount = num2;
		ui.imageShield1.fillAmount = fillAmount;
		ui.imageShield2.fillAmount = fillAmount2;
		if (num <= 0f || num >= 1f)
		{
			ui.imageHpEffect1.fillAmount = 0f;
		}
		else
		{
			ui.imageHpEffect1.fillAmount = num + 0.03f;
		}
		if (num2 <= 0f || num2 >= 1f)
		{
			ui.imageHpEffect2.fillAmount = 0f;
		}
		else
		{
			ui.imageHpEffect2.fillAmount = num2 + 0.03f;
		}
		ui.text_Hp.text = $"{_realRate * 100f:F0}%";
	}

	private (float, float) GetFillRate(float realRate)
	{
		float item = Mathf.Clamp01(realRate * 2f);
		float item2 = Mathf.Clamp01((realRate - 0.5f) * 2f);
		return (item, item2);
	}

	public void SetWeaknessPoint(int point)
	{
		bool flag = point <= 0;
		ui.weaknessPoint.SetActive(!flag);
		ui.weaknessBreak.SetActive(flag);
		ui.odd.SetActive(!flag);
		ui.normal.SetActive(!flag);
		ui.imageBrokenHp1.SetActive(flag);
		ui.imageBrokenHp2.SetActive(flag);
		if (flag)
		{
			ShowWeaknessBreakEffect().Forget();
		}
		ui.pointNum.text = point.ToString();
	}

	private async UniTaskVoid ShowWeaknessBreakEffect()
	{
		if (_breakEffectTimer != 0)
		{
			return;
		}
		ui.weaknessBreakEffect.SetActive(value: true);
		_breakEffectTimer = Singleton<TimerManager>.Instance.StartOneTimer(1f);
		(parentNode as UIN_HpBar)?.ShowWeaknessBreakHud();
		uint nOldTimer = _breakEffectTimer;
		await _breakEffectTimer.AwaitTimer();
		if (nOldTimer == _breakEffectTimer)
		{
			if (ui.weaknessBreakEffect != null)
			{
				ui.weaknessBreakEffect.SetActive(value: false);
			}
			_breakEffectTimer = 0u;
		}
	}

	public async UniTaskVoid LightWeakness(EWeaknessType weaknessType)
	{
		if (_weaknessEffect != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(_weaknessEffect);
			_weaknessEffect = null;
		}
		_lightWeaknessType = weaknessType;
		int nLen = Math.Min(_weaknessTypeList.Count, ui.weaknessTypeList.Length);
		for (int i = 0; i < nLen; i++)
		{
			EWeaknessType eWeaknessType = _weaknessTypeList.get_Item(i);
			if (eWeaknessType == weaknessType)
			{
				ui.weaknessTypeList[i].color = Color.white;
				_weaknessEffect = Singleton<UIEffectManager>.Instance.CreateEntity(APIUIBattle.GetWeakNessShieldEffect(eWeaknessType));
				if (await Singleton<UIEffectManager>.Instance.LoadEntity(_weaknessEffect, ui.weaknessTypeList[i].transform) != EntityLoadState.Error)
				{
					Renderer[] componentsInChildren = _weaknessEffect.gameObject.GetComponentsInChildren<Renderer>();
					foreach (Renderer obj in componentsInChildren)
					{
						obj.sortingLayerName = belongWindow.createConfig.layer.ToString();
						obj.sortingOrder = ui.canvas.sortingOrder + 1;
					}
					if (_lightWeaknessType != weaknessType)
					{
						Singleton<UIEffectManager>.Instance.HideEntity(_weaknessEffect);
						_weaknessEffect = null;
						break;
					}
				}
			}
			else
			{
				ui.weaknessTypeList[i].color = APIUIBattle.WeaknessShieldIconDarkColor;
			}
		}
	}

	public void ResetWeakness()
	{
		_lightWeaknessType = EWeaknessType.Min;
		if (_weaknessEffect != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(_weaknessEffect);
			_weaknessEffect = null;
		}
		for (int i = 0; i < ui.weaknessTypeList.Length; i++)
		{
			ui.weaknessTypeList[i].color = Color.white;
		}
	}

	public void SyncBuff(List<BuffView> buffs)
	{
		_buffs.Clear();
		_spBuffs.Clear();
		for (int i = 0; i < buffs.Count; i++)
		{
			BuffView buffView = buffs.get_Item(i);
			if (!buffView.visible)
			{
				continue;
			}
			CfgBuff cfgBuff = TableCenter.buff.Get(buffView.buffID);
			if (!string.IsNullOrEmpty(cfgBuff.Icon))
			{
				if (cfgBuff.SpBuff == 1)
				{
					_spBuffs.Add((buffView.guid != 0) ? (buffView.guid, 0) : (0, buffView.buffID));
				}
				else
				{
					_buffs.Add((buffView.guid != 0) ? (buffView.guid, 0) : (0, buffView.buffID));
				}
			}
		}
		_buffList.RefillCells(_buffs.Count);
		_spBuffList.RefillCells(_spBuffs.Count);
	}

	private void OnBuffChange(UIN_BattleBuffItem item, int index)
	{
		if (index < _buffs.Count)
		{
			ShowBuffItem(item, _buffs.get_Item(index));
		}
	}

	private void OnSpBuffChange(UIN_BattleBuffItem item, int index)
	{
		if (index < _spBuffs.Count)
		{
			ShowBuffItem(item, _spBuffs.get_Item(index));
		}
	}

	private void ShowBuffItem(UIN_BattleBuffItem item, (int buffGuid, int previewCid) identity)
	{
		BuffViewComponent buffViewComponent = _unit?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (buffViewComponent == null || !buffViewComponent.TryGetView(identity, out var view) || !view.visible)
		{
			item.Hide();
			return;
		}
		item.Show();
		item.SetBuff(view, OnBuffClicked);
	}

	public void SyncSkillOrder(List<int> orders)
	{
		if (!_showSkillList)
		{
			for (int i = 0; i < orders.Count; i++)
			{
				if (orders.get_Item(i) > 0)
				{
					_showSkillList = true;
					break;
				}
			}
		}
		ui.skill.SetActive(_showSkillList);
		if (!_showSkillList)
		{
			return;
		}
		for (int j = 0; j < _skillItems.Count; j++)
		{
			_skillItems.get_Item(j).SetIndex(-1);
		}
		int num = 0;
		List<UIN_BossSkillItem> list = ListPool<UIN_BossSkillItem>.Get();
		for (int k = 0; k < orders.Count; k++)
		{
			int num2 = orders.get_Item(k);
			UIN_BossSkillItem uIN_BossSkillItem = null;
			for (int l = num; l < _skillItems.Count; l++)
			{
				UIN_BossSkillItem uIN_BossSkillItem2 = _skillItems.get_Item(l);
				if (uIN_BossSkillItem2.skillId == num2)
				{
					uIN_BossSkillItem = uIN_BossSkillItem2;
					num = l + 1;
					break;
				}
			}
			if (uIN_BossSkillItem == null)
			{
				uIN_BossSkillItem = _skillPool.GetOne();
				uIN_BossSkillItem.SetSkill(num2, OnActiveSkillClicked, k);
			}
			else
			{
				uIN_BossSkillItem.SetIndex(k);
			}
			list.Add(uIN_BossSkillItem);
		}
		_skillItems.Clear();
		_skillItems.AddRange(list);
		ListPool<UIN_BossSkillItem>.Put(list);
	}

	private void OnActiveSkillClicked(int skillId)
	{
		_onActiveSkillClicked(skillId);
	}

	private void OnPassiveSkillClicked()
	{
		_onPassiveSkillClicked();
	}

	private void OnHeadClicked()
	{
		if (belongWindow is UIBattlePad { canShowDetail: not false } && _unit != null)
		{
			UD_BattleDetail data = UD_BattleDetail.Create(_unit.teamIndex, _unit.configID);
			ManagerCenter.UI.ShowWindow<UIBattleDetail>(data);
		}
	}

	private void OnBuffClicked(int buffId)
	{
		BuffViewComponent buffViewComponent = _unit?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (buffViewComponent != null)
		{
			bool flag = TableCenter.buff.Get(buffId).SpBuff == 1;
			ManagerCenter.UI.ShowWindow<UIBattleBuffTip>(UD_BattleBuffTip.Create(_unit.guid, buffViewComponent.buffs, flag ? 1 : 0));
		}
	}
}
