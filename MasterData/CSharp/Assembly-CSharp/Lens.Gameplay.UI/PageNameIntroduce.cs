using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageNameIntroduce")]
public class PageNameIntroduce : Page
{
	protected const string ON_CLICK_BG = "onClickBG";

	protected const string BTN_TEST = "btn_test";

	protected const string GO_BG_BTN = "go_bgBtn";

	protected const string INTRO_ITEM_LIST = "IntroItemList";

	protected const string REV_INTRO_ITEM_LIST = "RevIntroItemList";

	protected LButtonBinderWrap<UnityAction> m_onClickBG;

	protected LButtonBinderWrap<UnityAction> m_btnTest;

	protected GameObjectBinderWrapBool m_goBgBtn;

	protected LListBinderModuleWrap<CellNameIntroWnd> m_introItemList;

	protected LListBinderModuleWrap<CellNameIntroWnd> m_revIntroItemList;

	protected const string INTRO_LIST_RECT = "introListRect";

	protected const string BOUNDARY_BOX = "boundaryBox";

	protected const string INTRO_LIST_CONTENT_RECT = "introListContentRect";

	protected const string INTRO_WND_PREFAB_RECT = "introWndPrefabRect";

	protected const string POS_STORY = "pos_story";

	protected const string POS_STORY_REVIEW = "pos_storyReview";

	protected const string LIST_CONTENT_SIZE_CHANGE_LISTENER = "listContentSizeChangeListener";

	protected const string REVERSE_INTRO_LIST_RECT = "reverseIntroListRect";

	protected const string REV_INTRO_LIST_CONTENT_RECT = "revIntroListContentRect";

	protected const string REV_LIST_CONTENT_SIZE_CHANGE_LISTENER = "revListContentSizeChangeListener";

	protected const string ANCHOR_POS_RECT = "AnchorPosRect";

	protected RectTransform m_introListRect;

	protected RectTransform m_boundaryBox;

	protected RectTransform m_introListContentRect;

	protected RectTransform m_introWndPrefabRect;

	protected RectTransform m_posStory;

	protected RectTransform m_posStoryReview;

	protected UISizeChangeListener m_listContentSizeChangeListener;

	protected RectTransform m_reverseIntroListRect;

	protected RectTransform m_revIntroListContentRect;

	protected UISizeChangeListener m_revListContentSizeChangeListener;

	protected RectTransform m_anchorPosRect;

	private int mOriginIntroId;

	private List<int> m_showIntroCfgIdList = new List<int>();

	private List<int> m_oriOrderIntroIdList = new List<int>();

	private List<int> m_reverseIntroIdList = new List<int>();

	private TableComponent<CellNameIntroWnd> m_cellNameIntroWnds;

	private List<int> m_extraFixedIntroIdList = new List<int>();

	private PageNameIntroOptions mOption;

	private float introWndWidth = 450f;

	private float introWndHeight = 120f;

	private float introListWidth = 450f;

	private float introListHeight = 120f;

	private float defaultIntroListHeight = 600f;

	private float introListHeight_space = 80f;

	private Vector2 linkword_pos_LD;

	private Vector2 linkword_pos_LU;

	private Vector2 linkword_pos_RU;

	private Vector2 linkword_pos_RD;

	private float linkWord_width;

	private float linkWord_height;

	private Vector2 click_pos;

	private float padding_space_h = 15f;

	private float padding_space_v = 15f;

	private float reverseFlipOffsetY = 55f;

	private bool mCurListIsReverse;

	private float mIntroListItemVSpace;

	private float mRevListSpacing = 20f;

	private bool mIsFirstWndAdjustToLeft;

	private bool mIsFirstWndAdjustToTop;

	private bool mIsHoverState;

	private ScrollRect mIntroListScroll;

	private ContentSizeFitter mIntroListContentFitter;

	private ScrollRect mRevIntroListScroll;

	private ContentSizeFitter mRevIntroListContentFitter;

	private int mRevPrevCellCount;

	private int mOriPrevCellCount;

	private TimerComponent m_timer;

	private string mTimer_SetScrollElastic = "Timer_SetScrollElastic";

	private string mTimer_SetScrollClamp = "Timer_SetScrollClamp";

