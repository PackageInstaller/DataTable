using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameMainIncomeTipUIController : UIControllerBase
{
	private class IncomeTipInfo
	{
		public SimulationGameUtil.EmotionSpawnInfo Info;

		public float DelayTime;

		public float ShowTime;
	}

	private bool m_sendingEnd;

	[AutoBind("./ScoreGroup/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_tipContainer;

	private const float m_showDelay = 0.2f;

	private const float m_showDuration = 2f;

	private List<SimulationGameMainIncomeTipItemUIController> m_tipControllers;

	private Queue<IncomeTipInfo> m_pendingTips = new Queue<IncomeTipInfo>();

	public event Action EventOnPerformanceEnd;

	public void ShowIncomeTip(SimulationGameUtil.EmotionSpawnInfo _1)
	{
		IncomeTipInfo item = new IncomeTipInfo
		{
			Info = _1,
			DelayTime = 0.2f,
			ShowTime = 2f
		};
		m_pendingTips.Enqueue(item);
	}

	public void OnUpdate(float _1)
	{
		UpdatePendingTips(_1);
		UpdateActiveTips(_1);
	}

	public void ClearAllTips()
	{
		m_pendingTips.Clear();
		if (m_tipControllers == null)
		{
			return;
		}
		foreach (SimulationGameMainIncomeTipItemUIController tipController in m_tipControllers)
		{
			tipController.gameObject.SetActive(value: false);
		}
	}

	public bool ShowingTips()
	{
		if (m_pendingTips.Count > 0)
		{
			return true;
		}
		foreach (SimulationGameMainIncomeTipItemUIController tipController in m_tipControllers)
		{
			if (tipController.IsActive)
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tipControllers = new List<SimulationGameMainIncomeTipItemUIController>();
		for (int i = 0; i < m_tipContainer.childCount; i++)
		{
			GameObject gameObject = m_tipContainer.GetChild(i).gameObject;
			SimulationGameMainIncomeTipItemUIController simulationGameMainIncomeTipItemUIController = GameObjectUtility.AddControllerToGameObject<SimulationGameMainIncomeTipItemUIController>(gameObject);
			if (simulationGameMainIncomeTipItemUIController != null)
			{
				simulationGameMainIncomeTipItemUIController.EventOnHide += OnTipHide;
				m_tipControllers.Add(simulationGameMainIncomeTipItemUIController);
				gameObject.SetActive(value: false);
			}
		}
	}

	private void UpdatePendingTips(float _1)
	{
		foreach (IncomeTipInfo pendingTip in m_pendingTips)
		{
			pendingTip.DelayTime -= _1;
		}
		int num = 0;
		int count = m_tipControllers.Count;
		while (m_pendingTips.Count > 0 && num < count)
		{
			num++;
			IncomeTipInfo incomeTipInfo = m_pendingTips.Peek();
			if (incomeTipInfo.DelayTime <= 0f && GetAvailableTipController() != null)
			{
				m_pendingTips.Dequeue();
				ShowTipNow(incomeTipInfo);
			}
		}
	}

	private void UpdateActiveTips(float _1)
	{
		foreach (SimulationGameMainIncomeTipItemUIController tipController in m_tipControllers)
		{
			if (tipController.IsActive)
			{
				tipController.OnUpdate(_1);
			}
		}
	}

	private void ShowTipNow(IncomeTipInfo _1)
	{
		SimulationGameMainIncomeTipItemUIController availableTipController = GetAvailableTipController();
		if (availableTipController != null)
		{
			availableTipController.gameObject.SetActive(value: true);
			availableTipController.transform.SetAsLastSibling();
			availableTipController.Show(_1.Info, _1.ShowTime);
		}
	}

	private SimulationGameMainIncomeTipItemUIController GetAvailableTipController()
	{
		foreach (SimulationGameMainIncomeTipItemUIController tipController in m_tipControllers)
		{
			if (!tipController.IsActive && !tipController.gameObject.activeSelf)
			{
				return tipController;
			}
		}
		return null;
	}

	private void OnTipHide(SimulationGameMainIncomeTipItemUIController _1)
	{
		_1.gameObject.SetActive(value: false);
	}
}
