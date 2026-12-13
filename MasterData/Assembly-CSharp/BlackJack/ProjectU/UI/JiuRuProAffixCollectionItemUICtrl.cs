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

	public void UpdateAffixItem(List<int> _1, List<int> _1)
	{
		m_affixTabPool.Setup(m_affixItemPrefab, m_affixParent);
		m_affixItemPrefab.SetActiveSafely(_1: false);
		m_affixTabPool.Deactive();
		foreach (int item in _1)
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
		if (_1.Count == 2)
		{
			m_affixNameText.SetTextSafely(string.Format(StringTableId.StringTableId_JiuRuProAffixLevel1.GetString(), _1.get_Item(0), _1.get_Item(1)));
		}
		else if (_1.Count == 1)
		{
			m_affixNameText.SetTextSafely(string.Format(StringTableId.StringTableId_JiuRuProAffixLevel2.GetString(), _1.get_Item(0)));
		}
	}

	private void OnDescButtonClick(int _1)
	{
		if (EventOnAffixDecsBtnClick != null)
		{
			EventOnAffixDecsBtnClick(_1);
		}
	}
}
