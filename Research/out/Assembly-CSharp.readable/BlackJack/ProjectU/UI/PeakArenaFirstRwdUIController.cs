using System;
using System.Collections.Generic;
using System.Linq;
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

public class PeakArenaFirstRwdUIController : UIControllerBase
{
	private List<PeakArenaPRFirstRewardItem> m_RwdItemList = new List<PeakArenaPRFirstRewardItem>(32);

	private PeakArenaKORwdUIController m_KORwdCtrl;

	private bool m_bGradeState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCloseBk;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./InfoScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_PRRwdItemListRoot;

	[AutoBind("./Detail/PanelGroup/GradePanel", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGrade;

	[AutoBind("./Detail/PanelGroup/KnockOutPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnKo;

	[AutoBind("./Detail/ChangeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_toggleState;

	[AutoBind("./Detail/SkinButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSkinPreview;

	[AutoBind("./Detail/SkinButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgSkinIcon;

	public event Action EventOnReturn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnCloseBk.AddClickListener(OnClose);
		m_btnClose.AddClickListener(OnClose);
		m_btnGrade.AddClickListener(ToGrade);
		m_btnKo.AddClickListener(ToKo);
		m_KORwdCtrl = GameObjectUtility.AddControllerToGameObject<PeakArenaKORwdUIController>(gameObject);
	}

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateCloseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ClearItem()
	{
		for (int i = 0; i < m_RwdItemList.Count; i++)
		{
			m_RwdItemList.get_Item(i).ClearItem();
		}
	}

	public void UpdateContent()
	{
		_ = GameManager.Instance.PlayerContext;
		if (m_RwdItemList.Count == 0)
		{
			for (int i = 0; i < m_PRRwdItemListRoot.transform.childCount; i++)
			{
				GameObject p = m_PRRwdItemListRoot.transform.GetChild(i).gameObject;
				m_RwdItemList.Add(GameObjectUtility.AddControllerToGameObject<PeakArenaPRFirstRewardItem>(p));
			}
			List<KeyValuePair<int, ConfigDataPeakArenaDanInfo>> list = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaDanInfo().ToList();
			list.Sort((KeyValuePair<int, ConfigDataPeakArenaDanInfo> keyValuePair, KeyValuePair<int, ConfigDataPeakArenaDanInfo> keyValuePair2) => keyValuePair.Key - keyValuePair2.Key);
			int num = 0;
			foreach (KeyValuePair<int, ConfigDataPeakArenaDanInfo> item in list)
			{
				if (num >= m_RwdItemList.Count)
				{
					break;
				}
				if (item.Value.DisplayDan == item.Key)
				{
					PeakArenaPRFirstRewardItem peakArenaPRFirstRewardItem = m_RwdItemList.get_Item(num++);
					peakArenaPRFirstRewardItem.Create(item.Value);
					peakArenaPRFirstRewardItem.onRegGet = OnGetRwd;
				}
			}
		}
		for (int num2 = 0; num2 < m_RwdItemList.Count; num2++)
		{
			UpdateItemState(m_RwdItemList.get_Item(num2));
		}
		m_btnSkinPreview.gameObject.SetActiveSafely(p2: false);
	}

	public void UpdateItemState(PeakArenaPRFirstRewardItem p1)
	{
		p1.gameObject.SetActiveSafely(p2: true);
		if (p1.m_cfg != null)
		{
			p1.CreateItem();
			ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			PeakArenaPlayerInfo peakArenaPlayerInfo = obj.GamePlayer._0024CGD();
			PeakArenaSeasonInfo peakArenaSeasonInfo = obj.GamePlayer._0024dGD();
			bool flag = peakArenaSeasonInfo?.ReachGradeRewardAcquired.Contains(-p1.m_cfg.ID) ?? false;
			bool flag2 = false;
			bool normal = false;
			if (peakArenaPlayerInfo != null && p1.m_cfg != null)
			{
				normal = peakArenaPlayerInfo.Grade == p1.m_cfg.ID;
				flag2 = !flag && peakArenaSeasonInfo.ReachGradeRewardAcquired.Contains(p1.m_cfg.ID) && p1.m_cfg.FirstDanRewardDropId > 0;
			}
			if (flag)
			{
				p1.SetItemGetted();
			}
			else if (flag2)
			{
				p1.SetItemCanGet();
			}
			else
			{
				p1.SetItemNormal();
			}
			p1.SetNormal(normal);
		}
	}

	public void OnGetRwd(PeakArenaPRFirstRewardItem p1)
	{
		if (!m_bGradeState || !PeakArenaUtils.CanGetDanRwd())
		{
			return;
		}
		if (p1.CanGet)
		{
			PeakPVPGetDanReachRwdNetTask peakPVPGetDanReachRwdNetTask = new PeakPVPGetDanReachRwdNetTask(p1.m_cfg.ID);
			peakPVPGetDanReachRwdNetTask.EventOnStop += (Task task) =>
			{
				if (task is PeakPVPGetDanReachRwdNetTask { IsNetworkError: false } peakPVPGetDanReachRwdNetTask2)
				{
					if (peakPVPGetDanReachRwdNetTask2.Result != 0)
					{
						TipWindowUITask.ShowTipWindow(peakPVPGetDanReachRwdNetTask2.Result, TipWindowUITask.TipType.Normal);
						UpdateItemState(p1);
					}
					else if (peakPVPGetDanReachRwdNetTask2.m_rwdItems != null && peakPVPGetDanReachRwdNetTask2.m_rwdItems.Count > 0)
					{
						ShowRewardUITask.StartUITask(peakPVPGetDanReachRwdNetTask2.m_rwdItems);
						UpdateItemState(p1);
					}
				}
				else
				{
					Debug.LogError("PeakPVPGetDanReachRwdNetTask is null or error !");
				}
			};
			peakPVPGetDanReachRwdNetTask.Start();
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		PeakArenaSeasonInfo peakArenaSeasonInfo = projectUPlayerContext.GamePlayer._0024dGD();
		if (peakArenaSeasonInfo == null)
		{
			Debug.LogWarning("NoSeasonInfo");
			return;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = projectUPlayerContext.GamePlayer._0024CGD();
		if (peakArenaPlayerInfo == null)
		{
			Debug.LogWarning("NoPlayerSeasonInfo");
		}
		else if ((peakArenaSeasonInfo == null || !peakArenaSeasonInfo.ReachGradeRewardAcquired.Contains(-p1.m_cfg.ID)) && peakArenaPlayerInfo.Grade >= p1.m_cfg.ID && p1.m_cfg.FirstDanRewardDropId > 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaFirstRwdWarning1);
		}
	}

	public void OnClose()
	{
		EventOnReturn();
	}

	public void ToGrade()
	{
		m_toggleState.SetToUIStateExtra("Grade");
		m_KORwdCtrl.ClearItem();
		UpdateContent();
		m_bGradeState = true;
	}

	public void ToKo()
	{
		m_toggleState.SetToUIStateExtra("KnoukOut");
		ClearItem();
		m_KORwdCtrl.UpdateContent();
		m_bGradeState = false;
	}
}
