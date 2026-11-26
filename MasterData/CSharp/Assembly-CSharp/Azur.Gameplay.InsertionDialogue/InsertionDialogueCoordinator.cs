using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.InsertionDialogue;

public class InsertionDialogueCoordinator : BasePlay<EInsertionDialogueEvent>
{
	public const float STOP_TOLERATE_DURATION = 0.75f;

	private Dictionary<EDialogueModule, IInsertionDialogue> m_PlayingDialogueDic;

	private Dictionary<EDialogueModule, IInsertionDialogue> m_PendingDialogueDic;

	private Dictionary<EDialogueModule, IInsertionDialogue> m_StoppingDialogueDic;

	private Dictionary<EDialogueModule, float> m_StopTolerateTimerDic;

	private DialogueFactory m_Factory;

	public Dictionary<EDialogueModule, IInsertionDialogue> PlayingDialogueDic => m_PlayingDialogueDic;

	protected override void OnCreate()
	{
		m_PlayingDialogueDic = new Dictionary<EDialogueModule, IInsertionDialogue>();
		m_PendingDialogueDic = new Dictionary<EDialogueModule, IInsertionDialogue>();
		m_StoppingDialogueDic = new Dictionary<EDialogueModule, IInsertionDialogue>();
		m_StopTolerateTimerDic = new Dictionary<EDialogueModule, float>();
		m_Factory = ClassManager.Get<DialogueFactory>();
		SubscribeEvents();
	}

