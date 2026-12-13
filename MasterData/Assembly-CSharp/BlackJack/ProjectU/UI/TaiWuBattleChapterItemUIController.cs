using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TaiWuBattleChapterItemUIController : UIControllerBase
{
	public Action<TaiWuUnrealSeaNodeViewData, TaiWuBattleChapterItemUIController> EventOnClick;

	private const string StateNormal = "Normal";

	private const string StateBattle = "Battle";

	private const string StateDone = "Done";

	private const string StateUndo = "Undo";

	private TaiWuUnrealSeaNodeViewData m_nodeData;

	private RectTransform m_rectTransform;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rootButton;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentStateController;

	[AutoBind("./Root/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectImage;

	[AutoBind("./Root/TypeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeGroupStateController;

	[AutoBind("./BottomGroup/PointGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pointObj;

	[AutoBind("./BottomGroup/PointGroup/Point1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_point1StateController;

	[AutoBind("./BottomGroup/PointGroup/Point2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_point2StateController;

	[AutoBind("./InfoDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_infoDummy;

	[AutoBind("./Root/NameBG/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Root/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameNumText;

	public TaiWuUnrealSeaNodeViewData NodeData => m_nodeData;

	public RectTransform RectTransform => m_rectTransform;

	public RectTransform InfoDummy => m_infoDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rectTransform = gameObject.GetComponent<RectTransform>();
		SetButtonClickListener("m_rootButton", OnRootButtonClick);
	}

	public override void Clear()
	{
		SetButtonClickListener("m_rootButton", null);
		base.Clear();
	}

	public void UpdateItem(TaiWuUnrealSeaNodeViewData _1, bool _1)
	{
		m_nodeData = _1;
		bool flag = _1 != null && _1.IsBattle && _1.IsVisible;
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			UpdateNodeTypeState();
			UpdateCompleteState(_1, _1);
			UpdateProgressPoints(_1);
			UpdateDisplayText(_1);
		}
	}

	public void UpdateSelectedState(bool _1)
	{
		if (m_selectImage != null)
		{
			m_selectImage.SetActiveSafely(_1);
		}
	}

	public Vector3 GetInfoDummyWorldPosition()
	{
		return TaiWuUnrealSeaUIUtility.GetRectWorldCenter(InfoDummy);
	}

	private void OnRootButtonClick(UIControllerBase _1)
	{
		if (m_nodeData != null && m_nodeData.IsBattle)
		{
			EventOnClick?.Invoke(m_nodeData, this);
		}
	}

	private void UpdateNodeTypeState()
	{
		TaiWuUnrealSeaUIUtility.SetState(m_typeGroupStateController, "Battle");
	}

	private void UpdateCompleteState(TaiWuUnrealSeaNodeViewData _1, bool _1)
	{
		UpdateSelectedState(_1);
		m_contentStateController.SetToUIStateExtra(_1.IsComplete ? "Complete" : "Normal", true);
	}

	private void UpdateProgressPoints(TaiWuUnrealSeaNodeViewData _1)
	{
		bool flag = _1 != null && _1.IsBattle && _1.LevelIdList.Count > 1;
		m_pointObj.SetActiveSafely(flag);
		if (flag)
		{
			UpdateProgressPoint(m_point1StateController, _1, 0);
			UpdateProgressPoint(m_point2StateController, _1, 1);
		}
	}

	private static void UpdateProgressPoint(CommonUIStateController _1, TaiWuUnrealSeaNodeViewData _1, int _1)
	{
		if (!(_1 == null))
		{
			bool flag = false;
			if (_1 != null && _1.IsBattle && _1 < _1.LevelIdList.Count)
			{
				flag = GameStaticVar.gamePlayer != null && GameStaticVar.gamePlayer._0024ozD(_1.LevelIdList.get_Item(_1));
			}
			TaiWuUnrealSeaUIUtility.SetState(_1, flag ? "Done" : "Undo");
		}
	}

	private void UpdateDisplayText(TaiWuUnrealSeaNodeViewData _1)
	{
		if (m_nameText != null)
		{
			m_nameText.text = _1.DisplayName;
		}
		m_nameNumText.SetTextSafely(_1.UnrealSeaInfo.Name);
	}
}
