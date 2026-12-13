using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardSweepUIController : UIControllerBase
{
	private readonly GameObjectPool<SoulAbyssNewHardSweepStageItemUIController> m_damageStageCtrlPool = new GameObjectPool<SoulAbyssNewHardSweepStageItemUIController>();

	private GameObjectPool<SoulAbyssNewHardSweepProgressRewardItemUIController> m_sweepRewardItemPool = new GameObjectPool<SoulAbyssNewHardSweepProgressRewardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/TopGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_stageDamageRewardListScrollRect;

	[AutoBind("./Detail/TopGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_stageDamageRewardListRoot;

	[AutoBind("./Detail/TopGroup/ScrollView/Viewport/Content/First", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_stageDamageRewardListProto;

	[AutoBind("./Detail/MiddleGroup/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalDamageText;

	[AutoBind("./Detail/MiddleGroup/GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepBtn;

	[AutoBind("./Detail/MiddleGroup/Text1Group/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remainTimesText;

	[AutoBind("./Detail/MiddleGroup/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyCount;

	[AutoBind("./Detail/LowerGroup/ProgressBroup/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalSweepCount;

	[AutoBind("./Detail/LowerGroup/ProgressBroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_sliderImg;

	[AutoBind("./Detail/LowerGroup/ProgressBroup/startSlot", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_progressStartSlot;

	[AutoBind("./Detail/LowerGroup/ProgressBroup/endSlot", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_progressEndSlot;

	[AutoBind("./Detail/LowerGroup/ProgressBroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sweepRewardListRoot;

	[AutoBind("./Detail/LowerGroup/ProgressBroup/ChestButton1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_sweepRewardListProto;

	public Action ActionOnSweepBtnClick { get; set; }

	public Action ActionOnCloseBtnClick { get; set; }

	public Action<int> ActionOnSweepRewardItemClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_damageStageCtrlPool.Setup(m_stageDamageRewardListProto, m_stageDamageRewardListRoot);
		m_sweepRewardItemPool.Setup(m_sweepRewardListProto, m_sweepRewardListRoot);
		m_sweepBtn.AddClickListener(OnSweepBtnClick);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
	}

	public void ShowUI(int _1, bool _1 = true)
	{
		List<KeyValuePair<int, ConfigDataAbysslChallengeSweepInfo>> list = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeSweepInfo()
			where keyValuePair.Value.GroupId == _1
			select keyValuePair).ToList();
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024ebD();
		int num = GameStaticVar.gamePlayer._0024hbD(abyssChallengeRoundInfo.SecondTopDamage);
		int latestStage = GameStaticVar.gamePlayer._0024jbD();
		m_damageStageCtrlPool.Deactive();
		foreach (KeyValuePair<int, ConfigDataAbysslChallengeSweepInfo> item in list)
		{
			SoulAbyssNewHardSweepStageItemUIController soulAbyssNewHardSweepStageItemUIController = m_damageStageCtrlPool.Allocate();
			bool flag = latestStage == item.Key;
			bool flag2 = flag && num < latestStage;
			soulAbyssNewHardSweepStageItemUIController.FillInfo(item.Value, flag, flag2);
		}
		int num2 = list.FindIndex((KeyValuePair<int, ConfigDataAbysslChallengeSweepInfo> keyValuePair) => keyValuePair.Key == latestStage);
		num2 = ((num2 >= 0) ? num2 : 0);
		m_stageDamageRewardListScrollRect.verticalNormalizedPosition = 1f - (float)num2 / (float)Math.Max(1, list.Count - 1);
		ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(latestStage);
		m_totalDamageText.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(abyssChallengeRoundInfo.SecondTopDamage));
		m_energyCount.SetTextSafely(configDataAbysslChallengeSweepInfo.SweepEnergy);
		int num3 = Math.Max(0, ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepNum - abyssChallengeRoundInfo.WeekSweepTimes);
		string text = $"{num3}/{ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepNum}";
		m_remainTimesText.SetTextSafely(text);
		UpdateSweepReward(abyssChallengeRoundInfo);
		if (_1)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
		}
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void UpdateSweepReward(AbyssChallengeRoundInfo _1)
	{
		int num = ConfigDataAbysslChallengeExtInfo.Default.SweepRewards.Max((SweepRewardInfo sweepRewardInfo2) => sweepRewardInfo2.Num);
		int num2 = Math.Min(_1.TotalSweepTimes, num);
		string text = $"{num2}/{num}";
		m_totalSweepCount.SetTextSafely(text);
		float num3 = (float)num2 / (float)num;
		float num4 = (m_progressEndSlot.transform.localPosition.x - m_progressStartSlot.transform.localPosition.x) / (float)ConfigDataAbysslChallengeExtInfo.Default.SweepRewards.Count;
		float num5 = 1f / (float)ConfigDataAbysslChallengeExtInfo.Default.SweepRewards.Count;
		float num6 = 0f;
		float num7 = 0f;
		float num8 = 0f;
		m_sweepRewardItemPool.Deactive();
		for (int num9 = 0; num9 < ConfigDataAbysslChallengeExtInfo.Default.SweepRewards.Count; num9++)
		{
			SweepRewardInfo sweepRewardInfo = ConfigDataAbysslChallengeExtInfo.Default.SweepRewards.get_Item(num9);
			if (sweepRewardInfo.Num < num2)
			{
				num6 += num5;
				num7 = (float)sweepRewardInfo.Num / (float)num;
			}
			else if (num8 == 0f)
			{
				num8 = (float)sweepRewardInfo.Num / (float)num;
			}
			CommonLogicUtil.ConvertDropIdToBagItemBase(sweepRewardInfo.DropId, out var _2);
			SoulAbyssNewHardSweepProgressRewardItemUIController itemCtrl = m_sweepRewardItemPool.Allocate();
			itemCtrl.transform.localPosition = m_progressStartSlot.transform.localPosition + new Vector3((float)(num9 + 1) * num4, 0f, 0f);
			int gotState = ((sweepRewardInfo.Num <= _1.SweepRewardNum) ? 1 : ((sweepRewardInfo.Num > _1.TotalSweepTimes) ? (-1) : 0));
			BagItem showBagItem = _2.get_Item(0);
			itemCtrl.FillItemInfo(showBagItem, sweepRewardInfo.Num, gotState);
			itemCtrl.ActionOnRewardIconClick = (int obj) =>
			{
				if (gotState == 0)
				{
					if (ActionOnSweepRewardItemClick != null)
					{
						ActionOnSweepRewardItemClick(obj);
					}
				}
				else
				{
					CommonUITask.Instance.ShowItemDescView(showBagItem.m_type, showBagItem.m_itemId, itemCtrl.gameObject);
				}
			};
		}
		num6 += num5 * (num3 - num7) / (num8 - num7);
		m_sliderImg.fillAmount = num6;
	}

	private void OnSweepBtnClick()
	{
		if (ActionOnSweepBtnClick != null)
		{
			ActionOnSweepBtnClick();
		}
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}
}