	private string mTimer_RefreshContentVerticalLayout = "Timer_EnableContentVerticalLayout";

	private string mTimer_PlayFirstCellOutAnim = "Timer_PlayFirstCellOutAnim";

	private string mTimer_PlayAllCellsOutAnim = "Timer_PlayAllCellsOutAnim";

	private string mTimer_HoverSafeGuard = "Timer_HoverSafeGuard";

	private bool mIsRefreshing;

	private bool mIsPlayingFirstCellEnterAnim;

	private bool mIsPlayingFirstCellOutAnim;

	private bool mIsPlayingAllCellsOutAnim;

	private bool mHasClosedByHyperTextDisabledOrDestroyed;

	public override void BindComponent()
	{
		base.BindComponent();
		m_introListRect = bind.GetComponent<RectTransform>("introListRect");
		m_boundaryBox = bind.GetComponent<RectTransform>("boundaryBox");
		m_introListContentRect = bind.GetComponent<RectTransform>("introListContentRect");
		m_introWndPrefabRect = bind.GetComponent<RectTransform>("introWndPrefabRect");
		m_posStory = bind.GetComponent<RectTransform>("pos_story");
		m_posStoryReview = bind.GetComponent<RectTransform>("pos_storyReview");
		m_listContentSizeChangeListener = bind.GetComponent<UISizeChangeListener>("listContentSizeChangeListener");
		m_reverseIntroListRect = bind.GetComponent<RectTransform>("reverseIntroListRect");
		m_revIntroListContentRect = bind.GetComponent<RectTransform>("revIntroListContentRect");
		m_revListContentSizeChangeListener = bind.GetComponent<UISizeChangeListener>("revListContentSizeChangeListener");
		m_anchorPosRect = bind.GetComponent<RectTransform>("AnchorPosRect");
		m_onClickBG = new LButtonBinderWrap<UnityAction>("onClickBG", bind);
		m_btnTest = new LButtonBinderWrap<UnityAction>("btn_test", bind);
		m_goBgBtn = new GameObjectBinderWrapBool("go_bgBtn", bind);
		m_introItemList = new LListBinderModuleWrap<CellNameIntroWnd>("IntroItemList", bind, this);
		m_revIntroItemList = new LListBinderModuleWrap<CellNameIntroWnd>("RevIntroItemList", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_introItemList.Dispose();
		m_revIntroItemList.Dispose();
	}

	public override void Created()
	{
		RegistUIEvent();
	}

	private void RegistUIEvent()
	{
		m_introItemList.SetOnAddAction(OnNameIntroWndAdd);
		m_revIntroItemList.SetOnAddAction(OnNameIntroWndAdd);
		m_onClickBG.Add = OnClickBack;
		mIntroListScroll = m_introListRect.GetComponent<ScrollRect>();
		mIntroListContentFitter = m_introListContentRect.GetComponent<ContentSizeFitter>();
		mRevIntroListScroll = m_reverseIntroListRect.GetComponent<ScrollRect>();
		mRevIntroListContentFitter = m_revIntroListContentRect.GetComponent<ContentSizeFitter>();
		m_btnTest.Add = OnClickTestBtn;
		m_timer = AddComponent<TimerComponent>();
		EventAdapter<EHyperTextEvent>.GetInstance().RegisterEvent(EHyperTextEvent.OnTextChanged, OnHyperTextChanged);
		EventAdapter<EHyperTextEvent>.GetInstance().RegisterEvent(EHyperTextEvent.OnDisable, OnHyperTextDisabledOrDestroyed);
		EventAdapter<EHyperTextEvent>.GetInstance().RegisterEvent(EHyperTextEvent.OnDestroy, OnHyperTextDisabledOrDestroyed);
	}

	private void UnregistUIEvent()
	{
		m_onClickBG.Remove = OnClickBack;
		m_btnTest.Remove = OnClickTestBtn;
		if (m_timer.FindTimer(mTimer_SetScrollClamp))
		{
			m_timer.RemoveTimer(mTimer_SetScrollClamp);
		}
		if (m_timer.FindTimer(mTimer_SetScrollElastic))
		{
			m_timer.RemoveTimer(mTimer_SetScrollElastic);
		}
		if (m_timer.FindTimer(mTimer_PlayFirstCellOutAnim))
		{
			m_timer.RemoveTimer(mTimer_PlayFirstCellOutAnim);
		}
		if (m_timer.FindTimer(mTimer_PlayAllCellsOutAnim))
		{
			m_timer.RemoveTimer(mTimer_PlayAllCellsOutAnim);
		}
		if (m_timer.FindTimer(mTimer_HoverSafeGuard))
		{
			m_timer.RemoveTimer(mTimer_HoverSafeGuard);
		}
		mIsPlayingFirstCellOutAnim = false;
		mIsPlayingAllCellsOutAnim = false;
		EventAdapter<EHyperTextEvent>.GetInstance().UnregisterEvent(EHyperTextEvent.OnTextChanged, OnHyperTextChanged);
		EventAdapter<EHyperTextEvent>.GetInstance().UnregisterEvent(EHyperTextEvent.OnDisable, OnHyperTextDisabledOrDestroyed);
		EventAdapter<EHyperTextEvent>.GetInstance().UnregisterEvent(EHyperTextEvent.OnDestroy, OnHyperTextDisabledOrDestroyed);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		mHasClosedByHyperTextDisabledOrDestroyed = false;
		RefreshByOption(options as PageNameIntroOptions);
	}

	public void RefreshByOption(PageNameIntroOptions opt)
	{
		if (opt == null)
		{
			return;
		}
		CancelCloseAnimation();
		StopAllCellAnimations();
		StopHoverSafeGuard();
		mHasClosedByHyperTextDisabledOrDestroyed = false;
		if (options != opt)
		{
			if (options != null)
			{
				ClassManager.Free(options);
			}
			SetOptions(opt);
		}
		mOption = opt;
		TotalInit();
		GetLinkWordBoxPos();
		DecideIntroWndListPos();
		OnFirstIntroWndOpen();
	}

	private void CancelCloseAnimation()
	{
		if (m_timer != null)
		{
			if (m_timer.FindTimer(mTimer_PlayFirstCellOutAnim))
			{
				m_timer.RemoveTimer(mTimer_PlayFirstCellOutAnim);
			}
			if (m_timer.FindTimer(mTimer_PlayAllCellsOutAnim))
			{
				m_timer.RemoveTimer(mTimer_PlayAllCellsOutAnim);
			}
		}
		mIsPlayingFirstCellOutAnim = false;
		mIsPlayingAllCellsOutAnim = false;
	}

	private void StopAllCellAnimations()
	{
		StopCellAnimations(m_introItemList.ModuleTable);
		StopCellAnimations(m_revIntroItemList.ModuleTable);
	}

	private void StopCellAnimations(TableComponent<CellNameIntroWnd> table)
	{
		if (table == null)
		{
			return;
		}
		foreach (CellNameIntroWnd item in table)
		{
			item.StopAnim();
		}
	}

	public bool IsPlayingCloseAnim()
	{
		if (!mIsPlayingFirstCellOutAnim)
		{
			return mIsPlayingAllCellsOutAnim;
		}
		return true;
	}

	private void TotalInit()
	{
		mOriginIntroId = mOption.introduceID;
		m_introListRect.sizeDelta = new Vector2(m_introListRect.sizeDelta.x, defaultIntroListHeight);
		m_reverseIntroListRect.sizeDelta = new Vector2(m_introListRect.sizeDelta.x, defaultIntroListHeight);
		PageNameIntroOptions.LayoutStyleForPage layoutStyle = mOption.LayoutStyle;
		if (layoutStyle == PageNameIntroOptions.LayoutStyleForPage.Default || layoutStyle == PageNameIntroOptions.LayoutStyleForPage.ForStoryReviewPage)
		{
			m_introListRect.sizeDelta = new Vector2(m_introListRect.sizeDelta.x, (float)Screen.height * 0.5f - introListHeight_space);
			m_reverseIntroListRect.sizeDelta = new Vector2(m_introListRect.sizeDelta.x, (float)Screen.height * 0.5f - introListHeight_space);
		}
		introWndWidth = m_introWndPrefabRect.rect.width;
		introWndHeight = m_introWndPrefabRect.rect.height;
		introListWidth = m_introListRect.rect.width;
		introListHeight = m_introListRect.rect.height;
		VerticalLayoutGroup component = m_introListContentRect.GetComponent<VerticalLayoutGroup>();
		mIntroListItemVSpace = component.spacing;
		switch (mOption.LayoutStyle)
		{
		case PageNameIntroOptions.LayoutStyleForPage.Default:
		case PageNameIntroOptions.LayoutStyleForPage.ForStoryReviewPage:
			component.childAlignment = TextAnchor.UpperCenter;
			break;
		case PageNameIntroOptions.LayoutStyleForPage.ForStoryPage:
			component.childAlignment = TextAnchor.LowerCenter;
			break;
		}
		m_goBgBtn.Value = false;
		if (!mOption.isHover)
		{
			m_goBgBtn.Value = true;
		}
		mIsHoverState = mOption.isHover;
		m_showIntroCfgIdList.Clear();
		m_oriOrderIntroIdList.Clear();
		m_reverseIntroIdList.Clear();
		mCurListIsReverse = false;
		mIntroListScroll.movementType = ScrollRect.MovementType.Clamped;
		mIsPlayingFirstCellEnterAnim = false;
		mIsPlayingFirstCellOutAnim = false;
		mIsPlayingAllCellsOutAnim = false;
		if (mOption.isHover)
		{
			StartHoverSafeGuard();
		}
	}

	private void GetLinkWordBoxPos()
	{
		float x = 0f;
		float y = 0f;
		CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(rectTransform, mOption.linkWord_screenPos_min.x, mOption.linkWord_screenPos_min.y, out x, out y);
		linkword_pos_LD = new Vector2(x, y);
		CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(rectTransform, mOption.linkWord_screenPos_max.x, mOption.linkWord_screenPos_max.y, out x, out y);
		linkword_pos_RU = new Vector2(x, y);
		linkWord_width = Mathf.Abs(linkword_pos_RU.x - linkword_pos_LD.x);
		linkWord_height = Mathf.Abs(linkword_pos_RU.y - linkword_pos_LD.y);
		linkword_pos_LU = new Vector2(linkword_pos_LD.x, linkword_pos_RU.y);
		linkword_pos_RD = new Vector2(linkword_pos_RU.x, linkword_pos_LD.y);
		CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(rectTransform, mOption.click_screenPos.x, mOption.click_screenPos.y, out x, out y);
		click_pos = new Vector2(x, y);
	}

	private void DecideIntroWndListPos()
	{
		mIsFirstWndAdjustToLeft = false;
		mIsFirstWndAdjustToTop = false;
		switch (mOption.LayoutStyle)
		{
		case PageNameIntroOptions.LayoutStyleForPage.Default:
		{
			Vector2 preShowPos = linkword_pos_RU + new Vector2(padding_space_h, padding_space_v);
			Vector2 anchoredPosition = CheckBoundary(preShowPos, out mIsFirstWndAdjustToLeft, out mIsFirstWndAdjustToTop);
			m_introListRect.anchoredPosition = anchoredPosition;
			if (mIsFirstWndAdjustToTop)
			{
				SetIntroListReverse(isReverse: true);
				m_reverseIntroListRect.anchoredPosition = anchoredPosition;
			}
			else
			{
				SetIntroListReverse(isReverse: false);
			}
			break;
		}
		case PageNameIntroOptions.LayoutStyleForPage.ForStoryPage:
		{
			Vector3 vector2 = m_anchorPosRect.InverseTransformPoint(m_posStory.position);
			m_reverseIntroListRect.anchoredPosition = new Vector2(vector2.x, vector2.y + introListHeight * 0.5f);
			SetIntroListReverse(isReverse: true);
			break;
		}
		case PageNameIntroOptions.LayoutStyleForPage.ForStoryReviewPage:
		{
			Vector3 vector = m_anchorPosRect.InverseTransformPoint(m_posStoryReview.position);
			float y = linkword_pos_RU.y - introListHeight * 0.5f;
			m_introListRect.anchoredPosition = new Vector2(vector.x, y);
			break;
		}
		}
	}

	private Vector2 CheckBoundary(Vector2 preShowPos, out bool need_adjust_toLeft, out bool need_adjust_toTop)
	{
		need_adjust_toLeft = false;
		need_adjust_toTop = false;
		Vector2 vector = preShowPos;
		float x = preShowPos.x;
		float num = preShowPos.x + introWndWidth;
		float y = preShowPos.y;
		float num2 = preShowPos.y - introWndHeight;
		float xMin = m_boundaryBox.rect.xMin;
		float yMin = m_boundaryBox.rect.yMin;
		float xMax = m_boundaryBox.rect.xMax;
		float yMax = m_boundaryBox.rect.yMax;
		if (x < xMin)
		{
			vector = new Vector2(xMin, vector.y);
		}
		if (num > xMax)
		{
			float num3 = linkword_pos_LU.x - introListWidth - padding_space_h;
			if (linkword_pos_LU.x > xMax)
			{
				float num4 = linkword_pos_LU.x - xMax;
				num3 -= num4;
			}
			vector = new Vector2(num3, vector.y);
			need_adjust_toLeft = true;
		}
		if (y > yMax)
		{
			vector = new Vector2(vector.x, yMax);
		}
		if (num2 < yMin)
		{
			float y2 = linkword_pos_RU.y + introListHeight - reverseFlipOffsetY;
			vector = new Vector2(vector.x, y2);
			need_adjust_toTop = true;
		}
		float x2 = introListWidth * 0.5f;
		float num5 = introListHeight * 0.5f;
		num5 *= -1f;
		return vector + new Vector2(x2, num5);
	}

	private void AddIdToIdRecordList(int introId)
	{
		if (!m_oriOrderIntroIdList.Contains(introId))
		{
			m_oriOrderIntroIdList.Add(introId);
		}
		if (!m_reverseIntroIdList.Contains(introId))
		{
			m_reverseIntroIdList.Insert(0, introId);
		}
	}

	private void RemoveIdFromIdRecordList(int introId)
	{
		if (m_oriOrderIntroIdList.Contains(introId))
		{
			m_oriOrderIntroIdList.Remove(introId);
		}
		if (m_reverseIntroIdList.Contains(introId))
		{
			m_reverseIntroIdList.Remove(introId);
		}
	}

	private void SetShowIntroIdListFromRecord(bool getFromReverseList = false)
	{
		m_showIntroCfgIdList.Clear();
		for (int i = 0; i < m_oriOrderIntroIdList.Count; i++)
		{
			m_showIntroCfgIdList.Add(m_oriOrderIntroIdList.get_Item(i));
		}
	}

	public void OnFirstIntroWndOpen()
	{
		m_showIntroCfgIdList.Clear();
		m_extraFixedIntroIdList.Clear();
		AddIdToIdRecordList(mOption.introduceID);
		SetShowIntroIdListFromRecord(mCurListIsReverse);
		if (!mCurListIsReverse)
		{
			mOriPrevCellCount = 0;
			m_introItemList.Count = m_showIntroCfgIdList.Count;
		}
		else
		{
			mRevPrevCellCount = 0;
			m_revIntroItemList.Count = m_showIntroCfgIdList.Count;
			LayoutRevListCells();
		}
		RefreshScrollMoveType();
	}

	private void RefreshContentVerticalLayout()
	{
	}

	private void OnNameIntroWndAdd(GameObject go, int index, bool isAnim, CellNameIntroWnd cell)
	{
		int introId = m_showIntroCfgIdList.get_Item(index);
		int arrowPosType = -1;
		if (index == 0)
		{
			if (!mIsFirstWndAdjustToLeft && !mIsFirstWndAdjustToTop)
			{
				arrowPosType = 0;
			}
			else if (!mIsFirstWndAdjustToLeft && mIsFirstWndAdjustToTop)
			{
				arrowPosType = 1;
			}
			else if (mIsFirstWndAdjustToLeft && !mIsFirstWndAdjustToTop)
			{
				arrowPosType = 2;
			}
			else if (mIsFirstWndAdjustToLeft && mIsFirstWndAdjustToTop)
			{
				arrowPosType = 3;
			}
		}
		PageNameIntroOptions.LayoutStyleForPage layoutStyle = mOption.LayoutStyle;
		if ((uint)(layoutStyle - 1) <= 1u)
		{
			arrowPosType = -1;
		}
		cell.SetInfoData(index, introId, arrowPosType, OnIntroWndContentSizeChange);
		int num = (mCurListIsReverse ? mRevPrevCellCount : mOriPrevCellCount);
		bool flag = index >= num;
		bool flag2 = index == m_showIntroCfgIdList.Count - 1;
		if (flag & flag2)
		{
			if (m_showIntroCfgIdList.Count == 1)
			{
				PlayFirstCellEnterAnim();
			}
			else
			{
				PlayExtraWndEnterAnim(index);
			}
		}
	}

	private void OnIntroWndContentSizeChange(int introIndex, float sizeY)
	{
		if (mCurListIsReverse)
		{
			LayoutRevListCells();
		}
	}

	private void LayoutRevListCells()
	{
		RectTransform revIntroListContentRect = m_revIntroListContentRect;
		int childCount = revIntroListContentRect.childCount;
		float num = 0f;
		for (int i = 0; i < childCount; i++)
		{
			RectTransform rectTransform = revIntroListContentRect.GetChild(i) as RectTransform;
			if (!(rectTransform == null) && rectTransform.gameObject.activeSelf)
			{
				rectTransform.anchorMin = new Vector2(0.5f, 0f);
				rectTransform.anchorMax = new Vector2(0.5f, 0f);
				float height = rectTransform.rect.height;
				rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, num + height);
				num += height + mRevListSpacing;
			}
		}
		float y = ((num > 0f) ? (num - mRevListSpacing) : 0f);
		revIntroListContentRect.sizeDelta = new Vector2(revIntroListContentRect.sizeDelta.x, y);
	}

