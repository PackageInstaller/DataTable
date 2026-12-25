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

public class XiYouChallengeRecordItemUIController : UIControllerBase
{
	public Action<int> ActionOnReviewRecord;

	public Action<int> ActionOnClickRecord;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recordItemBtn;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./InfoGroup/HeadGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./InfoGroup/HeadGroup/SkillGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./InfoGroup/HeadGroup/SkillGroup/PassiveTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passiveTag;

	[AutoBind("./InfoGroup/HeadGroup/SkillGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costTag;

	[AutoBind("./InfoGroup/HeadGroup/SkillGroup/CostGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costNum;

	[AutoBind("./InfoGroup/HeadGroup/RightGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreRate;

	[AutoBind("./InfoGroup/HeadGroup/RightGroup/HeroGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroCardCount;

	[AutoBind("./InfoGroup/HeadGroup/RightGroup/MonsterGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_monsterCardCount;

	[AutoBind("./InfoGroup/HeadGroup/RightGroup/SpiritGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spellCardCount;

	[AutoBind("./InfoGroup/HeadGroup/RightGroup/RoadPoint/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyLevel;

	[AutoBind("./InfoGroup/HeadGroup/RightGroup/RelicGet/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_relicCount;

	[AutoBind("./CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reviewBtn;

	public bool IsSelect
	{
		get
		{
			return m_selectImage.gameObject.activeSelf;
		}
		set
		{
			m_selectImage.gameObject.SetActive(value);
		}
	}

	public XiyouGameRecordInfo RecordInfo { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_reviewBtn.AddClickListener(OnReviewBtnClick);
		m_recordItemBtn.AddClickListener(OnClickBtnClick);
	}

	public void FillInfo(XiyouGameRecordInfo p1, bool p2 = false, bool p3 = false)
	{
		m_mainState.SetToUIStateExtra(p3 ? "SaveNewRecord" : "Info");
		RecordInfo = p1;
		m_selectImage.gameObject.SetActive(!p3 & p2);
		m_reviewBtn.SetActiveSafely(p1 != null);
		if (!p3)
		{
			ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(p1.DifficultyConfId);
			if (configDataXiyouDifficultyEffectInfo != null)
			{
				m_scoreRate.SetTextSafely((1.0 * (double)configDataXiyouDifficultyEffectInfo.BossDamageRate / 10000.0).ToString("G"));
				m_difficultyLevel.SetTextSafely(configDataXiyouDifficultyEffectInfo.Name);
			}
			m_heroCardCount.SetTextSafely(p1.CardGroupInfo.CharacterCards.Count);
			m_monsterCardCount.SetTextSafely(p1.CardGroupInfo.MonsterCardIds.Sum((KeyValuePair<int, int> keyValuePair) => keyValuePair.Value));
			m_spellCardCount.SetTextSafely(p1.CardGroupInfo.SpellCardIds.Sum((KeyValuePair<int, int> keyValuePair) => keyValuePair.Value));
			ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p1.CardGroupInfo._0024Wmb());
			int p4 = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId);
			UIUtility.SetItemIcon(m_heroImage, p4, ItemType.ItemType_Character);
			m_skillImage.SetSpriteSafely(AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo.SepllIcon));
			bool flag = SouShenUIUtility.IsRefinerHasSpellEffect(configDataSouShenMonsterRefinerInfo.ID);
			m_passiveTag.SetActive(!flag);
			m_costTag.SetActive(flag);
			m_costNum.SetTextSafely(configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost);
			m_relicCount.SetTextSafely(p1.GetVisibleRelicList().Count);
		}
	}

	private void OnReviewBtnClick()
	{
		if (ActionOnReviewRecord != null)
		{
			ActionOnReviewRecord((RecordInfo != null) ? RecordInfo.RecordId : 0);
		}
	}

	private void OnClickBtnClick()
	{
		if (ActionOnClickRecord != null)
		{
			ActionOnClickRecord((RecordInfo != null) ? RecordInfo.RecordId : 0);
		}
	}
}
