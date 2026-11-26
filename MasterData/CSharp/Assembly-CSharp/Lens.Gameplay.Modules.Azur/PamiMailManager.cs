using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.Azur;

public class PamiMailManager : BasePlay
{
	protected PamiStore p_pamiStore;

	protected Dictionary<int, CancellationTokenSource> p_asyncDict;

	protected bool p_hasReadReminder;

	protected CancellationTokenSource p_reminderCancallation;

	protected override void OnCreate()
	{
		p_pamiStore = StoreManager.GetStore<PamiStore>();
		p_asyncDict = new Dictionary<int, CancellationTokenSource>();
		EventAdapter<EPamiStoreEvent>.instance.RegisterEvent(EPamiStoreEvent.PamiLetterSync, OnLetterSync);
		AzurWorld.RedDotMgr.RegistRedDot("PamiMailbox", null, RefreshRedDot, isRefresh: true, 60);
	}

	public bool RefreshRedDot(RedDotNode node)
	{
		p_pamiStore.RefreshRedDots();
		bool result = false;
		SystemUnlockStore store = StoreManager.GetStore<SystemUnlockStore>();
		foreach (KeyValuePair<int, TDPamiLetterCategory> item in TDBaseTable<TDPamiLetterCategoryTable, TDPamiLetterCategory, int>.GetInstance())
		{
			TDPamiLetterCategory value = item.Value;
			if (store.GetSystemIsOpen(value.systemId) && ShowCategoryRedDot(value.id))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	protected override void OnDispose()
	{
		EventAdapter<EPamiStoreEvent>.instance.UnregisterEvent(EPamiStoreEvent.PamiLetterSync, OnLetterSync);
		foreach (KeyValuePair<int, CancellationTokenSource> item in p_asyncDict)
		{
			item.Value.Cancel();
		}
		ClearReminderState();
	}

	public void ClearReminderState()
	{
		p_reminderCancallation?.Cancel();
		p_reminderCancallation = null;
		p_hasReadReminder = false;
	}

	private void OnLetterSync(EPamiStoreEvent eventName, VarList data)
	{
		if (!p_hasReadReminder && p_reminderCancallation == null && CheckNewKiboMail() && !UIManager.IsPageShowed("pagePamiMailbox"))
		{
			p_reminderCancallation = new CancellationTokenSource();
			TryJumpToPamiMail(p_reminderCancallation.Token).Forget();
		}
	}

	private bool CheckNewKiboMail()
	{
		Dictionary<int, PamiLetterGroup> pamiLetterGroups = p_pamiStore.GetPamiLetterGroups(2);
		if (pamiLetterGroups == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, PamiLetterGroup> item in pamiLetterGroups)
		{
			if (item.Value.groupId == 201)
			{
				bool flag = false;
				foreach (PamiLetter letter in item.Value.letters)
				{
					if (letter.textList.Count > 1 || letter.latestRead)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return true;
				}
			}
			p_hasReadReminder = true;
		}
		return false;
	}

	protected async UniTaskVoid TryJumpToPamiMail(CancellationToken token)
	{
		bool shouldShow = false;
		while (!shouldShow)
		{
			if (UIManager.IsPageShowed("pagePamiMailbox") || !CheckNewKiboMail())
			{
				p_reminderCancallation = null;
				p_hasReadReminder = true;
				return;
			}
			shouldShow = ShouldShowJump();
			if (shouldShow)
			{
				break;
			}
			await UniTask.Delay(2000, ignoreTimeScale: true, PlayerLoopTiming.Update, token);
		}
		p_reminderCancallation = null;
		p_hasReadReminder = true;
		if (shouldShow)
		{
			UIManager.Open<PagePamiMailReminder>();
		}
	}

	private bool ShouldShowJump()
	{
		if (!LuaShitManager.GameStore.DoFunc<bool>("isEntered"))
		{
			return false;
		}
		if (!WorldSceneManager.IsLoadingComplete(null))
		{
			return false;
		}
		if (UIManager.GetTopPage(EUIGroup.Stack).name != "pageMainCity")
		{
			return false;
		}
		if (BattleManager.IsInBattle(EntityManager.MainPlayer) || BattleManager.IsInBossBattle())
		{
			return false;
		}
		if (AzurWorld.proxyCenter == null || AzurWorld.proxyCenter.curProxy == null)
		{
			return false;
		}
		if (AzurWorld.proxyCenter.curProxy.proxyType != EWorldType.World && AzurWorld.proxyCenter.curProxy.proxyType != EWorldType.Home)
		{
			return false;
		}
		if (AzurWorld.PlayableUnitMgr.IsAnyPlayableRunning())
		{
			return false;
		}
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			return false;
		}
		if (LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			return false;
		}
		if (AzurWorld.UIRestoreMgr.HasRestoreUI())
		{
			return false;
		}
		if (GameFlow.inLoading)
		{
			return false;
		}
		return true;
	}

	public void AddPendingText(PamiLetter letter, PamiLetterText text, float delay)
	{
		AddPendingTextInternal(letter, text, delay).Forget();
	}

	protected async UniTaskVoid AddPendingTextInternal(PamiLetter letter, PamiLetterText text, float delay)
	{
		if (!p_asyncDict.ContainsKey(text.guid))
		{
			CancellationTokenSource tokenSource = new CancellationTokenSource();
			p_asyncDict.Add(text.guid, tokenSource);
			await UniTask.WaitForSeconds(delay, ignoreTimeScale: true, PlayerLoopTiming.Update, tokenSource.Token);
			if (!tokenSource.IsCancellationRequested)
			{
				p_asyncDict.Remove(text.guid);
				p_pamiStore.AddNewText(letter, text);
			}
		}
	}

	public static bool ShowCategoryRedDot(int category)
	{
		Dictionary<int, PamiLetterGroup> pamiLetterGroups = StoreManager.GetStore<PamiStore>().GetPamiLetterGroups(category);
		if (pamiLetterGroups == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, PamiLetterGroup> item in pamiLetterGroups)
		{
			if (item.Value.redDot)
			{
				return true;
			}
		}
		return false;
	}

	public static PamiLetterTextFlag CalculateTextFlag(PamiLetter letter, PamiLetterText text)
	{
		PamiLetterTextFlag pamiLetterTextFlag = PamiLetterTextFlag.None;
		if (!letter.latestRead)
		{
			List<PamiLetterText> textList = letter.textList;
			if (textList.get_Item(textList.Count - 1).guid == text.guid)
			{
				pamiLetterTextFlag |= PamiLetterTextFlag.NotRead;
			}
		}
		TDPamiLetterText data = TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetData(text.textId);
		if (data.teamId != 0 && text.replyId == 0)
		{
			pamiLetterTextFlag |= PamiLetterTextFlag.NotReplied;
		}
		List<List<int>> rewardList = data.GetRewardList();
		if (rewardList != null && rewardList.Count > 0 && !letter.rewardClaimed.Contains(text.guid))
		{
			pamiLetterTextFlag |= PamiLetterTextFlag.NotRewarded;
		}
		return pamiLetterTextFlag;
	}

	public void PaMiKiBoJump(int letterId, int commonJumpId)
	{
		PamiLetter pamiLetter = p_pamiStore.GetPamiLetter(letterId);
		if (pamiLetter != null && pamiLetter.args != null)
		{
			(uint, uint)[] args = pamiLetter.args;
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			for (int i = 0; i < args.Length; i++)
			{
				LuaTable luaTable3 = LuaManager.GetLuaEnv().NewTable();
				luaTable3.Set("attr_id", args[i].Item1);
				luaTable2.Set(i + 1, luaTable3);
			}
			if (args.Length >= 8)
			{
				Vector3 value = new Vector3((float)(int)args[5].Item1 / 100f, (float)(int)args[6].Item1 / 100f, (float)(int)args[7].Item1 / 100f);
				luaTable2.Set("pos", value);
			}
			luaTable.Set("args", luaTable2);
			AzurWorld.JumpMgr.JumpTo(commonJumpId, luaTable, ignoreProxyType: false);
		}
	}
}
