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

	public static SouShenDateTimeUIController CreateUIController(Transform _1, bool _1 = true)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodRightTimeGroup.prefab"), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		SouShenDateTimeUIController souShenDateTimeUIController = GameObjectUtility.AddControllerToGameObject<SouShenDateTimeUIController>(gameObject);
		souShenDateTimeUIController.InitPanel(_1);
		return souShenDateTimeUIController;
	}

	public void UpdateView(int _1 = 0, bool _1 = false)
	{
		if (_1 == 0)
		{
			_1 = 10;
		}
		m_areaId = _1;
		ConfigDataSouShenExploreAreaInfo configDataSouShenExploreAreaInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(m_areaId);
		if (configDataSouShenExploreAreaInfo == null || !configDataSouShenExploreAreaInfo.HideTimeChange)
		{
			SouShenTimeInfo souShenTimeInfo = GameStaticVar.gamePlayer._0024WYD();
			if (souShenTimeInfo == null)
			{
				return;
			}
			switch (souShenTimeInfo.DayPeriod)
			{
			case SouShenDayPeriod.SouShenDayPeriod_Morning:
				m_dateStateCtrl.SetToUIStateExtra("Morning", false, false);
				break;
			case SouShenDayPeriod.SouShenDayPeriod_Noon:
				m_dateStateCtrl.SetToUIStateExtra("Noon", false, false);
				break;
			case SouShenDayPeriod.SouShenDayPeriod_Evening:
				m_dateStateCtrl.SetToUIStateExtra("Evening", false, false);
				break;
			case SouShenDayPeriod.SouShenDayPeriod_MidNight:
				m_dateStateCtrl.SetToUIStateExtra("Midnight", false, false);
				break;
			}
		}
		else
		{
			m_dateStateCtrl.SetToUIStateExtra("None", false, false);
			m_timeTipText1.SetTextSafely(configDataSouShenExploreAreaInfo.TimeTip);
			m_timeTipText2.SetTextSafely(configDataSouShenExploreAreaInfo.TimeTip);
		}
		Debug.LogWarning("Area id is " + m_areaId);
		UpdateQuestList(_1);
	}

	public void SetCurrentPlaceName(string _1)
	{
		m_placeNameText.text = _1;
	}

	private void UpdateQuestList(bool _1)
	{
		if (_1)
		{
			QuestScrollRect.ScrollToTop();
		}
		AllocateQuestItem(m_mainQuestItemPool, _1: true);
		AllocateQuestItem(m_sideQuestItemPool, _1: false);
	}

	private void InitPanel(bool _1)
	{
		m_isFromHall = _1;
		m_panelStateCtrl.SetToUIStateExtra("GuildHall");
		m_contentStateCtrl.SetToUIStateExtra(_1 ? "Common" : "Map");
		GameObject gameObject = (_1 ? m_mainQuestItemTemplate : m_mapMainQuestItemTemplate);
		GameObject gameObject2 = (_1 ? m_sideQuestItemTemplate : m_mapSideQuestItemTemplate);
		GameObjectUtility.AddControllerToGameObject<SouShenQuestItemUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<SouShenQuestItemUIController>(gameObject2);
		m_mainQuestItemPool.Setup(gameObject, gameObject.transform.parent.gameObject);
		m_sideQuestItemPool.Setup(gameObject2, gameObject2.transform.parent.gameObject);
	}

	private void AllocateQuestItem(GameObjectPool<SouShenQuestItemUIController> _1, bool _1)
	{
		_1.Deactive();
		foreach (ConfigDataSouShenQuestInfo item in ConfigDataLoader.Instance.GetAllConfigDataSouShenQuestInfoEx())
		{
			if (item == null || (item.IsMaster ^ _1) || item.Area == null || !item.Area.Contains(m_areaId))
			{
				continue;
			}
			DateTime _2 = DateTime.MinValue;
			bool flag = true;
			foreach (SouShenExploreEventUnlockCondition showCondition in item.ShowConditionList)
			{
				if (showCondition.Type == SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_FixedTime)
				{
					if (!GameStaticVar.gamePlayer._0024vwd(item.Param1, out _2))
					{
						flag = false;
						break;
					}
					_2 = _2.AddMinutes(showCondition.P1);
				}
				else if (!GameStaticVar.gamePlayer._0024Uwd(item.Param1, showCondition))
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
				SouShenQuestItemUIController souShenQuestItemUIController = _1.Allocate();
				souShenQuestItemUIController.transform.SetAsLastSibling();
				souShenQuestItemUIController.UpdateView(item, num, _2);
			}
		}
	}
}
