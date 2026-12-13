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
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_canClick = true;
		});
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
				End();
			});
		}
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		PeakArenaDrawPlayerInfo peakArenaDrawPlayerInfo = null;
		PeakArenaDrawPlayerInfo peakArenaDrawPlayerInfo2 = null;
		if (_1.statInfo != null && _1.record != null)
		{
			List<PeakArenaDrawPlayerInfo> list = new List<PeakArenaDrawPlayerInfo>();
			PeakArenaDrawPlayerInfo hostPlayerInfo = null;
			foreach (PlayerTeamBattleFormationInfo playerFormation in _1.record.m_playerFormationList)
			{
				int num = _1.statInfo._0024nEb(playerFormation.m_playerCtxKey);
				PeakArenaDrawPlayerInfo peakArenaDrawPlayerInfo3 = new PeakArenaDrawPlayerInfo();
				list.Add(peakArenaDrawPlayerInfo3);
				peakArenaDrawPlayerInfo3.Set(playerFormation.m_playerInfo, _1.record, num);
				if (playerFormation.m_playerCtxKey == BattleStaticVar.hostUserId)
				{
					hostPlayerInfo = peakArenaDrawPlayerInfo3;
				}
			}
			if (hostPlayerInfo != null)
			{
				peakArenaDrawPlayerInfo = hostPlayerInfo;
				peakArenaDrawPlayerInfo2 = list.Find((PeakArenaDrawPlayerInfo peakArenaDrawPlayerInfo4) => peakArenaDrawPlayerInfo4 != hostPlayerInfo);
			}
			else
			{
				peakArenaDrawPlayerInfo = list.GetValueSafely(0);
				peakArenaDrawPlayerInfo2 = list.GetValueSafely(1);
			}
		}
		m_leftPlayerCtrl.UpdateView(peakArenaDrawPlayerInfo, m_leftDamageNumText, m_leftDamageNumState);
		m_rightPlayerCtrl.UpdateView(peakArenaDrawPlayerInfo2, m_rightDamageNumText, m_rightDamageNumState);
	}

	public void Play()
	{
		m_leftPlayerCtrl.Play();
		m_rightPlayerCtrl.Play();
	}
}
