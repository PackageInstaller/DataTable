using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmIntelligenceUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scroll;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemParent;

	[AutoBind("./Detail/ScrollView/Viewport/Content/PartRoot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	public ConfigDataChasmNodeInfo m_nodeConfig { get; private set; }

	public event Action<ConfigDataChasmNodeInfo> EventOnInformationNodeBtnClick;

	public event Action EventOnClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_item.AddComponent<ChasmIntelligenceItemUIController>();
		m_closeBtn.onClick.AddListener(OnCloseBtnClick);
	}

	public void Show(ConfigDataChasmNodeInfo p1, bool p2 = true)
	{
		m_nodeConfig = p1;
		m_stateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		if (p2)
		{
			m_scroll.verticalNormalizedPosition = 1f;
		}
		int num = p1?.NodeParam.Count ?? 0;
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemParent, num);
		for (int i = 0; i < num; i++)
		{
			ChasmIntelligenceItemUIController chasmIntelligenceItemUIController = null;
			if (i < m_itemParent.transform.childCount)
			{
				chasmIntelligenceItemUIController = m_itemParent.transform.GetChild(i).GetComponent<ChasmIntelligenceItemUIController>();
			}
			if (null == chasmIntelligenceItemUIController)
			{
				chasmIntelligenceItemUIController = GameObjectInstanteUtil.Instantiate(m_item, m_itemParent.transform, p3: false).GetComponent<ChasmIntelligenceItemUIController>();
			}
			chasmIntelligenceItemUIController.UpdateNode(ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(p1.NodeParam.get_Item(i)), OnEventConfirmBtnClick);
		}
	}

	private void OnEventConfirmBtnClick(ConfigDataChasmNodeInfo p1)
	{
		if (EventOnInformationNodeBtnClick != null)
		{
			EventOnInformationNodeBtnClick(p1);
		}
	}

	private void OnCloseBtnClick()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}
}
