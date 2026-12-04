using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class SimpleChatPanelController : LobbyBasePanelController
{
	private class SimpleMsgItem
	{
		public RectTransform rect;

		public UITextMeshPro txt;

		public uint endFrame;
	}

	private const int DisappearFrame = 150;

	private MonoSimpleChatPanelController monoData;

	private World m_world;

	private Queue<SimpleMsgItem> m_pool = new Queue<SimpleMsgItem>();

	private Queue<SimpleMsgItem> m_activeItem = new Queue<SimpleMsgItem>();

	private SimpleMsgItem m_lastMsg;

	private bool isTargetTransDirty = true;

	public RectTransform rectRoot;

	public RectTransform targetTransform;

	public RectTransform panelTransform;

	public float margin = 50f;

	public float horizontalSpacing = 20f;

	private UILayoutGroup layoutGrp;

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
		m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Signals.Get<NotifyDSChatMsg>().AddListener(OnRefreshChatMsg);
		AddLateUpdate(15);
		if (isTargetTransDirty && targetTransform == null)
		{
			targetTransform = MonoSingleton<UIViewManager>.Instance.FindUINodeByPath("BtnHUDChatPanelController", string.Empty) as RectTransform;
		}
	}

	protected override void OnHide()
	{
		AddLateUpdate();
		Signals.Get<NotifyDSChatMsg>().RemoveListener(OnRefreshChatMsg);
		m_world = null;
	}

	protected override void OnLateUpdate()
	{
		if (m_activeItem.Count == 0)
		{
			return;
		}
		bool flag = false;
		uint commandFrame = m_world.CommandFrame;
		SimpleMsgItem simpleMsgItem = m_activeItem.Peek();
		while (commandFrame > simpleMsgItem.endFrame)
		{
			flag = true;
			DisappearTxt();
			if (!m_activeItem.TryPeek(ref simpleMsgItem))
			{
				break;
			}
		}
		if (m_activeItem.Count > 1 && m_lastMsg.rect.offsetMin.y < panelTransform.rect.yMin)
		{
			flag = true;
			DisappearTxt();
		}
		if (flag)
		{
			layoutGrp.RefreshLayout();
		}
	}

	private void OnRefreshChatMsg(string userName, string content)
	{
		SimpleMsgItem msgItem = GetMsgItem();
		msgItem.txt.SetText(userName + ": " + content);
		m_activeItem.Enqueue(msgItem);
		msgItem.endFrame = m_world.CommandFrame + 150;
		if (m_activeItem.Count > 1 && m_lastMsg.rect.offsetMin.y - msgItem.rect.sizeDelta.y < panelTransform.rect.yMin)
		{
			DisappearTxt();
		}
		m_lastMsg = msgItem;
		layoutGrp.RefreshLayout();
	}

	private void DisappearTxt()
	{
		m_activeItem.Dequeue().rect.SetParent(monoData.transPool);
	}

	private SimpleMsgItem GetMsgItem()
	{
		SimpleMsgItem simpleMsgItem = default;
		if (m_pool.TryDequeue(ref simpleMsgItem))
		{
			simpleMsgItem.rect.SetParent(monoData.listTips.transform);
		}
		else
		{
			GameObject gameObject = monoData.listTips.AddListItem();
			simpleMsgItem = new SimpleMsgItem();
			simpleMsgItem.txt = gameObject.GetComponent<UITextMeshPro>();
			simpleMsgItem.rect = gameObject.transform as RectTransform;
		}
		return simpleMsgItem;
	}

	private void OnBtnChatTransChange(RectTransform obj)
	{
		targetTransform = obj;
		UIUtils.CalculateUIPanelPosition(rectRoot, panelTransform, targetTransform, horizontalSpacing, margin);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSimpleChatPanelController>();
			rectRoot = monoData.Root as RectTransform;
			panelTransform = monoData.listTips.transform as RectTransform;
			layoutGrp = monoData.listTips.GetComponent<UILayoutGroup>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