	private void OnClickTestBtn()
	{
		int introId = m_showIntroCfgIdList.Count + 1;
		AddNewIntroWndToList(introId);
	}

	private void RefreshIntroWndList()
	{
		RefreshIntroWndListHandle();
	}

	private void RefreshIntroWndListHandle()
	{
		if (mIsRefreshing)
		{
			return;
		}
		mIsRefreshing = true;
		try
		{
			switch (mOption.LayoutStyle)
			{
			case PageNameIntroOptions.LayoutStyleForPage.Default:
				CheckIntroListDirNeedReverse();
				break;
			}
			if (!mCurListIsReverse)
			{
				mOriPrevCellCount = m_introItemList.Count;
				m_introItemList.Count = m_showIntroCfgIdList.Count;
				m_revIntroItemList.Count = 0;
			}
			else
			{
				m_introItemList.Count = 0;
				mRevPrevCellCount = m_revIntroItemList.Count;
				m_revIntroItemList.Count = m_showIntroCfgIdList.Count;
				LayoutRevListCells();
			}
			RefreshScrollMoveType();
		}
		finally
		{
			mIsRefreshing = false;
		}
	}

	public void AddNewIntroWndToList(int introId, bool isHover = false)
	{
		if (mIsPlayingFirstCellOutAnim || mIsPlayingAllCellsOutAnim || mOption == null || introId == mOriginIntroId)
		{
			return;
		}
		if (m_showIntroCfgIdList.Contains(introId))
		{
			if (!isHover)
			{
				RecordExtraFixedIntroId(introId);
			}
			return;
		}
		AddIdToIdRecordList(introId);
		switch (mOption.LayoutStyle)
		{
		case PageNameIntroOptions.LayoutStyleForPage.Default:
			SetShowIntroIdListFromRecord(mCurListIsReverse);
			break;
		case PageNameIntroOptions.LayoutStyleForPage.ForStoryPage:
			SetShowIntroIdListFromRecord(getFromReverseList: true);
			break;
		case PageNameIntroOptions.LayoutStyleForPage.ForStoryReviewPage:
			SetShowIntroIdListFromRecord();
			break;
		}
		if (!isHover)
		{
			RecordExtraFixedIntroId(introId);
		}
		RefreshIntroWndList();
	}

