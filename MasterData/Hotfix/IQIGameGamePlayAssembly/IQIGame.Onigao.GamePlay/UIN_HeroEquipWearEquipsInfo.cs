using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroEquipWearEquipsInfo : UIBaseNode
{
	protected class UIB_UIN_HeroEquipWearEquipsInfo
	{
		public GameObject attribute { get; protected set; }

		public GameObject skillMould { get; protected set; }

		public GameObject noAttr { get; protected set; }

		public GameObject noSkill { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("attribute", out var value);
			attribute = value;
			__binding.TryGetVariableValue<GameObject>("skillMould", out var value2);
			skillMould = value2;
			__binding.TryGetVariableValue<GameObject>("noAttr", out var value3);
			noAttr = value3;
			__binding.TryGetVariableValue<GameObject>("noSkill", out var value4);
			noSkill = value4;
		}
	}

	private ListScrollAdapter<UIN_CommonIconTitleValue> _attributes;

	private ListScrollAdapter<UIN_CommonTitleValue> _skills;

	private HeroData _heroData;

	private readonly Dictionary<int, float> _dicAttributeData = new Dictionary<int, float>(4);

	private readonly List<int> _listAttributeData = new List<int>();

	private readonly List<(int, int)> _listSkillData = new List<(int, int)>();

	protected UIB_UIN_HeroEquipWearEquipsInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroEquipWearEquipsInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_attributes = InitListScroll<UIN_CommonIconTitleValue>(ui.attribute, OnAttributeChanged);
		_skills = InitListScroll<UIN_CommonTitleValue>(ui.skillMould, OnSkillNameDescChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		Clear();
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

	private void Clear()
	{
		_heroData = null;
	}

	public void Show(HeroData heroData)
	{
		Show();
		_heroData = heroData;
		RefreshShow();
	}

	public void RefreshShow()
	{
		ReInitEquipData();
		ShowAttribute();
		ShowSkillNameDesc();
	}

	private void ReInitEquipData()
	{
		_dicAttributeData.Clear();
		_listAttributeData.Clear();
		_listSkillData.Clear();
		Dictionary<int, int> dictionary = new Dictionary<int, int>(4);
		foreach (long value in _heroData.equips.Values)
		{
			if (Singleton<ItemModule>.Instance.GetItemById(value) is ItemEquipmentData itemEquipmentData)
			{
				CalcEquipAttribute(itemEquipmentData, _dicAttributeData);
				DoStatisticsEquipSkill(itemEquipmentData, dictionary);
			}
		}
		_listAttributeData.AddRange(_dicAttributeData.Keys);
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			_listSkillData.Add((item.Key, item.Value));
		}
	}

	private void CalcEquipAttribute(ItemEquipmentData equipItem, Dictionary<int, float> dicAttribute)
	{
		foreach (KeyValuePair<int, float> item in AttributeDataUtils.GetEquipAllAttributeDic(equipItem, GameDataCenter.PlayerData.equipSkins))
		{
			int key = item.Key;
			dicAttribute.TryGetValue(key, out var value);
			dicAttribute.set_Item(key, item.Value + value);
		}
	}

	private void DoStatisticsEquipSkill(ItemEquipmentData equipData, Dictionary<int, int> hsSkillCid)
	{
		CfgEquipStar cfgStar = equipData.cfgStar;
		Math.Min(equipData.star, equipData.maxStar);
		int num = cfgStar.SkillIds.Count / 2;
		for (int i = 0; i < num; i++)
		{
			hsSkillCid.set_Item(cfgStar.SkillIds.get_Item(i), cfgStar.SkillIds.get_Item(i + 1));
		}
	}

	private void ShowAttribute()
	{
		int count = _listAttributeData.Count;
		_attributes.RefillCells(count);
		ui.noAttr.SetActive(count == 0);
	}

	private void OnAttributeChanged(UIN_CommonIconTitleValue item, int index)
	{
		int key = _listAttributeData.get_Item(index);
		float attrValue = _dicAttributeData.get_Item(key);
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(key);
		string strAttributeValue = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, attrValue);
		item.Show(cfgAttribute.Icon_fullPath, cfgAttribute.Name, strAttributeValue);
	}

	private void ShowSkillNameDesc()
	{
		int count = _listSkillData.Count;
		_skills.RefillCells(count);
		ui.noSkill.SetActive(count == 0);
	}

	private void OnSkillNameDescChanged(UIN_CommonTitleValue item, int index)
	{
		(int, int) tuple = _listSkillData.get_Item(index);
		int item2 = tuple.Item1;
		int item3 = tuple.Item2;
		CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(item2, item3, getLv1IfNotFound: true);
		CfgSkill cfgSkill = TableCenter.skill.Get(item2);
		item.Show(cfg?.EffectText, cfgSkill.Name);
	}
}
