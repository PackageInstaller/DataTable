using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_AttributeDetails : UIBase
{
	[Header("底部按钮")]
	public DEffect_Toggle dEffect_Toggle;

	[Header("职业")]
	public Transform trans_careerPanel;

	public Transform trans_careerItem;

	public Transform trans_careerGrid;

	public UIGrid grid_career;

	[Header("元素")]
	public Transform trans_elementPanel;

	public Transform trans_elementItem;

	public Transform trans_elementGrid;

	public Transform trans_elementRelation;

	public UILayoutTable grid_element;

	[Header("元素反应")]
	public Transform trans_elementReactionPanel;

	public Transform trans_elementReactionItem;

	public Transform trans_elementReactionGrid;

	public UILayoutTable grid_elementReaction;

	private int _currPage;

	private Buddy _currBuddy;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_AttributeDetails_InitPanel>(InitPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_AttributeDetails_InitPanel>(InitPanel);
	}

	public void InitPanel(int page, Buddy buddy)
	{
		_currPage = page;
		_currBuddy = buddy;
		JumpPage();
	}

	public void RefreshCareerPanel()
	{
		GLMisc.SetActive(trans_careerPanel, in_enable: true);
		GLMisc.SetActive(trans_elementPanel, in_enable: false);
		GLMisc.SetActive(trans_elementReactionPanel, in_enable: false);
		GLMisc.HideAllChild(trans_careerGrid);
		List<GameData_AttributeDetails> attributeDetails = DataMisc.GetAttributeDetails(AttributeRuleType.Career);
		for (int i = 0; i < attributeDetails.Count; i++)
		{
			GameData_AttributeDetails gameData_AttributeDetails = attributeDetails.get_Item(i);
			if (gameData_AttributeDetails != null)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(trans_careerGrid, gameData_AttributeDetails.Name, trans_careerItem);
				if (childWithClone != null)
				{
					childWithClone.GetComponent<UIComponent_CareerDetail>()?.InitData(gameData_AttributeDetails, _currBuddy);
				}
			}
		}
		grid_career.Reposition();
	}

	public void RefreshElementPanel()
	{
		GLMisc.SetActive(trans_careerPanel, in_enable: false);
		GLMisc.SetActive(trans_elementPanel, in_enable: true);
		GLMisc.SetActive(trans_elementReactionPanel, in_enable: false);
		GLMisc.SetActive(trans_elementItem, in_enable: false);
		List<GameData_AttributeDetails> attributeDetails = DataMisc.GetAttributeDetails(AttributeRuleType.Element);
		for (int i = 0; i < attributeDetails.Count; i++)
		{
			GameData_AttributeDetails gameData_AttributeDetails = attributeDetails.get_Item(i);
			if (gameData_AttributeDetails != null)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(trans_elementGrid, gameData_AttributeDetails.Name, trans_elementItem);
				if (childWithClone != null)
				{
					childWithClone.GetComponent<UIComponent_ElementDetail>()?.InitData(gameData_AttributeDetails, _currBuddy);
				}
			}
		}
		trans_elementRelation.SetAsLastSibling();
		grid_element.Reposition();
	}

	public void RefreshElementReactionPanel()
	{
		GLMisc.SetActive(trans_careerPanel, in_enable: false);
		GLMisc.SetActive(trans_elementPanel, in_enable: false);
		GLMisc.SetActive(trans_elementReactionPanel, in_enable: true);
		GLMisc.HideAllChild(trans_elementReactionGrid);
		List<GameData_AttributeDetails> attributeDetails = DataMisc.GetAttributeDetails(AttributeRuleType.ElementReaction);
		for (int i = 0; i < attributeDetails.Count; i++)
		{
			GameData_AttributeDetails gameData_AttributeDetails = attributeDetails.get_Item(i);
			if (gameData_AttributeDetails != null)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(trans_elementReactionGrid, gameData_AttributeDetails.Name, trans_elementReactionItem);
				if (childWithClone != null)
				{
					childWithClone.GetComponent<UIComponent_ElementReactionDetail>()?.InitData(gameData_AttributeDetails, _currBuddy);
				}
			}
		}
		grid_elementReaction.Reposition();
	}

	private void JumpPage()
	{
		switch (_currPage)
		{
		default:
			CallBack_ClickCareer();
			break;
		case 1:
			CallBack_ClickElement();
			break;
		case 2:
			CallBack_ClickElementReaction();
			break;
		}
	}

	public void CallBack_ClickCareer()
	{
		dEffect_Toggle.SwitchTo(0, RefreshCareerPanel);
	}

	public void CallBack_ClickElement()
	{
		dEffect_Toggle.SwitchTo(1, RefreshElementPanel);
	}

	public void CallBack_ClickElementReaction()
	{
		dEffect_Toggle.SwitchTo(2, RefreshElementReactionPanel);
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
