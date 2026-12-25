using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTalentItemUIController : UIControllerBase
{
	private int m_talentNodeId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ImageSelected", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	[AutoBind("./Num/TextNUM", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	public bool IsAllUnlock { get; set; }

	public int Level { get; set; }

	public event Action<int> EventOnButtonClick;

	public void Init(Action<int> p1)
	{
		m_button.onClick.RemoveAllListeners();
		m_button.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
		EventOnButtonClick += p1;
	}

	public void UpdateItem(int p1)
	{
		m_talentNodeId = p1;
		ConfigDataClimbTowerTalentTreeNodeInfo configDataClimbTowerTalentTreeNodeInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentTreeNodeInfo(p1);
		if (configDataClimbTowerTalentTreeNodeInfo == null)
		{
			IsAllUnlock = false;
			Level = 0;
			return;
		}
		m_icon.sprite = AssetUtility.GetSprite(configDataClimbTowerTalentTreeNodeInfo.ImagePath);
		Level = XuanYuanSwordTalentTreeUIUtil.GetTalentNodeLevel(p1);
		bool flag = configDataClimbTowerTalentTreeNodeInfo.UsedTalentPoints > GameStaticVar.gamePlayer._0024tVd();
		bool flag2 = Level > 0;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p2;
		if (flag)
		{
			p2 = "Black";
		}
		else
		{
			p2 = (flag2 ? "Light" : "Gray");
		}
		stateCtrl.SetToUIStateExtra(p2);
		m_text.text = $"{Level}/{configDataClimbTowerTalentTreeNodeInfo.TalentIDList.Count}";
		IsAllUnlock = Level == configDataClimbTowerTalentTreeNodeInfo.TalentIDList.Count;
	}

	public void SetSelected(int p1)
	{
		m_selectObj.SetActiveSafely(p1 == m_talentNodeId && m_talentNodeId != 0);
	}

	public void ShowLevelUp(int p1)
	{
		if (m_talentNodeId == p1)
		{
			m_stateCtrl.SetToUIStateExtra("Active");
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_talentNodeId);
		}
	}
}
