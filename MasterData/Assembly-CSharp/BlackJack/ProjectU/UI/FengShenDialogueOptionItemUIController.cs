using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenDialogueOptionItemUIController : DialogOptionItemUIController
{
	private GameObjectPoolIns m_propPool;

	[AutoBind("./ItemLayout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propRoot;

	[AutoBind("./ItemLayout/ItemPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_propPrefab;

	public void UpdatePropInfo(int _1, int _1)
	{
		if (m_propPool == null)
		{
			m_propPool = new GameObjectPoolIns();
			m_propPool.Setup(m_propPrefab, m_propRoot);
		}
		m_propPool.Deactive();
		List<int> list = new List<int>();
		ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(_1);
		ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = null;
		if (configDataFengShenMapEventInfo.DialogSelectedEffects.IsIndexValid(_1))
		{
			configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(configDataFengShenMapEventInfo.DialogSelectedEffects.get_Item(_1));
			if (configDataFengShenEffectGroupInfo != null)
			{
				list.AddRange(configDataFengShenEffectGroupInfo.EffectIds);
			}
		}
		if (list.Count == 0)
		{
			m_propRoot.SetActiveSafely(_1: false);
			return;
		}
		m_propRoot.SetActiveSafely(_1: true);
		bool _2;
		if (configDataFengShenEffectGroupInfo != null && configDataFengShenEffectGroupInfo.ShowType == 0)
		{
			m_propPool.Allocate(out _2).GetComponent<CommonUIStateController>().SetToUIStateExtra("Secrete");
		}
		else if (configDataFengShenEffectGroupInfo != null && configDataFengShenEffectGroupInfo.ShowType == 1)
		{
			for (int i = 0; i < list.Count; i++)
			{
				ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(list.get_Item(i));
				if (configDataFengShenEffectInfo.FuncType == FengShenEffectType.FengShenEffectType_AddTrainingProperty)
				{
					GameObject gameObject = m_propPool.Allocate(out _2);
					CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
					Text component2 = gameObject.transform.Find("TitleTextGroup/PropText").GetComponent<Text>();
					CommonUIStateController component3 = gameObject.transform.Find("IncreaseGroup").GetComponent<CommonUIStateController>();
					Text component4 = gameObject.transform.Find("IncreaseGroup/NumText").GetComponent<Text>();
					component.SetToUIStateExtra("Prop");
					component2.SetTextSafely(FengShenEventUtil.GetPropStringByPropType((FengShenTrainingPropertyType)configDataFengShenEffectInfo.P1));
					component3.SetToUIStateExtra((configDataFengShenEffectInfo.P2 >= 0) ? "Increase" : "Decrease");
					component4.SetTextSafely((configDataFengShenEffectInfo.P2 >= 0) ? $"+{configDataFengShenEffectInfo.P2}" : configDataFengShenEffectInfo.P2.ToString());
				}
			}
		}
		else if (configDataFengShenEffectGroupInfo != null && configDataFengShenEffectGroupInfo.ShowType == 2)
		{
			m_propRoot.SetActiveSafely(_1: false);
		}
	}
}
