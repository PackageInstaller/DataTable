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

	public void UpdateItem(TaiWuUnrealSeaNodeViewData p1, bool p2)
	{
		m_nodeData = p1;
		bool flag = p1 != null && p1.IsBattle && p1.IsVisible;
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			UpdateNodeTypeState();
			UpdateCompleteState(p1, p2);
			UpdateProgressPoints(p1);
			UpdateDisplayText(p1);
		}
	}

	public void UpdateSelectedState(bool p1)
	{
		if (m_selectImage != null)
		{
			m_selectImage.SetActiveSafely(p1);
		}
	}

	public Vector3 GetInfoDummyWorldPosition()
	{
		return TaiWuUnrealSeaUIUtility.GetRectWorldCenter(InfoDummy);
	}

	private void OnRootButtonClick(UIControllerBase p1)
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

	private void UpdateCompleteState(TaiWuUnrealSeaNodeViewData p1, bool p2)
	{
		UpdateSelectedState(p2);
		m_contentStateController.SetToUIStateExtra(p1.IsComplete ? "Complete" : "Normal", p2: true);
	}

	private void UpdateProgressPoints(TaiWuUnrealSeaNodeViewData p1)
	{
		bool flag = p1 != null && p1.IsBattle && p1.LevelIdList.Count > 1;
		m_pointObj.SetActiveSafely(flag);
		if (flag)
		{
			UpdateProgressPoint(m_point1StateController, p1, 0);
			UpdateProgressPoint(m_point2StateController, p1, 1);
		}
	}

	private static void UpdateProgressPoint(CommonUIStateController p1, TaiWuUnrealSeaNodeViewData p2, int p3)
	{
		if (!(p1 == null))
		{
			bool flag = false;
			if (p2 != null && p2.IsBattle && p3 < p2.LevelIdList.Count)
			{
				flag = GameStaticVar.gamePlayer != null && GameStaticVar.gamePlayer._0024qae(p2.LevelIdList.get_Item(p3));
			}
			TaiWuUnrealSeaUIUtility.SetState(p1, flag ? "Done" : "Undo");
		}
	}

	private void UpdateDisplayText(TaiWuUnrealSeaNodeViewData p1)
	{
		if (m_nameText != null)
		{
			m_nameText.text = p1.DisplayName;
		}
		m_nameNumText.SetTextSafely(p1.UnrealSeaInfo.Name);
	}
}
