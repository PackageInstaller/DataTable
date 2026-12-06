using System;
using System.Collections.Generic;
using GF2.UI;
using SuperScrollView;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class NavGridData
{
	[JDIMOFDFJIA]
	public NavigableGridType mCurrentType;

	[SerializeField]
	private bool needScrollToBottom;

	[SerializeField]
	public float NeedScrollTolerance = 5f;

	public bool autoFindFirst = true;

	public Selectable firstSelect;

	public ScrollListChild mScrollListChild;

	public SuperGridScrollerController mSuperGrid;

	[NonSerialized]
	public Dictionary<LoopGridViewItem, MonoBehaviour> selectableHook;

	[NonSerialized]
	public Dictionary<MonoBehaviour, LoopGridViewItem> reverseHook;

	public SuperChatScrollerController mSuperChatGrid;

	public IMEADKLDFMI direction = IMEADKLDFMI.Horizontal;

	public List<Selectable> buttonBind;

	public UIRichText richText;

	public VirtualListEx virtualList;

	public VirtualList virtualListNormal;

	[HideInInspector]
	public int curSelectVirtualIndex;

	public NavigableGridLoopMethod mLoopType = NavigableGridLoopMethod.NotLoop;

	public ScrollRect scrollRect;

	public bool scrollWithAnim;

	public GFPSScrollInput scrollInput;

	public GFPSComplexGrid complexGrid;

	public bool NeedScrollToBottom => needScrollToBottom;
}