	protected override void OnDispose()
	{
		UnsubscribeEvents();
		StopAllDialogues(isImmediately: true, removePending: true);
		m_PlayingDialogueDic = null;
		m_PendingDialogueDic = null;
		m_StoppingDialogueDic = null;
		m_StopTolerateTimerDic = null;
		ClassManager.Free(m_Factory);
		m_Factory = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_StoppingDialogueDic == null || m_StopTolerateTimerDic == null)
		{
			MJLog.LogError("InsertionDialogueCoordinator Not OnCreate!!!!", ELogModule.Story);
		}
		else
		{
			if (m_StoppingDialogueDic.Count <= 0)
			{
				return;
			}
			List<EDialogueModule> list = null;
			foreach (KeyValuePair<EDialogueModule, IInsertionDialogue> item in m_StoppingDialogueDic)
			{
				float num = m_StopTolerateTimerDic.get_Item(item.Key);
				m_StopTolerateTimerDic.set_Item(item.Key, num - deltaTime);
				if (num <= 0f)
				{
					if (list == null)
					{
						list = AzurCollectionPool<List<EDialogueModule>, EDialogueModule>.Get();
					}
					list.Add(item.Key);
				}
			}
			if (list == null)
			{
				return;
			}
			foreach (EDialogueModule item2 in list)
			{
				OnReachTolerateDuration(m_StoppingDialogueDic.get_Item(item2));
			}
			list.Clear();
			AzurCollectionPool<List<EDialogueModule>, EDialogueModule>.Release(list);
		}
	}

	public void Play(InsertionDialogueArgBase playArg)
	{
		TryPlay(playArg);
	}

	public bool TryPlay(InsertionDialogueArgBase playArg)
	{
		VarList args = VarList.Get() < playArg;
		Dispatch(EInsertionDialogueEvent.TryPlay, args);
		if (!CheckExternalState())
		{
			return false;
		}
		if (playArg.module == EDialogueModule.None || playArg.source == EDialogueSource.None || !playArg.isValid)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		if (m_PlayingDialogueDic.TryGetValue(playArg.module, out var value))
		{
			flag = true;
			if (value.source == playArg.source)
			{
				if (value.state == EDialogueState.Playing)
				{
					if (value.IsSameDialogue(playArg))
					{
						return true;
					}
					if (value.AllowParallel)
					{
						value.AddParallel(playArg);
						return true;
					}
					flag2 = true;
				}
			}
			else if (value.source == EDialogueSource.Battle && playArg.source == EDialogueSource.Story)
			{
				flag2 = true;
			}
		}
		bool flag3 = false;
		if (m_PendingDialogueDic.TryGetValue(playArg.module, out var value2))
		{
			if (flag)
			{
				if (value2.source == EDialogueSource.Story && playArg.source == EDialogueSource.Battle)
				{
					return false;
				}
				if (value2.IsSameDialogue(playArg))
				{
					flag3 = true;
				}
				if (value2.source == playArg.source && value2.AllowParallel)
				{
					value2.AddParallel(playArg);
					flag3 = true;
				}
			}
			if (!flag3)
			{
				RemovePendingInternal(value2);
			}
		}
		if (flag3)
		{
			if (flag2)
			{
				StopInternal(value);
			}
			return true;
		}
		IInsertionDialogue insertionDialogue = m_Factory.CreateDialogue(playArg, CheckDialogueStatesAndPlayPending);
		if (insertionDialogue == null || insertionDialogue.state != EDialogueState.Idle || insertionDialogue.module == EDialogueModule.None || insertionDialogue.source == EDialogueSource.None)
		{
			MJLog.LogError("播放插入对话 失败,参数:{0}", playArg, ELogModule.InsertionDialogue);
			return false;
		}
		if (flag)
		{
			m_PendingDialogueDic.Add(playArg.module, insertionDialogue);
			if (flag2)
			{
				StopInternal(value);
			}
		}
		else
		{
			PlayInternal(insertionDialogue);
		}
		return true;
	}

	public void StopAllDialogues(bool isImmediately = false, bool removePending = false, bool notifyPending = false)
	{
		if (removePending)
		{
			foreach (IInsertionDialogue value in m_PendingDialogueDic.Values)
			{
				if (notifyPending)
				{
					value.OnStopPending();
				}
				value.Dispose();
			}
			m_PendingDialogueDic.Clear();
		}
		List<EDialogueModule> list = AzurCollectionPool<List<EDialogueModule>, EDialogueModule>.Get();
		list.Clear();
		list.AddRange(m_PlayingDialogueDic.Keys);
		foreach (EDialogueModule item in list)
		{
			if (isImmediately)
			{
				m_PlayingDialogueDic.get_Item(item).StopImmediately();
			}
			else
			{
				m_PlayingDialogueDic.get_Item(item).Stop();
			}
		}
		AzurCollectionPool<List<EDialogueModule>, EDialogueModule>.Release(list);
		if (isImmediately)
		{
			m_PlayingDialogueDic.Clear();
		}
	}

	private void PlayInternal(IInsertionDialogue dialogue)
	{
		if (m_PendingDialogueDic.TryGetValue(dialogue.module, out var value) && value == dialogue)
		{
			m_PendingDialogueDic.Remove(dialogue.module);
		}
		m_PlayingDialogueDic.Add(dialogue.module, dialogue);
		dialogue.Play();
	}

	private void StopInternal(IInsertionDialogue dialogue)
	{
		dialogue.Stop();
		if (m_StoppingDialogueDic.TryGetValue(dialogue.module, out var value))
		{
			MJLog.LogError("已经有正在尝试停止的dialogue:{0}", value, ELogModule.InsertionDialogue);
			OnReachTolerateDuration(value);
		}
		if (m_PlayingDialogueDic.TryGetValue(dialogue.module, out var value2) && value2 == dialogue)
		{
			m_StoppingDialogueDic.set_Item(dialogue.module, dialogue);
			m_StopTolerateTimerDic.set_Item(dialogue.module, 0.75f);
		}
	}

	private void RemovePendingInternal(IInsertionDialogue dialogue)
	{
		dialogue.OnStopPending();
		dialogue.Dispose();
		m_PendingDialogueDic.Remove(dialogue.module);
	}

	private void RemovePlayingInternal(IInsertionDialogue dialogue)
	{
		dialogue.Dispose();
		m_PlayingDialogueDic.Remove(dialogue.module);
	}

	private void OnReachTolerateDuration(IInsertionDialogue dialogue)
	{
		if (dialogue != null)
		{
			CheckDialogueStatesAndPlayPending(dialogue);
		}
	}

	private bool CheckExternalState()
	{
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			return false;
		}
		return true;
	}

	private void CheckDialogueStatesAndPlayPending(IInsertionDialogue dialogue)
	{
		if (m_PlayingDialogueDic == null)
		{
			return;
		}
		if (m_PlayingDialogueDic.TryGetValue(dialogue.module, out var value) && value == dialogue)
		{
			RemovePlayingInternal(dialogue);
		}
		if (m_StoppingDialogueDic.TryGetValue(dialogue.module, out var value2) && value2 == dialogue)
		{
			m_StoppingDialogueDic.Remove(dialogue.module);
			m_StopTolerateTimerDic.set_Item(dialogue.module, 0f);
		}
		if (m_PendingDialogueDic.Count == 0 && m_PlayingDialogueDic.Count == 0)
		{
			return;
		}
		List<EDialogueModule> list = AzurCollectionPool<List<EDialogueModule>, EDialogueModule>.Get();
		list.Clear();
		foreach (KeyValuePair<EDialogueModule, IInsertionDialogue> item in m_PlayingDialogueDic)
		{
			if (item.Value.state == EDialogueState.Idle || item.Value.state == EDialogueState.None)
			{
				list.Add(item.Key);
			}
		}
		foreach (EDialogueModule item2 in list)
		{
			RemovePlayingInternal(m_PlayingDialogueDic.get_Item(item2));
		}
		bool flag = CheckExternalState();
		list.Clear();
		foreach (KeyValuePair<EDialogueModule, IInsertionDialogue> item3 in m_PendingDialogueDic)
		{
			if (!m_PlayingDialogueDic.ContainsKey(item3.Key))
			{
				list.Add(item3.Key);
			}
		}
		foreach (EDialogueModule item4 in list)
		{
			IInsertionDialogue dialogue2 = m_PendingDialogueDic.get_Item(item4);
			if (flag)
			{
				PlayInternal(dialogue2);
			}
			else
			{
				RemovePendingInternal(dialogue2);
			}
		}
		AzurCollectionPool<List<EDialogueModule>, EDialogueModule>.Release(list);
	}

	private void SubscribeEvents()
	{
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryStart, OnStoryStart);
	}

	private void UnsubscribeEvents()
	{
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryStart, OnStoryStart);
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(args.GetInt(0));
		if (data != null && data.storyType != 2)
		{
			StopAllDialogues(isImmediately: true, removePending: true, notifyPending: true);
		}
	}
}