	private void RecordExtraFixedIntroId(int introId)
	{
		if (!m_extraFixedIntroIdList.Contains(introId))
		{
			m_extraFixedIntroIdList.Add(introId);
		}
	}

	private void CheckIntroListDirNeedReverse()
	{
		float yMin = m_boundaryBox.rect.yMin;
		_ = m_boundaryBox.rect.yMax;
		if (!mCurListIsReverse && m_introListRect.anchoredPosition.y + introListHeight * 0.5f - m_introListContentRect.sizeDelta.y < yMin)
		{
			SetIntroListReverse(isReverse: true);
			mIsFirstWndAdjustToTop = true;
			Vector2 anchoredPosition = new Vector2(m_introListRect.anchoredPosition.x, m_introListRect.anchoredPosition.y + introListHeight - reverseFlipOffsetY);
			m_reverseIntroListRect.anchoredPosition = anchoredPosition;
		}
	}

	private void SetIntroListReverse(bool isReverse)
	{
		mCurListIsReverse = isReverse;
		m_introListContentRect.GetComponent<VerticalLayoutGroup>();
		if (isReverse)
		{
			m_introListRect.gameObject.SetActive(value: false);
			m_reverseIntroListRect.gameObject.SetActive(value: true);
		}
		else
		{
			m_introListRect.gameObject.SetActive(value: true);
			m_reverseIntroListRect.gameObject.SetActive(value: false);
		}
		SetShowIntroIdListFromRecord(isReverse);
	}

