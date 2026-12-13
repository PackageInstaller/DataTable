using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WangZhiYuanRewardBoxCtrl : UIControllerBase
{
	public enum RewardState
	{
		Normal,
		CanGet,
		Got
	}

	public Action ActionOnRewardClick;

	private AbyssReappearDamageReward m_reward;

	private readonly string[] m_states = new string[3] { "Normal", "CanGet", "Unavaliable" };

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./GetItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardState;

	[AutoBind("./PercentGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_evaluateValueText;

	[AutoBind("./Redmark", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redPoint;

	[AutoBind("./GetItem/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardIcon;

	[AutoBind("./GetItem/IconImage1", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_rewardIconOpen;

	[AutoBind("./GetItem/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardCount;

	[AutoBind("./GetItem/LimitTime", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_timeLimitState;

	[AutoBind("./GetItem/ZhuanShu", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_zhuanShuTag;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardBtn.AddClickListener(OnRewardBtnClick);
	}

	public void FillInfo(AbyssReappearDamageReward _1, RewardState _1, float _1, int _1)
	{
		m_reward = _1;
		m_rewardState.SetToUIStateExtra(m_states[(int)_1]);
		m_evaluateValueText.SetTextSafely(_1.ToString("0%"));
		SetRewardIcon(_1);
		m_redPoint.mDynamicParams.Clear();
		m_redPoint.mDynamicParams.Add(_1.ToString());
		m_redPoint.mDynamicParams.Add(_1.EvaluateValue.ToString());
		m_redPoint._0024cpb();
	}

	public void FillInfo(AbyssReappearDamageReward _1, RewardState _1, int _1, int _1)
	{
		m_reward = _1;
		m_rewardState.SetToUIStateExtra(m_states[(int)_1]);
		m_evaluateValueText.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_1));
		SetRewardIcon(_1);
		m_redPoint.mDynamicParams.Clear();
		m_redPoint.mDynamicParams.Add(_1.ToString());
		m_redPoint.mDynamicParams.Add(_1.EvaluateValue.ToString());
		m_redPoint._0024cpb();
	}

	private void SetRewardIcon(AbyssReappearDamageReward _1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.DropId, out var _2);
		if (_2.Count > 0)
		{
			UIUtility.SetItemIcon(m_rewardIcon, _2.get_Item(0).m_itemId, _2.get_Item(0).m_type);
			UIUtility.SetItemIcon(m_rewardIconOpen, _2.get_Item(0).m_itemId, _2.get_Item(0).m_type);
			m_rewardCount.SetTextSafely(_2.get_Item(0).m_count.ToString());
		}
		m_zhuanShuTag.SetActiveSafely(SpecificMaterialUtility.IsExclusiveMaterial(_2.get_Item(0).m_itemId, out var _));
		if (SpecificMaterialUtility.IsTimeLimitItem(_2.get_Item(0).m_itemId, out var _, out var _5))
		{
			m_timeLimitState.SetActiveSafely(_1: true);
			m_timeLimitState.SetToUIStateExtra(_5);
		}
		else
		{
			m_timeLimitState.SetActiveSafely(_1: false);
		}
	}

	private void OnRewardBtnClick()
	{
		if (ActionOnRewardClick != null)
		{
			ActionOnRewardClick();
		}
	}
}
