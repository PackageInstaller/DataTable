using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

public class BloodDamageShow : MonoBehaviour
{
	private CommonUIStateController m_controller;

	private Text m_text;

	private bool m_isPlaying;

	private float m_timeSlice;

	private float m_currentAnimationSlices;

	private int m_currentTimes;

	public int m_damage;

	public int m_totalDamage;

	private int m_displayTotalDamage;

	[Range(0.1f, 2f)]
	public float m_time = 0.5f;

	[Range(1f, 100f)]
	public int m_times = 3;

	[Range(1f, 1000f)]
	public int m_animationTimes = 3;

	public void Start()
	{
		if (m_text == null)
		{
			m_text = GetComponent<Text>();
		}
		if (m_controller == null)
		{
			m_controller = GetComponent<CommonUIStateController>();
		}
	}

	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.R))
		{
			OnReset();
		}
		if (Input.GetKeyDown(KeyCode.S))
		{
			OnStart();
		}
		if (m_isPlaying)
		{
			if (m_currentTimes >= m_times)
			{
				m_isPlaying = false;
			}
			m_timeSlice -= Time.deltaTime;
			if (m_timeSlice <= 0f)
			{
				m_currentTimes++;
				m_timeSlice = m_time / (float)m_times;
				m_displayTotalDamage += (int)GetCurrentDamageValue();
				m_text.text = m_displayTotalDamage.ToString();
			}
			m_currentAnimationSlices -= Time.deltaTime;
			if (m_currentAnimationSlices <= 0f)
			{
				m_currentAnimationSlices = m_time / (float)m_animationTimes;
				m_controller.SetToUIStateExtra("Change");
			}
		}
	}

	private void OnStart()
	{
		m_currentTimes = 0;
		m_isPlaying = true;
		m_timeSlice = m_time / (float)m_times;
		m_currentAnimationSlices = m_time / (float)m_animationTimes;
		m_damage = Random.Range(200, 20000);
		m_totalDamage += m_damage;
	}

	private void OnReset()
	{
		m_totalDamage = 0;
		m_displayTotalDamage = 0;
		m_text.text = m_displayTotalDamage.ToString();
	}

	private float GetCurrentDamageValue()
	{
		return (float)m_damage * 1f / (float)m_times;
	}
}
