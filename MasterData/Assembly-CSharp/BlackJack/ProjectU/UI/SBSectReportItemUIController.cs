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

public class SBSectReportItemUIController : ScrollItemBaseUIController
{
	public Action<ulong> ActionOnRevengeClick;

	public Action<SBSectChallengeReportInfo, SBSectChallengeReportCityInfo> ActionOnShareClick;

	public Action<SBSectChallengeReportInfo, SBSectChallengeReportCityInfo> ActionOnPlayClick;

	private SBSectChallengeReportInfo m_reportData;

	private bool m_isOpen;

	private GameObjectPool<SBSectReportItemDetailUIController> m_detailPool;

	[AutoBind("./ReportItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ReportItem/OpenButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_openBtn;

	[AutoBind("./ReportItem/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./ReportItem/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./ReportItem/Force/ForceNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceTxt;

	[AutoBind("./ReportItem/HeroGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image CharImage;

	[AutoBind("./ReportItem/HeroGroup/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image RarityImage;

	[AutoBind("./ReportItem/HeroGroup/HeroFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform FrameImage;

	[AutoBind("./ReportItem/HeroGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text LevelText;

	[AutoBind("./ReportItem/NameFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./ReportItem/PlaqueDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_plaqueDummy;

	[AutoBind("./DetailItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemParent;

	[AutoBind("./DetailItemGroup/DetailItem", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_openBtn.OnClick.AddListener(OnOpenBtnClick);
		m_isOpen = false;
		m_detailPool = new GameObjectPool<SBSectReportItemDetailUIController>();
		m_detailPool.Setup(m_itemPrefab.gameObject, m_itemParent.gameObject);
	}

	public void UpdateView(SBSectChallengeReportInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_reportData = _1;
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || _1 == null)
		{
			return;
		}
		bool flag = _1.DefencePlayer.UserId == projectUPlayerContext.GamePlayer._0024PeD();
		SBSectPlayerSimpleInfo sBSectPlayerSimpleInfo = (flag ? _1.AttackPlayer : _1.DefencePlayer);
		bool isWin = _1.IsWin;
		m_nameTxt.text = sBSectPlayerSimpleInfo.Name;
		string text = (isWin ? string.Format("<color=#51AB8FFF>{0}{1}</color>", "+", _1.ChangeForce) : $"<color=#89472EFF>{_1.ChangeForce}</color>");
		m_forceTxt.text = text;
		UIUtility.SetPlayerHeadIcon(sBSectPlayerSimpleInfo.HeadIcon, CharImage, RarityImage, FrameImage);
		LevelText.text = sBSectPlayerSimpleInfo.Level.ToString();
		UIUtility.SetPlayerNameplate(m_nameTagDummy, sBSectPlayerSimpleInfo.EquipTitle);
		SBSectHomeUIUtil.AttachPlaquePrefab(m_plaqueDummy, sBSectPlayerSimpleInfo.PlaqueStyleId);
		m_timeTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildOffline), UIUtility.TimeSpanToString(projectUPlayerContext.GetCurrServerTime() - _1.BeginTime));
		string text2;
		if (flag)
		{
			text2 = (isWin ? "DefenseWin" : "DefenseLose");
		}
		else
		{
			text2 = (isWin ? "AttackWin" : "AttackLose");
		}
		m_stateCtrl.SetToUIStateExtra(text2);
		m_detailPool.Deactive();
		int num = ((_1.CityReports == null) ? 1 : _1.CityReports.Count);
		int num2 = 1;
		int num3 = 0;
		int num4 = ((_1.CityReports != null) ? _1.CityReports.Count : 0);
		for (int i = 0; i < num4; i++)
		{
			if (_1.CityReports.get_Item(i).CityId == num2)
			{
				num3 = i;
				break;
			}
		}
		for (int j = 0; j < num; j++)
		{
			SBSectReportItemDetailUIController sBSectReportItemDetailUIController = m_detailPool.Allocate(out var _);
			sBSectReportItemDetailUIController.ActionOnRevengeBtnClick = OnRevengeClick;
			sBSectReportItemDetailUIController.ActionOnPlayClick = OnRePlayBtnClick;
			sBSectReportItemDetailUIController.ActionOnShareClick = OnShareBtnClick;
			sBSectReportItemDetailUIController.UpdateView((_1.CityReports == null) ? null : _1.CityReports.get_Item(j), _1, num3 == j);
		}
		UpdateOpenState();
	}

	private void OnOpenBtnClick()
	{
		m_isOpen = !m_isOpen;
		UpdateOpenState();
	}

	private void UpdateOpenState()
	{
		m_openBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(m_isOpen ? "Up" : "Down");
		m_itemParent.SetActiveSafely(m_isOpen);
	}

	private void OnRevengeClick(ulong _1)
	{
		if (ActionOnRevengeClick != null)
		{
			ActionOnRevengeClick(_1);
		}
	}

	private void OnRePlayBtnClick(SBSectChallengeReportCityInfo _1)
	{
		if (_1 == null || m_reportData == null || ActionOnPlayClick == null)
		{
			Debug.Log("SBSectReportItemUIController OnRePlayBtnClick data is null");
		}
		else
		{
			ActionOnPlayClick(m_reportData, _1);
		}
	}

	private void OnShareBtnClick(SBSectChallengeReportCityInfo _1)
	{
		if (_1 == null || m_reportData == null || ActionOnShareClick == null)
		{
			Debug.Log("SBSectReportItemUIController OnShareBtnClick data is null");
		}
		else
		{
			ActionOnShareClick(m_reportData, _1);
		}
	}
}
