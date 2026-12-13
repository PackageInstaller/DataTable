using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouChallengeRewardUIController : UIControllerBase
{
	public Action ActionOnClose;

	private GameObjectPool<XiYouChallengeRewardItemUIController> m_rewardItemPool = new GameObjectPool<XiYouChallengeRewardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainCtrl;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItemPool.Setup(m_rewardItemProto, m_rewardItemRoot);
		m_rewardItemProto.SetActive(value: false);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
	}

	public void ShowRewardPreview(XiyouBossBattleInfo _1)
	{
		m_rewardItemPool.Deactive();
		foreach (DamageRewardInfo damageReward in _1.BossConf.DamageRewards)
		{
			m_rewardItemPool.Allocate().FillInfo(damageReward, damageReward.Damage <= _1.DamageMax);
		}
		m_mainCtrl.SetToUIStateExtra("Show");
	}

	public void CloseUI()
	{
		m_mainCtrl.SetToUIStateExtra("Close");
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnClose != null)
		{
			ActionOnClose();
		}
	}
}
