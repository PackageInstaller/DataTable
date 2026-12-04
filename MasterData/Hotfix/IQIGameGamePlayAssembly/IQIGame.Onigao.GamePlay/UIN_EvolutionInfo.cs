using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EvolutionInfo : UIBaseNode
{
	protected class UIB_UIN_EvolutionInfo
	{
		public ExButton evolutionInfo { get; protected set; }

		public GameObject attributeMould { get; protected set; }

		public GameObject infoPrevious { get; protected set; }

		public ExText namePrevious { get; protected set; }

		public ExText descPrevious { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("evolutionInfo", out var value);
			evolutionInfo = value;
			__binding.TryGetVariableValue<GameObject>("attributeMould", out var value2);
			attributeMould = value2;
			__binding.TryGetVariableValue<GameObject>("infoPrevious", out var value3);
			infoPrevious = value3;
			__binding.TryGetVariableValue<ExText>("namePrevious", out var value4);
			namePrevious = value4;
			__binding.TryGetVariableValue<ExText>("descPrevious", out var value5);
			descPrevious = value5;
		}
	}

	private ListScrollAdapter<UIN_CommonAttribute> _attrs;

	private HeroData _heroData;

	private CfgHeroStar _curHeroStar;

	private Dictionary<int, float> _evolutionAttrs = new Dictionary<int, float>();

	protected UIB_UIN_EvolutionInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EvolutionInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_attrs = InitListScroll<UIN_CommonAttribute>(ui.attributeMould, OnAttrChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.evolutionInfo.onClick.AddListener(OnClickClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Refresh(HeroData hero)
	{
		_heroData = hero;
		_curHeroStar = TableCenter.heroStar.GetCfg(hero.cid, _heroData.star);
		_evolutionAttrs.Clear();
		for (int i = 0; i < _curHeroStar.AttTypes.Count; i++)
		{
			int num = _curHeroStar.AttTypes.get_Item(i);
			int growTypeByAttrType = AttributeDataUtils.GetGrowTypeByAttrType(num);
			float value = _curHeroStar.DeltaAttrValues.get_Item(i);
			_evolutionAttrs.set_Item(num, (float)_curHeroStar.AttValues.get_Item(i));
			_evolutionAttrs.set_Item(growTypeByAttrType, value);
		}
		bool isShowFeature = _curHeroStar.IsShowFeature;
		if (isShowFeature)
		{
			ui.namePrevious.text = _curHeroStar.SkillName;
			ui.descPrevious.text = _curHeroStar.SkillEffectText;
		}
		ui.infoPrevious.SetActive(isShowFeature);
		_attrs.RefillCells(_curHeroStar.AttTypes.Count * 2);
	}

	private void OnAttrChanged(UIN_CommonAttribute item, int index)
	{
		if (index >= _curHeroStar.AttTypes.Count)
		{
			int growTypeByAttrType = AttributeDataUtils.GetGrowTypeByAttrType(_curHeroStar.AttTypes.get_Item(index % _curHeroStar.AttTypes.Count));
			float attrValue = _evolutionAttrs.get_Item(growTypeByAttrType);
			item.Show(growTypeByAttrType, attrValue, 0f, isGrow: true);
		}
		else
		{
			int growTypeByAttrType = _curHeroStar.AttTypes.get_Item(index);
			float attrValue2 = _evolutionAttrs.get_Item(growTypeByAttrType);
			item.Show(growTypeByAttrType, attrValue2);
		}
	}

	private void OnClickClose()
	{
		gameObject.SetActive(value: false);
	}
}
