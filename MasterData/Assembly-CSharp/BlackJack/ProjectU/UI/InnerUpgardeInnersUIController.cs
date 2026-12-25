using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class InnerUpgardeInnersUIController : MonoBehaviour
{
	public InnerUpgardeInnerUIController m_branch1;

	public InnerUpgardeInnerUIController m_main;

	public InnerUpgardeInnerUIController m_branch2;

	public CanvasGroup m_canvasGroup;

	public RectTransform m_root;

	public CommonUIStateController m_stateCtrl;

	public event Action<InnerPowerBranch> EventOnBranchClick;

	private void Awake()
	{
		m_branch1 = transform.Find("Root/ButtonGroup/Top").gameObject.AddComponent<InnerUpgardeInnerUIController>();
		m_main = transform.Find("Root/ButtonGroup/Middle").gameObject.AddComponent<InnerUpgardeInnerUIController>();
		m_branch2 = transform.Find("Root/ButtonGroup/Buttom").gameObject.AddComponent<InnerUpgardeInnerUIController>();
		m_root = transform.Find("Root").GetComponent<RectTransform>();
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_canvasGroup = transform.GetComponent<CanvasGroup>();
		m_branch1.EventOnBranchClick += BranchClickListner;
		m_main.EventOnBranchClick += BranchClickListner;
		m_branch2.EventOnBranchClick += BranchClickListner;
	}

	public void UpdateView(int p1, InnerPowerBranch p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo != null)
		{
			m_branch1.UpdateView(InnerPowerBranch.InnerPowerBranch_Support1, configDataInnerPowerInfo.Support1, p1, p2);
			m_main.UpdateView(InnerPowerBranch.InnerPowerBranch_Main, configDataInnerPowerInfo.Main, p1, p2);
			m_branch2.UpdateView(InnerPowerBranch.InnerPowerBranch_Support2, configDataInnerPowerInfo.Support2, p1, p2);
		}
	}

	public void FadeInOut(int p1)
	{
		string p2 = p1 switch
		{
			1 => "InOperation", 
			0 => "Normal", 
			_ => "Out", 
		};
		bool p3 = p1 == 0;
		m_stateCtrl.SetToUIStateExtra(p2, p2: false, p3: false);
		m_branch1.FadeInOut(p3);
		m_main.FadeInOut(p3);
		m_branch2.FadeInOut(p3);
	}

	private void BranchClickListner(InnerPowerBranch p1)
	{
		if (EventOnBranchClick != null)
		{
			EventOnBranchClick(p1);
		}
	}
}
