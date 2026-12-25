using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FengShenEventDialoguePropUIController : UIControllerBase
{
	private Action m_endAction;

	private List<FengShenEventDialoguePropItemUIController> m_propItemList = new List<FengShenEventDialoguePropItemUIController>();

	private FengShenEventDialogueMoraleItemUIController m_moraleCtrl;

	[AutoBind("./LeftTopGroup/Morale", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_moraleRoot;

	[AutoBind("./LeftTopGroup/PropRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		FengShenEventUtil.InitPropCtrl(m_propRoot, m_propItemList);
		for (int i = 0; i < m_propItemList.Count; i++)
		{
			m_propItemList.get_Item(i).Init((FengShenTrainingPropertyType)(i + 1));
		}
		m_moraleCtrl = GameObjectUtility.AddControllerToGameObject<FengShenEventDialogueMoraleItemUIController>(m_moraleRoot);
	}

	public void UpdatePanel()
	{
		for (int i = 0; i < m_propItemList.Count; i++)
		{
			m_propItemList.get_Item(i).UpdateItem();
		}
		m_moraleCtrl.UpdateItem();
	}

	public void PlayPropChangeEffect(int p1, int p2, Action p3)
	{
		List<int> list = new List<int>();
		ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(p1);
		if (configDataFengShenMapEventInfo.DialogSelectedEffects.IsIndexValid(p2))
		{
			ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(configDataFengShenMapEventInfo.DialogSelectedEffects.get_Item(p2));
			if (configDataFengShenEffectGroupInfo != null)
			{
				list.AddRange(configDataFengShenEffectGroupInfo.EffectIds);
			}
		}
		FengShenTrainingInfo trainingInfo = FengShenEventUtil.GetTrainingInfo();
		int num = list?.Count ?? 0;
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(list.get_Item(i));
			if (configDataFengShenEffectInfo.FuncType == FengShenEffectType.FengShenEffectType_AddTrainingProperty)
			{
				num2 = 0.8f;
				if (configDataFengShenEffectInfo.P1 == 5)
				{
					m_moraleCtrl.PlayChangeEffect(trainingInfo.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale) + configDataFengShenEffectInfo.P2);
				}
				else
				{
					m_propItemList.get_Item(configDataFengShenEffectInfo.P1 - 1).PlayIncreaseEffect(trainingInfo.Properties.get_Item((FengShenTrainingPropertyType)configDataFengShenEffectInfo.P1) + configDataFengShenEffectInfo.P2);
				}
			}
		}
		if (num2 < float.Epsilon)
		{
			p3?.Invoke();
			return;
		}
		if (m_endAction != null)
		{
			m_endAction();
		}
		m_endAction = p3;
		CancelInvoke("OnTimeUpEnd");
		Invoke("OnTimeUpEnd", num2);
	}

	private void OnTimeUpEnd()
	{
		Action endAction = m_endAction;
		m_endAction = null;
		endAction?.Invoke();
	}
}
