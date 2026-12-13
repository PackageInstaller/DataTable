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

	public void SetPrefab(GameObject _1)
	{
		ItemPool.Setup(_1, gameObject);
	}

	public void SelectTreasure(int _1)
	{
		List<GDTribulationTreasureItemUIController> list = ItemPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).SelectTreasure(_1);
		}
	}

	public void UpdateView(int _1, int _1, int _1, int _1, List<int> _1)
	{
		GroupId = _1;
		GDTribulationTreasureEffectType gDTribulationTreasureEffectType = GDTribulationTreasureEffectType.GDTribulationTreasureEffectType_Assist;
		for (int i = 0; i < _1.Count; i++)
		{
			int num = _1.get_Item(i);
			gDTribulationTreasureEffectType = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(num)?.EffectType ?? gDTribulationTreasureEffectType;
			GDTribulationTreasureItemUIController gDTribulationTreasureItemUIController = ItemPool.Refresh(i, out var _2);
			if (_2)
			{
				gDTribulationTreasureItemUIController.OnItemClick = OnTreasureItemClick;
			}
			gDTribulationTreasureItemUIController.UpdateView(_1, _1, num);
			gDTribulationTreasureItemUIController.SelectTreasure(_1);
		}
		ItemPool.DeactiveFrom(_1.Count);
		StringTableId stringTableId = StringTableId.StringTableId_GDTSpTreasureBuffer;
		if (gDTribulationTreasureEffectType == GDTribulationTreasureEffectType.GDTribulationTreasureEffectType_Assist)
		{
			stringTableId = StringTableId.StringTableId_GDTSpTreasureAssist;
		}
		if (gDTribulationTreasureEffectType == GDTribulationTreasureEffectType.GDTribulationTreasureEffectType_Skill)
		{
			stringTableId = StringTableId.StringTableId_GDTSpTreasureSkill;
		}
		m_nameTxt.text = stringTableId.GetString();
	}

	private void OnTreasureItemClick(int _1)
	{
		if (OnItemClick != null)
		{
			OnItemClick(GroupId, _1);
		}
	}
}
