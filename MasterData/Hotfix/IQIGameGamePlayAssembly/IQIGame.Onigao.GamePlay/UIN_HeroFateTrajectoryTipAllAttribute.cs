using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroFateTrajectoryTipAllAttribute : UIBaseNode
{
	protected class UIB_UIN_HeroFateTrajectoryTipAllAttribute
	{
		public ExButton buttonCloseTips { get; protected set; }

		public GameObject attributeMould { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("buttonCloseTips", out var value);
			buttonCloseTips = value;
			__binding.TryGetVariableValue<GameObject>("attributeMould", out var value2);
			attributeMould = value2;
		}
	}

	private ListScrollAdapter<UIN_CommonIconTitleValue> attrs;

	private Dictionary<int, int> dicAttrCid2Value = new Dictionary<int, int>();

	private List<int> listAttrCid = new List<int>();

	protected UIB_UIN_HeroFateTrajectoryTipAllAttribute ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroFateTrajectoryTipAllAttribute();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		attrs = InitListScroll<UIN_CommonIconTitleValue>(ui.attributeMould, OnAttributeChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		dicAttrCid2Value.Clear();
		listAttrCid.Clear();
	}

	protected override void AddUGUIListener()
	{
		ui.buttonCloseTips.onClick.AddListener(OnClickBtnClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(HeroData hero)
	{
		SetData(hero);
		Show();
		ShowAttribute();
	}

	private void SetData(HeroData hero)
	{
		listAttrCid.Clear();
		dicAttrCid2Value.Clear();
		CfgHeroFateTrajectory cfg = TableCenter.heroFateTrajectory.GetCfg(hero.cid, hero.fateTrajectoryStage);
		InitShowAttrInDictionary(cfg);
		listAttrCid.AddRange(dicAttrCid2Value.Keys);
	}

	private void InitShowAttrInDictionary(CfgHeroFateTrajectory cfg)
	{
		if (cfg != null)
		{
			for (int i = 0; i < cfg.AttType.Count; i++)
			{
				int key = cfg.AttType.get_Item(i);
				int num = cfg.AttValue.get_Item(i);
				dicAttrCid2Value.TryGetValue(key, out var value);
				value += num;
				dicAttrCid2Value.set_Item(key, value);
			}
		}
	}

	private void ShowAttribute()
	{
		int count = listAttrCid.Count;
		attrs.RefillCells(count);
	}

	private void OnAttributeChanged(UIN_CommonIconTitleValue item, int index)
	{
		int key = listAttrCid.get_Item(index);
		int num = dicAttrCid2Value.get_Item(key);
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(key);
		string strAttributeValue = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, num);
		item.Show(cfgAttribute.Icon_fullPath, cfgAttribute.Name, strAttributeValue);
	}

	private void OnClickBtnClose()
	{
		Hide();
	}
}
