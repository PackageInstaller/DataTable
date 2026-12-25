using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProAffixCollectionItemUICtrl : UIControllerBase
{
	[AutoBind("./Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixParent;

	[AutoBind("./Item1/KeyWordGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixItemPrefab;

	[AutoBind("./Item1/TitText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_affixNameText;

	private GameObjectPool<JiuRuTowerAffixTabUIController> m_affixTabPool = new GameObjectPool<JiuRuTowerAffixTabUIController>();

	public event Action<int> EventOnAffixDecsBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateAffixItem(List<int> p1, List<int> p2)
	{
		m_affixTabPool.Setup(m_affixItemPrefab, m_affixParent);
		m_affixItemPrefab.SetActiveSafely(p2: false);
		m_affixTabPool.Deactive();
		foreach (int item in p1)
		{
			ConfigDataJiuRuProAffixInfo configDataJiuRuProAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixInfo(item);
			if (configDataJiuRuProAffixInfo == null)
			{
				continue;
			}
			foreach (int affixId in configDataJiuRuProAffixInfo.AffixIds)
			{
				JiuRuTowerAffixTabUIController jiuRuTowerAffixTabUIController = m_affixTabPool.Allocate();
				jiuRuTowerAffixTabUIController.UpdateJiuRuPro(affixId, configDataJiuRuProAffixInfo.StateName);
				jiuRuTowerAffixTabUIController.EventOnDescButtonClick += OnDescButtonClick;
			}
		}
		if (p2.Count == 2)
		{
			m_affixNameText.SetTextSafely(string.Format(StringTableId.StringTableId_JiuRuProAffixLevel1.GetString(), p2.get_Item(0), p2.get_Item(1)));
		}
		else if (p2.Count == 1)
		{
			m_affixNameText.SetTextSafely(string.Format(StringTableId.StringTableId_JiuRuProAffixLevel2.GetString(), p2.get_Item(0)));
		}
	}

	private void OnDescButtonClick(int p1)
	{
		if (EventOnAffixDecsBtnClick != null)
		{
			EventOnAffixDecsBtnClick(p1);
		}
	}
}
