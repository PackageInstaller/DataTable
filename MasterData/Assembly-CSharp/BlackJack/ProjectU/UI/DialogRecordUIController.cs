using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DialogRecordUIController : UIControllerBase
{
	private readonly List<DialogRecordInfo> m_records = new List<DialogRecordInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./BGUnderImage", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_fullScreenCloseButton;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./DialogItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_dialogItem;

	[AutoBind("./DialogScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected ChatLoopVerticalScrollRect m_scrollRect;

	[AutoBind("./DialogScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_objectPool;

	[AutoBind("./DialogScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_parent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PrefabControllerCreater.CreateAllControllers(m_dialogItem);
		m_objectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_objectPool.CreatePools();
		m_mainUIState.SetActiveSafely(_1: false);
	}

	public void SetDialogBoxUIState(bool _1, bool _1 = false, Action<bool> _1 = null)
	{
		m_mainUIState.SetActiveSafely(_1: true);
		m_mainUIState.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1: false, _1);
	}

	public void ShowAndUpdateInfo(List<DialogRecordInfo> _1)
	{
		m_records.Clear();
		m_records.AddRange(_1);
		m_scrollRect.totalCount = m_records.Count;
		m_scrollRect.RefillCellsFromEnd(_1: false);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		DialogRecordItemUIController component = _1.GetComponent<DialogRecordItemUIController>();
		component.Init();
		component.RegisterItemNeedFillEvent(OnDialogRecordItemNeedFill);
	}

	private void OnDialogRecordItemNeedFill(UIControllerBase _1)
	{
		DialogRecordItemUIController dialogRecordItemUIController = _1 as DialogRecordItemUIController;
		if (!(dialogRecordItemUIController == null))
		{
			int itemIndex = dialogRecordItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_records.Count)
			{
				dialogRecordItemUIController.UpdateInfo(m_records.get_Item(itemIndex));
			}
		}
	}
}
