using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MonsterHpBar : UIBaseNode
{
	protected class UIB_UIN_MonsterHpBar
	{
		public ExImage background { get; protected set; }

		public ExImage fill { get; protected set; }

		public GameObject weaknessPoint { get; protected set; }

		public GameObject weaknessBreak { get; protected set; }

		public ExText pointNum { get; protected set; }

		public ExImage[] weaknessTypeList { get; protected set; }

		public ExImage shield { get; protected set; }

		public ExCanvas uIHpPrefabItem { get; protected set; }

		public ExImage damage { get; protected set; }

		public GameObject buffItem { get; protected set; }

		public ExCanvas canvas { get; protected set; }

		public GameObject weaknessBreakEffect { get; protected set; }

		public GameObject spMonsterBuffList { get; protected set; }

		public GameObject spBuffItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("background", out var value);
			background = value;
			__binding.TryGetVariableValue<ExImage>("fill", out var value2);
			fill = value2;
			__binding.TryGetVariableValue<GameObject>("weaknessPoint", out var value3);
			weaknessPoint = value3;
			__binding.TryGetVariableValue<GameObject>("weaknessBreak", out var value4);
			weaknessBreak = value4;
			__binding.TryGetVariableValue<ExText>("pointNum", out var value5);
			pointNum = value5;
			Variable variableByName = __binding.GetVariableByName("weaknessTypeList");
			weaknessTypeList = new ExImage[variableByName?.arrayValueCount ?? 0];
			for (int i = 0; i < weaknessTypeList.Length; i++)
			{
				weaknessTypeList[i] = variableByName.variableArray.GetValue<ExImage>(i);
			}
			__binding.TryGetVariableValue<ExImage>("shield", out var value6);
			shield = value6;
			__binding.TryGetVariableValue<ExCanvas>("uIHpPrefabItem", out var value7);
			uIHpPrefabItem = value7;
			__binding.TryGetVariableValue<ExImage>("damage", out var value8);
			damage = value8;
			__binding.TryGetVariableValue<GameObject>("buffItem", out var value9);
			buffItem = value9;
			__binding.TryGetVariableValue<ExCanvas>("canvas", out var value10);
			canvas = value10;
			__binding.TryGetVariableValue<GameObject>("weaknessBreakEffect", out var value11);
			weaknessBreakEffect = value11;
			__binding.TryGetVariableValue<GameObject>("spMonsterBuffList", out var value12);
			spMonsterBuffList = value12;
			__binding.TryGetVariableValue<GameObject>("spBuffItem", out var value13);
			spBuffItem = value13;
		}
	}

	private UIEffectEntityView _weaknessEffect;

	private List<EWeaknessType> _weaknessTypeList = new List<EWeaknessType>();

	private EWeaknessType _lightWeaknessType;

	private ListScrollAdapter<UICommonImageItem> _buffList;

	private ListScrollAdapter<UICommonImageItem> _spBuffList;

	private List<string> _buffIcons = new List<string>();

	private List<string> _spBuffIcons = new List<string>();

	private uint _breakEffectTimer;

	protected UIB_UIN_MonsterHpBar ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MonsterHpBar();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_buffList = InitListScroll<UICommonImageItem>(ui.buffItem, OnBuffChange);
		_spBuffList = InitListScroll<UICommonImageItem>(ui.spBuffItem, OnSpBuffChange);
		isLateUpdate = true;
	}

	protected override void OnShow()
	{
		Renderer[] componentsInChildren = ui.weaknessBreak.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer obj in componentsInChildren)
		{
			obj.sortingLayerName = belongWindow.createConfig.layer.ToString();
			obj.sortingOrder = ui.canvas.sortingOrder + 1;
		}
	}

	protected override void OnHide()
	{
		if (_breakEffectTimer != 0)
		{
			uint breakEffectTimer = _breakEffectTimer;
			_breakEffectTimer = 0u;
			Singleton<TimerManager>.Instance.StopTimer(breakEffectTimer);
		}
		_buffIcons.Clear();
		_spBuffIcons.Clear();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void OnLateUpdate()
	{
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		if (ui.damage.fillAmount > ui.fill.fillAmount)
		{
			ui.damage.fillAmount = Mathf.Lerp(ui.damage.fillAmount, ui.fill.fillAmount, 0.1f);
		}
		else
		{
			ui.damage.fillAmount = ui.fill.fillAmount;
		}
	}

	public void Initialize(IReadOnlyList<int> weaknessTypes)
	{
		_weaknessTypeList.Clear();
		for (int i = 0; i < ui.weaknessTypeList.Length; i++)
		{
			ExImage exImage = ui.weaknessTypeList[i];
			bool flag = weaknessTypes != null && weaknessTypes.Count > i;
			exImage.gameObject.SetActive(flag);
			if (flag)
			{
				EWeaknessType eWeaknessType = (EWeaknessType)weaknessTypes.get_Item(i);
				_weaknessTypeList.Add(eWeaknessType);
				string weakNessShieldIcon = APIUIBattle.GetWeakNessShieldIcon(eWeaknessType);
				if (!string.IsNullOrEmpty(weakNessShieldIcon))
				{
					SetImageSprite(exImage, weakNessShieldIcon);
				}
				exImage.color = Color.white;
			}
		}
	}

	public void ClearData()
	{
		_buffIcons.Clear();
		_spBuffIcons.Clear();
	}

	public void SetHp(LFloat hp, LFloat maxHp, LFloat shield)
	{
		LFloat lFloat = hp / maxHp;
		LFloat lFloat2 = LMath.Clamp01(shield / maxHp);
		ui.fill.fillAmount = lFloat.ToFloat();
		ui.shield.fillAmount = lFloat2.ToFloat();
	}

	public void SetWeaknessPoint(int point)
	{
		bool flag = point <= 0;
		ui.weaknessPoint.SetActive(!flag);
		ui.weaknessBreak.SetActive(flag);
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
						obj.sortingOrder = ui.uIHpPrefabItem.sortingOrder + 1;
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
		_buffIcons.Clear();
		_spBuffIcons.Clear();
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
				if (cfgBuff.SpBuff == 1 && ui.spMonsterBuffList.activeSelf)
				{
					_spBuffIcons.Add(cfgBuff.Icon_fullPath);
				}
				else
				{
					_buffIcons.Add(cfgBuff.Icon_fullPath);
				}
			}
		}
		_buffList.RefillCells(_buffIcons.Count);
		_spBuffList.RefillCells(_spBuffIcons.Count);
	}

	private void OnBuffChange(UICommonImageItem item, int index)
	{
		if (index < _buffIcons.Count)
		{
			item.SetImage(_buffIcons.get_Item(index));
		}
	}

	private void OnSpBuffChange(UICommonImageItem item, int index)
	{
		if (index < _spBuffIcons.Count)
		{
			item.SetImage(_spBuffIcons.get_Item(index));
		}
	}
}
