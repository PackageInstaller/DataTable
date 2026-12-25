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

	public void FillInfo(AbyssReappearDamageReward p1, RewardState p2, float p3, int p4)
	{
		m_reward = p1;
		m_rewardState.SetToUIStateExtra(m_states[(int)p2]);
		m_evaluateValueText.SetTextSafely(p3.ToString("0%"));
		SetRewardIcon(p1);
		m_redPoint.mDynamicParams.Clear();
		m_redPoint.mDynamicParams.Add(p4.ToString());
		m_redPoint.mDynamicParams.Add(p1.EvaluateValue.ToString());
		m_redPoint._0024nPb();
	}

	public void FillInfo(AbyssReappearDamageReward p1, RewardState p2, int p3, int p4)
	{
		m_reward = p1;
		m_rewardState.SetToUIStateExtra(m_states[(int)p2]);
		m_evaluateValueText.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(p3));
		SetRewardIcon(p1);
		m_redPoint.mDynamicParams.Clear();
		m_redPoint.mDynamicParams.Add(p4.ToString());
		m_redPoint.mDynamicParams.Add(p1.EvaluateValue.ToString());
		m_redPoint._0024nPb();
	}

	private void SetRewardIcon(AbyssReappearDamageReward p1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.DropId, out var p2);
		if (p2.Count > 0)
		{
			UIUtility.SetItemIcon(m_rewardIcon, p2.get_Item(0).m_itemId, p2.get_Item(0).m_type);
			UIUtility.SetItemIcon(m_rewardIconOpen, p2.get_Item(0).m_itemId, p2.get_Item(0).m_type);
			m_rewardCount.SetTextSafely(p2.get_Item(0).m_count.ToString());
		}
		m_zhuanShuTag.SetActiveSafely(SpecificMaterialUtility.IsExclusiveMaterial(p2.get_Item(0).m_itemId, out var _));
		if (SpecificMaterialUtility.IsTimeLimitItem(p2.get_Item(0).m_itemId, out var _, out var p5))
		{
			m_timeLimitState.SetActiveSafely(p2: true);
			m_timeLimitState.SetToUIStateExtra(p5);
		}
		else
		{
			m_timeLimitState.SetActiveSafely(p2: false);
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
