using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Gameplay.Modules.Chat;

public class ChatManager : BasePlay<EChatEvents>
{
	private bool bRedDotsInited;

	private Dictionary<string, int> m_chatBubbleRedType = new Dictionary<string, int>();

	private Dictionary<string, int> m_chatBackgroundRedType = new Dictionary<string, int>();

	private Dictionary<int, string> m_redTypeChatBubble = new Dictionary<int, string>();

	private Dictionary<int, string> m_redTypeChatBackground = new Dictionary<int, string>();

	private ChatStore m_chatStore => StoreManager.GetStore<ChatStore>();

	public ChatStore GetBagStore()
	{
		return m_chatStore;
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, SystemChatUnlockedWrapper);
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, SystemChatUnlockedWrapper);
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		InitAllRedDotNodes();
	}

	private void SystemChatUnlockedWrapper(ESystemUnlockEvent id, VarList args)
	{
		if (args.GetInt(0) == 18 && !bRedDotsInited)
		{
			InitAllRedDotNodes();
		}
	}

	private void InitAllRedDotNodes()
	{
		if (AzurWorld.RedDotMgr == null || bRedDotsInited || !StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(18))
		{
			return;
		}
		bRedDotsInited = true;
		RedDotNode parent = AzurWorld.RedDotMgr.RegistRedDot("FriendChatTipBubble", null, CheckShowChat);
		RedDotNode parent2 = AzurWorld.RedDotMgr.RegistRedDot("FriendChatTipBackground", null, CheckShowChat);
		foreach (int item in m_chatStore.GetByBubbleInfoConfigId())
		{
			if (!m_redTypeChatBubble.ContainsKey(item))
			{
				BubbleBackGroundStatus byConfigBubbleInfoStatus = m_chatStore.GetByConfigBubbleInfoStatus(item);
				TDChatBubble data = TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetData(item);
				if (byConfigBubbleInfoStatus != BubbleBackGroundStatus.Lock && byConfigBubbleInfoStatus != BubbleBackGroundStatus.None && data.showType != 0 && data.showType != -1)
				{
					string text = string.Format("{0}_{1}", "FriendChatTipBubble", item);
					m_chatBubbleRedType.Add(text, item);
					m_redTypeChatBubble.Add(item, text);
					AzurWorld.RedDotMgr.RegistRedDot(text, parent, CheckShowTypeChatBubble);
				}
			}
		}
		foreach (int item2 in m_chatStore.GetByBackgroundInfoConfigId())
		{
			if (!m_redTypeChatBackground.ContainsKey(item2))
			{
				BubbleBackGroundStatus byConfigBackgroundInfoStatus = m_chatStore.GetByConfigBackgroundInfoStatus(item2);
				TDChatBg data2 = TDBaseTable<TDChatBgTable, TDChatBg, int>.GetData(item2);
				if (byConfigBackgroundInfoStatus != BubbleBackGroundStatus.Lock && byConfigBackgroundInfoStatus != BubbleBackGroundStatus.None && data2.showType != 0 && data2.showType != -1)
				{
					string text2 = string.Format("{0}_{1}", "FriendChatTipBackground", item2);
					m_chatBackgroundRedType.Add(text2, item2);
					m_redTypeChatBackground.Add(item2, text2);
					AzurWorld.RedDotMgr.RegistRedDot(text2, parent2, CheckShowTypeChatBackground);
				}
			}
		}
	}

	public void RefreshChatBackgroundRed(List<int> chatBackgroundInfo)
	{
		if (!bRedDotsInited)
		{
			return;
		}
		RedDotNode redDot = AzurWorld.RedDotMgr.GetRedDot("FriendChatTipBackground");
		foreach (int item in chatBackgroundInfo)
		{
			if (!m_redTypeChatBackground.ContainsKey(item))
			{
				BubbleBackGroundStatus byConfigBackgroundInfoStatus = m_chatStore.GetByConfigBackgroundInfoStatus(item);
				TDChatBg data = TDBaseTable<TDChatBgTable, TDChatBg, int>.GetData(item);
				if (byConfigBackgroundInfoStatus != BubbleBackGroundStatus.Lock && byConfigBackgroundInfoStatus != BubbleBackGroundStatus.None && data.showType != 0 && data.showType != -1)
				{
					string text = string.Format("{0}_{1}", "FriendChatTipBackground", item);
					m_chatBackgroundRedType.Add(text, item);
					m_redTypeChatBackground.Add(item, text);
					AzurWorld.RedDotMgr.RegistRedDot(text, redDot, CheckShowTypeChatBackground);
				}
			}
		}
	}

	public void RefreshChatBubbleRed(List<int> chatBubbleInfo)
	{
		if (!bRedDotsInited)
		{
			return;
		}
		RedDotNode redDot = AzurWorld.RedDotMgr.GetRedDot("FriendChatTipBubble");
		foreach (int item in chatBubbleInfo)
		{
			if (!m_redTypeChatBubble.ContainsKey(item))
			{
				BubbleBackGroundStatus byConfigBubbleInfoStatus = m_chatStore.GetByConfigBubbleInfoStatus(item);
				TDChatBubble data = TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetData(item);
				if (byConfigBubbleInfoStatus != BubbleBackGroundStatus.Lock && byConfigBubbleInfoStatus != BubbleBackGroundStatus.None && data.showType != 0 && data.showType != -1)
				{
					string text = string.Format("{0}_{1}", "FriendChatTipBubble", item);
					m_chatBubbleRedType.Add(text, item);
					m_redTypeChatBubble.Add(item, text);
					AzurWorld.RedDotMgr.RegistRedDot(text, redDot, CheckShowTypeChatBubble);
				}
			}
		}
	}

	private bool CheckShowTypeChatBubble(RedDotNode node)
	{
		bool result = false;
		if (m_chatBubbleRedType.TryGetValue(node.name, out var _))
		{
			result = !AzurWorld.RedDotMgr.HaveNew(node.name);
		}
		return result;
	}

	private bool CheckShowTypeChatBackground(RedDotNode node)
	{
		bool result = false;
		if (m_chatBackgroundRedType.TryGetValue(node.name, out var _))
		{
			result = !AzurWorld.RedDotMgr.HaveNew(node.name);
		}
		return result;
	}

	private bool CheckShowChat(RedDotNode node)
	{
		return StoreManager.GetStore<SystemUnlockStore>()?.GetSystemIsOpen(18) ?? false;
	}

	public int GetByChatBubbleId()
	{
		return m_chatStore.GetNowChatBubble();
	}

	public int GetByChatBackgroundId()
	{
		return m_chatStore.GetNowChatBackground();
	}
}
