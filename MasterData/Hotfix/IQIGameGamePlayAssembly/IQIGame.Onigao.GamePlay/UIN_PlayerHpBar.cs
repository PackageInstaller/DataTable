using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PlayerHpBar : UIBaseNode
{
	protected class UIB_UIN_PlayerHpBar
	{
		public ExImage background { get; protected set; }

		public ExImage fill { get; protected set; }

		public ExImage shield { get; protected set; }

		public ExImage damage { get; protected set; }

		public GameObject buffItem { get; protected set; }

		public GameObject spPlayerBuffList { get; protected set; }

		public GameObject spBuffItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("background", out var value);
			background = value;
			__binding.TryGetVariableValue<ExImage>("fill", out var value2);
			fill = value2;
			__binding.TryGetVariableValue<ExImage>("shield", out var value3);
			shield = value3;
			__binding.TryGetVariableValue<ExImage>("damage", out var value4);
			damage = value4;
			__binding.TryGetVariableValue<GameObject>("buffItem", out var value5);
			buffItem = value5;
			__binding.TryGetVariableValue<GameObject>("spPlayerBuffList", out var value6);
			spPlayerBuffList = value6;
			__binding.TryGetVariableValue<GameObject>("spBuffItem", out var value7);
			spBuffItem = value7;
		}
	}

	private ListScrollAdapter<UICommonImageItem> _buffList;

	private ListScrollAdapter<UICommonImageItem> _spBuffList;

	private List<string> _buffIcons = new List<string>();

	private List<string> _spBuffIcons = new List<string>();

	protected UIB_UIN_PlayerHpBar ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PlayerHpBar();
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
	}

	protected override void OnHide()
	{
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
		if (ui.damage.fillAmount > ui.fill.fillAmount)
		{
			ui.damage.fillAmount = Mathf.Lerp(ui.damage.fillAmount, ui.fill.fillAmount, 0.1f);
		}
		else
		{
			ui.damage.fillAmount = ui.fill.fillAmount;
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
				if (cfgBuff.SpBuff == 1 && ui.spPlayerBuffList.activeSelf)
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
