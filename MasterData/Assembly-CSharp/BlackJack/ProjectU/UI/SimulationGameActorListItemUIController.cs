using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameActorListItemUIController : ScrollItemBaseUIController
{
	public Action<int> EventOnActorClick;

	private int m_actorId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_actorWorkState;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_actorIcon;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_actorPropertyGroup;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_actorNameText;

	[AutoBind("./PerformImage/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_tuneNameText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_clickButton;

	[AutoBind("./Recruitment", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_recruitment;

	public void UpdateItem(int _1)
	{
		UpdateItemCommon(_1);
		SimulationGameTuneTitleInfo simulationGameTuneTitleInfo = SimulationGameUtility.FindActorTune(_1);
		m_actorWorkState.SetToUIStateExtra((simulationGameTuneTitleInfo == null) ? "Free" : "Work");
		if (simulationGameTuneTitleInfo != null)
		{
			m_tuneNameText.SetTextSafely(simulationGameTuneTitleInfo.Conf.Name);
		}
		m_recruitment.SetActiveSafely(_1: false);
	}

	public void UpdateItemFromActorList(int _1)
	{
		UpdateItemCommon(_1);
		m_actorWorkState.SetToUIStateExtra("Free");
		bool flag = SimulationGameUtility.GetSimulationGameInfo()?.RecuritActorIds.Contains(_1) ?? false;
		m_recruitment.SetActiveSafely(flag);
	}

	public void ClearItem()
	{
		m_actorId = 0;
		if (m_actorIcon != null)
		{
			m_actorIcon.sprite = null;
		}
		if (m_actorNameText != null)
		{
			m_actorNameText.text = string.Empty;
		}
	}

	public int GetActorId()
	{
		return m_actorId;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_clickButton != null)
		{
			m_clickButton.onClick.AddListener(OnActorClickHandler);
		}
	}

	private void OnActorClickHandler()
	{
		if (m_actorId > 0)
		{
			EventOnActorClick?.Invoke(m_actorId);
		}
	}

	private void UpdateItemCommon(int _1)
	{
		m_actorId = _1;
		ConfigDataSimulationGameActorInfo configDataSimulationGameActorInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(_1);
		if (configDataSimulationGameActorInfo == null)
		{
			return;
		}
		m_actorIcon.SetSpriteSafely(UIUtility.GetPlayerHeadIconImageName(configDataSimulationGameActorInfo.CharId));
		m_actorNameText.SetTextSafely(configDataSimulationGameActorInfo.Name);
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_actorPropertyGroup.gameObject, m_actorPropertyGroup.childCount);
		for (int i = 0; i < m_actorPropertyGroup.childCount && i < configDataSimulationGameActorInfo.Tags.Count; i++)
		{
			Transform child = m_actorPropertyGroup.GetChild(i);
			CommonUIStateController commonUIStateController = ((null != child) ? child.GetComponent<CommonUIStateController>() : null);
			if (commonUIStateController != null)
			{
				commonUIStateController.SetToUIStateExtra(((int)configDataSimulationGameActorInfo.Tags.get_Item(i)).ToString());
			}
		}
		for (int j = configDataSimulationGameActorInfo.Tags.Count; j < m_actorPropertyGroup.childCount; j++)
		{
			Transform child2 = m_actorPropertyGroup.GetChild(j);
			CommonUIStateController commonUIStateController2 = ((null != child2) ? child2.GetComponent<CommonUIStateController>() : null);
			if (commonUIStateController2 != null)
			{
				commonUIStateController2.SetToUIStateExtra("5");
			}
		}
	}
}
