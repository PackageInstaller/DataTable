using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;
using behaviac;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTalentLayerUIController : UIControllerBase
{
	private List<XuanYuanSwordTalentItemUIController> m_talentNoteList = new List<XuanYuanSwordTalentItemUIController>();

	private List<GameObject> m_talentNoteRootList = new List<GameObject>();

	private GameObject m_nodeObj;

	private const string m_lockState = "Black";

	private const string m_unlockState = "Gray";

	private const string m_allUnlockState = "Light";

	[AutoBind("./LineItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Lock/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockTipText;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./LineItem/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_layerNumText;

	public event Action<int> EventOnTalentNodeButtonClick;

	protected override void OnBindFiledsCompleted()
	{
	}

	public void Init(int p1, GameObject p2, Action<int> p3)
	{
		m_nodeObj = p2;
		m_talentNoteList.Clear();
		m_talentNoteRootList.Clear();
		m_talentNoteRootList.AddRange(m_itemRoot.GetChildren());
		for (int i = 0; i < m_talentNoteRootList.Count; i++)
		{
			if (i < p1)
			{
				m_talentNoteRootList.get_Item(i).SetActiveSafely(p2: true);
				m_talentNoteList.Add(GetOrCreateNodeCtrl(m_talentNoteRootList.get_Item(i)));
			}
			else
			{
				m_talentNoteRootList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
		EventOnTalentNodeButtonClick = null;
		EventOnTalentNodeButtonClick += p3;
	}

	private XuanYuanSwordTalentItemUIController GetOrCreateNodeCtrl(GameObject p1)
	{
		XuanYuanSwordTalentItemUIController componentInChildren = p1.GetComponentInChildren<XuanYuanSwordTalentItemUIController>();
		if (componentInChildren != null)
		{
			return componentInChildren;
		}
		XuanYuanSwordTalentItemUIController xuanYuanSwordTalentItemUIController = GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTalentItemUIController>(GameObjectInstanteUtil.Instantiate(m_nodeObj, p1.transform));
		xuanYuanSwordTalentItemUIController.Init(OnTalentNodeButtonClick);
		xuanYuanSwordTalentItemUIController.transform.localPosition = Vector3.zero;
		return xuanYuanSwordTalentItemUIController;
	}

	public void UpdateLayer(int p1, int p2, List<int> p3)
	{
		m_layerNumText.SetTextSafely(UIUtility.GetComplexChineseNumber(p1 + 1));
		if (p3.Count > m_talentNoteList.Count)
		{
			behaviac.Debug._0024TC("XuanYuanSwordTalentLayerUIController.UpdateLayer node root not enough");
		}
		bool flag = true;
		for (int i = 0; i < m_talentNoteList.Count; i++)
		{
			if (i >= p3.Count)
			{
				m_talentNoteList.get_Item(i).UpdateItem(0);
				m_talentNoteList.get_Item(i).SetActiveSafely(p2: false);
				continue;
			}
			m_talentNoteList.get_Item(i).SetActiveSafely(p2: true);
			m_talentNoteList.get_Item(i).UpdateItem(p3.get_Item(i));
			if (!m_talentNoteList.get_Item(i).IsAllUnlock)
			{
				flag = false;
			}
		}
		int num = GameStaticVar.gamePlayer._0024tVd();
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p4;
		if (num < p2)
		{
			p4 = "Black";
		}
		else
		{
			p4 = (flag ? "Light" : "Gray");
		}
		stateCtrl.SetToUIStateExtra(p4);
		m_lockTipText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XuanYuanSwordTalentUnlockTip), p2);
	}

	public void ShowLevelUpAni(int p1)
	{
		foreach (XuanYuanSwordTalentItemUIController talentNote in m_talentNoteList)
		{
			talentNote.ShowLevelUp(p1);
		}
	}

	public void SetTalentNodeSelected(int p1)
	{
		foreach (XuanYuanSwordTalentItemUIController talentNote in m_talentNoteList)
		{
			talentNote.SetSelected(p1);
		}
	}

	private void OnTalentNodeButtonClick(int p1)
	{
		if (EventOnTalentNodeButtonClick != null)
		{
			EventOnTalentNodeButtonClick(p1);
		}
	}
}
