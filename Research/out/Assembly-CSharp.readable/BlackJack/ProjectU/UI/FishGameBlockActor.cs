using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FishGameBlockActor : UIControllerBase
{
	[SerializeField]
	public float m_speed = 2f;

	public float m_addSpeed = 50f;

	public float m_minusSpeed = 1f;

	public float m_clickSpeed = 5f;

	public float m_reboundRate = 0.8f;

	public ConfigDataFishGameInfo m_gameConf;

	public ConfigDataFishInfo m_fishConf;

	private bool m_isLongPress;

	public bool m_isStart;

	[Header("速度为上时候，下落的加速度倍率")]
	public float m_minusSpeedRate = 2f;

	[Header("速度为下时候，上升的加速度倍率")]
	public float m_addSpeedRate = 2f;

	private RectTransform m_rectTransform;

	public const float m_blockOffset = 74f;

	public static float m_yMin = 119f;

	public static float mYMax = 455f;

	public static float m_speedCheck1 = -190f;

	public static float m_speedCheck2 = -130f;

	private Vector3 m_maxVector3 = new Vector3(0f, mYMax, 0f);

	private Vector3 m_minector3 = new Vector3(0f, m_yMin, 0f);

	private Vector2 m_deltPos;

	public float m_minusMaxSpeed = -10f;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./FuBiaoImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fuBiaoImage;

	public void Init(ConfigDataFishInfo p1)
	{
		m_gameConf = ConfigDataLoader.Instance.GetConfigDataFishGameInfo(1);
		m_fishConf = p1;
		m_addSpeed = m_gameConf.AddSpeed;
		m_minusSpeed = m_gameConf.MinusSpeed;
		m_clickSpeed = m_gameConf.ClickSpeed;
		m_speedCheck1 = (float)m_gameConf.ReboundCheckSpeed * -1f;
		m_reboundRate = (float)m_gameConf.ReboundRate * 1f / 100f;
		m_isStart = false;
		m_ctrl.SetToUIStateExtra("HalfAlpha");
		m_isLongPress = false;
		m_rectTransform = gameObject.transform as RectTransform;
		m_rectTransform.anchoredPosition = m_minector3;
	}

	public void StartGame()
	{
		m_isStart = true;
		m_isLongPress = false;
	}

	public void Stop()
	{
		m_isStart = false;
		m_isLongPress = false;
		AudioPlayUtility.Stop3DSound("UI_XinNian_ShouGan_WuYouFanKang", null, 150);
	}

	public void Tick(float p1)
	{
		OnTick(p1);
	}

	public void AddPower()
	{
		if (m_speed < m_clickSpeed)
		{
			m_speed = m_clickSpeed;
		}
		AudioPlayUtility.PlaySoundIndependently("UI_XinNian_ShouGan_WuYouFanKang");
	}

	public void SetLongPress(bool p1)
	{
		m_isLongPress = p1;
	}

	public bool IsFishInRect(Transform p1)
	{
		if (Mathf.Abs((m_rectTransform.localPosition - p1.transform.localPosition).y) < 74f)
		{
			return true;
		}
		return false;
	}

	public void SetState(bool p1)
	{
		m_ctrl.SetToUIStateExtra(p1 ? "FullAlpha" : "HalfAlpha", p2: true, p3: false);
		m_fuBiaoImage.SetToUIStateExtra(p1 ? "In" : "Out", p2: true, p3: false);
	}

	private void OnTick(float p1)
	{
		if (m_isStart)
		{
			UpdateSpeed(p1);
		}
	}

	private void UpdateSpeed(float p1)
	{
		int num = IsInPos();
		float num2 = 0f;
		switch (num)
		{
		case 1:
			if (m_isLongPress || m_speed > 0f)
			{
				m_speed = 0f;
				break;
			}
			num2 = (0f - m_minusSpeed) * m_minusSpeedRate;
			m_speed += num2 * p1;
			break;
		case -1:
			if (m_isLongPress)
			{
				num2 = m_addSpeed * m_addSpeedRate;
				m_speed += num2 * p1;
			}
			else if (m_speed <= 0f)
			{
				if (m_speed < m_speedCheck1)
				{
					m_speed = Mathf.Abs(m_speed) * m_reboundRate;
				}
				else
				{
					m_speed = 0f;
				}
			}
			break;
		default:
			if (m_isLongPress)
			{
				num2 = ((!(m_speed > 0f)) ? (m_addSpeed * m_addSpeedRate) : m_addSpeed);
			}
			else
			{
				num2 = ((!(m_speed > 0f)) ? (0f - m_minusSpeed) : ((0f - m_minusSpeed) * m_minusSpeedRate));
			}
			m_speed += num2 * p1;
			break;
		}
		UpdatePos(p1, num);
	}

	private void UpdatePos(float p1, int p2)
	{
		if ((p2 == 1 && m_speed > 0f) || m_rectTransform.anchoredPosition.y > mYMax)
		{
			Debug.Log("isTop");
			m_rectTransform.anchoredPosition = m_maxVector3;
			return;
		}
		if (p2 == -1 && m_speed < 0f)
		{
			m_rectTransform.anchoredPosition = m_minector3;
			return;
		}
		m_deltPos.y = m_speed * p1;
		Vector2 anchoredPosition = m_rectTransform.anchoredPosition + new Vector2(0f, m_deltPos.y);
		if (anchoredPosition.y > mYMax)
		{
			m_rectTransform.anchoredPosition = m_maxVector3;
		}
		else if (anchoredPosition.y < m_yMin)
		{
			m_rectTransform.anchoredPosition = m_minector3;
		}
		else
		{
			m_rectTransform.anchoredPosition = anchoredPosition;
		}
	}

	private int IsInPos()
	{
		Vector2 anchoredPosition = (gameObject.transform as RectTransform).anchoredPosition;
		if (anchoredPosition.y <= m_yMin)
		{
			return -1;
		}
		if (anchoredPosition.y >= mYMax)
		{
			return 1;
		}
		return 0;
	}
}