	private void RefreshScrollMoveType()
	{
		ScrollRect.MovementType movementType = ScrollRect.MovementType.Elastic;
		if (m_showIntroCfgIdList.Count == 1)
		{
			movementType = ScrollRect.MovementType.Clamped;
		}
		if (!mCurListIsReverse)
		{
			mIntroListScroll.movementType = movementType;
		}
		else
		{
			mRevIntroListScroll.movementType = movementType;
		}
	}

	public void RemoveOneFromIntroList(int introId)
	{
		if (introId != mOriginIntroId && m_showIntroCfgIdList.Contains(introId))
		{
			RemoveIdFromIdRecordList(introId);
			SetShowIntroIdListFromRecord(mCurListIsReverse);
			if (m_extraFixedIntroIdList.Contains(introId))
			{
				m_extraFixedIntroIdList.Remove(introId);
			}
			RefreshIntroWndList();
			RefreshScrollMoveType();
		}
	}

	public int GetOriginIntroID()
	{
		return mOriginIntroId;
	}

	public bool GetIsHoverState()
	{
		return mIsHoverState;
	}

	public void SetPageFixedFromHover()
	{
		mOption.isHover = false;
		mIsHoverState = false;
		m_goBgBtn.Value = true;
		StopHoverSafeGuard();
	}

