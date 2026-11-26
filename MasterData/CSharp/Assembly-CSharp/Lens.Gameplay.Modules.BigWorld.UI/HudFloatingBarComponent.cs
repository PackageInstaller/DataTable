using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudFloatingBarComponent : HudSubBaseComponent
{
	public GameObject node;

	public Color enemyCol;

	public Color playerCol;

	public HpEffectShow HpEffectShow;

	private MyFloat m_historyHp;

	public override void Reset2Cache()
	{
		base.Reset2Cache();
		Reset();
	}

	public void SetActive(bool b)
	{
		node.SetActive(b);
	}

	public void Reset()
	{
		m_historyHp = 0;
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		FloatBarToken floatBarToken = (FloatBarToken)m_UserToken;
		InitBar(floatBarToken.current + floatBarToken.reduceHp, floatBarToken.max);
		RefreshHpEffect(0);
	}

	public override void Refresh()
	{
		FloatBarToken floatBarToken = (FloatBarToken)m_UserToken;
		UpdateBar(floatBarToken.current, floatBarToken.max);
	}

	public void RefreshHpEffect(int hpEffectType)
	{
		HpEffectShow.SetMainColor((hpEffectType == 0) ? playerCol : enemyCol);
	}

	public void InitBar(MyFloat hp, MyFloat maxHp)
	{
		HpEffectShow.InitHp(hp / maxHp);
		m_historyHp = hp;
	}

	public void UpdateBar(MyFloat hp, MyFloat maxHp)
	{
		if (hp != m_historyHp)
		{
			HpEffectShow.SetHp(hp / maxHp);
			m_historyHp = hp;
		}
	}
}
