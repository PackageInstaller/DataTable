using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultChallengeRefreshUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ButtonGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_changeBtn;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_cancelBtn;

	[AutoBind("./Detail/OldTeamGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightTeamGroup;

	[AutoBind("./Detail/NewTeamGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftTeamGroup;

	public Action actionOnChangeBtnClicked;

	public Action actionOnCancelBtnClicked;

	private BattleResultChallengeRefreshTeamUIController m_leftTeamCtrl;

	private BattleResultChallengeRefreshTeamUIController m_rightTeamCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_changeBtn.onClick.AddListener(OnChangeBtnClicked);
		m_cancelBtn.onClick.AddListener(OnCancelBtnClicked);
		m_leftTeamCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultChallengeRefreshTeamUIController>(m_leftTeamGroup);
		m_rightTeamCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultChallengeRefreshTeamUIController>(m_rightTeamGroup);
	}

	public void UpdateView(BattleResultDataCollection p1, int p2)
	{
		List<int> value = new List<int>();
		BossChallengeExLevelInfo bossChallengeLevelInfo = NewBossChallengeUtils.GetBossChallengeLevelInfo(p2);
		if (bossChallengeLevelInfo != null)
		{
			foreach (CharSimpleInfo usedCharSimpleInfo in bossChallengeLevelInfo.UsedCharSimpleInfos)
			{
				value.Add(usedCharSimpleInfo.CharId);
			}
			m_rightTeamCtrl.UpdateView(value, bossChallengeLevelInfo.RoundNum);
		}
		if (!Singleton<BattleManager>.HasInstance)
		{
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle != null)
		{
			BattleResultStatInfo battleResultStatInfo = mainBattle._0024iDd();
			if (battleResultStatInfo != null && battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(BattleStaticVar.hostUserId, out value))
			{
				m_leftTeamCtrl.UpdateView(value, BattleHelper._0024Tvb());
			}
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnChangeBtnClicked()
	{
		if (actionOnChangeBtnClicked != null)
		{
			actionOnChangeBtnClicked();
		}
	}

	private void OnCancelBtnClicked()
	{
		if (actionOnCancelBtnClicked != null)
		{
			actionOnCancelBtnClicked();
		}
	}
}
