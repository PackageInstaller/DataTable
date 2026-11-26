using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class ShieldBarComponent3D : Base3DBarComponent
{
	public enum EShieldBarStatus
	{
		DisableShield,
		UseShield,
		ToHpBar
	}

	public float shieldToHpAnimTime = 0.1f;

	public Image hp_Shield;

	public RectTransform rect_Shield;

	private Vector2 m_ahchor = new Vector2(0.5f, 0.5f);

	private bool m_isShow;

	private float m_curTime;

	private EShieldBarStatus m_status;

	public override void Init(IHeadInfoComponent parent)
	{
		base.Init(parent);
		gameObject.SetActive(value: false);
		m_status = EShieldBarStatus.DisableShield;
		m_curTime = 0f;
	}

	public override void MonoUpdate()
	{
		if (m_status == EShieldBarStatus.DisableShield)
		{
			if (IsShield())
			{
				Switch2Shield();
				UpdateShield();
			}
		}
		else if (m_status == EShieldBarStatus.UseShield)
		{
			UpdateShield();
			if (!IsShield())
			{
				Switch2Hp();
			}
		}
		else if (m_status == EShieldBarStatus.ToHpBar)
		{
			m_curTime += Time.deltaTime;
			if (m_curTime >= shieldToHpAnimTime)
			{
				hp_Shield.gameObject.SetActive(value: false);
				gameObject.SetActive(value: false);
				m_isShow = false;
				m_status = EShieldBarStatus.DisableShield;
			}
		}
	}

	private void UpdateShield()
	{
		OnPropertyShield();
	}

	private void Switch2Shield()
	{
		m_status = EShieldBarStatus.UseShield;
		gameObject.SetActive(value: true);
		hp_Shield.gameObject.SetActive(value: true);
		NotifyOtherComponentEvent(EBattleHeadInfoEventType.HpToShield);
	}

	private void Switch2Hp()
	{
		m_status = EShieldBarStatus.ToHpBar;
		NotifyOtherComponentEvent(EBattleHeadInfoEventType.ShieldToHp);
		m_curTime = 0f;
	}

	private bool IsShield()
	{
		bool result = false;
		AliveData aliveData = m_aliveEntity.entity.data as AliveData;
		if (aliveData.aliveProperty.luaShieldOutputCount == 0 && aliveData.aliveProperty.luaShieldHitCount == 0)
		{
			return result;
		}
		foreach (ShieldData shieldOutputValue in aliveData.aliveProperty.shieldOutputValueList)
		{
			if (shieldOutputValue != null && shieldOutputValue.isShowShieldUI)
			{
				result = shieldOutputValue.shieldHp > 0;
			}
		}
		foreach (ShieldData shieldHitValue in aliveData.aliveProperty.shieldHitValueList)
		{
			if (shieldHitValue != null && shieldHitValue.isShowShieldUI)
			{
				result = shieldHitValue.shieldHp > 0;
			}
		}
		return result;
	}

	private void OnPropertyShield()
	{
		AliveData aliveData = m_aliveEntity.entity.data as AliveData;
		bool flag = aliveData.aliveProperty.luaShieldOutputCount > 0 || aliveData.aliveProperty.luaShieldHitCount > 0;
		if (flag != m_isShow)
		{
			m_isShow = flag;
		}
		if (flag)
		{
			float currentHealth = 0f;
			bool flag2 = aliveData.aliveProperty.luaShieldOutputCount > 0;
			bool flag3 = aliveData.aliveProperty.luaShieldHitCount > 0;
			if (flag2)
			{
				UpdateShieldDisplay(aliveData.aliveProperty.luaShieldOutputHp, aliveData.aliveProperty.luaMaxHp, ref currentHealth);
			}
			else if (flag3)
			{
				UpdateShieldDisplay(aliveData.aliveProperty.luaShieldHitHp, aliveData.aliveProperty.luaMaxHp, ref currentHealth);
			}
			if (currentHealth > 0f)
			{
				currentHealth = currentHealth * 0.905f + 0.055f;
				m_ahchor.x = currentHealth;
				rect_Shield.anchorMax = m_ahchor;
				rect_Shield.anchorMin = m_ahchor;
				rect_Shield.anchoredPosition = Vector2.zero;
				hp_Shield.fillAmount = currentHealth;
			}
		}
	}

	private void UpdateShieldDisplay(int shieldHp, int maxHp, ref float currentHealth)
	{
		if (maxHp <= 0)
		{
			rect_Shield.gameObject.SetActive(value: false);
			hp_Shield.fillAmount = 1f;
		}
		else if (shieldHp > maxHp)
		{
			rect_Shield.gameObject.SetActive(value: false);
			hp_Shield.fillAmount = 1f;
		}
		else
		{
			rect_Shield.gameObject.SetActive(value: true);
			currentHealth = (float)shieldHp / (float)maxHp;
		}
	}
}
