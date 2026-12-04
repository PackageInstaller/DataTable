using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroSkillTips : UIBaseNode
{
	protected class UIB_UIN_HeroSkillTips
	{
		public ExText text_SkillName { get; protected set; }

		public ExText text_SkillType { get; protected set; }

		public GameObject skillCell { get; protected set; }

		public GameObject tagItem { get; protected set; }

		public GameObject skillDescItem { get; protected set; }

		public ExHrefText skillDesc { get; protected set; }

		public GameObject skillCostParent { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_SkillName", out var value);
			text_SkillName = value;
			__binding.TryGetVariableValue<ExText>("text_SkillType", out var value2);
			text_SkillType = value2;
			__binding.TryGetVariableValue<GameObject>("skillCell", out var value3);
			skillCell = value3;
			__binding.TryGetVariableValue<GameObject>("tagItem", out var value4);
			tagItem = value4;
			__binding.TryGetVariableValue<GameObject>("skillDescItem", out var value5);
			skillDescItem = value5;
			__binding.TryGetVariableValue<ExHrefText>("skillDesc", out var value6);
			skillDesc = value6;
			__binding.TryGetVariableValue<GameObject>("skillCostParent", out var value7);
			skillCostParent = value7;
		}
	}

	private UIN_HeroSkillCell skillCell;

	private ListScrollAdapter<UIN_BattleSkillDescItem> descList;

	private ListScrollAdapter<UIN_BattleDetailSkillTagItem> tagList;

	private readonly List<int> skillTags = new List<int>();

	private readonly List<(string, string)> skillDesc = new List<(string, string)>();

	protected UIB_UIN_HeroSkillTips ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroSkillTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		skillCell = InitChildNode<UIN_HeroSkillCell>(ui.skillCell);
		descList = InitListScroll<UIN_BattleSkillDescItem>(ui.skillDescItem, OnSkillDescChanged);
		tagList = InitListScroll<UIN_BattleDetailSkillTagItem>(ui.tagItem, OnSkillTagChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		skillCell = null;
		descList = null;
		tagList = null;
	}

	public void Show(SkillBaseData skillData)
	{
		Show();
		skillCell.Show(skillData);
		CfgSkill cfgData = skillData.cfgData;
		CfgSkillLevel cfgLv = skillData.cfgLv;
		ui.text_SkillType.text = APIUIHeroInfo.GetStrSkillType(cfgData.SkillType);
		ui.text_SkillName.text = cfgData.Name;
		ui.skillDesc.text = cfgLv.EffectText;
		skillDesc.Clear();
		int skillCd = cfgData.GetSkillCd(skillData.lv);
		if (skillCd > 0)
		{
			skillDesc.Add((APIUIBattle.SkillCdDesc, skillCd.ToString()));
		}
		int key;
		if (cfgData.SPCost > 0)
		{
			List<(string, string)> list = skillDesc;
			string skillCostDesc = APIUIBattle.SkillCostDesc;
			key = cfgData.SPCost;
			list.Add((skillCostDesc, key.ToString()));
		}
		if (cfgData.WeaknessHit > 0)
		{
			List<(string, string)> list2 = skillDesc;
			string skillWeakDesc = APIUIBattle.SkillWeakDesc;
			key = cfgData.WeaknessHit;
			list2.Add((skillWeakDesc, key.ToString()));
		}
		if (TableCenter.skillDesc.SkillIdMap.TryGetValue(skillData.cid, out var value))
		{
			foreach (KeyValuePair<int, int> item2 in value)
			{
				item2.Deconstruct(out key, out var value2);
				int num = key;
				int key2 = value2;
				int num2 = num - 1;
				if (cfgLv.SkillVar.Count <= num2)
				{
					continue;
				}
				int num3 = cfgLv.SkillVar.get_Item(num2);
				if (num3 != 0)
				{
					CfgSkillDesc cfgSkillDesc = TableCenter.skillDesc.Get(key2);
					value2 = cfgSkillDesc.ValueType;
					string text;
					switch (value2)
					{
					case 1:
						text = ((float)num3 / 100f).ToString("0") + "%";
						break;
					case 2:
						text = ((float)num3 / 100f).ToString("0.0") + "%";
						break;
					case 3:
						text = ((float)num3 / 100f).ToString("0.00") + "%";
						break;
					default:
						key = num3 / 10000;
						text = key.ToString();
						break;
					}
					string item = text;
					skillDesc.Add((cfgSkillDesc.Desc, item));
				}
			}
		}
		ui.skillCostParent.SetActive(skillDesc.Count > 0);
		descList.RefillCells(skillDesc.Count);
		skillTags.Clear();
		foreach (int item3 in cfgData.SkillTag)
		{
			if (TableCenter.skillTag.DataMap.ContainsKey(item3))
			{
				skillTags.Add(item3);
			}
		}
		tagList.RefillCells(skillTags.Count);
	}

	private void OnSkillDescChanged(UIN_BattleSkillDescItem item, int index)
	{
		item.SetData(skillDesc.get_Item(index));
	}

	private void OnSkillTagChanged(UIN_BattleDetailSkillTagItem item, int index)
	{
		item.SetTag(TableCenter.skillTag.Get(skillTags.get_Item(index)).Desc);
	}
}
