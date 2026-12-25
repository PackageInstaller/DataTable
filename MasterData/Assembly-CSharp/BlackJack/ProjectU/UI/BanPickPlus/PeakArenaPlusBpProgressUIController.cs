using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpProgressUIController : UIControllerBase
{
	private struct SingleStepData
	{
		public int banPickStepIdx;

		public bool isPickStep;

		public bool isBlue;

		public CommonUIStateController stepStateCtrl;
	}

	private GameObjectPool<CommonUIStateController> m_stepCtrlPool = new GameObjectPool<CommonUIStateController>();

	private List<SingleStepData> m_stepStates = new List<SingleStepData>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_progressRoot;

	[AutoBind("./Step1", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_stepProtoStateCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_stepCtrlPool.Setup(m_stepProtoStateCtrl.gameObject, m_progressRoot);
	}

	public void UpdateStepActiveStates()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.m_banPickSteps.Sum((PeakArenaBanPickData p1) => p1.operateNum) != m_stepStates.Count)
		{
			m_stepStates.Clear();
			m_stepCtrlPool.Deactive();
			for (int num = 0; num < currentProcess.m_banPickSteps.Length; num++)
			{
				PeakArenaBanPickData peakArenaBanPickData = currentProcess.m_banPickSteps[num];
				for (int num2 = 0; num2 < peakArenaBanPickData.operateNum; num2++)
				{
					m_stepStates.Add(new SingleStepData
					{
						banPickStepIdx = num,
						isPickStep = peakArenaBanPickData.isPickOperation,
						isBlue = peakArenaBanPickData.isFirstHand,
						stepStateCtrl = m_stepCtrlPool.Allocate()
					});
				}
			}
		}
		foreach (SingleStepData stepState in m_stepStates)
		{
			SetStepState(stepState.stepStateCtrl, stepState.isBlue, stepState.isPickStep, stepState.banPickStepIdx == currentProcess.m_currentBanPickStep);
		}
	}

	private void SetStepState(CommonUIStateController p1, bool p2, bool p3, bool p4)
	{
		string p5;
		if (p2)
		{
			if (p3)
			{
				p5 = (p4 ? "Activate3" : "Normal3");
			}
			else
			{
				p5 = (p4 ? "Activate2" : "Normal2");
			}
		}
		else if (p3)
		{
			p5 = (p4 ? "Activate4" : "Normal4");
		}
		else
		{
			p5 = (p4 ? "Activate1" : "Normal1");
		}
		p1.SetToUIStateExtra(p5);
	}
}
