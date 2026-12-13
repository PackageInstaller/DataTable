using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RecCombineUIController : UIControllerBase
{
	public Action actionOnClose;

	public Action<int> actionOnInfo;

	private int m_selectedEyeCharId;

	private List<RecCombineGroupUIController> m_showingGroupCtrls = new List<RecCombineGroupUIController>();

	private GameObjectPool<RecCombineGroupUIController> m_recGroupPool = new GameObjectPool<RecCombineGroupUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/CircleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_infoBtn;

	[AutoBind("./Detail/LeftGroup/TuijianScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_recListScrollRect;

	[AutoBind("./Detail/LeftGroup/TuijianScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recListRoot;

	[AutoBind("./Detail/LeftGroup/TuijianScrollView/Viewport/Content/TuiJian", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recGroupItem;

	[AutoBind("./Detail/RightGroup/TopTextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recReason;

	[AutoBind("./Detail/RightGroup/TextScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitedPlayPattern;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_recGroupPool.Setup(m_recGroupItem, m_recListRoot);
		m_recGroupItem.SetActiveSafely(_1: false);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_infoBtn.AddClickListener(OnInfoBtnClick);
	}

	public void ShowRecGroups(List<int> _1)
	{
		m_recListScrollRect.verticalNormalizedPosition = 1f;
		m_recGroupPool.Deactive();
		m_showingGroupCtrls.Clear();
		foreach (int item in _1)
		{
			RecCombineGroupUIController recCombineGroupUIController = m_recGroupPool.Allocate();
			m_showingGroupCtrls.Add(recCombineGroupUIController);
			recCombineGroupUIController.ActionOnSelectGroup = OnSelectGroup;
			recCombineGroupUIController.UpdateRecGroup(item);
		}
		OnSelectGroup(_1.FirstOrDefault());
		m_mainState.SetToUIStateExtra("Show");
	}

	public void Close(Action _1)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (actionOnClose != null)
		{
			actionOnClose();
		}
	}

	private void OnInfoBtnClick()
	{
		if (actionOnInfo != null)
		{
			actionOnInfo(m_selectedEyeCharId);
		}
	}

	private void OnSelectGroup(int _1)
	{
		ConfigDataRecommendCombineInfo configDataRecommendCombineInfo = ConfigDataLoader.Instance.GetConfigDataRecommendCombineInfo(_1);
		if (configDataRecommendCombineInfo == null)
		{
			m_recReason.SetTextSafely(string.Empty);
			m_suitedPlayPattern.SetTextSafely(string.Empty);
			return;
		}
		m_selectedEyeCharId = configDataRecommendCombineInfo.RecHeroList.ToList().FirstOrDefault((int num) => ConfigDataLoader.Instance.IsEyeCharacter(num));
		m_infoBtn.SetActiveSafely(m_selectedEyeCharId > 0);
		foreach (RecCombineGroupUIController showingGroupCtrl in m_showingGroupCtrls)
		{
			showingGroupCtrl.UpdateSelectState(_1 == showingGroupCtrl.RecGroupId);
		}
		m_recReason.SetTextSafely(configDataRecommendCombineInfo.RecReason);
		m_suitedPlayPattern.SetTextSafely(configDataRecommendCombineInfo.SuitedPlayPattern);
	}
}
