using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuel;

public class ModuleDuelResult : UIModule
{
	private const string RESULT_NOTIFY_ACTIVE = "resultNotifyActive";

	private const string MODULE_DUEL_RESULT_NOTIFY = "moduleDuelResultNotify";

	private GameObjectBinderWrapBool m_resultNotifyActive;

	private UIBindingBinderWrap<ModuleDuelResultNotify> m_moduleDuelResultNotify;

	private const string NOTIFY_ANIMATION = "notifyAnimation";

	private Animation m_notifyAnimation;

	private int continuousKillStart;

	private Dictionary<int, int> continuousKillTime = new Dictionary<int, int>();

	private int multiKillStart;

	private int continuousKillTimeCount;

	private bool notifyStuck;

	private Dictionary<long, PetDuelResultNotifyData> multiKillCache = new Dictionary<long, PetDuelResultNotifyData>();

	private Dictionary<long, bool> accStuck = new Dictionary<long, bool>();

	private HashSet<long> accTimer = new HashSet<long>();

	private Queue<PetDuelResultNotifyData> notifyCache = new Queue<PetDuelResultNotifyData>();

	private PetDuelResultNotifyData nextNotifyCache;

	private TimerComponent m_Timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_notifyAnimation = bind.GetComponent<Animation>("notifyAnimation");
		m_resultNotifyActive = new GameObjectBinderWrapBool("resultNotifyActive", bind);
		m_moduleDuelResultNotify = new UIBindingBinderWrap<ModuleDuelResultNotify>("moduleDuelResultNotify", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleDuelResultNotify.Dispose();
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
		continuousKillStart = TDGameExtend.intVal(TDGameTable.GetData("KIBO_DUEL_CONTINUITY_KO_NUM"));
		foreach (IReadOnlyList<int> item in TDGameExtend.listListVal(TDGameTable.GetData("KIBO_DUEL_CONTINUITY_KO_TIME")))
		{
			int key = item.get_Item(0);
			int value = item.get_Item(1);
			continuousKillTime.set_Item(key, value);
		}
		multiKillStart = TDGameExtend.intVal(TDGameTable.GetData("KIBO_DUEL_ACCUMULATE_KO_NUM"));
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RefreshDuelResult, OnRefreshDuelResult);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestartKiboDuel);
		continuousKillTimeCount = continuousKillTime.Count;
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RefreshDuelResult, OnRefreshDuelResult);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestartKiboDuel);
		m_Timer?.ClearTimer();
	}

	private void Reset()
	{
		DisposeNotifyTimer();
		m_resultNotifyActive.Value = false;
		AzurWorld.KiboDuelSystemMgr.Dispatch(EKiboDuelEvent.KillNotifyVisibleChanged, VarList.Get() < value: false);
		DisposeStuckTimer();
		notifyCache.Clear();
		notifyStuck = false;
		multiKillCache.Clear();
		nextNotifyCache = null;
		DisposeAllAccTimer();
		accTimer.Clear();
		accStuck.Clear();
	}

	private void OnRestartKiboDuel(EKiboDuelEvent e, VarList v)
	{
		Reset();
	}

	private void OnRefreshDuelResult(EKiboDuelEvent e, VarList v)
	{
		KiBoKillInfo data = v.GetObject(0) as KiBoKillInfo;
		if (data == null)
		{
			return;
		}
		bool winNotRecord = (data.isWin ? data.player.notRecord : data.enemy.notRecord);
		long winGuid = (data.isWin ? data.player.guid : data.enemy.guid);
		long loseGuid = (data.isWin ? data.enemy.guid : data.player.guid);
		if (winGuid == loseGuid)
		{
			multiKillCache.set_Item(loseGuid, new PetDuelResultNotifyData
			{
				killCount = 0,
				continuousKillCount = 0,
				killTime = 0f,
				isShutDown = false
			});
			return;
		}
		RecordMultiKillCache(winGuid, loseGuid, winNotRecord);
		if (!accStuck.ContainsKey(winGuid) || !accStuck.get_Item(winGuid))
		{
			bool isShutDown = multiKillCache.get_Item(loseGuid).isShutDown;
			float interval = (notifyStuck ? 2f : 0.1f);
			m_Timer.AddTimerOnce(winGuid.ToString(), (float deltaTime) =>
			{
				accStuck.set_Item(winGuid, false);
				DisposeAccTimer(winGuid);
				CreateNotify(data, winGuid, loseGuid, isShutDown);
			}, interval);
			accTimer.Add(winGuid);
			accStuck.set_Item(winGuid, true);
		}
	}

	private void CreateNotify(KiBoKillInfo data, long winGuid, long loseGuid, bool isShutDown)
	{
		int continuousKillCount = multiKillCache.get_Item(winGuid).continuousKillCount;
		PetDuelResultNotifyData petDuelResultNotifyData = new PetDuelResultNotifyData
		{
			isWin = data.isWin,
			player = data.player,
			enemy = data.enemy,
			isShutDown = isShutDown,
			continuousKillCount = continuousKillCount,
			killCount = multiKillCache.get_Item(winGuid).killCount
		};
		if (continuousKillCount > continuousKillTimeCount + 1)
		{
			multiKillCache.get_Item(winGuid).continuousKillCount = continuousKillCount % (continuousKillTimeCount + 1);
		}
		notifyCache.Enqueue(petDuelResultNotifyData);
		CheckAndPlayNofity();
	}

	private void CheckAndPlayNofity()
	{
		if ((notifyCache.Count == 0 && nextNotifyCache == null) || notifyStuck)
		{
			return;
		}
		notifyStuck = true;
		m_resultNotifyActive.Value = false;
		PetDuelResultNotifyData petDuelResultNotifyData = ((nextNotifyCache != null) ? nextNotifyCache : notifyCache.Dequeue());
		if (nextNotifyCache != null)
		{
			petDuelResultNotifyData.multiNotifyState = KiboDuelMultiNotifyEnum.ShutDown;
			nextNotifyCache = null;
		}
		float interval = 2.475f;
		string animation = (petDuelResultNotifyData.isWin ? "anim_petbattle_kill" : "anim_petbattle_killed");
		m_notifyAnimation.Play(animation);
		DisposeNotifyTimer();
		DisposeStuckTimer();
		m_moduleDuelResultNotify.Value?.PlayResultNotify(petDuelResultNotifyData);
		AudioManager.Play("Play_SFX_System_QiboChallenge_KO");
		m_resultNotifyActive.Value = true;
		AzurWorld.KiboDuelSystemMgr.Dispatch(EKiboDuelEvent.KillNotifyVisibleChanged, VarList.Get() < value: true);
		m_Timer.AddTimerOnce("notifyTimer", (float deltaTime) =>
		{
			notifyStuck = false;
			m_resultNotifyActive.Value = false;
			DisposeNotifyTimer();
			if (notifyCache.Count == 0 && nextNotifyCache == null)
			{
				AzurWorld.KiboDuelSystemMgr.Dispatch(EKiboDuelEvent.KillNotifyVisibleChanged, VarList.Get() < value: false);
			}
			CheckAndPlayNofity();
		}, interval);
		m_Timer.AddTimerOnce("stuckTimer", (float t) =>
		{
			notifyStuck = false;
			DisposeStuckTimer();
			if (notifyCache.Count > 0 || nextNotifyCache != null)
			{
				CheckAndPlayNofity();
				DisposeNotifyTimer();
			}
		}, 2f);
		if (petDuelResultNotifyData.multiNotifyState == KiboDuelMultiNotifyEnum.None && CheckIsmultiNotifyState(petDuelResultNotifyData))
		{
			petDuelResultNotifyData.multiNotifyState = KiboDuelMultiNotifyEnum.SpecialKill;
			nextNotifyCache = petDuelResultNotifyData;
		}
		PlayResult(petDuelResultNotifyData);
	}

	private void PlayResult(PetDuelResultNotifyData data)
	{
		m_Timer.AddTimerOnce((float deltaTime) =>
		{
			if (!(gameObject == null))
			{
				AzurWorld.FlymsgManager.Enqueue("petlDuelResult_flyMsg", data);
			}
		}, 0.17f);
	}

	private bool CheckIsmultiNotifyState(PetDuelResultNotifyData data)
	{
		bool num = data.continuousKillCount >= continuousKillStart && continuousKillTime.ContainsKey(data.continuousKillCount);
		bool flag = data.killCount >= multiKillStart;
		if (num | flag)
		{
			return data.isShutDown;
		}
		return false;
	}

	private void RecordMultiKillCache(long winGuid, long loseGuid, bool winNotRecord)
	{
		if (!multiKillCache.ContainsKey(winGuid) | winNotRecord)
		{
			multiKillCache.set_Item(winGuid, new PetDuelResultNotifyData
			{
				killCount = 1,
				continuousKillCount = 1,
				killTime = AzurWorld.KiboDuelSystemMgr.GetDuelTime(),
				isShutDown = false
			});
		}
		else
		{
			PetDuelResultNotifyData petDuelResultNotifyData = multiKillCache.get_Item(winGuid);
			float duelTime = AzurWorld.KiboDuelSystemMgr.GetDuelTime();
			int continuousKillCount = petDuelResultNotifyData.continuousKillCount;
			bool num = continuousKillCount > continuousKillTimeCount + 1 && !notifyStuck && (!accStuck.ContainsKey(winGuid) || !accStuck.get_Item(winGuid));
			bool flag = continuousKillTime.TryGetValue(continuousKillCount + 1, out var value);
			if (num || (flag && duelTime - petDuelResultNotifyData.killTime > (float)value))
			{
				petDuelResultNotifyData.continuousKillCount = 1;
			}
			else
			{
				petDuelResultNotifyData.continuousKillCount = continuousKillCount + 1;
			}
			petDuelResultNotifyData.isShutDown = false;
			petDuelResultNotifyData.killTime = duelTime;
			petDuelResultNotifyData.killCount++;
		}
		if (!multiKillCache.ContainsKey(loseGuid))
		{
			multiKillCache.set_Item(loseGuid, new PetDuelResultNotifyData
			{
				killCount = 0,
				continuousKillCount = 0,
				killTime = 0f,
				isShutDown = false
			});
		}
		else
		{
			bool isShutDown = multiKillCache.get_Item(loseGuid).killCount >= multiKillStart;
			multiKillCache.set_Item(loseGuid, new PetDuelResultNotifyData
			{
				killCount = 0,
				continuousKillCount = 0,
				killTime = 0f,
				isShutDown = isShutDown
			});
		}
	}

	private void DisposeNotifyTimer()
	{
		m_Timer.RemoveTimer("notifyTimer");
	}

	private void DisposeStuckTimer()
	{
		m_Timer.RemoveTimer("stuckTimer");
	}

	private void DisposeAccTimer(long guid)
	{
		accTimer.Remove(guid);
		m_Timer.RemoveTimer(guid.ToString());
	}

	private void DisposeAllAccTimer()
	{
		accStuck.Clear();
		foreach (long item in accTimer)
		{
			m_Timer.RemoveTimer(item.ToString());
		}
		accTimer.Clear();
	}
}
