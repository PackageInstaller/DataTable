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

	public void ShowList(List<AskWordInfo> _1)
	{
		m_itemPool.Deactive();
		Dictionary<int, int> dictionary = (from keyValuePair in GameStaticVar.gamePlayer._0024ApD()
			orderby keyValuePair.Value
			select keyValuePair).ToDictionary((KeyValuePair<int, int> keyValuePair) => keyValuePair.Key, (KeyValuePair<int, int> keyValuePair) => keyValuePair.Value);
		foreach (AskWordInfo item in _1)
		{
			bool _2 = false;
			EnvelopeSendItemUIController envelopeSendItemUIController = m_itemPool.Allocate(out _2);
			if (_2)
			{
				envelopeSendItemUIController.OnActionSend += OnItemClick;
				envelopeSendItemUIController.OnActionClick += OnOnActionClick;
			}
			int value = 0;
			dictionary.TryGetValue(item.m_askWordId, out value);
			envelopeSendItemUIController.ShowItem(item.m_userSummary, item.m_askWordId, value);
		}
		int num = GameStaticVar.gamePlayer._0024FpD();
		m_valueText.text = GameStaticVar.gamePlayer._0024CpD().Count() + "/" + ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(num).WordsAuspiciousGiveWordLimit;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_item, m_content);
		m_item.SetActiveSafely(_1: false);
	}

	private void OnItemClick(EnvelopeSendItemUIController _1)
	{
		if (EventOnSendWord != null)
		{
			EventOnSendWord(_1);
		}
	}

	private void OnOnActionClick(EnvelopeSendItemUIController _1)
	{
		if (EventOnWordItemClick != null)
		{
			EventOnWordItemClick(_1);
		}
	}
}