	public bool CheckIntroIdInExtraFixedList(int introId)
	{
		return m_extraFixedIntroIdList.Contains(introId);
	}

	private void OnClickBack()
	{
		if (!mIsPlayingFirstCellOutAnim && !mIsPlayingAllCellsOutAnim)
		{
			ClosePageWithAllCellsOutAnim();
		}
	}

	public void ClosePageWithAllCellsOutAnim()
	{
		if (mIsPlayingFirstCellOutAnim || mIsPlayingAllCellsOutAnim)
		{
			return;
		}
		mIsPlayingAllCellsOutAnim = true;
		m_goBgBtn.Value = true;
		LListBinderModuleWrap<CellNameIntroWnd> lListBinderModuleWrap = (mCurListIsReverse ? m_revIntroItemList : m_introItemList);
		for (int i = 0; i < m_showIntroCfgIdList.Count; i++)
		{
			if (lListBinderModuleWrap.ModuleTable.TryGetCell(i, out var cell))
			{
				cell.PlayOutAnim();
			}
		}
		if (m_timer.FindTimer(mTimer_PlayAllCellsOutAnim))
		{
			m_timer.RemoveTimer(mTimer_PlayAllCellsOutAnim);
		}
		m_timer.AddTimerOnce(mTimer_PlayAllCellsOutAnim, (float time) =>
		{
			mIsPlayingAllCellsOutAnim = false;
			UIManager.Close(name);
		}, 0.167f);
	}

