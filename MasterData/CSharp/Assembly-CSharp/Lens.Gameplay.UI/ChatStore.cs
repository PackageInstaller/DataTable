using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class ChatStore : BaseStore
{
	private List<ChatBackgroundInfo> m_chatBackgroundInfoLst;

	private Dictionary<int, int> m_chatBackgroundIndexInfo;

	private int m_nowChatBackgroundId;

	private List<ChatBubbleInfo> m_chatBubbleInfoLst;

	private Dictionary<int, int> m_chatBubbleIndexInfo;

	private int m_nowChatBubbleId;

	public void OnSocket_SCChatBubbleInfo(int errorCode, SCChatBubbleInfo msgData)
	{
		OnPopulateChatBubble(msgData);
	}

	public void OnSocket_SCChatBackgroundInfo(int errorCode, SCChatBackgroundInfo msgData)
	{
		OnPopulateChatBackground(msgData);
	}

	public void Req_CSProtoChatBubbleChange(uint chatBubbleId)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = chatBubbleId;
		NetManager.SendMessage(CSProtoIDType.CSProtoChatBubbleChangeReq, cSUint);
	}

	public void Req_CSProtoChatBackgroundChange(uint chatBubbleId)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = chatBubbleId;
		NetManager.SendMessage(CSProtoIDType.CSProtoChatBackgroundChangeReq, cSUint);
	}

	public override void Initialize()
	{
		InitChatBubble();
		InitChatBackground();
	}

	public override void Clear()
	{
		ChatBubbleClear();
		ChatBackgroundClear();
	}

	private void InitChatBackground()
	{
		m_chatBackgroundInfoLst = new List<ChatBackgroundInfo>();
		m_chatBackgroundIndexInfo = new Dictionary<int, int>();
		int num = 0;
		foreach (KeyValuePair<int, TDChatBg> item in TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance())
		{
			int key = item.Key;
			TDChatBg value = item.Value;
			ChatBackgroundInfo chatBackgroundInfo = ClassManager.Get<ChatBackgroundInfo>();
			chatBackgroundInfo.OnReset();
			chatBackgroundInfo.info_ConfigId = key;
			chatBackgroundInfo.info_Type = (BubbleShowType)value.showType;
			chatBackgroundInfo.info_Status = BubbleBackGroundStatus.Lock;
			m_chatBackgroundInfoLst.Add(chatBackgroundInfo);
			m_chatBackgroundIndexInfo.Add(key, num);
			num++;
		}
	}

	private void ChatBackgroundClear()
	{
		foreach (ChatBackgroundInfo item in m_chatBackgroundInfoLst)
		{
			ClassManager.Free(item);
		}
		m_chatBackgroundInfoLst.Clear();
		m_chatBackgroundIndexInfo.Clear();
	}

	public int GetNowChatBackground()
	{
		return m_nowChatBackgroundId;
	}

	public List<int> GetByBackgroundInfoConfigId()
	{
		List<int> list = new List<int>();
		foreach (ChatBackgroundInfo item in m_chatBackgroundInfoLst)
		{
			list.Add(item.info_ConfigId);
		}
		return list;
	}

	public BubbleBackGroundStatus GetByConfigBackgroundInfoStatus(int id)
	{
		if (m_chatBackgroundIndexInfo.TryGetValue(id, out var value) && m_chatBackgroundInfoLst.get_Item(value) != null)
		{
			return m_chatBackgroundInfoLst.get_Item(value).info_Status;
		}
		return BubbleBackGroundStatus.None;
	}

	public BubbleShowType GetByConfigBackgroundInfoType(int id)
	{
		if (m_chatBackgroundIndexInfo.TryGetValue(id, out var value) && m_chatBackgroundInfoLst.get_Item(value) != null)
		{
			TDChatBg data = TDBaseTable<TDChatBgTable, TDChatBg, int>.GetData(id);
			if (data.showType != (int)m_chatBackgroundInfoLst.get_Item(value).info_Type)
			{
				m_chatBackgroundInfoLst.get_Item(value).info_Type = (BubbleShowType)data.showType;
			}
			if (data.showType == 2 && m_chatBackgroundInfoLst.get_Item(value).info_Status == BubbleBackGroundStatus.Lock && !string.IsNullOrEmpty(data.showStartTime) && !string.IsNullOrEmpty(data.showEndTime) && (TimeUtility.TimeStringToTimestamp(data.showStartTime, "yyyyMMdd-HHmmss") >= TimeUtility.NowServer || TimeUtility.TimeStringToTimestamp(data.showEndTime, "yyyyMMdd-HHmmss") <= TimeUtility.NowServer))
			{
				return BubbleShowType.None;
			}
			return m_chatBackgroundInfoLst.get_Item(value).info_Type;
		}
		return BubbleShowType.None;
	}

	public void OnPopulateChatBackground(SCChatBackgroundInfo msgData)
	{
		if (msgData == null)
		{
			return;
		}
		if (msgData.ShouldSerializeUseBackground())
		{
			if (m_nowChatBackgroundId != 0 && m_nowChatBackgroundId != (int)msgData.useBackground && m_chatBackgroundIndexInfo.TryGetValue(m_nowChatBackgroundId, out var value) && m_chatBackgroundInfoLst.get_Item(value) != null)
			{
				m_chatBackgroundInfoLst.get_Item(value).info_Status = BubbleBackGroundStatus.NotInUse;
			}
			m_nowChatBackgroundId = (int)msgData.useBackground;
		}
		if (msgData.unlockBackgrounds != null)
		{
			List<int> list = new List<int>();
			uint[] unlockBackgrounds = msgData.unlockBackgrounds;
			foreach (uint num in unlockBackgrounds)
			{
				if (m_chatBackgroundIndexInfo.TryGetValue((int)num, out var value2) && m_chatBackgroundInfoLst.get_Item(value2) != null)
				{
					list.Add((int)num);
					m_chatBackgroundInfoLst.get_Item(value2).info_Status = BubbleBackGroundStatus.NotInUse;
				}
			}
			AzurWorld.ChatMgr.RefreshChatBackgroundRed(list);
		}
		if (m_chatBackgroundIndexInfo.TryGetValue(m_nowChatBackgroundId, out var value3) && m_chatBackgroundInfoLst.get_Item(value3) != null)
		{
			m_chatBackgroundInfoLst.get_Item(value3).info_Status = BubbleBackGroundStatus.InUse;
		}
		EventAdapter<EChatStoreEvent>.instance.Dispatch(EChatStoreEvent.RefreshChatBackground);
	}

	private void InitChatBubble()
	{
		m_chatBubbleInfoLst = new List<ChatBubbleInfo>();
		m_chatBubbleIndexInfo = new Dictionary<int, int>();
		int num = 0;
		foreach (KeyValuePair<int, TDChatBubble> item in TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance())
		{
			int key = item.Key;
			TDChatBubble value = item.Value;
			ChatBubbleInfo chatBubbleInfo = ClassManager.Get<ChatBubbleInfo>();
			chatBubbleInfo.OnReset();
			chatBubbleInfo.info_ConfigId = key;
			chatBubbleInfo.info_Type = (BubbleShowType)value.showType;
			chatBubbleInfo.info_Status = BubbleBackGroundStatus.Lock;
			m_chatBubbleInfoLst.Add(chatBubbleInfo);
			m_chatBubbleIndexInfo.Add(key, num);
			num++;
		}
	}

	private void ChatBubbleClear()
	{
		foreach (ChatBubbleInfo item in m_chatBubbleInfoLst)
		{
			ClassManager.Free(item);
		}
		m_chatBackgroundInfoLst.Clear();
		m_chatBubbleIndexInfo.Clear();
	}

	public int GetNowChatBubble()
	{
		return m_nowChatBubbleId;
	}

	public List<int> GetByBubbleInfoConfigId()
	{
		List<int> list = new List<int>();
		foreach (ChatBubbleInfo item in m_chatBubbleInfoLst)
		{
			list.Add(item.info_ConfigId);
		}
		return list;
	}

	public BubbleBackGroundStatus GetByConfigBubbleInfoStatus(int id)
	{
		if (m_chatBubbleIndexInfo.TryGetValue(id, out var value) && m_chatBubbleInfoLst.get_Item(value) != null)
		{
			return m_chatBubbleInfoLst.get_Item(value).info_Status;
		}
		return BubbleBackGroundStatus.None;
	}

	public BubbleShowType GetByConfigBubbleInfoType(int id)
	{
		if (m_chatBubbleIndexInfo.TryGetValue(id, out var value) && m_chatBubbleInfoLst.get_Item(value) != null)
		{
			TDChatBubble data = TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetData(id);
			if (data.showType != (int)m_chatBubbleInfoLst.get_Item(value).info_Type)
			{
				m_chatBubbleInfoLst.get_Item(value).info_Type = (BubbleShowType)data.showType;
			}
			if (data.showType == 2 && m_chatBubbleInfoLst.get_Item(value).info_Status == BubbleBackGroundStatus.Lock && !string.IsNullOrEmpty(data.showStartTime) && !string.IsNullOrEmpty(data.showEndTime) && (TimeUtility.TimeStringToTimestamp(data.showStartTime, "yyyyMMdd-HHmmss") >= TimeUtility.NowServer || TimeUtility.TimeStringToTimestamp(data.showEndTime, "yyyyMMdd-HHmmss") <= TimeUtility.NowServer))
			{
				return BubbleShowType.None;
			}
			return m_chatBubbleInfoLst.get_Item(value).info_Type;
		}
		return BubbleShowType.None;
	}

	public void OnPopulateChatBubble(SCChatBubbleInfo msgData)
	{
		if (msgData == null)
		{
			return;
		}
		if (msgData.ShouldSerializeUseBubble())
		{
			if (m_nowChatBackgroundId != 0 && m_nowChatBubbleId != (int)msgData.useBubble && m_chatBubbleIndexInfo.TryGetValue(m_nowChatBubbleId, out var value) && m_chatBubbleInfoLst.get_Item(value) != null)
			{
				m_chatBubbleInfoLst.get_Item(value).info_Status = BubbleBackGroundStatus.NotInUse;
			}
			m_nowChatBubbleId = (int)msgData.useBubble;
		}
		if (msgData.unlockBubbles != null)
		{
			List<int> list = new List<int>();
			uint[] unlockBubbles = msgData.unlockBubbles;
			foreach (uint num in unlockBubbles)
			{
				if (m_chatBubbleIndexInfo.TryGetValue((int)num, out var value2) && m_chatBubbleInfoLst.get_Item(value2) != null)
				{
					list.Add((int)num);
					m_chatBubbleInfoLst.get_Item(value2).info_Status = BubbleBackGroundStatus.NotInUse;
				}
			}
			AzurWorld.ChatMgr.RefreshChatBubbleRed(list);
		}
		if (m_chatBubbleIndexInfo.TryGetValue(m_nowChatBubbleId, out var value3) && m_chatBubbleInfoLst.get_Item(value3) != null)
		{
			m_chatBubbleInfoLst.get_Item(value3).info_Status = BubbleBackGroundStatus.InUse;
		}
		EventAdapter<EChatStoreEvent>.instance.Dispatch(EChatStoreEvent.RefreshChatBubble);
	}
}
