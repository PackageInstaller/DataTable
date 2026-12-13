using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WangZhiYuanUIController : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	public Action ActionOnQuickMenuClick;

	public Action ActionOnPeiZhuangBtnClick;

	public Action ActionOnRankBtnClick;

	public Action<int> ActionOnStartBattleClick;

	public Action<int, GameObject> ActionOnUpHeroBtnClick;

	public Action<int, int, GameObject> ActionOnRewardBtnClick;

	private ConfigDataAbyssReappearContent m_abyssReappearConf;

	private ConfigDataAbyssReappearLevelInfo m_abyssReappearLevelInfo;

	private AbyssReappearLevelInfo m_currLevelInfo;

	private List<UTuple<int, SkillTypeEnum>> m_skills = new List<UTuple<int, SkillTypeEnum>>();

	private List<UTuple<ButtonEx, GameObject>> m_skillBtns;

	private GameObjectPool<WangZhiYuanUpHeroItemCtrl> m_upHeroItemPool = new GameObjectPool<WangZhiYuanUpHeroItemCtrl>();

	private GameObjectPool<WangZhiYuanRewardBoxCtrl> m_rewardBoxPool = new GameObjectPool<WangZhiYuanRewardBoxCtrl>();

	private float m_progressOffset;

	private float m_initProgressWidth;

	private float m_factor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/MenuButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quickMenuBtn;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Root/LeftPanel/Detail/TitileImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_titleImg;

	[AutoBind("./Root/LeftPanel/Detail/NameAndLevelGroup/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyImg;

	[AutoBind("./Root/LeftPanel/Detail/NameAndLevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossNameText;

	[AutoBind("./Root/LeftPanel/Detail/NameAndLevelGroup/DifficultyLevel/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyLevelText;

	[AutoBind("./Root/LeftPanel/Detail/GiftGroup/SkillGroup/Skill1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button1;

	[AutoBind("./Root/LeftPanel/Detail/GiftGroup/SkillGroup/Skill2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button2;

	[AutoBind("./Root/LeftPanel/Detail/GiftGroup/SkillGroup/Skill2/YihuaText (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_button2yihua;

	[AutoBind("./Root/LeftPanel/Detail/GiftGroup/SkillGroup/Skill3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button3;

	[AutoBind("./Root/LeftPanel/Detail/GiftGroup/SkillGroup/Skill3/YihuaText (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_button3yihua;

	[AutoBind("./Root/LeftPanel/Detail/GiftGroup/SkillGroup/Skill4", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button4;

	[AutoBind("./Root/LeftPanel/Detail/GiftGroup/SkillGroup/Skill4/YihuaText (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_button4yihua;

	[AutoBind("./Root/LeftPanel/Detail/RecommandHeroGroup/Layout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_upHeroGroupRoot;

	[AutoBind("./Root/LeftPanel/Detail/RecommandHeroGroup/Layout/ItemDummy", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_upHeroItemProto;

	[AutoBind("./Root/MonsterDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_monsterActorWrap;

	[AutoBind("./Root/DamagePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_damagePanel;

	[AutoBind("./Root/DamagePanel/TitleGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxDamageText;

	[AutoBind("./Root/DamagePanel/TitleGroup/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_maxDamageState;

	[AutoBind("./Root/DamagePanel/TitleGroup/RankText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./Root/DamagePanel/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankTextBtn;

	[AutoBind("./Root/BottomGroup/FirstGroup/TopValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressValue;

	[AutoBind("./Root/BottomGroup/ScrollView/Viewport/Content/ProcessBar", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_progressBarContainer;

	[AutoBind("./Root/BottomGroup/ScrollView/Viewport/Content/ProcessBar/Box1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rewardBoxProto;

	[AutoBind("./Root/BottomGroup/ScrollView/Viewport/Content/ProcessBar/Bar/ImageLight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fillImg;

	[AutoBind("./Root/RightBottomButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enterBattleBtn;

	[AutoBind("./Root/RightBottomButton/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_enterBattleText;

	[AutoBind("./Root/PeiZhuangButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_peiZhuangBtn;

	[AutoBind("./Root/PeiZhuangButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chuanGongTag;

	[AutoBind("./Root/LeftPanel/Detail/RecommandHeroGroup/TitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recommendTipBtn;

	[AutoBind("./RecommendPopup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recommendPopup;

	[AutoBind("./RecommendPopup/TextGroup/ScrollView/Viewport/Content/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recommendText;

	[AutoBind("./RecommendPopup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recommendPopupCloseBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_upHeroItemPool.Setup(m_upHeroItemProto, m_upHeroGroupRoot);
		m_rewardBoxPool.Setup(m_rewardBoxProto, m_progressBarContainer.gameObject);
		m_skillBtns = new List<UTuple<ButtonEx, GameObject>>
		{
			new UTuple<ButtonEx, GameObject>(m_button1, null),
			new UTuple<ButtonEx, GameObject>(m_button2, m_button2yihua),
			new UTuple<ButtonEx, GameObject>(m_button3, m_button3yihua),
			new UTuple<ButtonEx, GameObject>(m_button4, m_button4yihua)
		};
		for (int i = 0; i < m_skillBtns.Count; i++)
		{
			int skillBtnIdx = i;
			m_skillBtns.get_Item(skillBtnIdx).Item1.AddClickListener(() =>
			{
				OnSkillBtnClick(skillBtnIdx);
			});
		}
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_quickMenuBtn.AddClickListener(OnQuickMenuBtnClick);
		m_explainBtn.AddClickListener(OnExplainBtnClick);
		m_rankTextBtn.AddClickListener(OnRankBtnClick);
		m_enterBattleBtn.AddClickListener(OnEnterBattleBtnClick);
		m_peiZhuangBtn.AddClickListener(OnPeiZhuangBtnClick);
		m_recommendTipBtn.AddClickListener(OnRecommendTipBtnClick);
		m_recommendPopupCloseBtn.AddClickListener(OnRecommendPopupCloseBtnClick);
		m_initProgressWidth = m_fillImg.rectTransform.rect.width;
		m_progressOffset = m_progressBarContainer.rect.width - m_fillImg.rectTransform.rect.width;
	}

	public void ShowUI(ConfigDataAbyssReappearContent _1, AbyssReappearLevelInfo _1, bool _1 = true)
	{
		if (_1 != null && _1 != null)
		{
			m_abyssReappearConf = _1;
			m_currLevelInfo = _1;
			m_abyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(m_currLevelInfo.LevelId);
			UpdateLeftPanel();
			UpdateRightPanel();
			UpdateBottomPanel();
			UpdatePeiZhuangBtn();
			if (_1)
			{
				m_mainState.SetToUIStateExtra("Show");
			}
		}
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void UpdatePeiZhuangBtn()
	{
		m_peiZhuangBtn.SetActiveSafely(EquipSeparatorWrapper.GetEquipSeparatorTypeInfoByActivity(OperationalActivityType.OperationalActivityType_AbyssReappear, m_abyssReappearConf.ActivityId) != null);
		m_chuanGongTag.SetActiveSafely(EquipSeparatorWrapper.IsKongfu(OperationalActivityType.OperationalActivityType_AbyssReappear, m_abyssReappearConf.ActivityId));
	}

	public void SetAllUpHeroUnSelect()
	{
		foreach (WangZhiYuanUpHeroItemCtrl item in m_upHeroItemPool.GetList())
		{
			if (item.gameObject.activeSelf)
			{
				item.SetSelect(_1: false);
			}
		}
	}

	private void UpdateLeftPanel()
	{
		m_titleImg.SetSpriteSafely(AssetUtility.GetSprite(m_abyssReappearLevelInfo.TitleImage));
		m_bossNameText.SetTextSafely(m_abyssReappearLevelInfo.Name);
		m_difficultyLevelText.SetTextSafely(m_abyssReappearLevelInfo.BossLevel);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_abyssReappearLevelInfo.BossId);
		if (configDataCharacterInfo != null)
		{
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
			m_propertyImg.SetSpriteSafely(AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath));
			m_skills.Clear();
			int num = ((configDataCharacterInfo.StarSkillIdList.Count > 0) ? configDataCharacterInfo.StarSkillIdList.get_Item(0) : 0);
			UpdateSkillIcon(m_skillBtns.get_Item(0).Item1, num, SkillTypeEnum.PassiveSkill);
			m_skillBtns.get_Item(0).Item2.SetActiveSafely(m_abyssReappearLevelInfo.YiHuaSkills.Contains(num));
			m_skills.Add(new UTuple<int, SkillTypeEnum>(num, SkillTypeEnum.PassiveSkill));
			int num2 = 1;
			foreach (int initSkillId in configDataCharacterInfo.InitSkillIdList)
			{
				if (num2 >= m_skillBtns.Count)
				{
					break;
				}
				UpdateSkillIcon(m_skillBtns.get_Item(num2).Item1, initSkillId, SkillTypeEnum.PositiveSkill);
				m_skillBtns.get_Item(num2).Item2.SetActiveSafely(m_abyssReappearLevelInfo.YiHuaSkills.Contains(initSkillId));
				m_skills.Add(new UTuple<int, SkillTypeEnum>(initSkillId, SkillTypeEnum.PositiveSkill));
				num2++;
			}
			foreach (int initPassiveSkillId in configDataCharacterInfo.InitPassiveSkillIdList)
			{
				if (num2 >= m_skillBtns.Count)
				{
					break;
				}
				UpdateSkillIcon(m_skillBtns.get_Item(num2).Item1, initPassiveSkillId, SkillTypeEnum.PassiveSkill);
				m_skillBtns.get_Item(num2).Item2.SetActiveSafely(m_abyssReappearLevelInfo.YiHuaSkills.Contains(initPassiveSkillId));
				m_skills.Add(new UTuple<int, SkillTypeEnum>(initPassiveSkillId, SkillTypeEnum.PassiveSkill));
				num2++;
			}
			for (int i = num2; i < m_skillBtns.Count; i++)
			{
				UpdateSkillIcon(m_skillBtns.get_Item(i).Item1, 0, SkillTypeEnum.PassiveSkill);
				m_skillBtns.get_Item(i).Item2.SetActiveSafely(_1: false);
				m_skills.Add(new UTuple<int, SkillTypeEnum>(0, SkillTypeEnum.PassiveSkill));
			}
		}
		m_upHeroItemPool.Deactive();
		foreach (int upCharacterInfoId in m_abyssReappearConf.UpCharacterInfoIdList)
		{
			WangZhiYuanUpHeroItemCtrl itemCtrl = m_upHeroItemPool.Allocate();
			itemCtrl.FillInfo(upCharacterInfoId);
			itemCtrl.ActionOnHeroBtnClick = (int arg) =>
			{
				if (ActionOnUpHeroBtnClick != null)
				{
					ActionOnUpHeroBtnClick(arg, itemCtrl.gameObject);
				}
			};
		}
	}

	private void UpdateSkillIcon(Button _1, int _1, SkillTypeEnum _1)
	{
		if (_1 != 0)
		{
			_1.SetActiveSafely(_1: true);
			Image component = _1.GetComponent<Image>();
			if (component != null)
			{
				string text = SkillUIInfo._0024atb(_1, _1);
				component.SetSpriteSafely(AssetUtility.GetSprite(text));
			}
		}
		else
		{
			_1.SetActiveSafely(_1: false);
		}
	}

	private void UpdateRightPanel()
	{
		if (m_abyssReappearLevelInfo.LevelType != AbyssReappearLevelType.AbyssReappearLevelType_Endless)
		{
			m_damagePanel.SetActiveSafely(_1: false);
			return;
		}
		m_damagePanel.SetActiveSafely(_1: true);
		m_maxDamageText.SetTextSafely(SoulAbyssUtility.FormatDamage(m_currLevelInfo.TopDamage));
		int num = m_abyssReappearConf.DamageEvaluateInfoList.FindLastIndex((DamageStage damageStage) => m_currLevelInfo.TopDamage >= damageStage.DamageUpLimit);
		if (num < 0)
		{
			num = 0;
		}
		if (num < m_abyssReappearConf.DamageEvaluateInfoList.Count - 1)
		{
			m_maxDamageState.SetToUIStateExtra(m_abyssReappearConf.DamageEvaluateInfoList.get_Item(num).DamageLevelState);
		}
		QueryAndUpdateRank();
	}

	private void QueryAndUpdateRank()
	{
		string key = RankingListHelper._0024Ykb(RankingListType.RankingListType_AbyssReappearDamage, m_currLevelInfo.LevelId);
		RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(key);
		if (rankingListInfo == null)
		{
			RankingListNetTask rankingListNetTask = new RankingListNetTask(RankingListType.RankingListType_AbyssReappearDamage, m_currLevelInfo.LevelId);
			rankingListNetTask.EventOnStop += (Task task) =>
			{
				RankingListNetTask rankingListNetTask2 = task as RankingListNetTask;
				if (rankingListNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(rankingListNetTask2.Result);
				}
				else
				{
					rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(key);
					UpdateRank(rankingListInfo);
				}
			};
			rankingListNetTask.Start();
		}
		else
		{
			UpdateRank(rankingListInfo);
		}
	}

	private void UpdateRank(RankingListInfo _1)
	{
		string text = ((_1 == null || _1.CurrRank == int.MaxValue) ? StringTableId.StringTableId_NotInRank.GetString() : string.Format(StringTableId.StringTableId_ArenaRankNum.GetString(), _1.CurrRank));
		m_rankText.SetTextSafely(text);
	}

	private void UpdateBottomPanel()
	{
		int num = m_abyssReappearLevelInfo.DamageRewards.Max((AbyssReappearDamageReward abyssReappearDamageReward2) => abyssReappearDamageReward2.EvaluateValue);
		m_factor = 1f * m_initProgressWidth / (float)m_abyssReappearLevelInfo.DamageRewards.Count;
		float num2 = (float)m_currLevelInfo.RewardRelatedValue / (float)num;
		float num3 = (float)num / (float)m_abyssReappearLevelInfo.DamageRewards.Count;
		int num4 = m_abyssReappearLevelInfo.DamageRewards.FindIndex((AbyssReappearDamageReward abyssReappearDamageReward2) => abyssReappearDamageReward2.EvaluateValue >= m_currLevelInfo.RewardRelatedValue);
		num4 = ((num4 < 0) ? (m_abyssReappearLevelInfo.DamageRewards.Count - 1) : num4);
		int num5 = ((num4 > 0) ? m_abyssReappearLevelInfo.DamageRewards.get_Item(num4 - 1).EvaluateValue : 0);
		int evaluateValue = m_abyssReappearLevelInfo.DamageRewards.get_Item(num4).EvaluateValue;
		float fillAmount = (num3 * (float)num4 + num3 * (float)(m_currLevelInfo.RewardRelatedValue - num5) / (float)(evaluateValue - num5)) / (float)num;
		m_fillImg.fillAmount = fillAmount;
		if (m_abyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower)
		{
			m_progressValue.SetTextSafely(num2.ToString("0%"));
		}
		else if (m_abyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_Endless)
		{
			m_progressValue.SetTextSafely(SoulAbyssUtility.FormatDamage(m_currLevelInfo.RewardRelatedValue));
		}
		m_progressBarContainer.rect.SetWidth(m_factor * (float)num);
		m_rewardBoxPool.Deactive();
		for (int num6 = 0; num6 < m_abyssReappearLevelInfo.DamageRewards.Count; num6++)
		{
			int rewardIdx = num6;
			AbyssReappearDamageReward abyssReappearDamageReward = m_abyssReappearLevelInfo.DamageRewards.get_Item(rewardIdx);
			WangZhiYuanRewardBoxCtrl rewardCtrl = m_rewardBoxPool.Allocate();
			int evaluateValue2 = abyssReappearDamageReward.EvaluateValue;
			float x = (float)(num6 + 1) * m_factor + m_progressOffset;
			rewardCtrl.transform.localPosition = new Vector3(x, m_rewardBoxProto.transform.localPosition.y, m_rewardBoxProto.transform.localPosition.z);
			WangZhiYuanRewardBoxCtrl.RewardState rewardState = WangZhiYuanRewardBoxCtrl.RewardState.Normal;
			if (num6 <= m_currLevelInfo.ClaimedTopRewardIndex)
			{
				rewardState = WangZhiYuanRewardBoxCtrl.RewardState.Got;
			}
			else if (evaluateValue2 <= m_currLevelInfo.RewardRelatedValue)
			{
				rewardState = WangZhiYuanRewardBoxCtrl.RewardState.CanGet;
			}
			if (m_abyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower)
			{
				rewardCtrl.FillInfo(abyssReappearDamageReward, rewardState, (float)evaluateValue2 / (float)num, m_abyssReappearLevelInfo.ID);
			}
			else if (m_abyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_Endless)
			{
				rewardCtrl.FillInfo(abyssReappearDamageReward, rewardState, evaluateValue2, m_abyssReappearLevelInfo.ID);
			}
			rewardCtrl.ActionOnRewardClick = () =>
			{
				if (ActionOnRewardBtnClick != null)
				{
					ActionOnRewardBtnClick(m_currLevelInfo.LevelId, rewardIdx, rewardCtrl.gameObject);
				}
			};
		}
		m_enterBattleText.SetTextSafely((m_currLevelInfo.TopDamage > 0 && m_abyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_Endless) ? StringTableId.StringTableId_WangZhiYuanReBattle.GetString() : StringTableId.StringTableId_WangZhiYuanStartBattle.GetString());
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}

	private void OnQuickMenuBtnClick()
	{
		if (ActionOnQuickMenuClick != null)
		{
			ActionOnQuickMenuClick();
		}
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_AbyssReappear);
	}

	private void OnEnterBattleBtnClick()
	{
		if (ActionOnStartBattleClick != null && m_currLevelInfo != null)
		{
			ActionOnStartBattleClick(m_currLevelInfo.LevelId);
		}
	}

	private void OnSkillBtnClick(int _1)
	{
		if (_1 < m_skills.Count)
		{
			CommonSkillDescUITask.StartUITask(m_skills.get_Item(_1).Item1, m_skills.get_Item(_1).Item2);
		}
	}

	private void OnRankBtnClick()
	{
		if (ActionOnRankBtnClick != null)
		{
			ActionOnRankBtnClick();
		}
	}

	private void OnPeiZhuangBtnClick()
	{
		if (ActionOnPeiZhuangBtnClick != null)
		{
			ActionOnPeiZhuangBtnClick();
		}
	}

	private void OnRecommendTipBtnClick()
	{
		m_recommendText.SetTextSafely(StringTableId.StringTableId_WangZhiRecommendHeroTip.GetString());
		m_recommendPopup.SetActiveSafely(_1: true);
	}

	private void OnRecommendPopupCloseBtnClick()
	{
		m_recommendPopup.SetActiveSafely(_1: false);
	}
}
