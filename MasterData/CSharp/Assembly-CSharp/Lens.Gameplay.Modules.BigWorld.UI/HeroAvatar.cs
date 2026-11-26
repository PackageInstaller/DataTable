using System;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HeroAvatar : MonoBehaviour
{
	public LImage[] needGreyImage;

	public LButton castSkillButton;

	public LButton avatarButton;

	public LImage hpBar;

	public LImage spBar;

	public LImage bg;

	public Sprite selectSprite;

	public Sprite deSelectSprite;

	public LImage heroIcon;

	public LImage petIcon;

	public LImage switchingImg;

	public LImage mask;

	public LImage selectRing;

	public LImage canSelectBG;

	public LText canSelectFont;

	private EntityHandle m_hero;

	private SkillProperty.Skill m_skillData;

	private MyFloat m_lastHp;

	private MyFloat m_lastPetHp;

	public UIEffectControl castSkillEffect;

	public LSlider spLight;

	public LImage canSwitchMark;

	public LImage[] skillCDMask;

	public LImage[] skillIcon;

	public LSlider[] skillCDLight;

	public LImage[] skillCDLightImg;

	public CanvasGroup canvasGroup;

	public Color[] hpStateColor;

	public Transform petNode;

	public LImage petSkillCDMask;

	public UIEffectControl switchInEffect;

	public UIEffectControl switchOutEffect;

	public UIEffectControl Skill1Effect;

	public UIEffectControl Skill2Effect;

	public UIEffectControl spEffect;

	private bool m_selected;

	private bool m_isLastSwitchingHide;

	public void Init(int configID, int index)
	{
		m_lastPetHp = -1;
		m_lastHp = -1;
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(0uL, configID));
		UIManager.Hide(mask.transform, hide: true);
		m_hero = EntityManager.GetHero(index);
		TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.unitId);
		if (configID == BattleConfigManager.Data.avatarHeroID)
		{
			Texture2D texture2D = UIManager.GetHeroIcon(0);
			if (texture2D != null)
			{
				heroIcon.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
			}
		}
		else
		{
			string text = data2.avatarTexture[3];
			if (!string.IsNullOrEmpty(text))
			{
				heroIcon.LoadSprite(text);
			}
		}
		petIcon.desaturate = false;
		UIManager.Hide(castSkillButton.transform, hide: true);
		petNode.gameObject.SetActive(m_hero.GetEntity<HeroEntity>().data.petEntity != null);
		UIManager.Hide(switchingImg.transform, hide: true);
		m_isLastSwitchingHide = true;
		for (int i = 0; i < needGreyImage.Length; i++)
		{
			needGreyImage[i].desaturate = false;
		}
	}

	public void RegisterAvatarClickEvent(Action action)
	{
		avatarButton.onClick.AddListener(() =>
		{
			action?.Invoke();
		});
	}

	public void RegisterSkillButonClickEvent(Action action)
	{
		castSkillButton.onClick.AddListener(() =>
		{
			action?.Invoke();
		});
	}

	public void RemoveAvatarClickEvent()
	{
		avatarButton.onClick.RemoveAllListeners();
	}

	public void RemoveSkillButonClickEvent()
	{
		castSkillButton.onClick.RemoveAllListeners();
	}

	public void OnSelect(bool b)
	{
		if (b)
		{
			switchInEffect.Stop();
			switchInEffect.Play();
			UIManager.Hide(canSwitchMark.transform, hide: true);
			ChangeNumAlpha(0.85f);
			canSelectBG.desaturate = true;
			canvasGroup.alpha = 1f;
			m_selected = true;
			UIManager.Hide(selectRing.transform, hide: false);
			bg.sprite = selectSprite;
		}
		else
		{
			bg.sprite = deSelectSprite;
			canvasGroup.alpha = 0.85f;
			m_selected = false;
			UIManager.Hide(selectRing.transform, hide: true);
		}
	}

	public void OnReset()
	{
		RemoveAvatarClickEvent();
		RemoveSkillButonClickEvent();
		m_skillData = null;
		m_hero = null;
		m_lastHp = MyFloat.Zero;
		m_lastPetHp = MyFloat.Zero;
	}

	private void RefreshSkill(bool force)
	{
		if (force)
		{
			m_hero.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(3);
			m_hero.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(4);
		}
		SkillProperty.Skill skillBySlot = m_hero.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(3);
		if (skillBySlot != null)
		{
			bool flag = skillBySlot.coolDown.Ready();
			UIManager.Hide(skillCDMask[0].transform, skillBySlot.coolDown.Ready());
			UIManager.Hide(skillCDLightImg[0].transform, skillBySlot.coolDown.Ready());
			if (!flag)
			{
				MyFloat myFloat = skillBySlot.coolDown.coolTime / skillBySlot.coolDown.coolDown;
				skillCDMask[0].fillAmount = myFloat;
				skillCDLight[0].normalizedValue = myFloat * 0.95f;
			}
		}
		SkillProperty.Skill skillBySlot2 = m_hero.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(4);
		if (skillBySlot2 != null)
		{
			bool flag2 = skillBySlot2.coolDown.Ready();
			UIManager.Hide(skillCDMask[1].transform, skillBySlot2.coolDown.Ready());
			UIManager.Hide(skillCDLightImg[1].transform, skillBySlot2.coolDown.Ready());
			if (!flag2)
			{
				MyFloat myFloat2 = skillBySlot2.coolDown.coolTime / skillBySlot2.coolDown.coolDown;
				skillCDMask[1].fillAmount = myFloat2;
				skillCDLight[1].normalizedValue = myFloat2;
			}
		}
		if (m_hero.GetEntity<HeroEntity>().data.petEntity == null)
		{
			return;
		}
		SkillProperty.Skill skillBySlot3 = m_hero.GetEntity<HeroEntity>().data.petEntity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(206);
		if (skillBySlot3 != null)
		{
			bool flag3 = skillBySlot3.coolDown.Ready();
			UIManager.Hide(petSkillCDMask.transform, skillBySlot3.coolDown.Ready());
			if (!flag3)
			{
				MyFloat myFloat3 = skillBySlot3.coolDown.coolTime / skillBySlot3.coolDown.coolDown;
				petSkillCDMask.fillAmount = myFloat3;
			}
		}
	}

	private bool CanSwitch()
	{
		return true;
	}

	public void OnUpdate()
	{
		if (m_hero == null || m_hero.IsValid())
		{
			UIManager.Hide(castSkillButton.transform, hide: true);
			UIManager.Hide(mask.transform, hide: false);
			return;
		}
		HeroData data = m_hero.GetEntity<HeroEntity>().data;
		float hp = data.aliveProperty.hp;
		if (hp != m_lastHp)
		{
			m_lastHp = hp;
			float num = hp / data.aliveProperty.maxHp;
			Mathf.Max(1f, num);
			Mathf.Min(0f, num);
			hpBar.fillAmount = num;
			int hPState = GetHPState(hp, data.aliveProperty.maxHp);
			hpBar.color = hpStateColor[hPState];
		}
		if (data.petEntity != null)
		{
			float hp2 = data.petEntity.GetEntity<PetEntity>().data.aliveProperty.hp;
			if (hp2 != m_lastPetHp)
			{
				m_lastPetHp = hp2;
				if (hp2 <= 0f || data.petEntity.GetEntity<PetEntity>().data.aliveState != EEntityAliveState.Alive)
				{
					petIcon.desaturate = true;
				}
			}
		}
		_ = m_selected;
		if (data.aliveState != EEntityAliveState.Alive)
		{
			UIManager.Hide(canSwitchMark.transform, hide: true);
			ChangeNumAlpha(0.85f);
			canSelectBG.desaturate = true;
			UIManager.Hide(castSkillButton.transform, hide: true);
			UIManager.Hide(mask.transform, hide: false);
			for (int i = 0; i < needGreyImage.Length; i++)
			{
				if (!needGreyImage[i].desaturate)
				{
					needGreyImage[i].desaturate = true;
				}
			}
			if (Skill1Effect.IsPlaying)
			{
				Skill1Effect.Stop();
			}
			if (Skill2Effect.IsPlaying)
			{
				Skill2Effect.Stop();
			}
			if (spEffect.IsPlaying)
			{
				spEffect.Stop();
			}
			return;
		}
		RefreshSkill(force: false);
		RefreshEffect();
		if (m_skillData == null)
		{
			int ultraSkillId = data.skillProperty.ultraSkillId;
			m_skillData = data.skillProperty.GetSkill(ultraSkillId);
		}
		if (m_skillData != null && m_skillData.config.spCost > 0)
		{
			float num2 = data.aliveProperty.sp / (float)m_skillData.config.spCost;
			float num3 = data.aliveProperty.sp / data.aliveProperty.maxSp;
			if (num2 <= 0f)
			{
				num2 = 0f;
			}
			if (num2 >= 1f)
			{
				num2 = 1f;
			}
			if (num3 <= 0f)
			{
				num3 = 0f;
			}
			if (num3 >= 1f)
			{
				num3 = 1f;
			}
			spBar.fillAmount = num3;
			spLight.value = num3;
			bool hide = num2 < 1f || !m_skillData.Ready();
			UIManager.Hide(castSkillButton.transform, hide);
		}
	}

	private void RefreshEffect()
	{
		if (!m_selected)
		{
			if (Skill1Effect.IsPlaying)
			{
				Skill1Effect.Stop();
			}
			if (Skill2Effect.IsPlaying)
			{
				Skill2Effect.Stop();
			}
			if (spEffect.IsPlaying)
			{
				spEffect.Stop();
			}
			return;
		}
		HeroData data = m_hero.GetEntity<HeroEntity>().data;
		SkillProperty.Skill skillBySlot = data.skillProperty.GetSkillBySlot(3);
		if (skillBySlot.CanReleaseSkill(data) && skillBySlot.Ready())
		{
			if (!Skill1Effect.IsPlaying)
			{
				Skill1Effect.Play();
			}
		}
		else if (Skill1Effect.IsPlaying)
		{
			Skill1Effect.Stop();
		}
		SkillProperty.Skill skillBySlot2 = data.skillProperty.GetSkillBySlot(4);
		if (skillBySlot2.CanReleaseSkill(data) && skillBySlot2.Ready() && data.aliveProperty.sp >= (float)skillBySlot2.config.spCost)
		{
			if (!Skill2Effect.IsPlaying)
			{
				Skill2Effect.Play();
			}
		}
		else if (Skill2Effect.IsPlaying)
		{
			Skill2Effect.Stop();
		}
		if (data.aliveProperty.sp >= data.aliveProperty.maxSp || data.aliveProperty.sp <= 0f)
		{
			if (spEffect.IsPlaying)
			{
				spEffect.Stop();
			}
		}
		else if (!spEffect.IsPlaying)
		{
			spEffect.Play();
		}
	}

	private void ChangeNumAlpha(float alp)
	{
		Color color = canSelectFont.color;
		color.a = alp;
		canSelectFont.color = color;
		color = canSelectBG.color;
		color.a = alp;
		canSelectBG.color = color;
	}

	private int GetHPState(MyFloat current, MyFloat max)
	{
		if ((double)(float)current >= (double)(float)max * 0.8)
		{
			return 2;
		}
		if ((double)(float)current >= (double)(float)max * 0.2)
		{
			return 1;
		}
		return 0;
	}
}
