using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FestivalSendWordUIController : UIControllerBase
{
	private GameObjectPool<EnvelopeSendItemUIController> m_itemPool = new GameObjectPool<EnvelopeSendItemUIController>();

	[AutoBind("./UpDescgroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./UpDescgroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	public event Action<EnvelopeSendItemUIController> EventOnSendWord;

	public event Action<EnvelopeSendItemUIController> EventOnWordItemClick;

	public void ShowList(List<AskWordInfo> p1)
	{
		m_itemPool.Deactive();
		Dictionary<int, int> dictionary = (from keyValuePair in GameStaticVar.gamePlayer._0024SvD()
			orderby keyValuePair.Value
			select keyValuePair).ToDictionary((KeyValuePair<int, int> keyValuePair) => keyValuePair.Key, (KeyValuePair<int, int> keyValuePair) => keyValuePair.Value);
		foreach (AskWordInfo item in p1)
		{
			bool p2 = false;
			EnvelopeSendItemUIController envelopeSendItemUIController = m_itemPool.Allocate(out p2);
			if (p2)
			{
				envelopeSendItemUIController.OnActionSend += OnItemClick;
				envelopeSendItemUIController.OnActionClick += OnOnActionClick;
			}
			int value = 0;
			dictionary.TryGetValue(item.m_askWordId, out value);
			envelopeSendItemUIController.ShowItem(item.m_userSummary, item.m_askWordId, value);
		}
		int p3 = GameStaticVar.gamePlayer._0024XvD();
		m_valueText.text = GameStaticVar.gamePlayer._0024UvD().Count() + "/" + ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(p3).WordsAuspiciousGiveWordLimit;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_item, m_content);
		m_item.SetActiveSafely(p2: false);
	}

	private void OnItemClick(EnvelopeSendItemUIController p1)
	{
		if (EventOnSendWord != null)
		{
			EventOnSendWord(p1);
		}
	}

	private void OnOnActionClick(EnvelopeSendItemUIController p1)
	{
		if (EventOnWordItemClick != null)
		{
			EventOnWordItemClick(p1);
		}
	}
}
