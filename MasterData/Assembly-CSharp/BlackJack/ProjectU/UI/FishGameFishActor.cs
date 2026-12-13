using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FishGameFishActor : UIControllerBase
{
	private enum MoveStep
	{
		Move,
		Reset
	}

	[SerializeField]
	private float m_speed;

	private float m_addSpeed;

	public int m_energy;

	public ConfigDataFishInfo m_fishConf;

	public ConfigDataFishMoveInfo m_curMoveInfo;

	[SerializeField]
	private float m_curMoveTime;

	public float m_curMoveStepTime;

	[SerializeField]
	private int m_moveDir;

	public float m_minPos;

	public float m_maxPos;

	private System.Random m_random;

	private Dictionary<int, int> m_weightDic = new Dictionary<int, int>();

	public RectTransform m_transform;

	private float m_curMoveInfoTotalTime;

	private float m_curMoveInfoMoveTime;

	private float m_curMoveInfoCoolTime;

	public bool m_isStart;

	private MoveStep m_moveStep;

	private Vector3 m_deltaPos = new Vector3(0f, 0f, 0f);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	private FishMoveType MoveType => m_curMoveInfo.MoveType;

	public static FishGameFishActor CreateFishActor(ConfigDataFishInfo _1, Transform _1)
	{
		return null;
	}

	public void Init(ConfigDataFishInfo _1)
	{
		m_fishConf = _1;
		string text = "Fish1";
		if (m_fishConf.Rarity == Rarity.Rarity_SSR)
		{
			text = "Fish3";
		}
		else if (m_fishConf.Rarity == Rarity.Rarity_SR)
		{
			text = "Fish2";
		}
		m_ctrl.SetToUIStateExtra(text);
		m_random = new System.Random(Time.frameCount);
		m_weightDic.Clear();
		foreach (FishBehavior actionWeight in m_fishConf.ActionWeightList)
		{
			m_weightDic.Add(actionWeight.Id, actionWeight.Weight);
		}
		m_transform = gameObject.transform as RectTransform;
		m_energy = m_fishConf.Energy;
		m_moveDir = 1;
		m_minPos = 0f;
		m_maxPos = 100f;
		m_curMoveInfo = null;
		m_curMoveTime = 0f;
		m_curMoveStepTime = 0f;
		m_isStart = false;
	}

	public void StartGame()
	{
		m_isStart = true;
		m_curMoveTime = 0f;
		m_curMoveStepTime = 0f;
		GetRandomMoveInfo();
	}

	public void Stop()
	{
		m_isStart = false;
	}

	public void Tick(float _1)
	{
		OnTick(_1);
	}

	private void OnTick(float _1)
	{
		if (m_isStart && m_curMoveInfo != null)
		{
			m_curMoveTime += _1;
			if (m_curMoveTime <= m_curMoveInfoTotalTime)
			{
				UpdatePos(_1);
			}
			else
			{
				FishNextMove();
			}
		}
	}

	private void UpdatePos(float _1)
	{
		if (MoveType == FishMoveType.FishMoveType_Accelerate)
		{
			UpdateAccelerateMove(_1);
		}
		else if (MoveType == FishMoveType.FishMoveType_Wander)
		{
			UpdateWanderMove(_1);
		}
	}

	private void UpdateWanderMove(float _1)
	{
		if (m_moveStep == MoveStep.Move)
		{
			m_curMoveStepTime += _1;
			if (m_curMoveStepTime < m_curMoveInfoMoveTime)
			{
				switch (IsInRect())
				{
				case 1:
					m_moveDir = -1;
					break;
				case -1:
					m_moveDir = 1;
					break;
				}
				m_deltaPos.y = m_speed * _1 * (float)m_moveDir;
				m_transform.localPosition += m_deltaPos;
			}
			else
			{
				m_moveStep = MoveStep.Reset;
				m_curMoveStepTime = 0f;
			}
		}
		else
		{
			m_curMoveStepTime += _1;
			if (m_curMoveStepTime >= m_curMoveInfoCoolTime)
			{
				m_moveStep = MoveStep.Move;
				m_curMoveStepTime = 0f;
				m_moveDir = -m_moveDir;
			}
		}
	}

	private void UpdateAccelerateMove(float _1)
	{
		if (m_moveStep == MoveStep.Move)
		{
			m_curMoveStepTime += _1;
			if (m_curMoveStepTime < m_curMoveInfoMoveTime)
			{
				switch (IsInRect())
				{
				case 1:
					m_moveDir = -1;
					break;
				case -1:
					m_moveDir = 1;
					break;
				}
				m_speed += m_addSpeed * _1;
				m_deltaPos.y = m_speed * _1 * (float)m_moveDir;
				m_transform.localPosition += m_deltaPos;
			}
			else
			{
				m_moveStep = MoveStep.Reset;
				m_curMoveStepTime = 0f;
			}
		}
		else
		{
			m_curMoveStepTime += _1;
			if (m_curMoveStepTime >= m_curMoveInfoCoolTime)
			{
				m_moveStep = MoveStep.Move;
				m_curMoveStepTime = 0f;
			}
		}
	}

	private void FishNextMove()
	{
		m_curMoveTime = 0f;
		m_curMoveStepTime = 0f;
		m_random = new System.Random(Time.frameCount);
		m_moveDir = GetRandomDir();
		GetRandomMoveInfo();
		m_speed = (float)m_fishConf.MoveSpeed * ((float)m_curMoveInfo.SpeedRate / 1000f);
		m_addSpeed = (float)m_fishConf.AddSpeed * ((float)m_curMoveInfo.AddSpeedRate / 1000f);
		m_energy -= m_curMoveInfo.Energy;
		m_energy = ((m_energy > 0) ? m_energy : 0);
	}

	private void GetRandomMoveInfo()
	{
		int i = 0;
		ConfigDataFishMoveInfo configDataFishMoveInfo = ConfigDataLoader.Instance.GetConfigDataFishMoveInfo(101);
		for (; i <= 0; i++)
		{
			int randomBumberByAccumulateWeight = m_random.GetRandomBumberByAccumulateWeight(m_weightDic);
			configDataFishMoveInfo = ConfigDataLoader.Instance.GetConfigDataFishMoveInfo(randomBumberByAccumulateWeight);
			if (m_energy >= configDataFishMoveInfo.EnergyMin && m_energy <= configDataFishMoveInfo.EnergyMax)
			{
				break;
			}
		}
		m_curMoveInfo = configDataFishMoveInfo;
		m_curMoveInfoTotalTime = (float)m_curMoveInfo.TotalTime / 1000f;
		m_curMoveInfoMoveTime = (float)m_curMoveInfo.MoveTime / 1000f;
		m_curMoveInfoCoolTime = (float)m_curMoveInfo.CoolTime / 1000f;
		m_speed = (float)m_fishConf.MoveSpeed * ((float)m_curMoveInfo.SpeedRate / 1000f);
		m_addSpeed = (float)m_fishConf.AddSpeed * ((float)m_curMoveInfo.AddSpeedRate / 1000f);
	}

	private int IsInRect()
	{
		Vector2 anchoredPosition = m_transform.anchoredPosition;
		if (anchoredPosition.y <= 70f)
		{
			return -1;
		}
		if (anchoredPosition.y >= 510f)
		{
			return 1;
		}
		return 0;
	}

	private int GetRandomDir()
	{
		if (m_random.GetRandomNums(-101, 100, 1).get_Item(0) < 0)
		{
			return -1;
		}
		return 1;
	}
}
