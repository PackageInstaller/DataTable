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
		m_randomItemObj.SetActiveSafely(_1: false);
		SetButtonClickListener("m_selectButton", OnAssistantSelectButtonClick);
		SetButtonClickListener("m_backButton", OnBackButtonClick);
	}

	public void ShowOrClosePanel(bool _1, bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1: true, (bool flag) =>
		{
			if (flag && !_1)
			{
				gameObject.SetActiveSafely(_1: false);
			}
		});
	}

	public void UpdatePanel(FengShenRoundInfo _1, FengShenTrainingInfo _1)
	{
		m_skillId = _1.UsedTrainingSkillId;
		if (_1.TrainingSkillIds.Count > 0)
		{
			if (m_skillId == 0)
			{
				m_skillId = _1.TrainingSkillIds.get_Item(0);
			}
			m_fixItemCtrl.SetActiveSafely(_1: true);
			m_fixItemCtrl.UpdateItem(_1.TrainingSkillIds.get_Item(0), _1.AssistId);
		}
		else
		{
			m_fixItemCtrl.SetActiveSafely(_1: false);
		}
		m_randomItemCtrlList.Clear();
		m_randomItemPool.Deactive();
		for (int i = 1; i < _1.TrainingSkillIds.Count; i++)
		{
			bool _2 = false;
			FengShenTrainAssistantListItemUIController fengShenTrainAssistantListItemUIController = m_randomItemPool.Allocate(out _2);
			if (_2)
			{
				fengShenTrainAssistantListItemUIController.Init();
				fengShenTrainAssistantListItemUIController.EventOnItemClick += OnAssistantItemClick;
			}
			fengShenTrainAssistantListItemUIController.UpdateItem(_1.TrainingSkillIds.get_Item(i), _1.AssistId);
			m_randomItemCtrlList.Add(fengShenTrainAssistantListItemUIController);
		}
		RefreshSelectState();
	}

	private void OnAssistantItemClick(int _1)
	{
		if (_1 != m_skillId)
		{
			m_skillId = _1;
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

	private void OnAssistantSelectButtonClick(UIControllerBase _1)
	{
		if (EventOnSelectButtonClick != null)
		{
			EventOnSelectButtonClick(m_skillId);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ShowOrClosePanel(false, false);
	}
}
