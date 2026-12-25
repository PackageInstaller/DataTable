using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanMapUIController : UIControllerBase
{
	private const float AutoCloseCharListPanelTime = 5f;

	private int m_areaId;

	private ConfigDataYunShanAreaInfo m_areaConfig;

	private readonly GameObjectPool<YunShanMapCharItemUIController> m_charItemPool = new GameObjectPool<YunShanMapCharItemUIController>();

	private readonly GameObjectPool<YunShanMapQuestItemUIController> m_questItemPool = new GameObjectPool<YunShanMapQuestItemUIController>();

	private YunShanMapNewSkillUIController m_newSkillCtrl;

	private YunShanMapLevelUpUIController m_levelUpCtrl;

	private YunShanMapMemberChangeUIController m_memberChangeCtrl;

	private Coroutine m_runningExpUpCoroutine;

	private int m_currentShowLevel;

	private int m_currentShowExp;

	private float m_charListShowTimeAcc = -1f;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/LeftBottomGroup/Joystick", AutoBindAttribute.InitState.NotInit, false)]
	public SimpleJoystick m_joystick;

	[AutoBind("./Root/LeftBottomGroup/Joystick", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_joystickStatCtrl;

	[AutoBind("./Root/LeftTopGroup/RegionalProgress", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_progressButton;

	[AutoBind("./Root/LeftTopGroup/RegionalProgress", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_progressRoot;

	[AutoBind("./Root/LeftTopGroup/RegionalProgress/ChestButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardStateCtrl;

	[AutoBind("./Root/LeftTopGroup/RegionalProgress/ProgressBarImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressImage;

	[AutoBind("./Root/LeftTopGroup/RegionalProgress/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressText;

	[AutoBind("./Root/RightBottomGroup/TeamLevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_expProgressStateCtrl;

	[AutoBind("./Root/RightBottomGroup/TeamLevelGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_expProgressImage;

	[AutoBind("./Root/RightBottomGroup/TeamLevelGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Root/RightBottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_charListStateCtrl;

	[AutoBind("./Root/RightBottomGroup/PanelGroup/ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_hideCharListButton;

	[AutoBind("./Root/RightBottomGroup/TeamLevelGroup/ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_showCharListButton;

	[AutoBind("./Root/Component", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_componentRoot;

	[AutoBind("./Root/RightTopGroup/MissionGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_questItemTemplate;

	[AutoBind("./Root/RightBottomGroup/PanelGroup/LayoutGroup/HeroItem1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_charItemTemplate;

	private int EntryId
	{
		get
		{
			if (m_areaConfig == null)
			{
				return 0;
			}
			return m_areaConfig.EntryId;
		}
	}

	public event Action<int> EventOnClickCharacterItem;

	public event Action EventOnClickShowNextTips;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void HideAllMessageTips()
	{
		m_newSkillCtrl.SetActiveSafely(p2: false);
		m_levelUpCtrl.SetActiveSafely(p2: false);
		m_memberChangeCtrl.SetActiveSafely(p2: false);
	}

	public UIProcess CreateLevelUpProcess(int p1)
	{
		m_levelUpCtrl.SetActiveSafely(p2: true);
		m_levelUpCtrl.UpdateView(p1);
		return CreateTipsShowProcess(m_levelUpCtrl.m_panelStateCtrl, 1f);
	}

	public UIProcess CreateNewSkillProcess(int p1, int p2, bool p3)
	{
		m_newSkillCtrl.SetActiveSafely(p2: true);
		m_newSkillCtrl.UpdateView(p1, p2, p3);
		return CreateTipsShowProcess(m_newSkillCtrl.m_panelStateCtrl, 1f);
	}

	public UIProcess CreateTeamChangeProcess(int p1, bool p2)
	{
		m_memberChangeCtrl.SetActiveSafely(p2: true);
		m_memberChangeCtrl.UpdateView(p1, p2);
		return CreateTipsShowProcess(m_memberChangeCtrl.m_panelStateCtrl, 1f);
	}

	private UIProcess CreateTipsShowProcess(CommonUIStateController p1, float p2)
	{
		CustomUIProcess customUIProcess = new CustomUIProcess(null, UIProcess.ProcessExecMode.Serial);
		customUIProcess.AddChild(new CommonUIStateEffectProcess(new UIPlayingEffectInfo(p1, "Show"), UIProcess.ProcessExecMode.Serial));
		customUIProcess.AddChild(new CustomUIProcess((Action<bool> action) =>
		{
			Singleton<TimerManager>.Instance.Start(p2, () =>
			{
				action(obj: true);
			});
		}, UIProcess.ProcessExecMode.Serial));
		return customUIProcess;
	}

	public UIProcess CreateExpUpProcess(int p1, int p2)
	{
		CustomUIProcess customUIProcess = new CustomUIProcess(null, UIProcess.ProcessExecMode.Parallel);
		customUIProcess.AddChild(new CommonUIStateEffectProcess(new UIPlayingEffectInfo(m_charListStateCtrl, "Show"), UIProcess.ProcessExecMode.Parallel));
		customUIProcess.AddChild(new CustomUIProcess((Action<bool> action) =>
		{
			Singleton<TimerManager>.Instance.Start(0.1f, () =>
			{
				OnClickShowNext(null);
				if (m_runningExpUpCoroutine != null)
				{
					StopCoroutine(m_runningExpUpCoroutine);
				}
				m_runningExpUpCoroutine = StartCoroutine(ExpUpProcessCoroutine(p1, p2));
				action(obj: true);
			});
		}, UIProcess.ProcessExecMode.Parallel));
		return customUIProcess;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_joystick.Initialize();
		m_joystick.EventOnDragBegin += OnJoystickDragBegin;
		m_joystick.EventOnDragEnd += OnJoystickDragEnd;
		m_questItemPool.Setup(m_questItemTemplate, m_questItemTemplate.transform.parent.gameObject);
		m_charItemPool.Setup(m_charItemTemplate, m_charItemTemplate.transform.parent.gameObject);
		m_hideCharListButton.AddClickListener(OnClickHideCharList);
		m_showCharListButton.AddClickListener(OnClickShowCharList);
		m_newSkillCtrl = YunShanMapNewSkillUIController.Create(m_componentRoot);
		m_levelUpCtrl = YunShanMapLevelUpUIController.Create(m_componentRoot);
		m_memberChangeCtrl = YunShanMapMemberChangeUIController.Create(m_componentRoot);
		m_newSkillCtrl.SetButtonClickListener("m_closeButton", OnClickShowNext);
		m_levelUpCtrl.SetButtonClickListener("m_closeButton", OnClickShowNext);
		m_memberChangeCtrl.SetButtonClickListener("m_closeButton", OnClickShowNext);
		HideAllMessageTips();
	}

	public void InitState()
	{
		ResetJoystickState();
		m_charListStateCtrl.SetToUIStateExtra("Show", p2: true);
	}

	public void ResetJoystickState()
	{
		ResetCharListAutoCloseTime();
		m_joystickStatCtrl.SetToUIStateExtra("Inactivate", p2: true);
		m_joystick.ResetPosition();
	}

	public void UpdateView(int p1)
	{
		m_areaId = p1;
		m_areaConfig = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_areaId);
		UpdateAreaProgress();
		UpdateQuestList();
		UpdateLevelAndExp();
		UpdateCharList();
	}

	public void SetLevelAndExp(int p1, int p2)
	{
		m_levelText.text = p1.ToString();
		ConfigDataYunShanLevelInfo configDataYunShanLevelInfo = ConfigDataLoader.Instance.GetConfigDataYunShanLevelInfo(p1);
		if (configDataYunShanLevelInfo != null && configDataYunShanLevelInfo.Exp > 0 && p2 < configDataYunShanLevelInfo.Exp)
		{
			m_expProgressImage.fillAmount = (float)p2 / (float)configDataYunShanLevelInfo.Exp;
		}
		else
		{
			m_expProgressImage.fillAmount = 1f;
		}
		m_currentShowLevel = p1;
		m_currentShowExp = p2;
	}

	public void Tick(bool p1)
	{
		if (!p1)
		{
			return;
		}
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			if (!m_charListStateCtrl.CheckCurrentUIState("Show"))
			{
				m_charListStateCtrl.SetToUIStateExtra("Show");
				ResetCharListAutoCloseTime();
			}
		}
		else if (!m_charListStateCtrl.CheckCurrentUIState("Close"))
		{
			if (m_charListShowTimeAcc < 0f)
			{
				ResetCharListAutoCloseTime();
			}
			m_charListShowTimeAcc -= Time.deltaTime;
			if (m_charListShowTimeAcc < 0f)
			{
				m_charListStateCtrl.SetToUIStateExtra("Close");
			}
		}
	}

	public void OnEventFinishedEnd()
	{
		if (!m_charListStateCtrl.CheckCurrentUIState("Show"))
		{
			m_charListStateCtrl.SetToUIStateExtra("Show");
		}
		ResetCharListAutoCloseTime();
	}

	private void UpdateAreaProgress()
	{
		if (YunShanBigMapUIUtil.IsAreaAllMainEventPass(m_areaId) && YunShanUIUtility.CheckAreaProgress(m_areaId, out var p, out var p2))
		{
			m_progressRoot.SetActiveSafely(p2: true);
			m_progressImage.fillAmount = (float)p / (float)p2;
			m_progressText.text = p + "/" + p2;
			bool flag = GameStaticVar.gamePlayer._0024ZGe(m_areaId, out var p3);
			CommonUIStateController rewardStateCtrl = m_rewardStateCtrl;
			string p4;
			if (flag)
			{
				p4 = "CanGet";
			}
			else
			{
				p4 = ((p3 == 12896) ? "Got" : "Normal");
			}
			rewardStateCtrl.SetToUIStateExtra(p4);
		}
		else
		{
			m_progressRoot.SetActiveSafely(p2: false);
		}
	}

	private void UpdateQuestList()
	{
		m_questItemPool.Deactive();
		foreach (ConfigDataYunShanQuestInfo item in YunShanUIUtility.GetAllQuestByAreaId(m_areaId))
		{
			bool flag = true;
			foreach (int showEvent in item.ShowEventList)
			{
				if (!YunShanUIUtility.CheckEventFinished(EntryId, showEvent))
				{
					flag = false;
					break;
				}
			}
			if (!flag || (item.DisapperGuardId != 0 && YunShanUIUtility.CheckGuardIsUnlock(EntryId, item.DisapperGuardId)))
			{
				continue;
			}
			int num = 0;
			foreach (int disapperEvent in item.DisapperEventList)
			{
				if (YunShanUIUtility.CheckEventFinished(EntryId, disapperEvent))
				{
					num++;
				}
			}
			if (num != item.DisapperEventList.Count)
			{
				m_questItemPool.Allocate().UpdateView(item, num);
			}
		}
	}

	private void UpdateCharList()
	{
		bool p = YunShanUIUtility.IsGuardUnlock(EntryId, p2: false);
		bool p2 = YunShanUIUtility.HasFreeEscort(EntryId);
		m_charItemPool.Deactive();
		foreach (YunShanActorInfo item in GameStaticVar.gamePlayer._0024ofD(EntryId))
		{
			YunShanMapCharItemUIController yunShanMapCharItemUIController = m_charItemPool.Allocate(out var p3);
			if (p3)
			{
				yunShanMapCharItemUIController.SetButtonClickListener("m_button", OnClickCharacterItem);
			}
			yunShanMapCharItemUIController.UpdateView(item, p, p2);
		}
	}

	private void UpdateLevelAndExp()
	{
		if (m_runningExpUpCoroutine != null)
		{
			StopCoroutine(m_runningExpUpCoroutine);
			m_runningExpUpCoroutine = null;
		}
		m_expProgressStateCtrl.SetToUIStateExtra("Normal");
		YunShanClientData yunShanClientData = GameStaticVar.gamePlayer._0024tfD(EntryId);
		SetLevelAndExp(yunShanClientData.TeamLevel, yunShanClientData.TeamExp);
	}

	private IEnumerator ExpUpProcessCoroutine(int p1, int p2)
	{
		int currentShowLevel = m_currentShowLevel;
		int startExp = m_currentShowExp;
		ConfigDataYunShanLevelInfo startLevelInfo = ConfigDataLoader.Instance.GetConfigDataYunShanLevelInfo(currentShowLevel);
		int totalChangeExp = ((m_currentShowLevel < p1) ? (startLevelInfo.Exp - startExp + p2) : (p2 - startExp));
		if (totalChangeExp > 0)
		{
			float duration = 1f;
			float startTime = Time.realtimeSinceStartup;
			WaitForEndOfFrame waitFrame = new WaitForEndOfFrame();
			m_expProgressStateCtrl.SetToUIStateExtra("HighLight");
			yield return waitFrame;
			float progress = 0f;
			while (progress < 1f)
			{
				progress = (Time.realtimeSinceStartup - startTime) / duration;
				int num = (int)((float)totalChangeExp * progress);
				int p3 = m_currentShowLevel;
				int num2 = startExp + ((num > totalChangeExp) ? totalChangeExp : num);
				if (num2 > startLevelInfo.Exp)
				{
					p3 = p1;
					num2 -= startLevelInfo.Exp;
				}
				SetLevelAndExp(p3, num2);
				yield return waitFrame;
			}
		}
		m_expProgressStateCtrl.SetToUIStateExtra("Normal", p2: false, p3: false);
		SetLevelAndExp(p1, p2);
	}

	private void ResetCharListAutoCloseTime()
	{
		m_charListShowTimeAcc = 5f;
	}

	private void OnClickHideCharList()
	{
		m_charListStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
	}

	private void OnClickShowCharList()
	{
		m_charListStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		ResetCharListAutoCloseTime();
	}

	private void OnClickCharacterItem(UIControllerBase p1)
	{
		YunShanMapCharItemUIController yunShanMapCharItemUIController = p1 as YunShanMapCharItemUIController;
		if (yunShanMapCharItemUIController != null && EventOnClickCharacterItem != null)
		{
			EventOnClickCharacterItem(yunShanMapCharItemUIController.ActorInfo.CharId);
		}
	}

	private void OnClickShowNext(UIControllerBase p1)
	{
		CommonUIStateController commonUIStateController = null;
		if (p1 is YunShanMapNewSkillUIController)
		{
			commonUIStateController = m_newSkillCtrl.m_panelStateCtrl;
		}
		else if (p1 is YunShanMapLevelUpUIController)
		{
			commonUIStateController = m_levelUpCtrl.m_panelStateCtrl;
		}
		else if (p1 is YunShanMapMemberChangeUIController)
		{
			commonUIStateController = m_memberChangeCtrl.m_panelStateCtrl;
		}
		if (commonUIStateController == null || commonUIStateController.CheckCurrentUIState("Close"))
		{
			if (EventOnClickShowNextTips != null)
			{
				EventOnClickShowNextTips();
			}
			return;
		}
		commonUIStateController.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (EventOnClickShowNextTips != null)
			{
				EventOnClickShowNextTips();
			}
		});
	}

	private void OnJoystickDragBegin()
	{
		m_joystickStatCtrl.SetToUIStateExtra("Activate", p2: false, p3: false);
	}

	private void OnJoystickDragEnd()
	{
		m_joystickStatCtrl.SetToUIStateExtra("Inactivate", p2: false, p3: false);
	}
}
