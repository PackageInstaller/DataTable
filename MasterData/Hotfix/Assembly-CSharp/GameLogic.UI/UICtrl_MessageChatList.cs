using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_MessageChatList : MonoBehaviour
{
	private static readonly int CHATLIST_HEIGHT_NORMAL = 1328;

	private static readonly int CHATLIST_CENTER_NORMAL = -173;

	private static readonly int CHATLIST_HEIGHT_CONTEXT = 1000;

	private static readonly int CHATLIST_CENTER_CONTEXT = -4;

	private static readonly int CHATLIST_HEIGHT_EMO = 1056;

	private static readonly int CHATLIST_CENTER_EMO = -37;

	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	public UILayoutTable uiLayout;

	public UIWidget uiWidget;

	private List<UIComponentBase> _listComponent = new List<UIComponentBase>();

	private float _targetHeight = CHATLIST_HEIGHT_NORMAL;

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void ResetDraggablePanelPosition()
	{
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel);
	}

	public void AddData(MessageData_Dialog messageData, bool showAnim)
	{
		if (messageData != null)
		{
			CreateComponent(messageData, showAnim);
			uiLayout.Reposition();
			ResetPosition();
		}
	}

	public void AddData(MessageData_System messageData)
	{
		if (messageData != null)
		{
			CreateComponent(messageData);
			uiLayout.Reposition();
			ResetPosition();
		}
	}

	public void ResetPosition()
	{
		if (!(uiTrans_addTo == null) && !(uiPanel == null))
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(uiTrans_addTo);
			if (!(bounds.size.y <= _targetHeight))
			{
				Vector3 localPosition = uiPanel.transform.localPosition;
				localPosition.y = bounds.size.y - _targetHeight;
				SpringPanel.Begin(uiPanel.gameObject, new Vector3(localPosition.x, localPosition.y), 20f);
			}
		}
	}

	public void ResetSize(int state)
	{
		switch (state)
		{
		case 0:
			TweenHeight.Begin(uiWidget, 0.2f, CHATLIST_HEIGHT_NORMAL).method = UITweener.Method.EaseIn;
			_targetHeight = CHATLIST_HEIGHT_NORMAL;
			ResetPosition();
			break;
		case 1:
			TweenHeight.Begin(uiWidget, 0.2f, CHATLIST_HEIGHT_CONTEXT).method = UITweener.Method.EaseOut;
			_targetHeight = CHATLIST_HEIGHT_CONTEXT;
			ResetPosition();
			break;
		default:
			TweenHeight.Begin(uiWidget, 0.2f, CHATLIST_HEIGHT_EMO).method = UITweener.Method.EaseOut;
			_targetHeight = CHATLIST_HEIGHT_EMO;
			ResetPosition();
			break;
		}
	}

	private void CreateComponent(MessageData_Dialog messageData, bool showAnim)
	{
		if (messageData.self == 1)
		{
			UIComponent_messageChatSelf uIComponent = GLMisc.GetUIComponent<UIComponent_messageChatSelf>(Name_UIComponent.UIComponent_messageChatSelf, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.gameObject.name = Name_UIComponent.UIComponent_messageChatSelf + "_" + _listComponent.Count;
				uIComponent.RefreshData(messageData, this, showAnim);
				_listComponent.Add(uIComponent);
			}
		}
		else
		{
			UIComponent_messageChatOther uIComponent2 = GLMisc.GetUIComponent<UIComponent_messageChatOther>(Name_UIComponent.UIComponent_messageChatOther, uiTrans_addTo);
			if (!(uIComponent2 == null))
			{
				uIComponent2.gameObject.name = Name_UIComponent.UIComponent_messageChatOther + "_" + _listComponent.Count;
				uIComponent2.RefreshData(messageData, this, showAnim);
				_listComponent.Add(uIComponent2);
			}
		}
	}

	private void CreateComponent(MessageData_System messageData)
	{
		UIComponent_messageChatCommon uIComponent = GLMisc.GetUIComponent<UIComponent_messageChatCommon>(Name_UIComponent.UIComponent_messageChatCommon, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_messageChatCommon + "_" + _listComponent.Count;
			uIComponent.RefreshData(messageData);
			_listComponent.Add(uIComponent);
		}
	}
}
