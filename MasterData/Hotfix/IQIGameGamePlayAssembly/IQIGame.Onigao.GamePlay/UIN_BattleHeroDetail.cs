using System.Collections.Generic;
using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleHeroDetail : UIBaseNode
{
	protected class UIB_UIN_BattleHeroDetail
	{
		public ExImage hpBar { get; protected set; }

		public ExImage imageElement { get; protected set; }

		public ExImage imageClass { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExText text_Hp { get; protected set; }

		public ExText text_HpMax { get; protected set; }

		public GameObject attributeMould { get; protected set; }

		public GameObject panel_Buff { get; protected set; }

		public GameObject buffListTitle { get; protected set; }

		public GameObject deBuffListTitle { get; protected set; }

		public GameObject buff { get; protected set; }

		public ExText buff_TxtNum { get; protected set; }

		public GameObject deBuff { get; protected set; }

		public GameObject buff_Empty { get; protected set; }

		public ExText buff_Num { get; protected set; }

		public ExText deBuff_TxtNum { get; protected set; }

		public ExText deBuff_Num { get; protected set; }

		public ExImage hero_Head { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("hpBar", out var value);
			hpBar = value;
			__binding.TryGetVariableValue<ExImage>("imageElement", out var value2);
			imageElement = value2;
			__binding.TryGetVariableValue<ExImage>("imageClass", out var value3);
			imageClass = value3;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value4);
			text_Name = value4;
			__binding.TryGetVariableValue<ExText>("text_Hp", out var value5);
			text_Hp = value5;
			__binding.TryGetVariableValue<ExText>("text_HpMax", out var value6);
			text_HpMax = value6;
			__binding.TryGetVariableValue<GameObject>("attributeMould", out var value7);
			attributeMould = value7;
			__binding.TryGetVariableValue<GameObject>("panel_Buff", out var value8);
			panel_Buff = value8;
			__binding.TryGetVariableValue<GameObject>("buffListTitle", out var value9);
			buffListTitle = value9;
			__binding.TryGetVariableValue<GameObject>("deBuffListTitle", out var value10);
			deBuffListTitle = value10;
			__binding.TryGetVariableValue<GameObject>("buff", out var value11);
			buff = value11;
			__binding.TryGetVariableValue<ExText>("buff_TxtNum", out var value12);
			buff_TxtNum = value12;
			__binding.TryGetVariableValue<GameObject>("deBuff", out var value13);
			deBuff = value13;
			__binding.TryGetVariableValue<GameObject>("buff_Empty", out var value14);
			buff_Empty = value14;
			__binding.TryGetVariableValue<ExText>("buff_Num", out var value15);
			buff_Num = value15;
			__binding.TryGetVariableValue<ExText>("deBuff_TxtNum", out var value16);
			deBuff_TxtNum = value16;
			__binding.TryGetVariableValue<ExText>("deBuff_Num", out var value17);
			deBuff_Num = value17;
			__binding.TryGetVariableValue<ExImage>("hero_Head", out var value18);
			hero_Head = value18;
		}
	}

	private ListScrollAdapter<UIN_CommonAttribute> _attrList;

	private ListScrollAdapter<UIN_BattleDetailBuff> _buffList;

	private ListScrollAdapter<UIN_BattleDetailBuff> _debuffList;

	private List<(int, int)> _attrs = new List<(int, int)>();

	private int _targetGuid;

	private List<(int buffGuid, int previewCid)> _buffs = new List<(int, int)>();

	private List<(int buffGuid, int previewCid)> _debuffs = new List<(int, int)>();

	protected UIB_UIN_BattleHeroDetail ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleHeroDetail();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_attrList = InitListScroll<UIN_CommonAttribute>(ui.attributeMould, OnAttrChanged);
		_buffList = InitListScroll<UIN_BattleDetailBuff>(ui.buff, OnBuffChanged);
		_debuffList = InitListScroll<UIN_BattleDetailBuff>(ui.deBuff, OnDebuffChanged);
	}

	protected override void OnShow()
	{
		UnitView unitView = Singleton<BattleManager>.Instance?.ctrl?.data?.GetUnit(_targetGuid);
		if (unitView != null && !unitView.disposed)
		{
			RefreshHeroDetail(unitView);
		}
	}

	protected override void OnHide()
	{
		_buffs.Clear();
		_debuffs.Clear();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_buffs.Clear();
		_debuffs.Clear();
		_targetGuid = 0;
	}

	public void RefreshHeroDetail(UnitView rCurUnit)
	{
		_targetGuid = rCurUnit.guid;
		CfgSkin cfgSkin = TableCenter.skin.Get(rCurUnit.skinID);
		string name = cfgSkin.Name;
		string headIcon_fullPath = cfgSkin.HeadIcon_fullPath;
		SetImageSprite(ui.hero_Head, headIcon_fullPath);
		ui.text_Name.text = name;
		AttributeViewComponent component = rCurUnit.GetComponent<AttributeViewComponent>(ETComponentType.AttributeViewComponent);
		_attrs.Clear();
		for (int i = 0; i < APIUIBattle.DetailAttr.Length; i++)
		{
			EAttributeType eAttributeType = APIUIBattle.DetailAttr[i];
			int item = component.Get(eAttributeType).ToInt();
			_attrs.Add(((int)eAttributeType, item));
		}
		LFloat lFloat = component.Get(EAttributeType.Hp);
		LFloat lFloat2 = component.Get(EAttributeType.MaxHp);
		ui.text_Hp.text = $"{lFloat.ToInt()}";
		ui.text_HpMax.text = $"/{lFloat2.ToInt()}";
		ui.hpBar.fillAmount = (lFloat / lFloat2).ToFloat();
		if (rCurUnit.unitType == EUnitType.Hero)
		{
			CfgHero cfgHero = TableCenter.hero.Get(rCurUnit.configID);
			SetImageSprite(ui.imageClass, APIUIHeroInfo.GetHeroClassTypeIcon(cfgHero.HeroClass));
			SetImageSprite(ui.imageElement, APIUIFormationPopup.GetHeroElementTypeIcon(cfgHero.HeroElementType));
		}
		BuffViewComponent rBuffComp = rCurUnit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		_buffs.Clear();
		_debuffs.Clear();
		for (int j = 0; j < rBuffComp.buffs.Count; j++)
		{
			BuffView buffView = rBuffComp.buffs.get_Item(j);
			if (!buffView.visible)
			{
				continue;
			}
			CfgBuff cfgBuff = TableCenter.buff.Get(buffView.buffID);
			if (!string.IsNullOrEmpty(cfgBuff.Icon))
			{
				if (cfgBuff.Tag.Contains(1002))
				{
					_debuffs.Add((buffView.guid != 0) ? (buffView.guid, 0) : (0, buffView.buffID));
				}
				else
				{
					_buffs.Add((buffView.guid != 0) ? (buffView.guid, 0) : (0, buffView.buffID));
				}
			}
		}
		if (_buffs.Count <= 0 && _debuffs.Count <= 0)
		{
			ui.buff_Empty.SetActive(value: true);
			ui.panel_Buff.SetActive(value: false);
		}
		else
		{
			ui.buff_Empty.SetActive(value: false);
			ui.panel_Buff.SetActive(value: true);
			int count = _buffs.Count;
			int count2 = _debuffs.Count;
			ui.buff_TxtNum.text = count.ToString();
			ui.buff_Num.text = count.ToString();
			ui.deBuff_TxtNum.text = count2.ToString();
			ui.deBuff_Num.text = count2.ToString();
			ui.buffListTitle.SetActive(count > 0);
			ui.deBuffListTitle.SetActive(count2 > 0);
		}
		_buffs.Sort(((int buffGuid, int previewCid) x, (int buffGuid, int previewCid) y) =>
		{
			rBuffComp.TryGetView(x, out var view);
			rBuffComp.TryGetView(y, out var view2);
			if (view.isSpBuff != view2.isSpBuff)
			{
				return -view.isSpBuff.CompareTo(view2.isSpBuff);
			}
			return (view.buffID == view2.buffID) ? rBuffComp.buffs.IndexOf(view).CompareTo(rBuffComp.buffs.IndexOf(view2)) : view.buffID.CompareTo(view2.buffID);
		});
		_attrList.RefillCells(_attrs.Count);
		_buffList.RefillCells(_buffs.Count);
		_debuffList.RefillCells(_debuffs.Count);
	}

	private void OnAttrChanged(UIN_CommonAttribute item, int index)
	{
		var (attrCid, num) = _attrs.get_Item(index);
		item.ShowWhite(attrCid, num);
	}

	private void OnBuffChanged(UIN_BattleDetailBuff item, int index)
	{
		RefreshBuffItem(item, _buffs.get_Item(index));
	}

	private void OnDebuffChanged(UIN_BattleDetailBuff item, int index)
	{
		RefreshBuffItem(item, _debuffs.get_Item(index));
	}

	private void RefreshBuffItem(UIN_BattleDetailBuff item, (int buffGuid, int previewCid) identity)
	{
		BuffViewComponent buffViewComponent = (Singleton<BattleManager>.Instance?.ctrl?.data?.GetUnit(_targetGuid))?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (buffViewComponent == null || !buffViewComponent.TryGetView(identity, out var view) || !view.visible)
		{
			item.Hide();
			return;
		}
		item.Show();
		item.Refresh(view);
	}
}
