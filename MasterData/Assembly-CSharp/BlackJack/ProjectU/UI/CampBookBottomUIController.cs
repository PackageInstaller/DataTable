using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampBookBottomUIController : UIControllerBase
{
	private List<BagItem> m_showReward = new List<BagItem>();

	private bool m_isShowUp;

	private float m_curPercent;

	private GameFunctionType m_functionType;

	[AutoBind("./HeadInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_headInfoGroup;

	[AutoBind("./HeadInfoGroup/ExpBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_expBar;

	[AutoBind("./HeadInfoGroup/ExpBar/FillState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fillState;

	[AutoBind("./HeadInfoGroup/ExpBar/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_expText;

	[AutoBind("./HeadInfoGroup/ExpBar/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./HeadInfoGroup/ExperienceText/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./CollectionButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_collectionButton;

	[AutoBind("./RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_bookButtonGroup;

	[AutoBind("./RightGroup/BookButton4", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_bookButton4;

	[AutoBind("./RightGroup/BookButton2", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_bookButton2;

	[AutoBind("./RightGroup/BookButton1", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_bookButton1;

	[AutoBind("./RightGroup/BookButton3", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_bookButton3;

	[AutoBind("./RightGroup/BookButton5", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_bookButton5;

	[AutoBind("./UpButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_upButton;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<GameFunctionType> EventGoToFunc;

	public event Action EventCampLevelUp;

	public void UpdateView(GameFunctionType p1, bool p2)
	{
		m_functionType = p1;
		m_bookButtonGroup.SetActiveSafely(p2);
		m_collectionButton.SetActiveSafely(!p2);
		UpdateInfo();
		if (p2)
		{
			UpdateBtnBottom();
		}
	}

	public void UpdateInfo()
	{
		int num = m_playerContext.GamePlayer._0024wmD();
		int num2 = m_playerContext.GamePlayer._0024xmD();
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(num);
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip);
		m_levelText.text = string.Format(format, num);
		CommonUIStateController component = m_headInfoGroup.GetComponent<CommonUIStateController>();
		int p = 0;
		bool flag = m_playerContext.GamePlayer._0024UmD(out p);
		float num3 = 0f;
		if (configDataPlayerCampLevelInfo != null)
		{
			num3 = (float)num2 / (float)configDataPlayerCampLevelInfo.Exp;
			m_expText.text = num2 + "/" + configDataPlayerCampLevelInfo.Exp;
		}
		else
		{
			m_expText.text = "";
		}
		if (p == 5405)
		{
			m_expText.text = "0/-";
		}
		component.SetToUIStateExtra(flag ? "CanGot" : "Normal");
		m_expBar.value = num3;
		m_curPercent = num3;
		m_fillState.SetToUIStateExtra(flag ? "Fill" : "Normal");
	}

	public void CleaChahe()
	{
		m_curPercent = 0f;
	}

	public override void Clear()
	{
		base.Clear();
		CleaChahe();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnCampsiteDialog -= OnCampsiteDialogRes;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bookButton1.onClick.AddListener(() =>
		{
			OnOpenFunc(GameFunctionType.GameFunctionType_Diary);
		});
		m_bookButton2.onClick.AddListener(() =>
		{
			OnOpenFunc(GameFunctionType.GameFunctionType_BambooRoom);
		});
		m_bookButton3.onClick.AddListener(() =>
		{
			OnOpenFunc(GameFunctionType.GameFunctionType_ShareBook);
		});
		m_bookButton4.onClick.AddListener(() =>
		{
			OnOpenFunc(GameFunctionType.GameFunctionType_YiJianLu);
		});
		m_bookButton5.onClick.AddListener(() =>
		{
			OnOpenFunc(GameFunctionType.GameFunctionType_Atlas);
		});
		m_upButton.SetActiveSafely(p2: false);
		m_headInfoGroup.onClick.AddListener(OnPlayerLevelUp);
		PlayerContext.EventOnCampsiteDialog += OnCampsiteDialogRes;
	}

	protected void OnCampsiteDialogRes(int p1, int p2, int p3, int p4, int p5, List<BagItem> p6)
	{
		UpdateInfo();
	}

	public void UpdateBtnBottom()
	{
		m_bookButton1.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Diary, p2: false));
		m_bookButton2.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BambooRoom, p2: false));
		m_bookButton3.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShareBook, p2: false));
		m_bookButton5.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Atlas, p2: false));
		m_bookButton4.SetActiveSafely(p2: false);
		SetSelectSingleBtn(m_bookButton1, p2: false);
		SetSelectSingleBtn(m_bookButton2, p2: false);
		SetSelectSingleBtn(m_bookButton3, p2: false);
		SetSelectSingleBtn(m_bookButton5, p2: false);
		if (m_functionType == GameFunctionType.GameFunctionType_Diary)
		{
			SetSelectSingleBtn(m_bookButton1, p2: true);
		}
		else if (m_functionType == GameFunctionType.GameFunctionType_BambooRoom)
		{
			SetSelectSingleBtn(m_bookButton2, p2: true);
		}
		else if (m_functionType == GameFunctionType.GameFunctionType_ShareBook)
		{
			SetSelectSingleBtn(m_bookButton3, p2: true);
		}
		else if (m_functionType == GameFunctionType.GameFunctionType_Atlas)
		{
			SetSelectSingleBtn(m_bookButton5, p2: true);
		}
	}

	private void SetSelectSingleBtn(Button p1, bool p2)
	{
		CommonUIStateController componentInChildren = p1.GetComponentInChildren<CommonUIStateController>();
		if ((bool)componentInChildren && componentInChildren.gameObject.activeSelf)
		{
			componentInChildren.SetToUIStateExtra(p2 ? "Selected" : "Normal");
		}
	}

	private void OnOpenFunc(GameFunctionType p1)
	{
		if (p1 != m_functionType && EventGoToFunc != null)
		{
			EventGoToFunc(p1);
		}
	}

	private void ShowDesUI()
	{
		CampDiaryShowRewardUITask.StartUITask();
	}

	private void OnPlayerLevelUp()
	{
		int p = 0;
		if (!m_playerContext.GamePlayer._0024UmD(out p))
		{
			ShowDesUI();
			return;
		}
		int p2 = m_playerContext.GamePlayer._0024wmD();
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(p2);
		m_showReward.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBase(configDataPlayerCampLevelInfo.Reward, out m_showReward);
		CampPlayerLevelUpNetTask campPlayerLevelUpNetTask = new CampPlayerLevelUpNetTask();
		campPlayerLevelUpNetTask.EventOnStop += (Task task) =>
		{
			CampPlayerLevelUpNetTask campPlayerLevelUpNetTask2 = task as CampPlayerLevelUpNetTask;
			if (campPlayerLevelUpNetTask2.Result == 0)
			{
				UpdateInfo();
				CampDiaryLevelUpUITask.StartUITask(m_showReward);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(campPlayerLevelUpNetTask2.Result);
			}
		};
		campPlayerLevelUpNetTask.Start();
	}
}