	public void PlayFirstCellEnterAnim()
	{
		if (m_showIntroCfgIdList.Count > 0 && (mCurListIsReverse ? m_revIntroItemList : m_introItemList).ModuleTable.TryGetCell(0, out var cell) && !mIsPlayingFirstCellOutAnim && !mIsPlayingAllCellsOutAnim)
		{
			cell.PlayEnterAnim();
		}
	}

	public void ClosePageWithFirstWndAnim()
	{
		if (mIsPlayingFirstCellOutAnim || mIsPlayingAllCellsOutAnim)
		{
			return;
		}
		m_goBgBtn.Value = true;
		CellNameIntroWnd cell2;
		if (!mCurListIsReverse)
		{
			if (m_introItemList.ModuleTable.TryGetCell(0, out var cell))
			{
				cell.PlayOutAnim();
			}
		}
		else if (m_revIntroItemList.ModuleTable.TryGetCell(0, out cell2))
		{
			cell2.PlayOutAnim();
		}
		mIsPlayingFirstCellOutAnim = true;
		if (m_timer.FindTimer(mTimer_PlayFirstCellOutAnim))
		{
			m_timer.RemoveTimer(mTimer_PlayFirstCellOutAnim);
		}
		m_timer.AddTimerOnce(mTimer_PlayFirstCellOutAnim, (float time) =>
		{
			mIsPlayingFirstCellOutAnim = false;
			UIManager.Close(name);
		}, 0.167f);
	}

