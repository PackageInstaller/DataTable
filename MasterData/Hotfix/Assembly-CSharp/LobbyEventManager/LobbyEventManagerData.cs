using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;

namespace LobbyEventManager;

[Serializable]
public class LobbyEventManagerData
{
	[CompilerGenerated]
	private sealed class COKDLEFIFCN
	{
		public uint finishedEventId;

		public LobbyEventManagerData _003C_003E4__this;

		public Action<uint> _003C_003E9__1;

		internal void JCHGOICGJKK(uint roomId)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				_ = 0;
				_ = 8;
				/*Error near IL_0009: Unknown opcode: 0xEC*/;
			}
			_ = /*Error near IL_0024: Stack underflow*// /*Error near IL_0024: Stack underflow*/;
			/*Error near IL_0024: Unknown opcode: 0xCB*/;
		}

		internal void GOJIGJJAJAA(uint roomId)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				_ = 0;
				_ = 8;
				/*Error near IL_0009: Unknown opcode: 0xEC*/;
			}
			_ = /*Error near IL_0024: Stack underflow*// /*Error near IL_0024: Stack underflow*/;
			/*Error near IL_0024: Unknown opcode: 0xCB*/;
		}

		public COKDLEFIFCN()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[SerializeField]
	private List<BaseLobbyEvent> _events = new List<BaseLobbyEvent>();

	private Dictionary<uint, BaseLobbyEvent> _eventId2Event = new Dictionary<uint, BaseLobbyEvent>();

	private Dictionary<uint, RandomLobbyEvent> _randomLobbyEventsTableData = new Dictionary<uint, RandomLobbyEvent>();

	private Dictionary<uint, List<uint>> _RoomId2SpotIds = new Dictionary<uint, List<uint>>();

	private CoreLobbyEvent _triggeredCoreEvent;

	public uint TriggeredCoreEventIds;

	private List<ImportantLobbyEvent> _triggeredImportantEvents = new List<ImportantLobbyEvent>();

	public List<uint> TriggeredImportantEventIds = new List<uint>();

	private List<NormalLobbyEvent> _triggeredNormalEvents = new List<NormalLobbyEvent>();

	public List<uint> TriggeredNormalEventId = new List<uint>();

	private List<RandomLobbyEvent> _triggeredRandomEvents = new List<RandomLobbyEvent>();

	public List<uint> TriggeredRandomEventId = new List<uint>();

	private List<ImportantLobbyEvent> _triggerableImportantEvents = new List<ImportantLobbyEvent>();

	public List<uint> TriggerableImportantEventIds = new List<uint>();

	private List<NormalLobbyEvent> _triggerableNormalEvents = new List<NormalLobbyEvent>();

	public List<uint> TriggerableNormalEventIds = new List<uint>();

	private List<RandomLobbyEvent> _triggerableRandomEvents = new List<RandomLobbyEvent>();

	public List<uint> TriggerableRandomEventIds = new List<uint>();

	public HashSet<uint> LockedGunIds = new HashSet<uint>();

	public Dictionary<uint, uint> LockedGunIds2RoomId = new Dictionary<uint, uint>();

	public List<BaseLobbyEvent> Events => _events;

	public Dictionary<uint, BaseLobbyEvent> EventId2Event => _eventId2Event;

	public CoreLobbyEvent TriggeredCoreEvent => _triggeredCoreEvent;

	public List<ImportantLobbyEvent> TriggeredImportantEvents => _triggeredImportantEvents;

	public List<NormalLobbyEvent> TriggeredNormalEvents => _triggeredNormalEvents;

	public List<RandomLobbyEvent> TriggeredRandomEvents => _triggeredRandomEvents;

	public List<ImportantLobbyEvent> TriggerableImportantEvents
	{
		get
		{
			return _triggerableImportantEvents;
		}
		set
		{
			_triggerableImportantEvents = value;
		}
	}

	public List<NormalLobbyEvent> TriggerableNormalEvents
	{
		get
		{
			return _triggerableNormalEvents;
		}
		set
		{
			_triggerableNormalEvents = value;
		}
	}

	public List<RandomLobbyEvent> TriggerableRandomEvents
	{
		get
		{
			return _triggerableRandomEvents;
		}
		set
		{
			_triggerableRandomEvents = value;
		}
	}

	public void ANOLDBHNIHF(uint GLMHFKJLMDP)
	{
		foreach (BaseLobbyEvent @event in _events)
		{
			if (@event.DNDOBEEJKNA() && @event.EventGuns.Contains(GLMHFKJLMDP))
			{
				@event.EKHBMFIMDKM(GLMHFKJLMDP);
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		foreach (BaseLobbyEvent @event in _events)
		{
			@event.NIJCKENBIHJ();
		}
		LockedGunIds.Clear();
		LockedGunIds2RoomId.Clear();
		_events.Clear();
		_eventId2Event.Clear();
		_randomLobbyEventsTableData.Clear();
		TriggeredCoreEventIds = 0u;
		_triggeredCoreEvent = null;
		_triggeredImportantEvents.Clear();
		_triggeredNormalEvents.Clear();
		_triggeredRandomEvents.Clear();
		_triggerableImportantEvents.Clear();
		_triggerableNormalEvents.Clear();
		_triggerableRandomEvents.Clear();
		TriggeredImportantEventIds.Clear();
		TriggeredNormalEventId.Clear();
		TriggeredRandomEventId.Clear();
		TriggerableImportantEventIds.Clear();
		TriggerableNormalEventIds.Clear();
		TriggerableRandomEventIds.Clear();
		_RoomId2SpotIds.Clear();
	}

	public void PHJCPMLFECH(BaseLobbyEvent KIEJJIILIIG)
	{
		_events.Remove(KIEJJIILIIG);
		_eventId2Event.Remove(KIEJJIILIIG.EventId);
	}

	public void PJLNIINFAGF()
	{
		foreach (KeyValuePair<uint, bool> item in Singleton<ELCLECKEIGP>.Instance.IAPOELPMFMD)
		{
			if (_eventId2Event.ContainsKey(item.Key))
			{
				_eventId2Event.get_Item(item.Key).JBOIJIJMKMO();
			}
		}
		foreach (KeyValuePair<uint, PHLLHIOEKEE> item2 in Singleton<ELCLECKEIGP>.Instance.BMANFCANKEG)
		{
			if (_eventId2Event.ContainsKey(item2.Key))
			{
				BaseLobbyEvent baseLobbyEvent = _eventId2Event.get_Item(item2.Key);
				if (!baseLobbyEvent.JPGGJIDOMLD())
				{
					baseLobbyEvent.EPAEMFLAKDN();
					continue;
				}
				_eventId2Event.get_Item(item2.Key).KGMMCOPECNL(LBMFLFFFNIL: true);
				if (item2.Value.HNMCGDEECBM != 0)
				{
					_eventId2Event.get_Item(item2.Key).EventCheckPoint = item2.Value.HNMCGDEECBM;
				}
			}
			else
			{
				Singleton<ELCLECKEIGP>.Instance.PNKNFMPJKGH(item2.Key);
			}
		}
		ELKKGOGFGPK();
		BCKMFGPALON();
	}

	public void OENGMPFEKOL(LBMNALPEDBA AOOFHNOFACE)
	{
		foreach (BaseLobbyEvent @event in _events)
		{
			@event.EventManager = AOOFHNOFACE;
		}
	}

	public void DBODOPFKCOH(uint OLMAMEOINOJ = 0u)
	{
		COKDLEFIFCN CS_0024_003C_003E8__locals4 = new COKDLEFIFCN();
		CS_0024_003C_003E8__locals4.finishedEventId = OLMAMEOINOJ;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		NCFPNCMOGAD nCFPNCMOGAD = new NCFPNCMOGAD();
		if (TriggeredCoreEvent != null && TriggeredCoreEvent.NeedShowHintDialog)
		{
			nCFPNCMOGAD.EGMMPPMFOHG = TriggeredCoreEvent.EventId;
			nCFPNCMOGAD.HCPHHBEOLJF = (uint roomId) =>
			{
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
				{
					_ = 0;
					_ = 8;
					/*Error near IL_0009: Unknown opcode: 0xEC*/;
				}
				_ = /*Error near IL_0024: Stack underflow*// /*Error near IL_0024: Stack underflow*/;
				/*Error near IL_0024: Unknown opcode: 0xCB*/;
			};
			nCFPNCMOGAD.EJOEJOKBFHH = TriggeredCoreEvent.EventRoomId;
			if (!Singleton<ELCLECKEIGP>.Instance.BBGMCDOLLID(TriggeredCoreEvent.EventId))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEventHintDialog, nCFPNCMOGAD);
				Singleton<ELCLECKEIGP>.Instance.DGEHHNNBLEG(TriggeredCoreEvent.EventId);
				return;
			}
		}
		foreach (ImportantLobbyEvent triggeredImportantEvent in TriggeredImportantEvents)
		{
			if (!TriggeredCoreEvent.NeedShowHintDialog)
			{
				continue;
			}
			nCFPNCMOGAD.EGMMPPMFOHG = triggeredImportantEvent.EventId;
			nCFPNCMOGAD.HCPHHBEOLJF = (uint roomId) =>
			{
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
				{
					_ = 0;
					_ = 8;
					/*Error near IL_0009: Unknown opcode: 0xEC*/;
				}
				_ = /*Error near IL_0024: Stack underflow*// /*Error near IL_0024: Stack underflow*/;
				/*Error near IL_0024: Unknown opcode: 0xCB*/;
			};
			nCFPNCMOGAD.EJOEJOKBFHH = triggeredImportantEvent.EventRoomId;
			if (!Singleton<ELCLECKEIGP>.Instance.BBGMCDOLLID(triggeredImportantEvent.EventId))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEventHintDialog, nCFPNCMOGAD);
				Singleton<ELCLECKEIGP>.Instance.DGEHHNNBLEG(triggeredImportantEvent.EventId);
				return;
			}
		}
		if (CS_0024_003C_003E8__locals4.finishedEventId != 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyTutorialEventFinished, null, CS_0024_003C_003E8__locals4.finishedEventId);
		}
	}

	public void ELKKGOGFGPK()
	{
		foreach (IGrouping<uint, BaseLobbyEvent> item in from e in _events
			where e.Status >= IELHAICHKBE.Triggered && e.Status <= IELHAICHKBE.Running
			group e by e.EventRoomId into g
			where g.Key != 0
			select g)
		{
			List<BaseLobbyEvent> list = (from e in item
				orderby e.EventWeight descending, e.EventId
				select e).ToList();
			if (list.Count > 1)
			{
				for (int num = 1; num < list.Count; num++)
				{
					list.get_Item(num).EPAEMFLAKDN();
				}
			}
		}
	}

	public void EPGHKBKIOLE(uint GLMHFKJLMDP)
	{
		foreach (BaseLobbyEvent @event in _events)
		{
			if (@event.DNDOBEEJKNA() && @event.EventGuns.Contains(GLMHFKJLMDP))
			{
				@event.FHJNOBPEEHC(HOEEFLDLHDB: true);
			}
		}
	}

	public void IOCAOCHFDNC(List<uint> JGOMKODPKDK)
	{
		foreach (uint item in JGOMKODPKDK)
		{
			if (!_RoomId2SpotIds.ContainsKey(item))
			{
				NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(item);
				_RoomId2SpotIds.set_Item(dataById.EJOEJOKBFHH, new List<uint>(dataById.GILGJJHPFCJ));
			}
		}
		List<uint> list = new List<uint>();
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (uint item2 in JGOMKODPKDK)
		{
			list.AddRange(_RoomId2SpotIds.get_Item(item2));
			foreach (uint item3 in _RoomId2SpotIds.get_Item(item2))
			{
				dictionary.set_Item(item3, item2);
			}
		}
		foreach (BaseLobbyEvent @event in _events)
		{
			if (@event.DNDOBEEJKNA() && ((@event.EventPlace == 0 && JGOMKODPKDK.Contains(@event.EventRoomId)) || list.Contains(@event.EventPlace)))
			{
				@event.EFECIMHADGC();
			}
		}
	}

	private void KIFANMFLDEE(BaseLobbyEvent ILCDDLDDHCM)
	{
		foreach (uint eventGun in ILCDDLDDHCM.EventGuns)
		{
			LockedGunIds.Add(eventGun);
			LockedGunIds2RoomId.set_Item(eventGun, ILCDDLDDHCM.EventRoomId);
		}
	}

	public BaseLobbyEvent JCHGNBBGDJO(uint LHIDNGKLHBP)
	{
		if (!_eventId2Event.ContainsKey(LHIDNGKLHBP))
		{
			LoggerHelper.Error("BaseLobbyEvent GetEvent Event = null " + LHIDNGKLHBP);
			return null;
		}
		return _eventId2Event.get_Item(LHIDNGKLHBP);
	}

	public void PLAKOPLDFLN(List<uint> JGOMKODPKDK)
	{
		foreach (uint item in JGOMKODPKDK)
		{
			if (!_RoomId2SpotIds.ContainsKey(item))
			{
				NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(item);
				_RoomId2SpotIds.set_Item(dataById.EJOEJOKBFHH, new List<uint>(dataById.GILGJJHPFCJ));
			}
		}
		List<uint> list = new List<uint>();
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (uint item2 in JGOMKODPKDK)
		{
			list.AddRange(_RoomId2SpotIds.get_Item(item2));
			foreach (uint item3 in _RoomId2SpotIds.get_Item(item2))
			{
				dictionary.set_Item(item3, item2);
			}
		}
		foreach (BaseLobbyEvent @event in _events)
		{
			if (@event.DNDOBEEJKNA() && ((@event.EventPlace == 0 && JGOMKODPKDK.Contains(@event.EventRoomId)) || list.Contains(@event.EventPlace)))
			{
				if (@event.IsActivated)
				{
					@event.FHJNOBPEEHC();
				}
				else if (@event.EventPlace == 0)
				{
					@event.HJBGILGCHND(@event.EventRoomId);
				}
				else
				{
					@event.HJBGILGCHND(dictionary.get_Item(@event.EventPlace));
				}
			}
		}
	}

	public void MPCNKJNKGOL(LBMNALPEDBA AOOFHNOFACE)
	{
		NIJCKENBIHJ();
		LKPKEOCIFAI.KFMKALECNJI.ForcePreLoadAll();
		foreach (KNJIPKOPCLH item in LKPKEOCIFAI.KFMKALECNJI.GetList())
		{
			if (item.NLCEOGLCJCH == 1)
			{
				JEKAPBCHDAD(new CoreLobbyEvent(AOOFHNOFACE, item.BJHIGAPDGBP, item));
			}
			else if (item.NLCEOGLCJCH == 2)
			{
				JEKAPBCHDAD(new ImportantLobbyEvent(AOOFHNOFACE, item.BJHIGAPDGBP, item));
			}
			else if (item.NLCEOGLCJCH == 3)
			{
				JEKAPBCHDAD(new NormalLobbyEvent(AOOFHNOFACE, item.BJHIGAPDGBP, item));
			}
			else if (item.NLCEOGLCJCH == 4)
			{
				_randomLobbyEventsTableData.set_Item(item.BJHIGAPDGBP, new RandomLobbyEvent(AOOFHNOFACE, item.BJHIGAPDGBP, item));
			}
		}
	}

	public void JEKAPBCHDAD(BaseLobbyEvent KIEJJIILIIG)
	{
		_events.Add(KIEJJIILIIG);
		_eventId2Event.set_Item(KIEJJIILIIG.EventId, KIEJJIILIIG);
	}

	public void NENEJEAMDKJ(uint EBIKBKEKOHI)
	{
		foreach (BaseLobbyEvent @event in _events)
		{
			if (@event.EventId == EBIKBKEKOHI && @event.DNDOBEEJKNA())
			{
				@event.FHJNOBPEEHC(HOEEFLDLHDB: true);
				break;
			}
		}
	}

	public void ABMBLJHEBGN()
	{
		foreach (BaseLobbyEvent @event in _events)
		{
			@event.ABMBLJHEBGN();
		}
	}

	private bool LBIEHOHMJFM(uint EBIKBKEKOHI)
	{
		if (TriggeredCoreEvent != null && TriggeredCoreEvent.EventId == EBIKBKEKOHI && TriggeredCoreEvent.NeedShowHintDialog)
		{
			return !Singleton<ELCLECKEIGP>.Instance.BBGMCDOLLID(EBIKBKEKOHI);
		}
		foreach (ImportantLobbyEvent triggeredImportantEvent in TriggeredImportantEvents)
		{
			if (TriggeredCoreEvent.NeedShowHintDialog && triggeredImportantEvent.EventId == EBIKBKEKOHI)
			{
				return !Singleton<ELCLECKEIGP>.Instance.BBGMCDOLLID(triggeredImportantEvent.EventId);
			}
		}
		return false;
	}

	public void GCLHOLIDLLP(uint FGGOFDJBDKM)
	{
		if ((MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.OtherPanel) || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD || AVG3DMainSystem.IMEHFOJFKKB.AAFAIEOHGEC())
		{
			return;
		}
		if (!_RoomId2SpotIds.ContainsKey(FGGOFDJBDKM))
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
			_RoomId2SpotIds.set_Item(dataById.EJOEJOKBFHH, new List<uint>(dataById.GILGJJHPFCJ));
		}
		List<uint> list = _RoomId2SpotIds.get_Item(FGGOFDJBDKM);
		foreach (BaseLobbyEvent @event in _events)
		{
			if (@event.DNDOBEEJKNA() && ((@event.EventPlace == 0 && FGGOFDJBDKM == @event.EventRoomId) || list.Contains(@event.EventPlace)) && !LBIEHOHMJFM(@event.EventId))
			{
				@event.GCLHOLIDLLP();
			}
		}
	}

	public void CKLCOEJHIBK()
	{
		LockedGunIds.Clear();
		LockedGunIds2RoomId.Clear();
		TriggeredCoreEventIds = 0u;
		_triggeredCoreEvent = null;
		_triggeredImportantEvents.Clear();
		_triggeredNormalEvents.Clear();
		_triggeredRandomEvents.Clear();
		TriggeredImportantEventIds.Clear();
		TriggeredNormalEventId.Clear();
		TriggeredRandomEventId.Clear();
		TriggerableImportantEventIds.Clear();
		TriggerableNormalEventIds.Clear();
		TriggerableRandomEventIds.Clear();
		foreach (BaseLobbyEvent @event in _events)
		{
			if (@event.Priority == LDLFGDNEKJI.Core)
			{
				if (@event.Status == IELHAICHKBE.Triggered)
				{
					_triggeredCoreEvent = @event as CoreLobbyEvent;
					TriggeredCoreEventIds = @event.EventId;
					KIFANMFLDEE(@event);
				}
			}
			else if (@event.Priority == LDLFGDNEKJI.Important)
			{
				if (@event.Status == IELHAICHKBE.Triggered)
				{
					_triggeredImportantEvents.Add(@event as ImportantLobbyEvent);
					KIFANMFLDEE(@event);
				}
			}
			else if (@event.Priority == LDLFGDNEKJI.Normal)
			{
				if (@event.Status == IELHAICHKBE.Triggered)
				{
					_triggeredNormalEvents.Add(@event as NormalLobbyEvent);
					KIFANMFLDEE(@event);
				}
			}
			else if (@event.Priority == LDLFGDNEKJI.Random && @event.Status == IELHAICHKBE.Triggered)
			{
				_triggeredRandomEvents.Add(@event as RandomLobbyEvent);
				KIFANMFLDEE(@event);
			}
		}
		foreach (ImportantLobbyEvent triggeredImportantEvent in _triggeredImportantEvents)
		{
			TriggeredImportantEventIds.Add(triggeredImportantEvent.EventId);
		}
		foreach (NormalLobbyEvent triggeredNormalEvent in _triggeredNormalEvents)
		{
			TriggeredNormalEventId.Add(triggeredNormalEvent.EventId);
		}
		foreach (RandomLobbyEvent triggeredRandomEvent in _triggeredRandomEvents)
		{
			TriggeredRandomEventId.Add(triggeredRandomEvent.EventId);
		}
		foreach (ImportantLobbyEvent triggerableImportantEvent in _triggerableImportantEvents)
		{
			TriggerableImportantEventIds.Add(triggerableImportantEvent.EventId);
		}
		foreach (NormalLobbyEvent triggerableNormalEvent in _triggerableNormalEvents)
		{
			TriggerableNormalEventIds.Add(triggerableNormalEvent.EventId);
		}
		foreach (RandomLobbyEvent triggerableRandomEvent in _triggerableRandomEvents)
		{
			TriggerableRandomEventIds.Add(triggerableRandomEvent.EventId);
		}
	}

	public void GABMHHPDOLJ(List<uint> JGOMKODPKDK)
	{
		foreach (uint item in JGOMKODPKDK)
		{
			if (!_RoomId2SpotIds.ContainsKey(item))
			{
				NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(item);
				_RoomId2SpotIds.set_Item(dataById.EJOEJOKBFHH, new List<uint>(dataById.GILGJJHPFCJ));
			}
		}
		List<uint> list = new List<uint>();
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (uint item2 in JGOMKODPKDK)
		{
			list.AddRange(_RoomId2SpotIds.get_Item(item2));
			foreach (uint item3 in _RoomId2SpotIds.get_Item(item2))
			{
				dictionary.set_Item(item3, item2);
			}
		}
		foreach (BaseLobbyEvent @event in _events)
		{
			if (@event.DNDOBEEJKNA() && ((@event.EventPlace == 0 && JGOMKODPKDK.Contains(@event.EventRoomId)) || list.Contains(@event.EventPlace)))
			{
				@event.FHJNOBPEEHC();
			}
		}
	}

	public void BCKMFGPALON()
	{
		uint num = Singleton<ELCLECKEIGP>.Instance.CPBNMFAKPBP();
		if (num != 0 && Singleton<ELCLECKEIGP>.Instance.GAMDNPKLKMK.Contains(num))
		{
			if (_randomLobbyEventsTableData.ContainsKey(num) && !_events.Contains(_randomLobbyEventsTableData.get_Item(num)))
			{
				JEKAPBCHDAD(_randomLobbyEventsTableData.get_Item(num));
			}
		}
		else if (Singleton<ELCLECKEIGP>.Instance.GAMDNPKLKMK.Count != 0)
		{
			int index = UnityEngine.Random.Range(0, Singleton<ELCLECKEIGP>.Instance.GAMDNPKLKMK.Count);
			uint num2 = Singleton<ELCLECKEIGP>.Instance.GAMDNPKLKMK[index];
			if (_randomLobbyEventsTableData.ContainsKey(num2) && !_events.Contains(_randomLobbyEventsTableData.get_Item(num2)))
			{
				JEKAPBCHDAD(_randomLobbyEventsTableData.get_Item(num2));
				Singleton<ELCLECKEIGP>.Instance.IMKFBNFMDBG((int)num2);
			}
		}
	}
}
