using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AdventureEventItemUICtrl : UIControllerBase
{
	private ConfigDataWayPointEventInfo m_config;

	private bool m_bTimeExpire;

	private Action OnClick;

	private RandomEvent m_randEvt;

	[AutoBind("./BGImages/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./BGImages/SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_dangerstate;

	[AutoBind("./Mission", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goMission;

	[AutoBind("./GreenMission", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goActivityMission;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./EnegryValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_staminacostTxt;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelvalueTxt;

	[AutoBind("./TimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemActivityRoot;

	public bool IsExipre => m_bTimeExpire;

	public ConfigDataWayPointEventInfo Config => m_config;

	public RandomEvent RandEvt => m_randEvt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.OnClick.AddListener(OnItemClick);
		m_itemActivityRoot.SetActiveSafely(_1: true);
		m_itemRoot.SetActiveSafely(_1: true);
	}

	public static bool IsCliqueDelegateEvent(ConfigDataWayPointEventInfo _1)
	{
		foreach (CliqueMissionInfo item in GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024xqd())
		{
			if (item.State != CliqueMissionState.Accept)
			{
				continue;
			}
			ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(item.Id);
			if (configDataCliqueMission == null)
			{
				continue;
			}
			foreach (CliqueMissionTypeInfo item2 in configDataCliqueMission.MissionType)
			{
				if (item2.CondType != CliqueMissionType.CliqueMissionType_Mission)
				{
					continue;
				}
				ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2.P1);
				if (configDataMissionInfo == null || configDataMissionInfo.MissionType != MissionType.MissionType_CliqueManual)
				{
					continue;
				}
				for (int i = 0; i < configDataMissionInfo.CompleteCondList.Count; i++)
				{
					if (configDataMissionInfo.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_SpecialWayPointEventFortuitousTimes)
					{
						ConfigDataRandomEventCategoryInfo configDataRandomEventCategoryInfo = ConfigDataLoader.Instance.GetConfigDataRandomEventCategoryInfo(configDataMissionInfo.CompleteCondList.get_Item(i).P1);
						if (configDataRandomEventCategoryInfo != null && configDataRandomEventCategoryInfo.EventIds.Contains(_1.ID))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public void ShowItem(ConfigDataWayPointEventInfo _1, RandomEvent _1, Action _1)
	{
		m_config = _1;
		m_bTimeExpire = false;
		m_staminacostTxt.text = _1.EnergySuccess.ToString();
		m_titleTxt.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.FuncTypeParam);
		if (configDataBattleSceneInfo == null)
		{
			m_levelvalueTxt.text = "??";
		}
		else
		{
			m_levelvalueTxt.text = configDataBattleSceneInfo.DefaultNpcLevel.ToString();
		}
		if (m_icon != null)
		{
			m_icon.sprite = AssetUtility.GetSprite(_1.ItemIcon);
		}
		m_randEvt = _1;
		OnClick = _1;
		m_dangerstate.SetToUIStateExtra(_1.IsDanger ? "Hard" : "Normal");
		GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		m_goMission.SetActiveSafely(_1: false);
		m_goActivityMission.SetActiveSafely(_1: false);
		m_itemActivityRoot.SetActiveSafely(_1: false);
		m_itemRoot.SetActiveSafely(_1: false);
		bool flag = IsCliqueDelegateEvent(_1);
		bool flag2 = _1.EventShowType == WayPointEventShowType.WayPointEventShowType_Activity;
		if (flag)
		{
			m_goMission.SetActiveSafely(_1: true);
		}
		else
		{
			m_goActivityMission.SetActiveSafely(flag2);
		}
		if (flag2)
		{
			m_itemActivityRoot.SetActiveSafely(_1: true);
		}
		else
		{
			m_itemRoot.SetActiveSafely(_1.IsTreasure);
		}
	}

	private void OnItemClick()
	{
		if (OnClick != null)
		{
			OnClick();
		}
	}

	private void Update()
	{
		if (m_randEvt != null && m_timeTxt != null)
		{
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			TimeSpan timeSpan = new DateTime(m_randEvt.ExpiredTime) - projectUPlayerContext.GamePlayer._0024Jpd();
			m_timeTxt.text = UIUtility.TimeSpanToStringDay2(timeSpan);
			m_bTimeExpire = timeSpan.Ticks <= 0;
			if (IsExipre)
			{
				transform.SetActiveSafely(_1: false);
			}
		}
	}
}
