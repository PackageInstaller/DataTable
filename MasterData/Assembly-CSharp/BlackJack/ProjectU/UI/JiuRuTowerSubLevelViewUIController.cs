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

	public void Init(Action<int> _1)
	{
		EventOnDescButtonClick = null;
		EventOnDescButtonClick += _1;
		m_button.OnClick.AddListener(OnDescButtonClick);
	}

	public void UpdateItem(bool _1, int _1, bool _1 = true, bool _1 = false, int _1 = 0, bool _1 = false)
	{
		SubLevelId = _1;
		ConfigDataJiuruSubLevelInfo configDataJiuruSubLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(_1);
		List<int> list = null;
		list = ((!_1) ? new List<int>() : JiuRuTowerUtil.GetLockedCharacterIdListBySubLevelId(_1));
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
			Debug.LogError($"JiuRuTowerSubLevelViewUIController.UpdateItem subLevelConfig.Type Error ID : {_1}");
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
			m_heroIconList.get_Item(i).SetActiveSafely(_1: true);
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
					component3.SetActiveSafely(_1: true);
					component3.UpdateHeroIcon(list.get_Item(j));
				}
			}
			else
			{
				gameObject.SetActiveSafely(_1: false);
			}
		}
		bool flag = _1 && SubLevelId == _1;
		m_stateCtrl.SetToUIStateExtra((!_1 | flag) ? "Normal" : "Break", _1);
	}

	private void OnDescButtonClick()
	{
		if (EventOnDescButtonClick != null)
		{
			EventOnDescButtonClick(SubLevelId);
		}
	}
}
