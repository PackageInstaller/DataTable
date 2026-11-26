using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class StoryStore : BaseStore
{
	private Queue<StoryPlayParam> m_CachedPlayList = new Queue<StoryPlayParam>();

	private Dictionary<int, bool> m_RecordStoryIds = new Dictionary<int, bool>();

	private bool m_IsAutoPlay;

	private int m_StorySpeedId;

	private bool m_BoradClickEnabled = true;

	public bool BoradClickEnabled
	{
		get
		{
			return m_BoradClickEnabled;
		}
		set
		{
			if (m_BoradClickEnabled != value)
			{
				m_BoradClickEnabled = value;
				EventAdapter<EStoryEvent>.instance.DispatchEvent(EStoryEvent.BoradClickEnabledChanged);
			}
		}
	}

	public int StoryUIClickCount { get; set; }

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<StoryPlayParam> enumerator = m_CachedPlayList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				StoryPlayParam current = enumerator.Current;
				if (current != null && current.storyId != 0)
				{
					current.NotifyStoryStart(started: false);
					ClassManager.Free(current);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_CachedPlayList.Clear();
		m_RecordStoryIds.Clear();
		m_IsAutoPlay = false;
		StoryUIClickCount = 0;
	}

	public void CachePlayParam(StoryPlayParam playParam)
	{
		if (playParam != null)
		{
			m_CachedPlayList.Enqueue(playParam);
		}
	}

	public bool HasCachedPlayParam()
	{
		return m_CachedPlayList.Count > 0;
	}

	public StoryPlayParam GetCachedPlayParam(int storyId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<StoryPlayParam> enumerator = m_CachedPlayList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				StoryPlayParam current = enumerator.Current;
				if (current != null && current.storyId == storyId)
				{
					return current;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return null;
	}

	public StoryPlayParam GetNextCachedPlayParam()
	{
		if (m_CachedPlayList.Count > 0)
		{
			return m_CachedPlayList.Dequeue();
		}
		return null;
	}

	public void ReportStoryWatch(int storyId, int storyType, int tag, bool isSkip)
	{
		if (storyId != 0 && !(TDBaseTable<TDStoryTable, TDStory, int>.GetData(storyId) == null))
		{
			CSSetStory cSSetStory = ProtoFactory.Get<CSSetStory>();
			cSSetStory.storyId = (uint)storyId;
			cSSetStory.storyType = (uint)storyType;
			cSSetStory.tag = (uint)tag;
			cSSetStory.isSkip = isSkip;
			cSSetStory.param = (uint)StoryUIClickCount;
			ReqSetStoryId(cSSetStory);
		}
	}

	public void ReqSetStoryId(CSSetStory data, Action callBack = null)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoSetStoryId, data, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				int u = (int)(msgData as CSUint32).u32;
				m_RecordStoryIds.set_Item(u, true);
				callBack?.Invoke();
			}
		}, isMask: false);
	}

	public void SyncStory(SCStorySync msg)
	{
		uint[] array = msg?.infos?.infos;
		if (array != null)
		{
			uint[] array2 = array;
			foreach (uint key in array2)
			{
				m_RecordStoryIds.set_Item((int)key, true);
			}
		}
	}

	public bool IsStoryRecord(int storyId)
	{
		bool value;
		return m_RecordStoryIds.TryGetValue(storyId, out value) & value;
	}

	public void SetAutoPlay(bool isAutoPlay)
	{
		m_IsAutoPlay = isAutoPlay;
	}

	public bool IsAutoPlay()
	{
		return m_IsAutoPlay;
	}

	public void SetPlaySpeed(int speedId)
	{
		if (m_StorySpeedId != speedId)
		{
			TDStorySpeed data = TDBaseTable<TDStorySpeedTable, TDStorySpeed, int>.GetData(speedId);
			if (!(null == data))
			{
				m_StorySpeedId = speedId;
			}
		}
	}

	public int GetPlaySpeedId()
	{
		return m_StorySpeedId;
	}

	public float GetPlaySpeed()
	{
		TDStorySpeed data = TDBaseTable<TDStorySpeedTable, TDStorySpeed, int>.GetData(m_StorySpeedId);
		if (null == data)
		{
			return 1f;
		}
		return data.speed;
	}

	public bool IsStoryCanPlay(int storyId)
	{
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(storyId);
		if (data == null)
		{
			return false;
		}
		if (data.isRepeat != 1)
		{
			return IsStoryRecord(storyId);
		}
		return true;
	}
}
