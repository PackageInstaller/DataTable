using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerSubLevelViewUIController : UIControllerBase
{
	public List<JiuRuTowerHeroIconUIController> m_heroIconList = new List<JiuRuTowerHeroIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconRoot;

	[AutoBind("./HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroCountStateCtrl;

	[AutoBind("./ElementGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_elementGroupCtrl;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public int SubLevelId { get; set; }

	public event Action<int> EventOnDescButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroIconList.Clear();
		foreach (GameObject child in m_heroIconRoot.GetChildren())
		{
			m_heroIconList.Add(GameObjectUtility.AddControllerToGameObject<JiuRuTowerHeroIconUIController>(child));
		}
	}

	public void Init(Action<int> p1)
	{
		EventOnDescButtonClick = null;
		EventOnDescButtonClick += p1;
		m_button.OnClick.AddListener(OnDescButtonClick);
	}

	public void UpdateItem(bool p1, int p2, bool p3 = true, bool p4 = false, int p5 = 0, bool p6 = false)
	{
		SubLevelId = p2;
		ConfigDataJiuruSubLevelInfo configDataJiuruSubLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(p2);
		List<int> list = null;
		list = ((!p6) ? new List<int>() : JiuRuTowerUtil.GetLockedCharacterIdListBySubLevelId(p2));
		string empty = string.Empty;
		switch (configDataJiuruSubLevelInfo.Type)
		{
		case ActorSign.ActorSign_Light:
			empty = "Light";
			break;
		case ActorSign.ActorSign_Shadow:
			empty = "Dark";
			break;
		case ActorSign.ActorSign_Fire:
			empty = "Fire";
			break;
		case ActorSign.ActorSign_Electricity:
			empty = "Ele";
			break;
		case ActorSign.ActorSign_Ice:
			empty = "Ice";
			break;
		case ActorSign.ActorSign_None:
			empty = "None";
			break;
		default:
			Debug.LogError($"JiuRuTowerSubLevelViewUIController.UpdateItem subLevelConfig.Type Error ID : {p2}");
			empty = "Ice";
			break;
		}
		m_elementGroupCtrl.SetToUIStateExtra(empty);
		UIStateDesc uIStateDescByName = m_heroCountStateCtrl.GetUIStateDescByName(configDataJiuruSubLevelInfo.TeamMaxCount.ToString());
		if (uIStateDescByName == null)
		{
			uIStateDescByName = m_heroCountStateCtrl.GetUIStateDescByName("5");
		}
		for (int i = 0; i < m_heroIconList.Count; i++)
		{
			m_heroIconList.get_Item(i).SetActiveSafely(p2: true);
			CommonUIStateController component = m_heroIconList.get_Item(i).gameObject.GetComponent<CommonUIStateController>();
			if (!(component == null))
			{
				component.SetToUIStateExtra("None");
			}
		}
		for (int j = 0; j < uIStateDescByName.SetToShowGameObjectList.Count; j++)
		{
			GameObject gameObject = uIStateDescByName.SetToShowGameObjectList.get_Item(j);
			CommonUIStateController component2 = gameObject.GetComponent<CommonUIStateController>();
			if (component2 != null)
			{
				component2.SetToUIStateExtra("Normal");
			}
			if (j < list.Count)
			{
				JiuRuTowerHeroIconUIController component3 = gameObject.GetComponent<JiuRuTowerHeroIconUIController>();
				if (component3 != null)
				{
					component3.SetActiveSafely(p2: true);
					component3.UpdateHeroIcon(list.get_Item(j));
				}
			}
			else
			{
				gameObject.SetActiveSafely(p2: false);
			}
		}
		bool flag = p4 && SubLevelId == p5;
		m_stateCtrl.SetToUIStateExtra((!p1 | flag) ? "Normal" : "Break", p3);
	}

	private void OnDescButtonClick()
	{
		if (EventOnDescButtonClick != null)
		{
			EventOnDescButtonClick(SubLevelId);
		}
	}
}