	private void PlayExtraWndEnterAnim(int index)
	{
		if (index >= 0 && index < m_showIntroCfgIdList.Count && (mCurListIsReverse ? m_revIntroItemList : m_introItemList).ModuleTable.TryGetCell(index, out var cell) && !mIsPlayingFirstCellOutAnim && !mIsPlayingAllCellsOutAnim)
		{
			cell.PlayEnterAnim();
		}
	}

	public int GetWndIndexByIntroId(int introId)
	{
		for (int i = 0; i < m_showIntroCfgIdList.Count; i++)
		{
			if (m_showIntroCfgIdList.get_Item(i) == introId)
			{
				return i;
			}
		}
		return -1;
	}

	public void RemoveOneWndWithOutAnim(int introId)
	{
		int wndIndexByIntroId = GetWndIndexByIntroId(introId);
		if (wndIndexByIntroId < 0)
		{
			return;
		}
		CellNameIntroWnd cell2;
		if (!mCurListIsReverse)
		{
			if (m_introItemList.ModuleTable.TryGetCell(wndIndexByIntroId, out var cell))
			{
				cell.PlayOutAnimWithCb(RemoveOneFromIntroList);
			}
		}
		else if (m_revIntroItemList.ModuleTable.TryGetCell(wndIndexByIntroId, out cell2))
		{
			cell2.PlayOutAnimWithCb(RemoveOneFromIntroList);
		}
	}

	private void OnHyperTextChanged(EHyperTextEvent id, VarList args)
	{
		if (args != null && args.count > 0 && args.GetObject(0) is LHyperText lHyperText && (object)mOption?.MyHyperText == lHyperText)
		{
			ClosePageWithAllCellsOutAnim();
		}
	}

	private void OnHyperTextDisabledOrDestroyed(EHyperTextEvent id, VarList args)
	{
		if (!mHasClosedByHyperTextDisabledOrDestroyed && args != null && args.count > 0 && args.GetObject(0) is LHyperText lHyperText && (object)mOption?.MyHyperText == lHyperText)
		{
			mHasClosedByHyperTextDisabledOrDestroyed = true;
			ClosePageWithAllCellsOutAnim();
		}
	}

	private void StartHoverSafeGuard()
	{
		if (m_timer.FindTimer(mTimer_HoverSafeGuard))
		{
			m_timer.RemoveTimer(mTimer_HoverSafeGuard);
		}
		m_timer.AddTimer(mTimer_HoverSafeGuard, OnHoverSafeGuardCheck, 0.2f);
	}

	private void StopHoverSafeGuard()
	{
		if (m_timer != null && m_timer.FindTimer(mTimer_HoverSafeGuard))
		{
			m_timer.RemoveTimer(mTimer_HoverSafeGuard);
		}
	}

	private void OnHoverSafeGuardCheck(float time)
	{
		if (mIsHoverState)
		{
			LHyperText lHyperText = mOption?.MyHyperText;
			if (lHyperText == null || !lHyperText.isActiveAndEnabled || !lHyperText.IsMouseInIntroLinkRegion(mOriginIntroId))
			{
				StopHoverSafeGuard();
				ClosePageWithFirstWndAnim();
			}
		}
	}

	public override void OnClose()
	{
		UnregistUIEvent();
		mOriginIntroId = 0;
		(options as PageNameIntroOptions)?.onClose?.Invoke();
		base.OnClose();
	}
}
