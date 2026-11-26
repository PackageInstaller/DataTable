using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI.Item;

public class BattleInfoDamageText : UIModule
{
	private const string NUM_TEXT = "NumText";

	private const string NUM_OUTLINE_TEXT = "NumOutlineText";

	private const string DAMAGE_TEXT = "DamageText";

	private const string DAMAGE_OUTLINE_TEXT = "DamageOutlineText";

	private LTextBinderWrap<string> m_numText;

	private LTextBinderWrap<string> m_numOutlineText;

	private LTextBinderWrap<string> m_damageText;

	private LTextBinderWrap<string> m_damageOutlineText;

	private const string TEXT_F = "TextF";

	private const string COMBO = "Combo";

	private const string IMG_OVER_DRIVE = "imgOverDrive";

	private const string IMG_OVER_DRIVE_OUTLINE = "imgOverDriveOutline";

	private const string ANIM = "anim";

	private LUIGradient m_textF;

	private LUIGradient m_combo;

	private LUIGradient m_imgOverDrive;

	private LUIGradient m_imgOverDriveOutline;

	private Animation m_anim;

	private int m_currentValue;

	private int m_targetValue;

	private float m_timer;

	private float m_currentMultiplier = 1f;

	private float m_targetMultiplier = 1f;

	private static readonly float DAMAGE_SHOW_TIME = 0.5f;

	public EDamageElementalType ElementalType { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_textF = bind.GetComponent<LUIGradient>("TextF");
		m_combo = bind.GetComponent<LUIGradient>("Combo");
		m_imgOverDrive = bind.GetComponent<LUIGradient>("imgOverDrive");
		m_imgOverDriveOutline = bind.GetComponent<LUIGradient>("imgOverDriveOutline");
		m_anim = bind.GetComponent<Animation>("anim");
		m_numText = new LTextBinderWrap<string>("NumText", bind);
		m_numOutlineText = new LTextBinderWrap<string>("NumOutlineText", bind);
		m_damageText = new LTextBinderWrap<string>("DamageText", bind);
		m_damageOutlineText = new LTextBinderWrap<string>("DamageOutlineText", bind);
	}

	public override void Created()
	{
	}

	public void ResetState()
	{
		m_currentValue = 0;
		m_targetValue = 0;
		m_timer = 0f;
		m_currentMultiplier = 1f;
		m_targetMultiplier = 1f;
	}

	public void SetInfo(EDamageElementalType type, float damage, int layer)
	{
		ElementalType = type;
		float num = 1f + (float)layer * BattleConfigManager.Data.battleInfoDamageTextNum;
		if ((int)damage > m_targetValue)
		{
			m_timer = DAMAGE_SHOW_TIME;
			m_targetValue = (int)damage;
		}
		if (num > m_targetMultiplier)
		{
			m_timer = DAMAGE_SHOW_TIME;
			m_targetMultiplier = num;
		}
		Tick(0f);
	}

	public void Tick(float deltaTime)
	{
		if (m_currentValue != m_targetValue)
		{
			m_timer -= deltaTime;
			if (m_timer <= 0f)
			{
				m_currentValue = m_targetValue;
				m_currentMultiplier = m_targetMultiplier;
			}
			else
			{
				m_currentValue = (int)((float)m_currentValue + deltaTime / DAMAGE_SHOW_TIME * (float)(m_targetValue - m_currentValue));
				m_currentMultiplier += deltaTime / DAMAGE_SHOW_TIME * (m_targetMultiplier - m_currentMultiplier);
			}
		}
		string value = m_currentValue.ToString();
		m_damageText.Value = value;
		m_damageOutlineText.Value = value;
		string value2 = $"x{m_currentMultiplier:F2}";
		m_numText.Value = value2;
		m_numOutlineText.Value = value2;
	}

	public override void OnClose()
	{
	}

	public void PlayDismissAnim()
	{
		m_anim.Play("anim_battle_measure_num_hide");
	}

	public void PlayShowAnim()
	{
		m_anim.Play("anim_battle_measure_num");
	}

	public bool IsAnimPlaying()
	{
		return m_anim.isPlaying;
	}
}
