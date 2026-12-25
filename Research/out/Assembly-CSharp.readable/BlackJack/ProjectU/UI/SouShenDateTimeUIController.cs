using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenDateTimeUIController : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodRightTimeGroup.prefab";

	private int m_areaId;

	private bool m_isFromHall;

	private readonly GameObjectPool<SouShenQuestItemUIController> m_mainQuestItemPool = new GameObjectPool<SouShenQuestItemUIController>();

	private readonly GameObjectPool<SouShenQuestItemUIController> m_sideQuestItemPool = new GameObjectPool<SouShenQuestItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./StateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentStateCtrl;

	[AutoBind("./RightTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_dateStateCtrl;

	[AutoBind("./RightTopGroup/GuildHallText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_placeNameText;

	[AutoBind("./RightGroup/TaskScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_questScrollRect;

	[AutoBind("./RightGroup/TaskScrollView/Viewport/Content/TaskGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_mainQuestItemTemplate;

	[AutoBind("./RightGroup/TaskScrollView/Viewport/Content/TaskGroup1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_sideQuestItemTemplate;

	[AutoBind("./RightGroupMap/TaskScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_mapQuestScrollRect;

	[AutoBind("./RightGroupMap/TaskScrollView/Viewport/Content/TaskGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_mapMainQuestItemTemplate;

	[AutoBind("./RightGroupMap/TaskScrollView/Viewport/Content/TaskGroup1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_mapSideQuestItemTemplate;

	[AutoBind("./RightTopGroup/BigText/TextBTime5", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTipText1;

	[AutoBind("./RightTopGroup/GuildHallText/TextSTime5", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTipText2;

	public ScrollRect QuestScrollRect
	{
		get
		{
			if (!m_isFromHall)
			{
				return m_mapQuestScrollRect;
			}
			return m_questScrollRect;
		}
	}

	public static SouShenDateTimeUIController CreateUIController(Transform p1, bool p2 = true)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodRightTimeGroup.prefab"), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		SouShenDateTimeUIController souShenDateTimeUIController = GameObjectUtility.AddControllerToGameObject<SouShenDateTimeUIController>(gameObject);
		souShenDateTimeUIController.InitPanel(p2);
		return souShenDateTimeUIController;
	}

	public void UpdateView(int p1 = 0, bool p2 = false)
	{
		if (p1 == 0)
		{
			p1 = 10;
		}
		m_areaId = p1;
		ConfigDataSouShenExploreAreaInfo configDataSouShenExploreAreaInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(m_areaId);
		if (configDataSouShenExploreAreaInfo == null || !configDataSouShenExploreAreaInfo.HideTimeChange)
		{
			SouShenTimeInfo souShenTimeInfo = GameStaticVar.gamePlayer._0024dFe();
			if (souShenTimeInfo == null)
			{
				return;
			}
			switch (souShenTimeInfo.DayPeriod)
			{
			case SouShenDayPeriod.SouShenDayPeriod_Morning:
				m_dateStateCtrl.SetToUIStateExtra("Morning", p2: false, p3: false);
				break;
			case SouShenDayPeriod.SouShenDayPeriod_Noon:
				m_dateStateCtrl.SetToUIStateExtra("Noon", p2: false, p3: false);
				break;
			case SouShenDayPeriod.SouShenDayPeriod_Evening:
				m_dateStateCtrl.SetToUIStateExtra("Evening", p2: false, p3: false);
				break;
			case SouShenDayPeriod.SouShenDayPeriod_MidNight:
				m_dateStateCtrl.SetToUIStateExtra("Midnight", p2: false, p3: false);
				break;
			}
		}
		else
		{
			m_dateStateCtrl.SetToUIStateExtra("None", p2: false, p3: false);
			m_timeTipText1.SetTextSafely(configDataSouShenExploreAreaInfo.TimeTip);
			m_timeTipText2.SetTextSafely(configDataSouShenExploreAreaInfo.TimeTip);
		}
		Debug.LogWarning("Area id is " + m_areaId);
		UpdateQuestList(p2);
	}

	public void SetCurrentPlaceName(string p1)
	{
		m_placeNameText.text = p1;
	}

	private void UpdateQuestList(bool p1)
	{
		if (p1)
		{
			QuestScrollRect.ScrollToTop();
		}
		AllocateQuestItem(m_mainQuestItemPool, p2: true);
		AllocateQuestItem(m_sideQuestItemPool, p2: false);
	}

	private void InitPanel(bool p1)
	{
		m_isFromHall = p1;
		m_panelStateCtrl.SetToUIStateExtra("GuildHall");
		m_contentStateCtrl.SetToUIStateExtra(p1 ? "Common" : "Map");
		GameObject gameObject = (p1 ? m_mainQuestItemTemplate : m_mapMainQuestItemTemplate);
		GameObject gameObject2 = (p1 ? m_sideQuestItemTemplate : m_mapSideQuestItemTemplate);
		GameObjectUtility.AddControllerToGameObject<SouShenQuestItemUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<SouShenQuestItemUIController>(gameObject2);
		m_mainQuestItemPool.Setup(gameObject, gameObject.transform.parent.gameObject);
		m_sideQuestItemPool.Setup(gameObject2, gameObject2.transform.parent.gameObject);
	}

	private void AllocateQuestItem(GameObjectPool<SouShenQuestItemUIController> p1, bool p2)
	{
		p1.Deactive();
		foreach (ConfigDataSouShenQuestInfo item in ConfigDataLoader.Instance.GetAllConfigDataSouShenQuestInfoEx())
		{
			if (item == null || (item.IsMaster ^ p2) || item.Area == null || !item.Area.Contains(m_areaId))
			{
				continue;
			}
			DateTime p3 = DateTime.MinValue;
			bool flag = true;
			foreach (SouShenExploreEventUnlockCondition showCondition in item.ShowConditionList)
			{
				if (showCondition.Type == SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_FixedTime)
				{
					if (!GameStaticVar.gamePlayer._0024hcD(item.Param1, out p3))
					{
						flag = false;
						break;
					}
					p3 = p3.AddMinutes(showCondition.P1);
				}
				else if (!GameStaticVar.gamePlayer._0024GcD(item.Param1, showCondition))
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			int num = 0;
			foreach (int disapperEvent in item.DisapperEventList)
			{
				if (SouShenUIUtility.CheckEventFinished(disapperEvent))
				{
					num++;
				}
			}
			if (num != item.DisapperEventList.Count)
			{
				SouShenQuestItemUIController souShenQuestItemUIController = p1.Allocate();
				souShenQuestItemUIController.transform.SetAsLastSibling();
				souShenQuestItemUIController.UpdateView(item, num, p3);
			}
		}
	}
}
