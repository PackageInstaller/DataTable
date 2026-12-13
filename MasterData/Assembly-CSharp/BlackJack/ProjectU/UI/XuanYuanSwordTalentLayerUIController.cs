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

	public void Init(int _1, GameObject _1, Action<int> _1)
	{
		m_nodeObj = _1;
		m_talentNoteList.Clear();
		m_talentNoteRootList.Clear();
		m_talentNoteRootList.AddRange(m_itemRoot.GetChildren());
		for (int i = 0; i < m_talentNoteRootList.Count; i++)
		{
			if (i < _1)
			{
				m_talentNoteRootList.get_Item(i).SetActiveSafely(_1: true);
				m_talentNoteList.Add(GetOrCreateNodeCtrl(m_talentNoteRootList.get_Item(i)));
			}
			else
			{
				m_talentNoteRootList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
		EventOnTalentNodeButtonClick = null;
		EventOnTalentNodeButtonClick += _1;
	}

	private XuanYuanSwordTalentItemUIController GetOrCreateNodeCtrl(GameObject _1)
	{
		XuanYuanSwordTalentItemUIController componentInChildren = _1.GetComponentInChildren<XuanYuanSwordTalentItemUIController>();
		if (componentInChildren != null)
		{
			return componentInChildren;
		}
		XuanYuanSwordTalentItemUIController xuanYuanSwordTalentItemUIController = GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTalentItemUIController>(GameObjectInstanteUtil.Instantiate(m_nodeObj, _1.transform));
		xuanYuanSwordTalentItemUIController.Init(OnTalentNodeButtonClick);
		xuanYuanSwordTalentItemUIController.transform.localPosition = Vector3.zero;
		return xuanYuanSwordTalentItemUIController;
	}

	public void UpdateLayer(int _1, int _1, List<int> _1)
	{
		m_layerNumText.SetTextSafely(UIUtility.GetComplexChineseNumber(_1 + 1));
		if (_1.Count > m_talentNoteList.Count)
		{
			behaviac.Debug._0024TC("XuanYuanSwordTalentLayerUIController.UpdateLayer node root not enough");
		}
		bool flag = true;
		for (int i = 0; i < m_talentNoteList.Count; i++)
		{
			if (i >= _1.Count)
			{
				m_talentNoteList.get_Item(i).UpdateItem(0);
				m_talentNoteList.get_Item(i).SetActiveSafely(_1: false);
				continue;
			}
			m_talentNoteList.get_Item(i).SetActiveSafely(_1: true);
			m_talentNoteList.get_Item(i).UpdateItem(_1.get_Item(i));
			if (!m_talentNoteList.get_Item(i).IsAllUnlock)
			{
				flag = false;
			}
		}
		int num = GameStaticVar.gamePlayer._0024rUd();
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (num < _1)
		{
			text = "Black";
		}
		else
		{
			text = (flag ? "Light" : "Gray");
		}
		stateCtrl.SetToUIStateExtra(text);
		m_lockTipText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XuanYuanSwordTalentUnlockTip), _1);
	}

	public void ShowLevelUpAni(int _1)
	{
		foreach (XuanYuanSwordTalentItemUIController talentNote in m_talentNoteList)
		{
			talentNote.ShowLevelUp(_1);
		}
	}

	public void SetTalentNodeSelected(int _1)
	{
		foreach (XuanYuanSwordTalentItemUIController talentNote in m_talentNoteList)
		{
			talentNote.SetSelected(_1);
		}
	}

	private void OnTalentNodeButtonClick(int _1)
	{
		if (EventOnTalentNodeButtonClick != null)
		{
			EventOnTalentNodeButtonClick(_1);
		}
	}
}
