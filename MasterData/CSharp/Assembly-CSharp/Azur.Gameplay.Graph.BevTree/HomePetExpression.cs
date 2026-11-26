using System;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("家园宠物表情变化", 0)]
[Description("家园宠物表情变化")]
public class HomePetExpression : HomeUpdateBaseAction
{
	private const int MUSIC_SKILL_ID = 600002;

	private const int HAPPY_SKILL_ID = 600003;

	private const int SLEEP_SKILL_ID = 600004;

	private const int STRIKE_SKILL_ID = 609999;

	private int m_homePetHighSatietyValue;

	private int m_homePetHighSatietyPlayExpressionProbability;

	private int m_homePetHighSatietyPlayExpressionDuration;

	private int m_homePetLowSatietyValue;

	private int m_homePetLowSatietyPlayExpressionProbability;

	private int m_homePetLowSatietyPlayExpressionDuration;

	private int m_homePetStrikePlayExpressionProbability;

	private int m_homePetStrikePlayExpressionDuration;

	private float m_lastUpdateTime;

	private float m_curTime;

	private int m_expressionDuration;

	private System.Random m_random;

	private string m_homePetName;

	private Lens.Gameplay.UI.PetData m_homePetData;

	private KiboExpression m_kiboExpression;

	private SkillSyncInfo m_skillSyncInfo;

	protected override EStartStatus OnStart()
	{
		if (!(entity.entity is HomePetEntity homePetEntity))
		{
			return EStartStatus.Failure;
		}
		m_homePetData = homePetEntity.homePetData?.GetPetObject()?.storeData;
		if (m_homePetData == null)
		{
			return EStartStatus.Failure;
		}
		m_kiboExpression = homePetEntity.model.Get<KiboExpression>();
		if (m_kiboExpression == null)
		{
			return EStartStatus.Failure;
		}
		m_skillSyncInfo = homePetEntity.data.skillSyncInfo;
		if (m_skillSyncInfo == null)
		{
			return EStartStatus.Failure;
		}
		m_homePetName = homePetEntity.model.gameObject.name;
		m_homePetHighSatietyValue = (int)((float)TDGameTable.QueryInt(ConstType.PET_HOME_EMOJI_HIGHSATIETY_RATE) / 10000f * 100f);
		m_homePetHighSatietyPlayExpressionProbability = TDGameTable.QueryInt(ConstType.PET_HOME_EMOJI_HIGHSATIETY_PROBABILITY);
		m_homePetHighSatietyPlayExpressionDuration = TDGameTable.QueryInt(ConstType.PET_HOME_EMOJI_HIGHSATIETY_TIME);
		m_homePetLowSatietyValue = (int)((float)TDGameTable.QueryInt(ConstType.PET_HOME_EMOJI_LOWSATIETY_RATE) / 10000f * 100f);
		m_homePetLowSatietyPlayExpressionProbability = TDGameTable.QueryInt(ConstType.PET_HOME_EMOJI_LOWSATIETY_PROBABILITY);
		m_homePetLowSatietyPlayExpressionDuration = TDGameTable.QueryInt(ConstType.PET_HOME_EMOJI_LOWSATIETY_TIME);
		m_homePetStrikePlayExpressionProbability = TDGameTable.QueryInt(ConstType.PET_HOME_EMOJI_STRIKE_RATE);
		m_homePetStrikePlayExpressionDuration = TDGameTable.QueryInt(ConstType.PET_HOME_EMOJI_STRIKE_TIME);
		m_lastUpdateTime = -1f;
		m_curTime = Time.time;
		m_random = new System.Random();
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		m_curTime = Time.time;
		if (m_lastUpdateTime > 0f && m_curTime - m_lastUpdateTime < 0.5f)
		{
			return true;
		}
		if (AzurWorld.HomeMgr.CaressModule.IsInCaressing())
		{
			m_lastUpdateTime = m_curTime;
			return true;
		}
		switch (m_skillSyncInfo.curSkillId)
		{
		case 600002:
			OnPlayMusicSkill();
			break;
		case 600003:
			OnPlayHappySkill();
			break;
		case 609999:
			OnPlayStrikeSkill();
			break;
		case 600004:
			OnPlaySleepSkill();
			break;
		default:
			if (m_homePetData.IsInCanteen())
			{
				OnInCanteen();
			}
			else if (m_homePetData.IsHomePetEntityWorkingInBuilding() && m_homePetData.satietyVal >= m_homePetHighSatietyValue)
			{
				OnWorkingWithHighSatiety();
			}
			else if (m_homePetData.IsHomePetEntityWorkingInBuilding() && m_homePetData.satietyVal <= m_homePetLowSatietyValue)
			{
				OnWorkingWithLowSatiety();
			}
			else if (m_kiboExpression.GetEyeIndex() != 1 && m_kiboExpression.GetMouthIndex() != 1)
			{
				ResetExpression();
			}
			break;
		}
		m_lastUpdateTime = m_curTime;
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
	}

	private void OnPlayMusicSkill()
	{
		int eyeIndex = m_kiboExpression.GetEyeIndex();
		EmoteIndexType mouthIndex = (EmoteIndexType)m_kiboExpression.GetMouthIndex();
		if (eyeIndex != 9 || mouthIndex != EmoteIndexType.Joy)
		{
			m_kiboExpression.LockExpression = false;
			m_kiboExpression.SetEyeAndMouth(9, KiboExpression.EEmoteLayer.High);
		}
	}

