using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultPeakArenaDrawUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ReplayResult/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Detail/ReplayResult/LeftPlayer", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftPlayerObj;

	[AutoBind("./Detail/ReplayResult/RightPlayer", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightPlayerObj;

	[AutoBind("./Detail/ReplayResult/HarmGroup/HarmNum/Text", AutoBindAttribute.InitState.NotInit, false)]
	private LerpNumText m_leftDamageNumText;

	[AutoBind("./Detail/ReplayResult/HarmGroup/HarmNum2/Text", AutoBindAttribute.InitState.NotInit, false)]
	private LerpNumText m_rightDamageNumText;

	[AutoBind("./Detail/ReplayResult/HarmGroup/HarmNum", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_leftDamageNumState;

	[AutoBind("./Detail/ReplayResult/HarmGroup/HarmNum2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rightDamageNumState;

	private BattleResultPeakArenaDrawPlayerUIController m_leftPlayerCtrl;

	private BattleResultPeakArenaDrawPlayerUIController m_rightPlayerCtrl;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_leftPlayerCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaDrawPlayerUIController>(m_leftPlayerObj);
		m_rightPlayerCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaDrawPlayerUIController>(m_rightPlayerObj);
	}

	protected override void OnStartProcess()
	{
		Play();
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			m_canClick = true;
		});
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				End();
			});
		}
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		PeakArenaDrawPlayerInfo p2 = null;
		PeakArenaDrawPlayerInfo p3 = null;
		if (p1.statInfo != null && p1.record != null)
		{
			List<PeakArenaDrawPlayerInfo> list = new List<PeakArenaDrawPlayerInfo>();
			PeakArenaDrawPlayerInfo hostPlayerInfo = null;
			foreach (PlayerTeamBattleFormationInfo playerFormation in p1.record.m_playerFormationList)
			{
				int p4 = p1.statInfo._0024tfb(playerFormation.m_playerCtxKey);
				PeakArenaDrawPlayerInfo peakArenaDrawPlayerInfo = new PeakArenaDrawPlayerInfo();
				list.Add(peakArenaDrawPlayerInfo);
				peakArenaDrawPlayerInfo.Set(playerFormation.m_playerInfo, p1.record, p4);
				if (playerFormation.m_playerCtxKey == BattleStaticVar.hostUserId)
				{
					hostPlayerInfo = peakArenaDrawPlayerInfo;
				}
			}
			if (hostPlayerInfo != null)
			{
				p2 = hostPlayerInfo;
				p3 = list.Find((PeakArenaDrawPlayerInfo peakArenaDrawPlayerInfo2) => peakArenaDrawPlayerInfo2 != hostPlayerInfo);
			}
			else
			{
				p2 = list.GetValueSafely(0);
				p3 = list.GetValueSafely(1);
			}
		}
		m_leftPlayerCtrl.UpdateView(p2, m_leftDamageNumText, m_leftDamageNumState);
		m_rightPlayerCtrl.UpdateView(p3, m_rightDamageNumText, m_rightDamageNumState);
	}

	public void Play()
	{
		m_leftPlayerCtrl.Play();
		m_rightPlayerCtrl.Play();
	}
}
