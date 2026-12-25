using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CampShrineUIController : UIControllerBase
{
	private ShrineState m_curShowState = ShrineState.None;

	private ConfigDataShrineWords m_cfgShrineWords;

	private List<BagItem> m_rwdshowitem = new List<BagItem>();

	private int m_accCount;

	private bool m_lockUI;

	private List<GameObject> m_rwdItemObjs = new List<GameObject>();

	public Action OnClose;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Root/Dialogue/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_TitleTxt;

	[AutoBind("./Root/OptionGroup/Option1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_StartOptionBtn1;

	[AutoBind("./Root/OptionGroup/Option1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_StartOptionTxt1;

	[AutoBind("./Root/OptionGroup/Option2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_StartOptionBtn2;

	[AutoBind("./Root/OptionGroup/Option2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_StartOptionTxt2;

	[AutoBind("./Root/TipsGroup/GameObject/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_RemainTimeTxt;

	[AutoBind("./Root/TipsGroup/GameObject/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_accTimeTxt;

	[AutoBind("./Root/SrineRoot", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_ShrineModelRoot;

	[AutoBind("./Root/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeShrineBtn;

	[AutoBind("./Root/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeCampBtn;

	public ShrineState CurrentShrineState => CampCharacterShrine.GetCurState();

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public UIProcess CreateUIProcess(bool p1)
	{
		if (m_lockUI && !p1)
		{
			return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
			{
				gameObject.SetActive(value: false);
				action(obj: true);
			});
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_StartOptionBtn1.OnClick.AddListener(Option1);
		m_StartOptionBtn2.OnClick.AddListener(Option2);
	}

	public override void Clear()
	{
		base.Clear();
		StopAllCoroutines();
	}

	private void Option1()
	{
		if (!m_lockUI)
		{
			switch (m_curShowState)
			{
			case ShrineState.Demand:
				ReqSend();
				break;
			case ShrineState.Work:
				CloseUI();
				break;
			case ShrineState.DailyReward:
			case ShrineState.AccumulateReward:
				PickReward();
				break;
			default:
				CloseUI();
				break;
			}
		}
	}

	private void Option2()
	{
		if (!m_lockUI)
		{
			CloseUI();
		}
	}

	private void ReqSend()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int p = 0;
		if (!playerContext.GamePlayer._0024OZD(out p))
		{
			CommonUtility.ShowErrorCodeStringInfo(p);
		}
		else
		{
			new CampShrineSendTributeNetTask().Start();
		}
	}

	private void PickReward()
	{
		HideUI();
		new CampShrineSendGetRwdNetTask().Start();
	}

	private void CloseUI()
	{
		HideUI();
		if (OnClose != null)
		{
			OnClose();
		}
	}

	public void OnRecReqAck()
	{
		if (CampCharacterShrine.s_Instance != null)
		{
			CampCharacterShrine.s_Instance.OnReadyDemandAck(1);
		}
		StartCoroutine(ShowRecReqCoroutine());
	}

	private IEnumerator ShowRecReqCoroutine()
	{
		HideUI();
		yield return new WaitForSeconds(0.5f);
		float seconds = 0f;
		if (CampCharacterShrine.s_Instance != null)
		{
			seconds = CampCharacterShrine.s_Instance.OnReadyDemandAck(2);
		}
		yield return new WaitForSeconds(seconds);
		if (CampCharacterShrine.s_Instance != null)
		{
			CampCharacterShrine.s_Instance.OnReadyDemandAckEnd();
		}
		CloseUI();
	}

	public void Show()
	{
		ShrineState currentShrineState = CurrentShrineState;
		m_lockUI = false;
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int p = CurrentRwdCount();
		ConfigDataShrineReward configDataShrineReward = ConfigDataLoader.Instance.GetConfigDataShrineReward(p);
		m_cfgShrineWords = null;
		if (configDataShrineReward != null && configDataShrineReward.Words.Count > 0)
		{
			int p2 = configDataShrineReward.Words.get_Item(Time.frameCount % configDataShrineReward.Words.Count);
			m_cfgShrineWords = ConfigDataLoader.Instance.GetConfigDataShrineWords(p2);
		}
		switch (currentShrineState)
		{
		case ShrineState.Demand:
			ShowReqState();
			break;
		case ShrineState.Work:
			ShowReqConfirmState();
			break;
		case ShrineState.DailyReward:
			ShowGetRewardState();
			break;
		case ShrineState.AccumulateReward:
			ShowAccRewardState();
			break;
		default:
			ShowNoneState();
			break;
		}
		m_curShowState = currentShrineState;
		m_RemainTimeTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ShrineRemainTimes), playerContext.GamePlayer._0024xBD());
		int num = playerContext.GamePlayer._0024oZD();
		Dictionary<int, ConfigDataShrineAccumulateReward> allConfigDataShrineAccumulateReward = ConfigDataLoader.Instance.GetAllConfigDataShrineAccumulateReward();
		int num2 = -1;
		int num3 = 0;
		foreach (KeyValuePair<int, ConfigDataShrineAccumulateReward> item in allConfigDataShrineAccumulateReward)
		{
			if (currentShrineState == ShrineState.Demand)
			{
				if (item.Value.Count > num)
				{
					num2 = item.Value.Count;
					break;
				}
			}
			else if (item.Value.Count >= num)
			{
				num2 = item.Value.Count;
				break;
			}
			num3 = item.Value.Count;
		}
		if (num2 > 0)
		{
			m_accTimeTxt.SetActiveSafely(p2: true);
			m_accTimeTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ShrineAccTimes), num2 - num3, num - num3, num2 - num3);
		}
		else
		{
			m_accTimeTxt.SetActiveSafely(p2: false);
		}
	}

	public void ShowReqState()
	{
		if (CampCharacterShrine.s_Instance != null)
		{
			CampCharacterShrine.s_Instance.OnReadyDemand();
		}
		if (m_cfgShrineWords != null)
		{
			ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
			string text = ConfigDataUtils._0024Shb(m_cfgShrineWords.StartTitleWordStrKey);
			text = text.Replace("#username#", playerContext.GamePlayer._0024vjD());
			string text2 = ConfigDataUtils._0024Shb(m_cfgShrineWords.StartOption1WordStrKey);
			string text3 = ConfigDataUtils._0024Shb(m_cfgShrineWords.StartOption2WordStrKey);
			m_TitleTxt.text = text;
			m_StartOptionTxt1.text = text2;
			m_StartOptionTxt2.text = text3;
		}
		m_StartOptionBtn1.SetActiveSafely(p2: true);
		m_StartOptionBtn2.SetActiveSafely(p2: true);
	}

	public int CurrentRwdCount()
	{
		int num = PlayerContext.GamePlayer._0024WBD();
		if (CurrentShrineState == ShrineState.Demand)
		{
			num++;
		}
		return num;
	}

	public void ShowReqConfirmState()
	{
		if (m_cfgShrineWords != null)
		{
			string text = ConfigDataUtils._0024Shb(m_cfgShrineWords.StartEndTitleWordWordStrKey);
			ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
			int num = playerContext.GamePlayer._0024wBD() - playerContext.GamePlayer._0024NZD();
			text = text.Replace("#onlinetime#", UIUtility.TimeSpanToStringDay2(TimeSpan.FromSeconds(num / 1000)));
			text = text.Replace("#username#", playerContext.GamePlayer._0024vjD());
			string text2 = ConfigDataUtils._0024Shb(m_cfgShrineWords.StartEndConfirmWordWordStrKey);
			m_TitleTxt.text = text;
			m_StartOptionTxt1.text = text2;
		}
		m_StartOptionBtn1.SetActiveSafely(p2: true);
		m_StartOptionBtn2.SetActiveSafely(p2: false);
	}

	public void ShowGetRewardState()
	{
		if (m_cfgShrineWords != null)
		{
			string text = ConfigDataUtils._0024Shb(m_cfgShrineWords.GetRewardTitleWordWordStrKey);
			m_TitleTxt.text = text;
		}
		m_StartOptionTxt1.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Confirm);
		m_StartOptionBtn1.SetActiveSafely(p2: true);
		m_StartOptionBtn2.SetActiveSafely(p2: false);
	}

	private IEnumerator ShowBonusCoroutine(bool p1, float p2)
	{
		yield return new WaitForSeconds(p2);
		if (CampCharacterShrine.s_Instance != null)
		{
			CampCharacterShrine.s_Instance.OnGetRwdShowEnd(p1);
		}
		yield return new WaitForSeconds(0.5f);
		yield return new WaitForEndOfFrame();
		if (m_rwdshowitem.Count > 0)
		{
			if (p1)
			{
				CampRewardUITask.StartTask("Show", m_rwdshowitem, () =>
				{
					OnGetRwdEnd(p1);
				});
			}
			else
			{
				ShowRewardUITask.StartUITask(m_rwdshowitem, p2: false, () =>
				{
					OnGetRwdEnd(p1);
				});
			}
		}
		else
		{
			OnGetRwdEnd(p1);
		}
	}

	private void UpdateState()
	{
		if (CurrentShrineState != m_curShowState && !m_lockUI)
		{
			Show();
		}
	}

	public void HideUI()
	{
		m_lockUI = true;
		m_uiState.SetToUIStateExtra("Close", p2: true);
	}

	public void ShowUI()
	{
		Show();
		m_uiState.SetToUIStateExtra("Show");
	}

	private void Update()
	{
		UpdateState();
	}

	private void OnGetRwdEnd(bool p1)
	{
		if (CampCharacterShrine.s_Instance != null)
		{
			CampCharacterShrine.s_Instance.OnGetRwdEnd(p1);
		}
		StartCoroutine(ShowStateCoroutine());
	}

	private IEnumerator ShowStateCoroutine()
	{
		yield return new WaitForSeconds(1f);
		if (CurrentShrineState == ShrineState.None || CurrentShrineState == ShrineState.Concealment)
		{
			CloseUI();
		}
		else
		{
			ShowUI();
		}
	}

	public void OnPickRwdAck(List<BagItem> p1, List<BagItem> p2)
	{
		float p3 = 0f;
		if (CampCharacterShrine.s_Instance != null)
		{
			p3 = CampCharacterShrine.s_Instance.OnGetRwd(p2.Count > 0);
		}
		m_rwdshowitem.Clear();
		for (int i = 0; i < p1.Count; i++)
		{
			m_rwdshowitem.Add(UIUtility.ConvertBagItemToRewardItem(p1.get_Item(i), RewardItemWithTagUIController.ERewardState.None));
		}
		for (int j = 0; j < p2.Count; j++)
		{
			m_rwdshowitem.Add(UIUtility.ConvertBagItemToRewardItem(p2.get_Item(j), RewardItemWithTagUIController.ERewardState.Plus));
		}
		HideUI();
		StartCoroutine(ShowBonusCoroutine(p2.Count > 0, p3));
	}

	public void OnPickAccRwdAck(List<BagItem> p1)
	{
		ShowRewardUITask.StartUITask(p1);
		if (CurrentShrineState == ShrineState.None || CurrentShrineState == ShrineState.Concealment)
		{
			CloseUI();
		}
		else
		{
			ShowUI();
		}
	}

	public void ShowAccRewardState()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		m_accCount = playerContext.GamePlayer._0024oZD();
		ConfigDataShrineAccumulateReward configDataShrineAccumulateReward = ConfigDataLoader.Instance.GetAllConfigDataShrineAccumulateReward().Values.FirstOrDefault((ConfigDataShrineAccumulateReward p1) => p1.Count == m_accCount);
		if (configDataShrineAccumulateReward != null)
		{
			m_TitleTxt.text = ConfigDataUtils._0024Shb(configDataShrineAccumulateReward.WordsStrKey);
		}
		m_StartOptionTxt1.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Confirm);
		m_StartOptionBtn1.SetActiveSafely(p2: true);
		m_StartOptionBtn2.SetActiveSafely(p2: false);
	}

	private void ShowNoneState()
	{
		m_TitleTxt.text = StringTableId.StringTableId_ShrineFullInfo0.GetString();
		m_StartOptionTxt1.text = StringTableId.StringTableId_ShrineFullInfo1.GetString();
		m_StartOptionBtn1.SetActiveSafely(p2: true);
		m_StartOptionBtn2.SetActiveSafely(p2: false);
	}

	public void DisplayAccReward(List<BagItem> p1)
	{
		ShowRewardUITask.StartUITask(p1);
	}
}