	private void OnPlayHappySkill()
	{
		int eyeIndex = m_kiboExpression.GetEyeIndex();
		EmoteIndexType mouthIndex = (EmoteIndexType)m_kiboExpression.GetMouthIndex();
		if (eyeIndex != 5 || mouthIndex != EmoteIndexType.Happy)
		{
			m_kiboExpression.LockExpression = false;
			m_kiboExpression.SetEyeAndMouth(5, KiboExpression.EEmoteLayer.High);
		}
	}

	private void OnPlayStrikeSkill()
	{
		EmoteIndexType eyeIndex = (EmoteIndexType)m_kiboExpression.GetEyeIndex();
		EmoteIndexType mouthIndex = (EmoteIndexType)m_kiboExpression.GetMouthIndex();
		if ((eyeIndex == EmoteIndexType.Fierce && mouthIndex == EmoteIndexType.Fierce) || (eyeIndex == EmoteIndexType.Weep && mouthIndex == EmoteIndexType.Weep))
		{
			if (m_expressionDuration >= m_homePetStrikePlayExpressionDuration)
			{
				ResetExpression();
				m_expressionDuration = 0;
			}
			else
			{
				m_expressionDuration++;
			}
			return;
		}
		if (m_random.Next(1, 10001) > m_homePetStrikePlayExpressionProbability)
		{
			ResetExpression();
			return;
		}
		int num = m_random.Next(1, 3);
		m_expressionDuration = 0;
		m_kiboExpression.LockExpression = false;
		if (num == 1)
		{
			m_kiboExpression.SetEyeAndMouth(2, KiboExpression.EEmoteLayer.High);
		}
		else
		{
			m_kiboExpression.SetEyeAndMouth(7, KiboExpression.EEmoteLayer.High);
		}
	}

	private void OnPlaySleepSkill()
	{
		int eyeIndex = m_kiboExpression.GetEyeIndex();
		EmoteIndexType mouthIndex = (EmoteIndexType)m_kiboExpression.GetMouthIndex();
		if (eyeIndex != 11 || mouthIndex != EmoteIndexType.Sleep)
		{
			m_kiboExpression.LockExpression = false;
			m_kiboExpression.SetEyeAndMouth(11, KiboExpression.EEmoteLayer.High);
		}
	}

	private void OnInCanteen()
	{
		int eyeIndex = m_kiboExpression.GetEyeIndex();
		EmoteIndexType mouthIndex = (EmoteIndexType)m_kiboExpression.GetMouthIndex();
		if (eyeIndex != 5 || mouthIndex != EmoteIndexType.Happy)
		{
			m_kiboExpression.LockExpression = false;
			m_kiboExpression.SetEyeAndMouth(5, KiboExpression.EEmoteLayer.High);
		}
	}

	private void OnWorkingWithHighSatiety()
	{
		int eyeIndex = m_kiboExpression.GetEyeIndex();
		EmoteIndexType mouthIndex = (EmoteIndexType)m_kiboExpression.GetMouthIndex();
		if (eyeIndex == 3 && mouthIndex == EmoteIndexType.Alertness)
		{
			if (m_expressionDuration >= m_homePetHighSatietyPlayExpressionDuration)
			{
				ResetExpression();
				m_expressionDuration = 0;
			}
			else
			{
				m_expressionDuration++;
			}
		}
		else if (m_random.Next(1, 10001) > m_homePetHighSatietyPlayExpressionProbability)
		{
			ResetExpression();
		}
		else
		{
			m_expressionDuration = 0;
			m_kiboExpression.LockExpression = false;
			m_kiboExpression.SetEyeAndMouth(3, KiboExpression.EEmoteLayer.High);
		}
	}

	private void OnWorkingWithLowSatiety()
	{
		EmoteIndexType eyeIndex = (EmoteIndexType)m_kiboExpression.GetEyeIndex();
		EmoteIndexType mouthIndex = (EmoteIndexType)m_kiboExpression.GetMouthIndex();
		if ((eyeIndex == EmoteIndexType.Pain && mouthIndex == EmoteIndexType.Pain) || (eyeIndex == EmoteIndexType.Vertigo && mouthIndex == EmoteIndexType.Vertigo))
		{
			if (m_expressionDuration >= m_homePetLowSatietyPlayExpressionDuration)
			{
				ResetExpression();
				m_expressionDuration = 0;
			}
			else
			{
				m_expressionDuration++;
			}
			return;
		}
		if (m_random.Next(1, 10001) > m_homePetLowSatietyPlayExpressionProbability)
		{
			ResetExpression();
			return;
		}
		int num = m_random.Next(1, 3);
		m_expressionDuration = 0;
		m_kiboExpression.LockExpression = false;
		if (num == 1)
		{
			m_kiboExpression.SetEyeAndMouth(10, KiboExpression.EEmoteLayer.High);
		}
		else
		{
			m_kiboExpression.SetEyeAndMouth(4, KiboExpression.EEmoteLayer.High);
		}
	}

	private void ResetExpression()
	{
		m_kiboExpression.LockExpression = false;
		m_kiboExpression.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.High);
	}
}
