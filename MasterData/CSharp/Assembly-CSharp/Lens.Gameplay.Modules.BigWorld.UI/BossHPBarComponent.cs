using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BossHPBarComponent : MonoBehaviour
{
	public LImage hpBar;

	public LImage shieldBar;

	public GameObject shieldNode;

	public LText bossName;

	private bool m_hasShield;

	private bool m_fading;

	private float m_fadeTime;

	private AliveData m_data;

	public LImage weaknessBar;

	public void Set(AliveData bossData)
	{
		m_data = bossData;
		bossName.text = bossData.configName;
		float maxHp = m_data.aliveProperty.maxHp;
		MyFloat myFloat = m_data.aliveProperty.hp.ToFloat() / maxHp.ToFloat();
		myFloat = Mathf.Max(0, myFloat);
		hpBar.fillAmount = myFloat;
		if (m_data.aliveProperty.shieldOutputValueList.Count > 0)
		{
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < m_data.aliveProperty.shieldOutputValueList.Count; i++)
			{
				num += (float)m_data.aliveProperty.shieldOutputValueList.get_Item(i).shieldHp;
				num2 += (float)m_data.aliveProperty.shieldOutputValueList.get_Item(i).shieldMaxHp;
			}
			float b = num / num2;
			b = Mathf.Max(0f, b);
			shieldBar.fillAmount = b;
			m_hasShield = true;
			if (!shieldNode.activeSelf)
			{
				shieldNode.SetActive(value: true);
			}
		}
		weaknessBar.fillAmount = m_data.aliveProperty.weaknessPoint / m_data.aliveProperty.weaknessPointMax;
		m_fading = false;
	}

	public bool Refresh()
	{
		if (m_data == null || m_data.aliveState != EEntityAliveState.Alive || m_data.aliveProperty.hp <= 0f)
		{
			hpBar.fillAmount = 0f;
			return true;
		}
		if (!m_data.banishProperty.canShowHPBar)
		{
			return false;
		}
		float maxHp = m_data.aliveProperty.maxHp;
		MyFloat myFloat = m_data.aliveProperty.hp.ToFloat() / maxHp.ToFloat();
		myFloat = Mathf.Max(0, myFloat);
		hpBar.fillAmount = myFloat;
		weaknessBar.fillAmount = m_data.aliveProperty.weaknessPoint / m_data.aliveProperty.weaknessPointMax;
		if (m_data.aliveProperty.shieldOutputValueList.Count > 0)
		{
			if (!shieldNode.activeSelf)
			{
				shieldNode.SetActive(value: true);
			}
			if (!m_hasShield)
			{
				m_fadeTime = 0f;
				m_fading = true;
				m_hasShield = true;
			}
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < m_data.aliveProperty.shieldOutputValueList.Count; i++)
			{
				num += (float)m_data.aliveProperty.shieldOutputValueList.get_Item(i).shieldHp;
				num2 += (float)m_data.aliveProperty.shieldOutputValueList.get_Item(i).shieldMaxHp;
			}
			float b = num / num2;
			b = Mathf.Max(0f, b);
			if (m_fading)
			{
				m_fadeTime += Time.deltaTime;
				float num3 = Mathf.Lerp(0f, 1f, m_fadeTime / 0.5f);
				if (num3 >= b)
				{
					m_fading = false;
				}
				else
				{
					b = num3;
				}
				shieldBar.fillAmount = b;
				m_hasShield = true;
			}
			else
			{
				shieldBar.fillAmount = b;
				m_hasShield = true;
			}
		}
		else
		{
			m_hasShield = false;
			if (shieldNode.activeSelf)
			{
				shieldNode.SetActive(value: false);
			}
		}
		return true;
	}
}
