using System;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class PressableStick : MonoBehaviour
{
	private enum PressableStickType
	{
		Attack,
		NormalSkill,
		UltimateSkill,
		Jump,
		Dodge
	}

	[SerializeField]
	private PressableStickType m_pressableStickType;

	public LJoystick joystick;

	public bool isButton;

	public Text text;

	public Image image;

	public Image mask;

	public Image spMmask;

	public LImage exImg;

	public LImage exRing;

	public UIEffectControl ultimateSkillcdEffect;

	public UIEffectControl ultimateSkillRecoverEffect;

	public UIEffectControl ultimateSkillStartEffect;

	public UIEffectControl ultimateSkillLoopEffect;

	public LImage copSkill;

	public int slot;

	public Action<int> onStickPointerDownHandler;

	public Action<int, bool> onStickPointerUpHandler;

	public Action<int, Vector2> onStickPointerDragHandler;

	public Action onDisableStickHandler;

	public bool canPress;

	private Transform m_textTrs;

	private Transform m_spMaskTrs;

	private Color atkCol = Color.red;

	private Color defCol = Color.blue;

	private Color supCol = Color.yellow;

	private bool m_initedFormation;

	private MyFloat m_lastSp = 0;

	private bool isRuning;

	public void Init()
	{
		m_textTrs = text.transform;
		m_spMaskTrs = spMmask.transform;
		canPress = true;
		m_initedFormation = false;
		mask.gameObject.SetActive(value: true);
		HideCDMask(b: true);
		UIManager.Hide(m_textTrs, hide: true);
		UIManager.Hide(m_spMaskTrs, hide: true);
		if (exRing != null)
		{
			UIManager.Hide(exRing.transform, hide: true);
		}
		if (slot == 4)
		{
			if (m_lastSp > 0)
			{
				ultimateSkillcdEffect.Play();
			}
			else
			{
				ultimateSkillcdEffect.Stop();
			}
			ultimateSkillLoopEffect.Stop();
		}
	}

	public void StartBattle()
	{
		isRuning = true;
	}

	public void BattleDispose()
	{
		isRuning = false;
	}

	private void ResetCoopSkill(EntityHandle player, SkillProperty.Skill skill)
	{
		_ = copSkill == null;
		m_initedFormation = true;
	}

	private void Update()
	{
		if (!isRuning)
		{
			return;
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity == null || slot == 0)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot(slot);
		if (skillBySlot == null)
		{
			return;
		}
		_ = m_initedFormation;
		if (joystick.Direction != Vector2.zero && joystick.enabled)
		{
			if (!canPress)
			{
				return;
			}
			onStickPointerDragHandler?.Invoke(slot, joystick.Direction);
		}
		_ = entity.data.skillProperty;
		bool flag = false;
		if (skillBySlot != null)
		{
			flag = skillBySlot.CanReleaseSkill(entity.data);
		}
		if (skillBySlot != null && skillBySlot.config.spCost > 0)
		{
			float num = entity.data.aliveProperty.sp / (float)skillBySlot.config.spCost;
			if (num <= 0f)
			{
				UIManager.Hide(m_spMaskTrs, hide: true);
			}
			else
			{
				spMmask.fillAmount = num;
				UIManager.Hide(m_spMaskTrs, hide: false);
			}
		}
		bool flag2 = entity.data.skillSyncInfo.curSkillId == skillBySlot.id;
		bool flag3 = false;
		switch (m_pressableStickType)
		{
		case PressableStickType.Attack:
			flag3 = !flag;
			UpdateAttackSkill();
			break;
		case PressableStickType.NormalSkill:
			flag3 = !flag;
			UpdateNormalSkill();
			break;
		case PressableStickType.UltimateSkill:
			flag3 = !flag && skillBySlot.config.spCost <= 0;
			break;
		}
		if (flag3)
		{
			canPress = false;
			if (joystick.enabled)
			{
				joystick.enabled = false;
				onDisableStickHandler?.Invoke();
				joystick.OnPointerUp();
			}
			HideCDMask(b: false);
			mask.fillAmount = 1f;
		}
		else if ((skillBySlot.config.skillLogicType == 1) & flag2)
		{
			if (!joystick.enabled)
			{
				joystick.enabled = true;
			}
			canPress = true;
			HideCDMask(b: true);
		}
		else
		{
			skillBySlot.Ready();
		}
	}

	private void UpdateAttackSkill()
	{
	}

	private void UpdateNormalSkill()
	{
	}

	private void UpdateExSkill(EntityHandle player)
	{
		RefreshEXSkillAlpha(player);
	}

	private void RefreshEXSkillAlpha(EntityHandle handle)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot(slot);
		if (!(exImg != null))
		{
			return;
		}
		Color color = exImg.color;
		float sp = entity.data.aliveProperty.sp;
		if (sp != m_lastSp)
		{
			ultimateSkillRecoverEffect?.Play();
			if (sp >= (float)skillBySlot.config.spCost)
			{
				ultimateSkillStartEffect.Play();
			}
		}
		if (sp > 0f && !ultimateSkillcdEffect.IsPlaying)
		{
			ultimateSkillcdEffect.Play();
		}
		else if (sp <= 0f && ultimateSkillcdEffect.IsPlaying)
		{
			ultimateSkillcdEffect.Stop();
		}
		m_lastSp = sp;
		float num = sp / (float)skillBySlot.config.spCost;
		if (num >= 1f && !ultimateSkillLoopEffect.IsPlaying)
		{
			ultimateSkillLoopEffect.Play();
		}
		else if (num < 1f && ultimateSkillLoopEffect.IsPlaying)
		{
			ultimateSkillLoopEffect.Stop();
		}
		color.a = ((num >= 1f) ? 1f : 0.5f);
		if (exRing != null)
		{
			UIManager.Hide(exRing.transform, num < 1f);
		}
		exImg.color = color;
	}

	private void RefreshCDText(MyFloat coolTime, bool cd)
	{
		if (cd)
		{
			UIManager.Hide(m_textTrs, hide: false);
			text.text = coolTime.ToFloat().ToString("f0");
		}
		else
		{
			canPress = true;
			UIManager.Hide(m_textTrs, hide: true);
		}
	}

	private void RefreshCDMask(MyFloat coolTime, MyFloat coolDown, bool cd)
	{
		if (cd)
		{
			canPress = false;
			if (joystick.enabled)
			{
				joystick.enabled = false;
				onDisableStickHandler?.Invoke();
				joystick.OnPointerUp();
			}
			HideCDMask(b: false);
			UIManager.Hide(m_textTrs, hide: false);
			text.text = coolTime.ToFloat().ToString("f0");
			MyFloat myFloat = coolTime / coolDown;
			Mathf.Max(0, myFloat);
			mask.fillAmount = myFloat;
		}
		else
		{
			if (!joystick.enabled)
			{
				joystick.enabled = true;
			}
			canPress = true;
			UIManager.Hide(m_textTrs, hide: true);
			HideCDMask(b: true);
		}
	}

	private void HideCDMask(bool b)
	{
		UIManager.Hide(mask.transform, b);
	}

	public void Dispose()
	{
		joystick.onPointerUpHandler = null;
		joystick.onPointerDownHandler = null;
		onStickPointerUpHandler = null;
		onStickPointerDragHandler = null;
		onDisableStickHandler = null;
	}
}
