using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class GuildResearchSkillTreeItemUIController : UIControllerBase
{
	private GuildResearchNodeInfo m_nodeInfo;

	private int m_itemId = -1;

	private GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType m_currentType;

	private List<GameObject> m_branchLists = new List<GameObject>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_itemSelectCommonUIStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rootGameObject;

	[AutoBind("./ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_itemStateCommonUIStateController;

	[AutoBind("./ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_ItemButtonEx;

	[AutoBind("./ItemButton1/Centerimage/EffectPattern/CircleImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_circleImage;

	[AutoBind("./ItemButton1/Centerimage/EffectPattern/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./ItemButton1/RecommendText", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_recommendText;

	[AutoBind("./ItemButton1/AmountGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_amountGroup;

	[AutoBind("./ItemButton1/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_LevelText;

	[AutoBind("./ItemButton1/FrameBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_frameCommonUIStateController;

	public Vector3 ItemPosition => m_rootGameObject.GetComponent<RectTransform>().position;

	public int ItemId => m_itemId;

	public GuildResearchNodeInfo NodeInfo => m_nodeInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		foreach (GameObject child in m_rootGameObject.GetChildren())
		{
			if (child.name.Contains("Branch"))
			{
				m_branchLists.Add(child);
			}
		}
	}

	public void SetToSelect(bool p1)
	{
		m_itemSelectCommonUIStateController.SetToUIStateExtra(p1 ? "Selected" : "Normal");
	}

	public UIProcess ActivateEffectUIProcess()
	{
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		list.Add(new UIPlayingEffectInfo(m_itemStateCommonUIStateController, "Active"));
		foreach (GameObject branchList in m_branchLists)
		{
			CommonUIStateController component = branchList.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				list.Add(new UIPlayingEffectInfo(component, "Activate"));
			}
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, list.ToArray());
	}

	public void UpdateItem(GuildResearchNodeInfo p1)
	{
		if (p1 != null)
		{
			m_nodeInfo = p1;
			m_itemId = p1.m_nodeId;
			m_iconImage.sprite = AssetUtility.GetSprite(p1.m_configDataInfo.IconPath);
			m_LevelText.text = ((p1.m_statusType == GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.FullLevel) ? p1.MaxLevel.ToString() : (p1.CurrentLevel + "/" + p1.MaxLevel));
			m_circleImage.fillAmount = (float)p1.CurrentExp / (float)p1.CurrentLevelMaxExp;
			switch (p1.m_statusType)
			{
			case GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.NotOpen:
				SetIconNotOpen();
				break;
			case GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.FullLevel:
			case GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.Open:
				SetIconOpen();
				break;
			case GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.CanOpen:
				SetIconCanResearch();
				break;
			}
			m_recommendText.SetActiveSafely(p1.m_isRecommend);
		}
	}

	private void SetIconOpen()
	{
		m_itemStateCommonUIStateController.SetToUIStateExtra("Open");
		m_frameCommonUIStateController.SetToUIStateExtra("Unlock");
		foreach (GameObject branchList in m_branchLists)
		{
			GameObject gameObject = branchList.FindChild("ActiveGroup1");
			if ((bool)gameObject)
			{
				gameObject.SetActive(value: true);
			}
		}
		m_amountGroup.SetActive(value: true);
	}

	private void SetIconCanResearch()
	{
		m_itemStateCommonUIStateController.SetToUIStateExtra("CanResearch");
		m_frameCommonUIStateController.SetToUIStateExtra("Unlock");
		foreach (GameObject branchList in m_branchLists)
		{
			GameObject gameObject = branchList.FindChild("ActiveGroup1");
			if ((bool)gameObject)
			{
				gameObject.SetActive(value: false);
			}
		}
		m_amountGroup.SetActive(value: true);
	}

	private void SetIconNotOpen()
	{
		m_itemStateCommonUIStateController.SetToUIStateExtra("NotOpen");
		m_frameCommonUIStateController.SetToUIStateExtra("Lock");
		foreach (GameObject branchList in m_branchLists)
		{
			GameObject gameObject = branchList.FindChild("ActiveGroup1");
			if ((bool)gameObject)
			{
				gameObject.SetActive(value: false);
			}
		}
		m_amountGroup.SetActive(value: false);
	}

	[ContextMenu("播放升级动画")]
	private void PlayActivateAnim()
	{
		ActivateEffectUIProcess().Start();
	}
}
