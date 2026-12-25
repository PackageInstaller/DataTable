using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationTreasureGroupUIController : UIControllerBase
{
	public Action<int, int> OnItemClick;

	public GameObjectPool<GDTribulationTreasureItemUIController> ItemPool = new GameObjectPool<GDTribulationTreasureItemUIController>();

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	public int GroupId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_nameTxt.text = string.Empty;
	}

	public void SetPrefab(GameObject p1)
	{
		ItemPool.Setup(p1, gameObject);
	}

	public void SelectTreasure(int p1)
	{
		List<GDTribulationTreasureItemUIController> list = ItemPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).SelectTreasure(p1);
		}
	}

	public void UpdateView(int p1, int p2, int p3, int p4, List<int> p5)
	{
		GroupId = p2;
		GDTribulationTreasureEffectType gDTribulationTreasureEffectType = GDTribulationTreasureEffectType.GDTribulationTreasureEffectType_Assist;
		for (int i = 0; i < p5.Count; i++)
		{
			int num = p5.get_Item(i);
			gDTribulationTreasureEffectType = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(num)?.EffectType ?? gDTribulationTreasureEffectType;
			GDTribulationTreasureItemUIController gDTribulationTreasureItemUIController = ItemPool.Refresh(i, out var p6);
			if (p6)
			{
				gDTribulationTreasureItemUIController.OnItemClick = OnTreasureItemClick;
			}
			gDTribulationTreasureItemUIController.UpdateView(p1, p3, num);
			gDTribulationTreasureItemUIController.SelectTreasure(p4);
		}
		ItemPool.DeactiveFrom(p5.Count);
		StringTableId p7 = StringTableId.StringTableId_GDTSpTreasureBuffer;
		if (gDTribulationTreasureEffectType == GDTribulationTreasureEffectType.GDTribulationTreasureEffectType_Assist)
		{
			p7 = StringTableId.StringTableId_GDTSpTreasureAssist;
		}
		if (gDTribulationTreasureEffectType == GDTribulationTreasureEffectType.GDTribulationTreasureEffectType_Skill)
		{
			p7 = StringTableId.StringTableId_GDTSpTreasureSkill;
		}
		m_nameTxt.text = p7.GetString();
	}

	private void OnTreasureItemClick(int p1)
	{
		if (OnItemClick != null)
		{
			OnItemClick(GroupId, p1);
		}
	}
}
