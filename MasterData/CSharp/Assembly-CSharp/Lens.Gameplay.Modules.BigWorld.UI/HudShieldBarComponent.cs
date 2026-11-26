using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudShieldBarComponent : HudSubBaseComponent
{
	public GameObject node;

	public Animation barAnim;

	public string existAnim;

	public string breakAnim;

	public string burstAnim;

	public string baseAnim;

	public float nearDistance;

	public float farDistance;

	public HpEffectShow HpEffectShow;

	private MyFloat m_lastShieldHp;

	private MyFloat m_maxHp;

	private bool m_isEnd;

	public override void Reset2Cache()
	{
		base.Reset2Cache();
		Reset();
	}

	public void SetActive(bool b)
	{
		node.SetActive(b);
	}

	public void OnEnable()
	{
		barAnim.Play(existAnim);
		Reset();
	}

	public void Reset()
	{
		m_lastShieldHp = 1;
		m_maxHp = 1;
		m_isEnd = false;
		InitBar(m_lastShieldHp, m_maxHp);
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		m_isEnd = false;
		FloatBarToken floatBarToken = (FloatBarToken)m_UserToken;
		InitBar(floatBarToken.current + floatBarToken.reduceHp, floatBarToken.max);
	}

	public override void Refresh()
	{
		FloatBarToken floatBarToken = (FloatBarToken)m_UserToken;
		UpdateBar(floatBarToken.current, floatBarToken.max);
	}

	public void RefreshHpEffect(int hpEffectType)
	{
	}

	public void InitBar(MyFloat hp, MyFloat maxHp)
	{
		HpEffectShow.InitHp(hp / maxHp);
		m_lastShieldHp = hp;
		m_maxHp = maxHp;
	}

	public void UpdateBar(MyFloat hp, MyFloat maxHp)
	{
		bool flag = barAnim.IsPlaying(existAnim);
		if (flag && barAnim.get_Item(existAnim).normalizedTime >= 0.875f)
		{
			barAnim.Play(baseAnim);
		}
		if ((m_isEnd && hp * maxHp == 0) || (!(hp != m_lastShieldHp) && !(maxHp != m_maxHp)))
		{
			return;
		}
		if (maxHp > 0)
		{
			HpEffectShow.SetHp(hp / maxHp);
			if (hp == 0 && !flag)
			{
				barAnim.Play(breakAnim);
				m_isEnd = true;
			}
		}
		else if (!flag)
		{
			barAnim.Play(burstAnim);
			m_isEnd = true;
		}
		m_lastShieldHp = hp;
		m_maxHp = maxHp;
	}
}
