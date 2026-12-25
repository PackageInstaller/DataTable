using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainAssistantListUIController : UIControllerBase
{
	private int m_skillId;

	private FengShenTrainAssistantListItemUIController m_fixItemCtrl;

	private GameObjectPool<FengShenTrainAssistantListItemUIController> m_randomItemPool = new GameObjectPool<FengShenTrainAssistantListItemUIController>();

	private List<FengShenTrainAssistantListItemUIController> m_randomItemCtrlList = new List<FengShenTrainAssistantListItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./PatternerGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fixRoot;

	[AutoBind("./TopdayRandomGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_randomRoot;

	[AutoBind("./TopdayRandomGroup/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_randomItemObj;

	[AutoBind("./BottomGroup/AmountGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectCountText;

	[AutoBind("./BottomGroup/AmountGroup/NumText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectMaxCountText;

	[AutoBind("./BottomGroup/ConfirmSelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectButton;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	public event Action<int> EventOnSelectButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_fixItemCtrl = GameObjectUtility.AddControllerToGameObject<FengShenTrainAssistantListItemUIController>(m_fixRoot);
		m_fixItemCtrl.EventOnItemClick += OnAssistantItemClick;
		m_randomItemCtrlList.Clear();
		GameObjectUtility.AddControllerToGameObject<FengShenTrainAssistantListItemUIController>(m_randomItemObj);
		m_randomItemPool.Setup(m_randomItemObj, m_randomRoot);
		m_randomItemObj.SetActiveSafely(p2: false);
		SetButtonClickListener("m_selectButton", OnAssistantSelectButtonClick);
		SetButtonClickListener("m_backButton", OnBackButtonClick);
	}

	public void ShowOrClosePanel(bool p1, bool p2)
	{
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: true, (bool flag) =>
		{
			if (flag && !p1)
			{
				gameObject.SetActiveSafely(p2: false);
			}
		});
	}

	public void UpdatePanel(FengShenRoundInfo p1, FengShenTrainingInfo p2)
	{
		m_skillId = p2.UsedTrainingSkillId;
		if (p2.TrainingSkillIds.Count > 0)
		{
			if (m_skillId == 0)
			{
				m_skillId = p2.TrainingSkillIds.get_Item(0);
			}
			m_fixItemCtrl.SetActiveSafely(p2: true);
			m_fixItemCtrl.UpdateItem(p2.TrainingSkillIds.get_Item(0), p1.AssistId);
		}
		else
		{
			m_fixItemCtrl.SetActiveSafely(p2: false);
		}
		m_randomItemCtrlList.Clear();
		m_randomItemPool.Deactive();
		for (int i = 1; i < p2.TrainingSkillIds.Count; i++)
		{
			bool p3 = false;
			FengShenTrainAssistantListItemUIController fengShenTrainAssistantListItemUIController = m_randomItemPool.Allocate(out p3);
			if (p3)
			{
				fengShenTrainAssistantListItemUIController.Init();
				fengShenTrainAssistantListItemUIController.EventOnItemClick += OnAssistantItemClick;
			}
			fengShenTrainAssistantListItemUIController.UpdateItem(p2.TrainingSkillIds.get_Item(i), p1.AssistId);
			m_randomItemCtrlList.Add(fengShenTrainAssistantListItemUIController);
		}
		RefreshSelectState();
	}

	private void OnAssistantItemClick(int p1)
	{
		if (p1 != m_skillId)
		{
			m_skillId = p1;
		}
		else
		{
			m_skillId = 0;
		}
		RefreshSelectState();
	}

	private void RefreshSelectState()
	{
		if (m_fixItemCtrl.gameObject.activeSelf)
		{
			m_fixItemCtrl.SetSelect(m_skillId);
		}
		foreach (FengShenTrainAssistantListItemUIController randomItemCtrl in m_randomItemCtrlList)
		{
			if (randomItemCtrl.gameObject.activeSelf)
			{
				randomItemCtrl.SetSelect(m_skillId);
			}
		}
		m_selectCountText.SetTextSafely((m_skillId != 0) ? "1" : "0");
	}

	private void OnAssistantSelectButtonClick(UIControllerBase p1)
	{
		if (EventOnSelectButtonClick != null)
		{
			EventOnSelectButtonClick(m_skillId);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ShowOrClosePanel(p1: false, p2: false);
	}
}
