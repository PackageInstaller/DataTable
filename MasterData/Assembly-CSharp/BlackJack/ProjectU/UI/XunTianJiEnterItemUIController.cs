using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XunTianJiEnterItemUIController : UIControllerBase
{
	private int m_id;

	private List<Text> m_titleTextList = new List<Text>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ChapterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterText;

	[AutoBind("./OverGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_compTip;

	[AutoBind("./TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activityTip;

	private event Action<int> EventOnButtonClick;

	public void Init(Action<int> _1)
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
		EventOnButtonClick = _1;
	}

	public void UpdateItem(int _1)
	{
		m_id = _1;
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(m_id);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_id);
		if (configDataTianDiCollectXunTianJiInfo == null || configDataUnrealSeaSetting == null)
		{
			return;
		}
		m_stateCtrl.SetToUIStateExtra(m_id.ToString());
		m_chapterText.SetTextSafely(configDataTianDiCollectXunTianJiInfo.ChapterName);
		UIStateDesc uIStateDescByName = m_stateCtrl.GetUIStateDescByName(m_id.ToString());
		m_titleTextList.Clear();
		if (uIStateDescByName != null)
		{
			foreach (GameObject setToShowGameObject in uIStateDescByName.SetToShowGameObjectList)
			{
				if (!setToShowGameObject.transform.name.Contains("TitleRoot"))
				{
					continue;
				}
				foreach (GameObject child in setToShowGameObject.gameObject.GetChildren())
				{
					m_titleTextList.Add(child.GetComponent<Text>());
				}
			}
		}
		List<char> list = configDataTianDiCollectXunTianJiInfo.SectionName.ToList();
		for (int i = 0; i < m_titleTextList.Count && i < list.Count; i++)
		{
			if (i < list.Count)
			{
				m_titleTextList.get_Item(i).SetActiveSafely(_1: true);
				m_titleTextList.get_Item(i).SetTextSafely(list.get_Item(i).ToString());
			}
			else
			{
				m_titleTextList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(configDataUnrealSeaSetting.ActivityID);
		m_activityTip.SetActiveSafely(iLBOperationalActivityBase != null);
		m_compTip.SetActiveSafely(GameStaticVar.gamePlayer._0024xTD(configDataUnrealSeaSetting.EndID));
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_id);
		}
	}
}
