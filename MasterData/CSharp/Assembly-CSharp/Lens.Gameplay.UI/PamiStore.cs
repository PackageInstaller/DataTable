using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine.Pool;

namespace Lens.Gameplay.UI;

public class PamiStore : BaseStore
{
	private const int PAMI_LETTER_FINISH_CONDITION = 12082;

	private Dictionary<int, PamiLetter> m_letters;

	private Dictionary<int, Dictionary<int, PamiLetterGroup>> m_categoryToletterGroups;

	private bool m_isSynced;

	private List<PamiLetterGroup> m_newGroupList;

	private List<PamiLetter> m_newLetterList;

	private List<PamiLetterText> m_newTextList;

	public void SyncPamiMail_9970(int errorCode, SCPamiMailSync pamiMailSync)
	{
		if (pamiMailSync != null)
		{
			MergeData(pamiMailSync.mailTabs);
			EventAdapter<EPamiStoreEvent>.instance.Dispatch(EPamiStoreEvent.PamiLetterSync);
			AzurWorld.RedDotMgr.MarkDirty("PamiMailbox");
		}
	}

	public void ReqPamiMailRead(int letterGuid, OnNetMsgCallback callback = null)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)letterGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoPamiMailRead, cSUint, (int errorCode, object message) =>
		{
			if (errorCode == 0)
			{
				ApplyRead(letterGuid);
			}
			callback?.Invoke(errorCode, message);
		}, isMask: false);
	}

	public void ReqPamiMailReply(int textGuid, int replyId, OnNetMsgCallback callback = null)
	{
		CSPamiMailChoose cSPamiMailChoose = ProtoFactory.Get<CSPamiMailChoose>();
		cSPamiMailChoose.textId = (uint)textGuid;
		cSPamiMailChoose.replyId = (uint)replyId;
		NetManager.SendMessage(CSProtoIDType.CSProtoPamiMailChoose, cSPamiMailChoose, (int errorCode, object message) =>
		{
			if (errorCode == 0)
			{
				ApplyReply(textGuid, replyId);
			}
			callback?.Invoke(errorCode, message);
		}, isMask: false);
	}

	public void ReqPamiMailReward(int textGuid, OnNetMsgCallback callback = null)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)textGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoPamiMailReward, cSUint, (int errorCode, object message) =>
		{
			if (errorCode == 0)
			{
				ApplyReward(textGuid);
			}
			callback?.Invoke(errorCode, message);
		}, isMask: false);
	}

	public void SyncPamiMail_DayChanged(int errorCode, ProtoNullRsp rsp)
	{
		DayChangedCheck();
	}

	public override void Initialize()
	{
		m_letters = new Dictionary<int, PamiLetter>();
		m_categoryToletterGroups = new Dictionary<int, Dictionary<int, PamiLetterGroup>>();
		m_isSynced = false;
		if (m_newGroupList == null)
		{
			m_newGroupList = new List<PamiLetterGroup>();
		}
		if (m_newLetterList == null)
		{
			m_newLetterList = new List<PamiLetter>();
		}
		if (m_newTextList == null)
		{
			m_newTextList = new List<PamiLetterText>();
		}
	}

	[Obsolete("给 PamiLetterGroup 调用的，不要用")]
	internal void AddNewLetter(PamiLetter letter)
	{
		if (!m_letters.TryGetValue(letter.guid, out var _))
		{
			m_letters.set_Item(letter.guid, letter);
		}
	}

	private void MergeData(List<PamiMailTab> mailList)
	{
		double nowServer = TimeUtility.NowServer;
		foreach (PamiMailTab mail in mailList)
		{
			_ = mail.mailType;
			foreach (PamiMailLetterContent content in mail.contents)
			{
				int mailId = (int)content.mailId;
				TDPamiLetterList data = TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetData(mailId);
				if (data.disappear > 0 && (double)(content.timestamp + (uint)data.disappear) <= nowServer)
				{
					continue;
				}
				if (m_letters.TryGetValue(mailId, out var value))
				{
					int count = value.textList.Count;
					value.Populate(content);
					for (int i = count; i < value.textList.Count; i++)
					{
						if (m_isSynced)
						{
							m_newTextList.Add(value.textList.get_Item(i));
						}
					}
					continue;
				}
				value = new PamiLetter();
				value.Populate(content);
				if (value.textList.Count == 0)
				{
					continue;
				}
				for (int j = 0; j < value.textList.Count; j++)
				{
					if (m_isSynced)
					{
						m_newTextList.Add(value.textList.get_Item(j));
					}
				}
				if (m_isSynced)
				{
					m_newLetterList.Add(value);
				}
				TDPamiLetterGroup data2 = TDBaseTable<TDPamiLetterGroupTable, TDPamiLetterGroup, int>.GetData(value.groupId);
				if (!m_categoryToletterGroups.TryGetValue(data2.categoryId, out var value2))
				{
					value2 = new Dictionary<int, PamiLetterGroup>();
					m_categoryToletterGroups.set_Item(data2.categoryId, value2);
				}
				if (!value2.ContainsKey(value.groupId))
				{
					PamiLetterGroup pamiLetterGroup = new PamiLetterGroup(value.groupId);
					value2.set_Item(value.groupId, pamiLetterGroup);
					if (m_isSynced)
					{
						m_newGroupList.Add(pamiLetterGroup);
					}
				}
				value2.get_Item(value.groupId).AddLetter(value);
			}
		}
		RefreshRedDots();
		SendNewEvents();
		m_isSynced = true;
	}

	private void SendNewEvents()
	{
		VarList varList = VarList.Get();
		foreach (PamiLetterGroup newGroup in m_newGroupList)
		{
			varList.AddInt(newGroup.groupId);
		}
		EventAdapter<EPamiStoreEvent>.instance.Dispatch(EPamiStoreEvent.PamiNewGroup, varList);
		varList.Clear();
		foreach (PamiLetter newLetter in m_newLetterList)
		{
			varList.AddInt(newLetter.guid);
		}
		EventAdapter<EPamiStoreEvent>.instance.Dispatch(EPamiStoreEvent.PamiNewLetter, varList);
		varList.Clear();
		foreach (PamiLetterText newText in m_newTextList)
		{
			varList.AddInt(newText.guid);
		}
		EventAdapter<EPamiStoreEvent>.instance.Dispatch(EPamiStoreEvent.PamiNewText, varList);
		m_newGroupList.Clear();
		m_newLetterList.Clear();
		m_newTextList.Clear();
	}

	public void RefreshRedDots()
	{
		foreach (Dictionary<int, PamiLetterGroup> value in m_categoryToletterGroups.Values)
		{
			foreach (PamiLetterGroup value2 in value.Values)
			{
				value2.RefreshRedDot();
			}
		}
	}

	private void ApplyReply(int textGuid, int selectedReplyId)
	{
		foreach (PamiLetter value in m_letters.Values)
		{
			if (value.ApplyReply(textGuid, selectedReplyId))
			{
				NotifyRedDotChanged();
				break;
			}
		}
	}

	private void ApplyRead(int letterGuid)
	{
		if (m_letters.TryGetValue(letterGuid, out var value))
		{
			value.ApplyRead();
			NotifyRedDotChanged();
		}
	}

	private void ApplyReward(int textGuid)
	{
		foreach (PamiLetter value in m_letters.Values)
		{
			if (value.ApplyReward(textGuid))
			{
				NotifyRedDotChanged();
				break;
			}
		}
	}

	private void NotifyRedDotChanged()
	{
		RefreshRedDots();
		EventAdapter<EPamiStoreEvent>.instance.Dispatch(EPamiStoreEvent.PamiLetterSync);
		AzurWorld.RedDotMgr.MarkDirty("PamiMailbox");
	}

	public void AddNewText(PamiLetter letter, PamiLetterText text)
	{
		TDPamiLetterList data = TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetData(letter.letterId);
		if (data.disappear > 0 && (double)(letter.timestamp + (uint)data.disappear) <= TimeUtility.NowServer)
		{
			return;
		}
		TDPamiLetterGroup data2 = TDBaseTable<TDPamiLetterGroupTable, TDPamiLetterGroup, int>.GetData(letter.groupId);
		if (m_letters.TryGetValue(letter.guid, out var value))
		{
			if (!value.textList.Contains(text))
			{
				value.textList.Add(text);
				value.latestRead = false;
				value.RefreshRedDot();
				m_newTextList.Add(text);
				if (m_categoryToletterGroups.TryGetValue(data2.categoryId, out var value2))
				{
					value2.get_Item(letter.groupId).RefreshRedDot();
				}
			}
		}
		else
		{
			letter.textList.Add(text);
			letter.latestRead = false;
			letter.RefreshRedDot();
			m_newTextList.Add(text);
			m_newLetterList.Add(letter);
			if (!m_categoryToletterGroups.TryGetValue(data2.categoryId, out var value3))
			{
				value3 = new Dictionary<int, PamiLetterGroup>();
				m_categoryToletterGroups.set_Item(data2.categoryId, value3);
			}
			if (!value3.ContainsKey(letter.groupId))
			{
				PamiLetterGroup pamiLetterGroup = new PamiLetterGroup(letter.groupId);
				value3.set_Item(letter.groupId, pamiLetterGroup);
				m_newGroupList.Add(pamiLetterGroup);
			}
			value3.get_Item(letter.groupId).AddLetter(letter);
		}
		SendNewEvents();
		EventAdapter<EPamiStoreEvent>.instance.Dispatch(EPamiStoreEvent.PamiLetterSync);
		AzurWorld.RedDotMgr.MarkDirty("PamiMailbox");
	}

	private void DayChangedCheck()
	{
		double nowServer = TimeUtility.NowServer;
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (Dictionary<int, PamiLetterGroup> value in m_categoryToletterGroups.Values)
		{
			list.Clear();
			foreach (PamiLetterGroup value2 in value.Values)
			{
				for (int num = value2.letters.Count - 1; num >= 0; num--)
				{
					PamiLetter pamiLetter = value2.letters.get_Item(num);
					TDPamiLetterList data = TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetData(pamiLetter.letterId);
					if (data.disappear > 0 && (double)(pamiLetter.timestamp + (uint)data.disappear) <= nowServer)
					{
						value2.letters.RemoveAt(num);
						m_letters.Remove(pamiLetter.guid);
					}
				}
				if (value2.letters.Count == 0)
				{
					list.Add(value2.groupId);
				}
				else
				{
					value2.RefreshRedDot();
				}
			}
			foreach (int item in list)
			{
				value.Remove(item);
			}
		}
		CollectionPool<List<int>, int>.Release(list);
		AzurWorld.PamiMgr.ClearReminderState();
		EventAdapter<EPamiStoreEvent>.instance.Dispatch(EPamiStoreEvent.PamiLetterSync);
		AzurWorld.RedDotMgr.MarkDirty("PamiMailbox");
		EventAdapter<EPamiStoreEvent>.instance.Dispatch(EPamiStoreEvent.PamiToDayChangedCheck);
	}

	public override void Clear()
	{
		m_letters.Clear();
		m_categoryToletterGroups.Clear();
	}

	public PamiLetter GetPamiLetter(int guid)
	{
		if (m_letters.TryGetValue(guid, out var value))
		{
			return value;
		}
		return null;
	}

	public uint GetTextDisplayTimestamp(PamiLetter letter, PamiLetterText text)
	{
		uint num = GetReplyTimestamp(letter, text.textId);
		if (num != 0)
		{
			return num;
		}
		TDPamiLetterList data = TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetData(letter.letterId);
		if (data.firstId != text.textId)
		{
			return text.timestamp;
		}
		List<List<int>> listListInt = Singleton<TableMgr>.Instance.GetListListInt(data.conditionVStr);
		for (int i = 0; i < listListInt.Count; i++)
		{
			List<int> list = listListInt.get_Item(i);
			if (list.Count >= 2 && list.get_Item(0) == 12082 && m_letters.TryGetValue(list.get_Item(1), out var value))
			{
				num = Math.Max(num, GetReplyTimestamp(value, 0));
			}
		}
		if (num == 0)
		{
			return text.timestamp;
		}
		return num;
	}

	private static uint GetReplyTimestamp(PamiLetter letter, int nextTextId)
	{
		uint num = 0u;
		for (int i = 0; i < letter.textList.Count; i++)
		{
			PamiLetterText pamiLetterText = letter.textList.get_Item(i);
			if (pamiLetterText.replyId != 0 && pamiLetterText.replyTimestamp != 0 && TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetData(pamiLetterText.replyId).textId == nextTextId)
			{
				num = Math.Max(num, pamiLetterText.replyTimestamp);
			}
		}
		return num;
	}

	public Dictionary<int, PamiLetterGroup> GetPamiLetterGroups(int category)
	{
		if (m_categoryToletterGroups.TryGetValue(category, out var value))
		{
			return value;
		}
		return null;
	}
}
