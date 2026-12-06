using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using Lobby.World.Furniture.EventPlace;
using LogEngine;
using UnityEngine;

namespace LobbyEventManager;

[Serializable]
public class BaseLobbyEvent
{
	[CompilerGenerated]
	private sealed class GCDNNLOKEPP
	{
		public bool needDayNightSwitch;

		public BaseLobbyEvent _003C_003E4__this;

		internal void NKFIEAEIOAC()
		{
			if (needDayNightSwitch)
			{
				_003C_003E4__this.playAfterDayNightSwitch = true;
				return;
			}
			_003C_003E4__this.isAvgStart = true;
			_003C_003E4__this.avg3DMetaData.IGPJNKMKENC = true;
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(_003C_003E4__this.avg3DMetaData);
		}

		public GCDNNLOKEPP()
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

	[CompilerGenerated]
	private sealed class LGAEHOJMDCI
	{
		public PGHHLLCJJJH partyData;

		public Action _003C_003E9__2;

		internal void MFJDNIADBAB()
		{
			if (AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
			{
				AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAGIHOMJNHF(() =>
				{
					if (partyData.KFONHAGKEMM != 0)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.HCGAAHFKMGH = true;
						Singleton<ELCLECKEIGP>.Instance.LLNIFLLHDHH(partyData.IHCHOJFOAAJ);
					}
				});
			}
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
		}

		internal void LOLNOKNKNHA()
		{
			if (partyData.KFONHAGKEMM != 0)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.HCGAAHFKMGH = true;
				Singleton<ELCLECKEIGP>.Instance.LLNIFLLHDHH(partyData.IHCHOJFOAAJ);
			}
		}

		public LGAEHOJMDCI()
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

	private static int baseEventInteractionType = 500;

	private bool isActivated;

	private bool isAvgStart;

	private bool playAfterDayNightSwitch;

	public NHKMFJNKABH EventAlivetype = NHKMFJNKABH.Auto;

	public BIMHIAPDNGO avg3DMetaData;

	private GameObject eventTriggerPlace;

	private Dictionary<GJGJONIEKIC, Func<string, bool>> ConditionType2Checker = new Dictionary<GJGJONIEKIC, Func<string, bool>>
	{
		{
			GJGJONIEKIC.None,
			DCMEBNKEIEL
		},
		{
			GJGJONIEKIC.Gun,
			LFIHKAGKCBB
		},
		{
			GJGJONIEKIC.GunLove,
			ILLFBOLHBHP
		},
		{
			GJGJONIEKIC.GunInLobby,
			INKOINABMPP
		},
		{
			GJGJONIEKIC.GunInRoom,
			HPCBBABJGKM
		},
		{
			GJGJONIEKIC.EventCompleted,
			KEAFMIPPIGG
		},
		{
			GJGJONIEKIC.OnTime,
			KPFMJJGOOLO
		},
		{
			GJGJONIEKIC.FurnitureInLobby,
			GABGIBHJLND
		},
		{
			GJGJONIEKIC.FurnitureSkin,
			KJBKDMKIHDO
		},
		{
			GJGJONIEKIC.GunSkin,
			KMKGDEBJFLE
		},
		{
			GJGJONIEKIC.UnlockCondition,
			DMILMGPKMNN
		},
		{
			GJGJONIEKIC.HavePutDesignatedSkin,
			OFLBKGFHEAA
		},
		{
			GJGJONIEKIC.GunTransform,
			BJHJCINHANL
		},
		{
			GJGJONIEKIC.RoomUnlock,
			MHHKPHBONMJ
		},
		{
			GJGJONIEKIC.LobbyPartUnlock,
			NGIKOLIAJMM
		}
	};

	private const uint DefaultEventId = 2000001u;

	public LBMNALPEDBA EventManager;

	public uint EventId;

	public uint InteractionType = 503u;

	public uint ExecuteTime;

	public uint EventCheckPoint;

	public LDLFGDNEKJI Priority = LDLFGDNEKJI.Normal;

	public uint EventWeight;

	private uint eventRoomId;

	private KIFAHDCJPML lobbySpotData;

	private KKKGPEABIBJ eventTopIconItem;

	public uint Avg
	{
		get
		{
			if (EventData == null)
			{
				return 0u;
			}
			return EventData.IFMOHDAGFMB;
		}
	}

	public bool IsActivated => isActivated;

	public KNJIPKOPCLH EventData { get; }

	public IELHAICHKBE Status { get; private set; }

	public List<GJGJONIEKIC> EventStartConditionType { get; } = new List<GJGJONIEKIC> { GJGJONIEKIC.Gun };

	public string StartCondition
	{
		get
		{
			if (EventData == null)
			{
				return "";
			}
			return EventData.AHBBOMKCGHD;
		}
	}

	public List<GJGJONIEKIC> EventStopConditionType { get; } = new List<GJGJONIEKIC> { GJGJONIEKIC.Gun };

	public string StopCondition
	{
		get
		{
			if (EventData == null)
			{
				return "";
			}
			return EventData.JAOAMCDNAIL;
		}
	}

	public uint EventPlace
	{
		get
		{
			if (EventData == null)
			{
				return 0u;
			}
			return EventData.COAJIAIFHLN;
		}
	}

	public uint EventRoomId
	{
		get
		{
			if (eventRoomId == 0)
			{
				if (EventData.FDDMBOMMIPI != 0)
				{
					eventRoomId = EventData.FDDMBOMMIPI;
				}
				else
				{
					foreach (NGGBAOMODNK item in LKPKEOCIFAI.JIBMJKOPLEJ.GetList())
					{
						if (item.GILGJJHPFCJ.Contains(EventPlace))
						{
							eventRoomId = item.EJOEJOKBFHH;
							break;
						}
					}
				}
			}
			return eventRoomId;
		}
	}

	public KIFAHDCJPML EventSpotData
	{
		get
		{
			if (lobbySpotData == null)
			{
				if (EventData.FDDMBOMMIPI != 0)
				{
					lobbySpotData = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(2000001L).Clone();
					lobbySpotData.HLNJFOONABA = EventData.NHOIFJNFBBJ;
					lobbySpotData.HALJEEBHEHK = EventData.MBBACMGANGM;
					lobbySpotData.LPKHEECLCMA.Clear();
					lobbySpotData.LPKHEECLCMA.Add(InteractionType);
				}
				else
				{
					lobbySpotData = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(EventPlace);
				}
			}
			return lobbySpotData;
		}
	}

	public RepeatedField<uint> EventGuns
	{
		get
		{
			if (EventData == null)
			{
				return new RepeatedField<uint>();
			}
			return EventData.AFALBEJNOGK;
		}
	}

	public RepeatedField<uint> EventNpcs
	{
		get
		{
			if (EventData == null)
			{
				return new RepeatedField<uint>();
			}
			return EventData.CCOJLPCHDJC;
		}
	}

	public bool NeedShowHintDialog
	{
		get
		{
			if (EventData == null)
			{
				return true;
			}
			if (EventData.AEBDDLBFONN != 1)
			{
				return true;
			}
			return false;
		}
	}

	private void IBFCAHEKDAD()
	{
		if (!(eventTriggerPlace != null))
		{
			eventTriggerPlace = new GameObject(EventId.ToString());
			eventTriggerPlace.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.LCMIFIKKPNA.transform);
			eventTriggerPlace.transform.position = HJFIHDFHLNM.NFDAGKBGOFP(EventSpotData);
			Vector3 vector = HJFIHDFHLNM.JHBLCFGLNKI(EventSpotData);
			eventTriggerPlace.transform.rotation = Quaternion.Euler(vector.x, vector.y, vector.z);
		}
	}

	public static bool GABGIBHJLND(string LIGNGBHGLHA)
	{
		foreach (uint item in LIGNGBHGLHA.Split('|').Select(uint.Parse).ToList())
		{
			if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item))
			{
				return false;
			}
		}
		return true;
	}

	private void MAPCNFCJKGM<T>(GameObject LELLACKBGKK) where T : EventTriggerPlace
	{
		if (!(LELLACKBGKK == null))
		{
			EventTriggerPlace eventTriggerPlace = LELLACKBGKK.gameObject.AddComponent<EventTriggerPlace>();
			long num = EventData.NLCEOGLCJCH + baseEventInteractionType;
			if ((ulong)(num - 501) <= 3uL)
			{
				eventTriggerPlace.PKBKGFGNFBL(this);
			}
		}
	}

	public static bool BJHJCINHANL(string KLBLAMAKGCK)
	{
		string[][] array = (from g in KLBLAMAKGCK.Split('|')
			select g.Split('_')).ToArray();
		if (array == null || array.Length == 0)
		{
			return true;
		}
		List<uint> list = (from item in Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK()
			select item.OMPKIALFHKL).ToList();
		string[][] array2 = array;
		foreach (string[] obj in array2)
		{
			bool flag = false;
			string[] array3 = obj;
			foreach (string iNDFEGPJJLP in array3)
			{
				if (list.Contains(iNDFEGPJJLP.KBPCOLMMOPB()))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private (Vector3, Quaternion, Vector3) MLBGPCNPEGL()
	{
		if (eventTriggerPlace != null)
		{
			return (eventTriggerPlace.transform.position, eventTriggerPlace.transform.rotation, eventTriggerPlace.transform.localScale);
		}
		Vector3 item = HJFIHDFHLNM.NFDAGKBGOFP(EventSpotData);
		Vector3 vector = HJFIHDFHLNM.JHBLCFGLNKI(EventSpotData);
		Quaternion item2 = Quaternion.Euler(vector.x, vector.y, vector.z);
		return (item, item2, Vector3.one);
	}

	public static bool LFIHKAGKCBB(string LIGNGBHGLHA)
	{
		List<uint> list = LIGNGBHGLHA.Split('|').Select(uint.Parse).ToList();
		List<uint> list2 = (from item in Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK()
			select item.OMPKIALFHKL).ToList();
		foreach (uint item in list)
		{
			if (!list2.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public static bool HPCBBABJGKM(string LIGNGBHGLHA)
	{
		foreach (KeyValuePair<uint, uint> item in ((IEnumerable<string>)LIGNGBHGLHA.Split('|')).Select((Func<string, string[]>)((string part) =>
		{
			//IL_0003: Invalid comparison between Unknown and I8
			//IL_000d: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0005: Stack underflow*/ != (long)checked((ulong)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ >= 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error near IL_0010: Unknown opcode: 0xAE*/;
		})).ToDictionary((Func<string[], uint>)((string[] pair) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAE*/;
		}), (Func<string[], uint>)((string[] pair) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAE*/;
		})))
		{
			uint key = item.Key;
			uint value = item.Value;
			if (!Singleton<FHBNACNALEO>.Instance.OMPOBIFGODI(key, value))
			{
				return false;
			}
		}
		return true;
	}

	public void ICMNGAMEHMG()
	{
		GCDNNLOKEPP CS_0024_003C_003E8__locals7 = new GCDNNLOKEPP();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (avg3DMetaData == null || isAvgStart)
		{
			return;
		}
		CS_0024_003C_003E8__locals7.needDayNightSwitch = ELCLECKEIGP.KMHOIFPNFLC(avg3DMetaData.BJHIGAPDGBP, out var _);
		Singleton<ELCLECKEIGP>.Instance.AMIKIKKOGLK(avg3DMetaData.BJHIGAPDGBP, () =>
		{
			if (CS_0024_003C_003E8__locals7.needDayNightSwitch)
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.playAfterDayNightSwitch = true;
			}
			else
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.isAvgStart = true;
				CS_0024_003C_003E8__locals7._003C_003E4__this.avg3DMetaData.IGPJNKMKENC = true;
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals7._003C_003E4__this.avg3DMetaData);
			}
		}, () =>
		{
		});
	}

	public static bool INKOINABMPP(string LIGNGBHGLHA)
	{
		foreach (uint item in LIGNGBHGLHA.Split('|').Select(uint.Parse).ToList())
		{
			if (Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(item) == null)
			{
				return false;
			}
		}
		return true;
	}

	public void KMOJODPFGFL()
	{
		LoggerHelper.Info($"BaseLobbyEvent OnDisable EventId: {EventId}");
		LOPFJGKGAKK();
		EFECIMHADGC();
	}

	public static bool DMILMGPKMNN(string LIGNGBHGLHA)
	{
		foreach (uint item in LIGNGBHGLHA.Split('|').Select(uint.Parse).ToList())
		{
			if (!Singleton<ELCLECKEIGP>.Instance.HGJOCDJKAKA(item))
			{
				return false;
			}
		}
		return true;
	}

	protected void BCKLBIKHICO()
	{
		if ((EventData.NLCEOGLCJCH == 1 || EventData.NLCEOGLCJCH == 2) && NeedShowHintDialog)
		{
			CMBJCPNIJGM cMBJCPNIJGM = new CMBJCPNIJGM();
			cMBJCPNIJGM.EGMMPPMFOHG = EventId;
			cMBJCPNIJGM.HCPHHBEOLJF = () =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyEventFinished, null, EventId);
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEventCompletedDialog, cMBJCPNIJGM);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyEventFinished, null, EventId);
		}
	}

	public static bool ILLFBOLHBHP(string LIGNGBHGLHA)
	{
		foreach (KeyValuePair<uint, uint> item in ((IEnumerable<string>)LIGNGBHGLHA.Split('|')).Select((Func<string, string[]>)((string part) =>
		{
			//IL_0003: Invalid comparison between Unknown and I8
			//IL_000d: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0005: Stack underflow*/ != (long)checked((ulong)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ >= 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error near IL_0010: Unknown opcode: 0xAE*/;
		})).ToDictionary((Func<string[], uint>)((string[] pair) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAE*/;
		}), (Func<string[], uint>)((string[] pair) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAE*/;
		})))
		{
			uint key = item.Key;
			uint value = item.Value;
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.ADGMEBHAHPF(key);
			if (eOICOPLMKAL == null)
			{
				return false;
			}
			if (value > eOICOPLMKAL.GNJKHHNHNDO.IKFEJIEOGIP)
			{
				return false;
			}
		}
		return true;
	}

	private void HIPHEJNHNLK()
	{
		if (!(eventTriggerPlace == null))
		{
			eventTriggerPlace.transform.SetParent((Status == IELHAICHKBE.Running) ? MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.AAGHJLFKKCE.transform : MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.LCMIFIKKPNA.transform);
		}
	}

	private void LLHJIAMAHKO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CJABGJDPIJP cJABGJDPIJP = (CJABGJDPIJP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (cJABGJDPIJP != null && cJABGJDPIJP.FOPAOAMGKIC.StartsWith("EventAvg3D") && cJABGJDPIJP.BJHIGAPDGBP == Avg && DNDOBEEJKNA())
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyEventStart, null, EventId);
		}
	}

	public static bool KPFMJJGOOLO(string LIGNGBHGLHA)
	{
		long num = NJLJGIPKOMP.NJJIFNGAFFN(LIGNGBHGLHA);
		long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= num2)
		{
			return true;
		}
		return false;
	}

	public void LOPFJGKGAKK()
	{
		EAFHOIEKNGF(IELHAICHKBE.Disable);
	}

	public void FHJNOBPEEHC(bool HOEEFLDLHDB = false)
	{
		if (avg3DMetaData != null && !isAvgStart && (HOEEFLDLHDB || (!avg3DMetaData.BDEFAALCOIE() && !avg3DMetaData.BAKFLKEMFAJ())) && !(avg3DMetaData.LPLAPHFKGHB == null) && !avg3DMetaData.CEGLHPJPGDC)
		{
			avg3DMetaData.NIJCKENBIHJ();
			avg3DMetaData.PMKMNHMBHOP = true;
			avg3DMetaData.HPPLELFEEAN = false;
			avg3DMetaData.KCNCLIHDLKJ = true;
			KPMFMOHEAFP(avg3DMetaData);
			avg3DMetaData.KEJBAKJOBOF();
		}
	}

	public Vector3 PPJFPDCEGLL(uint GLMHFKJLMDP)
	{
		Vector3 zero = Vector3.zero;
		if (avg3DMetaData == null)
		{
			(Vector3, Quaternion, Vector3) tuple = MLBGPCNPEGL();
			BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO = new BIMHIAPDNGO.PHBOCIGOKEC(tuple.Item1, tuple.Item2, tuple.Item3);
			avg3DMetaData = new BIMHIAPDNGO(Avg, iKBICKDANDO);
			avg3DMetaData.DEOHMFLIEFA();
			zero = avg3DMetaData.DAEACBMHAMN(GLMHFKJLMDP);
			avg3DMetaData.OIBEGEKOHPE();
			avg3DMetaData = null;
		}
		else
		{
			GameObject gameObject = avg3DMetaData.BMBGGLBOFAM(GLMHFKJLMDP);
			if (gameObject != null)
			{
				zero = gameObject.transform.position;
			}
			else
			{
				(Vector3, Quaternion, Vector3) tuple2 = MLBGPCNPEGL();
				BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO2 = new BIMHIAPDNGO.PHBOCIGOKEC(tuple2.Item1, tuple2.Item2, tuple2.Item3);
				avg3DMetaData = new BIMHIAPDNGO(Avg, iKBICKDANDO2);
				avg3DMetaData.DEOHMFLIEFA();
				zero = avg3DMetaData.DAEACBMHAMN(GLMHFKJLMDP);
				avg3DMetaData.OIBEGEKOHPE();
				avg3DMetaData = null;
			}
		}
		return zero;
	}

	public void ICAEJFNJLPA(uint BBDPPFKMOAI)
	{
		if (PKDGPAJBEAC())
		{
			EventCheckPoint = BBDPPFKMOAI;
		}
	}

	public static bool KMKGDEBJFLE(string LIGNGBHGLHA)
	{
		foreach (uint item in LIGNGBHGLHA.Split('|').Select(uint.Parse).ToList())
		{
			if (!Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(item))
			{
				return false;
			}
		}
		return true;
	}

	private void OOPDALDCJPM(uint FGGOFDJBDKM)
	{
		IBFCAHEKDAD();
		MAPCNFCJKGM<EventTriggerPlace>(eventTriggerPlace);
		BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO = new BIMHIAPDNGO.PHBOCIGOKEC(eventTriggerPlace.transform);
		avg3DMetaData = new BIMHIAPDNGO(Avg, iKBICKDANDO);
		avg3DMetaData.FOPAOAMGKIC = $"EventAvg3D_{avg3DMetaData.BJHIGAPDGBP}";
		avg3DMetaData.PMKMNHMBHOP = true;
		avg3DMetaData.HPPLELFEEAN = false;
		avg3DMetaData.KCNCLIHDLKJ = true;
		avg3DMetaData.EMHLEDFNBBD = FGGOFDJBDKM;
		KPMFMOHEAFP(avg3DMetaData);
		avg3DMetaData.KEJBAKJOBOF();
	}

	public void GCLHOLIDLLP()
	{
		if (EventAlivetype == NHKMFJNKABH.EnterLobby)
		{
			ICMNGAMEHMG();
		}
	}

	public bool ANCLLGMIGPE()
	{
		return Status == IELHAICHKBE.Completed;
	}

	public bool DNDOBEEJKNA()
	{
		return Status == IELHAICHKBE.Triggered;
	}

	public void LKOLLIOIEBI()
	{
		if (eventTopIconItem != null)
		{
			eventTopIconItem.Update();
		}
	}

	private void BAMIGNKMCGL(uint FGGOFDJBDKM)
	{
		IBFCAHEKDAD();
		MAPCNFCJKGM<EventTriggerPlace>(eventTriggerPlace);
		BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO = new BIMHIAPDNGO.PHBOCIGOKEC(eventTriggerPlace.transform);
		avg3DMetaData = new BIMHIAPDNGO(Avg, iKBICKDANDO);
		avg3DMetaData.FOPAOAMGKIC = $"EventAvg3D_{avg3DMetaData.BJHIGAPDGBP}";
		avg3DMetaData.PMKMNHMBHOP = true;
		avg3DMetaData.HPPLELFEEAN = false;
		avg3DMetaData.KCNCLIHDLKJ = true;
		avg3DMetaData.EMHLEDFNBBD = FGGOFDJBDKM;
		KPMFMOHEAFP(avg3DMetaData);
		avg3DMetaData.KEJBAKJOBOF();
	}

	public static bool KEAFMIPPIGG(string LIGNGBHGLHA)
	{
		foreach (uint item in LIGNGBHGLHA.Split('|').Select(uint.Parse).ToList())
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null)
			{
				return false;
			}
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager == null)
			{
				return false;
			}
			if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.KAALFCONENL.EventId2Event.ContainsKey(item))
			{
				return false;
			}
			if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.KAALFCONENL.EventId2Event.get_Item(item).ANCLLGMIGPE())
			{
				return false;
			}
		}
		return true;
	}

	private bool MDHPCHKOPPA()
	{
		foreach (PGHHLLCJJJH item in LKPKEOCIFAI.EBBBJOHEIII.GetList())
		{
			if (EventId == item.NGGNBCMPAHC)
			{
				if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100066) == 1 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyParty))
				{
					return true;
				}
				return false;
			}
		}
		return true;
	}

	public void JBOIJIJMKMO()
	{
		LoggerHelper.Info($"BaseLobbyEvent OnCompleted EventId: {EventId}");
		EAFHOIEKNGF(IELHAICHKBE.Completed);
		EventCheckPoint = 0u;
		EFECIMHADGC();
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyEventCompleted, null, EventId);
	}

	public bool PKKKNNGKGGD(MapField<uint, string> FJPLGDPCGOD)
	{
		if (FJPLGDPCGOD.Count <= 0)
		{
			return true;
		}
		foreach (GJGJONIEKIC item in EventStartConditionType)
		{
			string arg = FJPLGDPCGOD[(uint)item];
			if (item == GJGJONIEKIC.OnTime)
			{
				if (ConditionType2Checker.get_Item(GJGJONIEKIC.OnTime)(arg))
				{
					return false;
				}
			}
			else if (!ConditionType2Checker.get_Item(item)(arg))
			{
				return false;
			}
		}
		return true;
	}

	public static bool MHHKPHBONMJ(string KLBLAMAKGCK)
	{
		foreach (uint item in KLBLAMAKGCK.Split('|').Select(uint.Parse).ToList())
		{
			if (!LobbyHelper.DKMMAMJLFPG(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool JPGGJIDOMLD()
	{
		bool flag = false;
		bool flag2 = true;
		if (EventStartConditionType.Count <= 0)
		{
			flag = true;
		}
		else
		{
			foreach (GJGJONIEKIC item in EventStartConditionType)
			{
				string arg = EventData.NJDNNCLCLDD[(uint)item];
				if (item == GJGJONIEKIC.OnTime)
				{
					if (ConditionType2Checker.get_Item(GJGJONIEKIC.OnTime)(arg))
					{
						flag = false;
						break;
					}
					flag = true;
				}
				else
				{
					if (!ConditionType2Checker.get_Item(item)(arg))
					{
						flag = false;
						break;
					}
					flag = true;
				}
			}
		}
		if (EventStopConditionType.Count <= 0)
		{
			flag2 = false;
		}
		else
		{
			foreach (GJGJONIEKIC item2 in EventStopConditionType)
			{
				string arg2 = EventData.PKFIMJNICLE[(uint)item2];
				if (item2 == GJGJONIEKIC.OnTime)
				{
					if (!ConditionType2Checker.get_Item(GJGJONIEKIC.OnTime)(arg2))
					{
						flag2 = true;
						break;
					}
					flag2 = false;
				}
				else
				{
					if (!ConditionType2Checker.get_Item(item2)(arg2))
					{
						flag2 = true;
						break;
					}
					flag2 = false;
				}
			}
		}
		if (!MDHPCHKOPPA())
		{
			return false;
		}
		if (flag && !flag2)
		{
			return true;
		}
		return false;
	}

	private void FBHENPLBBCH(uint FGGOFDJBDKM)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		if (FGGOFDJBDKM == 0)
		{
			list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MIPIGJNHMBK();
		}
		else
		{
			list.Add(FGGOFDJBDKM);
		}
		if (list.Contains(EventRoomId) && LJDPGCCCLGJ())
		{
			isActivated = true;
			Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DStart, LLHJIAMAHKO);
			Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
			if (EventAlivetype == NHKMFJNKABH.Manual)
			{
				HIGBKAKMKOL(FGGOFDJBDKM);
			}
			else if (EventAlivetype == NHKMFJNKABH.Auto)
			{
				BAMIGNKMCGL(FGGOFDJBDKM);
			}
			else if (EventAlivetype == NHKMFJNKABH.EnterLobby)
			{
				OOPDALDCJPM(FGGOFDJBDKM);
			}
			EIPLKKPELMK();
			Singleton<FHBNACNALEO>.Instance.NAAAOHPMNLC(EventRoomId, EventGuns.ToList());
			if (playAfterDayNightSwitch)
			{
				playAfterDayNightSwitch = false;
				ICMNGAMEHMG();
			}
		}
	}

	public bool MNLLALAGGIO()
	{
		return Status == IELHAICHKBE.Disable;
	}

	[CompilerGenerated]
	private void AOMPJKOMMIH()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyEventFinished, null, EventId);
	}

	public static bool OFLBKGFHEAA(string KLBLAMAKGCK)
	{
		foreach (uint item in KLBLAMAKGCK.Split('|').Select(uint.Parse).ToList())
		{
			if (!Singleton<FHBNACNALEO>.Instance.AMNMHLNIDCI(item))
			{
				return false;
			}
		}
		return true;
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INLAKKOIMAP iNLAKKOIMAP = (INLAKKOIMAP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (iNLAKKOIMAP != null && iNLAKKOIMAP.FOPAOAMGKIC.StartsWith("EventAvg3D") && iNLAKKOIMAP.BJHIGAPDGBP == Avg && PKDGPAJBEAC())
		{
			BCKLBIKHICO();
		}
	}

	public static bool NGIKOLIAJMM(string KLBLAMAKGCK)
	{
		foreach (uint item in KLBLAMAKGCK.Split('|').Select(uint.Parse).ToList())
		{
			if (!Singleton<KCCEOAPFOEH>.Instance.OOIACOFHJGD(item))
			{
				return false;
			}
		}
		return true;
	}

	public void HPEMFOAJBLD()
	{
		EAFHOIEKNGF(IELHAICHKBE.Running);
		if (eventTopIconItem != null)
		{
			eventTopIconItem.PHGOAMJKHEP(JMIBAFKJDJF: false);
		}
	}

	public void IDGAAPLLMEB()
	{
		if (eventTopIconItem != null)
		{
			eventTopIconItem.BGEOHDGJPOC();
			eventTopIconItem = null;
			if (EventManager != null)
			{
				EventManager.HBAEDNPMFAO(this);
			}
		}
	}

	public static bool KJBKDMKIHDO(string LIGNGBHGLHA)
	{
		foreach (uint item in LIGNGBHGLHA.Split('|').Select(uint.Parse).ToList())
		{
			if (!Singleton<ELCLECKEIGP>.Instance.PEHNCFMNGIP(item))
			{
				return false;
			}
		}
		return true;
	}

	public void KGMMCOPECNL(bool LBMFLFFFNIL = false)
	{
		EAFHOIEKNGF(IELHAICHKBE.Triggered);
		if (!LBMFLFFFNIL)
		{
			HJBGILGCHND();
		}
	}

	private void JMKJHHENKCG()
	{
		HIPHEJNHNLK();
	}

	private void EAFHOIEKNGF(IELHAICHKBE PKLHLHFFCLD)
	{
		Status = PKLHLHFFCLD;
		JMKJHHENKCG();
	}

	public void EPAEMFLAKDN()
	{
		LoggerHelper.Info($"BaseLobbyEvent OnReset EventId: {EventId}");
		LOPFJGKGAKK();
		Singleton<ELCLECKEIGP>.Instance.PNKNFMPJKGH(EventId);
		EFECIMHADGC();
	}

	public void HJBGILGCHND(uint FGGOFDJBDKM = 0u)
	{
		if (!isActivated)
		{
			FBHENPLBBCH(FGGOFDJBDKM);
		}
	}

	private void KPMFMOHEAFP(BIMHIAPDNGO OCOBNKEAJOB)
	{
		using List<PGHHLLCJJJH>.Enumerator enumerator = LKPKEOCIFAI.EBBBJOHEIII.GetList().GetEnumerator();
		while (enumerator.MoveNext())
		{
			LGAEHOJMDCI CS_0024_003C_003E8__locals6 = new LGAEHOJMDCI();
			CS_0024_003C_003E8__locals6.partyData = enumerator.Current;
			if (EventId != CS_0024_003C_003E8__locals6.partyData.NGGNBCMPAHC)
			{
				continue;
			}
			List<BIMHIAPDNGO.CGOOJLLCNAG> list = new List<BIMHIAPDNGO.CGOOJLLCNAG>();
			AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(511L);
			Sprite iFECOKPIPNB = null;
			if (dataById != null)
			{
				iFECOKPIPNB = APCFNMEIDEM.PLFANNNABBO(string.Format(dataById.KGEGBMIBGFD, CS_0024_003C_003E8__locals6.partyData.DJHKCIMONGH));
			}
			list.Add(new BIMHIAPDNGO.CGOOJLLCNAG(JPKBLHJDOAI.MEKONCAOKFG(EventData.MOLMKCBPIAH), () =>
			{
				if (AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
				{
					AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAGIHOMJNHF(() =>
					{
						if (CS_0024_003C_003E8__locals6.partyData.KFONHAGKEMM != 0)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.HCGAAHFKMGH = true;
							Singleton<ELCLECKEIGP>.Instance.LLNIFLLHDHH(CS_0024_003C_003E8__locals6.partyData.IHCHOJFOAAJ);
						}
					});
				}
				AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
			}, iFECOKPIPNB, 1u));
			list.Add(new BIMHIAPDNGO.CGOOJLLCNAG("", () =>
			{
				/*Error near IL_0002: Invalid metadata token*/;
			}, null, 1u));
			OCOBNKEAJOB.NAHEPDAHGII = CS_0024_003C_003E8__locals6.partyData;
			OCOBNKEAJOB.KAALFCONENL = EventData;
			OCOBNKEAJOB.MANDJJAKHKB(0u, list);
			break;
		}
	}

	public bool HLNNCLKBOMJ(BaseLobbyEvent ILCDDLDDHCM)
	{
		if (ILCDDLDDHCM == null)
		{
			return false;
		}
		if (EventPlace != 0 && EventPlace == ILCDDLDDHCM.EventPlace)
		{
			return true;
		}
		if (EventPlace == 0 && EventSpotData.HLNJFOONABA == ILCDDLDDHCM.EventSpotData.HLNJFOONABA)
		{
			return true;
		}
		return false;
	}

	public bool LJDPGCCCLGJ()
	{
		return true;
	}

	public void EFECIMHADGC()
	{
		Singleton<FHBNACNALEO>.Instance.OJHPAEHHCBB(EventRoomId, EventGuns.ToList());
		NIJCKENBIHJ();
	}

	public bool PCBFAMEPKDG()
	{
		if (JPGGJIDOMLD() && (Status == IELHAICHKBE.Disable || Status == IELHAICHKBE.Triggerable || Status == IELHAICHKBE.Reseted || Status == IELHAICHKBE.Interrupt))
		{
			EAFHOIEKNGF(IELHAICHKBE.Triggerable);
			return true;
		}
		return false;
	}

	private void EIPLKKPELMK()
	{
		if (EventManager == null)
		{
			LoggerHelper.Error("Lobby BaseLobbyEvent InitTopIcon EventManager == null.");
		}
		else if (Priority == LDLFGDNEKJI.Core || Priority == LDLFGDNEKJI.Important || Priority == LDLFGDNEKJI.Normal || Priority == LDLFGDNEKJI.Random)
		{
			eventTopIconItem = new KKKGPEABIBJ();
			eventTopIconItem.AMHGBJMOHKE(this, eventTriggerPlace);
			EventManager.FNHKMHEJIOO(this);
		}
	}

	public bool PKDGPAJBEAC()
	{
		return Status == IELHAICHKBE.Running;
	}

	public void GHNPBJBDBLI()
	{
		LoggerHelper.Info($"BaseLobbyEvent OnInterrupt EventId: {EventId}");
		EAFHOIEKNGF(IELHAICHKBE.Triggerable);
		Singleton<ELCLECKEIGP>.Instance.PNKNFMPJKGH(EventId);
		EFECIMHADGC();
	}

	public bool FMPHAGONONG()
	{
		return Status == IELHAICHKBE.Triggerable;
	}

	public void ABMBLJHEBGN()
	{
		IDGAAPLLMEB();
		isAvgStart = false;
		isActivated = false;
		if (avg3DMetaData != null)
		{
			avg3DMetaData.NIJCKENBIHJ();
		}
		avg3DMetaData = null;
		if (eventTriggerPlace != null)
		{
			UnityEngine.Object.Destroy(eventTriggerPlace);
		}
		eventTriggerPlace = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DStart, LLHJIAMAHKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
	}

	public void EKHBMFIMDKM(uint GLMHFKJLMDP)
	{
		if (avg3DMetaData != null && !isAvgStart && !(avg3DMetaData.LPLAPHFKGHB == null))
		{
			avg3DMetaData.KCOFJEEBBHB();
			avg3DMetaData.DFLIMHDEKNK(GLMHFKJLMDP);
		}
	}

	private static bool DCMEBNKEIEL(string LIGNGBHGLHA)
	{
		return true;
	}

	protected BaseLobbyEvent(LBMNALPEDBA AOOFHNOFACE, uint EBIKBKEKOHI, KNJIPKOPCLH OPEDCGCEIGF, LDLFGDNEKJI OFEAMDIDEMG, IELHAICHKBE PKLHLHFFCLD)
	{
		EventManager = AOOFHNOFACE;
		EventId = EBIKBKEKOHI;
		EventData = OPEDCGCEIGF;
		if (EventData != null)
		{
			EventStartConditionType.Clear();
			foreach (KeyValuePair<uint, string> item in EventData.NJDNNCLCLDD)
			{
				EventStartConditionType.Add((GJGJONIEKIC)item.Key);
			}
			EventStopConditionType.Clear();
			foreach (KeyValuePair<uint, string> item2 in EventData.PKFIMJNICLE)
			{
				EventStopConditionType.Add((GJGJONIEKIC)item2.Key);
			}
			EventAlivetype = (NHKMFJNKABH)EventData.JEIFPPJHEAJ;
			EventWeight = EventData.OIHOGHDOJED;
			if (lobbySpotData == null)
			{
				if (EventData.FDDMBOMMIPI != 0)
				{
					lobbySpotData = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(2000001L).Clone();
					lobbySpotData.HLNJFOONABA = EventData.NHOIFJNFBBJ;
					lobbySpotData.HALJEEBHEHK = EventData.MBBACMGANGM;
					lobbySpotData.LPKHEECLCMA.Clear();
					lobbySpotData.LPKHEECLCMA.Add(InteractionType);
				}
				else
				{
					lobbySpotData = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(EventPlace);
				}
			}
		}
		Priority = OFEAMDIDEMG;
		EAFHOIEKNGF(PKLHLHFFCLD);
	}

	public void NIJCKENBIHJ()
	{
		IDGAAPLLMEB();
		isAvgStart = false;
		isActivated = false;
		playAfterDayNightSwitch = false;
		if (avg3DMetaData != null)
		{
			avg3DMetaData.NIJCKENBIHJ();
		}
		avg3DMetaData = null;
		if (eventTriggerPlace != null)
		{
			UnityEngine.Object.Destroy(eventTriggerPlace);
		}
		eventTriggerPlace = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DStart, LLHJIAMAHKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
	}

	private void HIGBKAKMKOL(uint FGGOFDJBDKM)
	{
		IBFCAHEKDAD();
		MAPCNFCJKGM<EventTriggerPlace>(eventTriggerPlace);
		BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO = new BIMHIAPDNGO.PHBOCIGOKEC(eventTriggerPlace.transform);
		avg3DMetaData = new BIMHIAPDNGO(Avg, iKBICKDANDO);
		avg3DMetaData.FOPAOAMGKIC = $"EventAvg3D_{avg3DMetaData.BJHIGAPDGBP}";
		avg3DMetaData.PMKMNHMBHOP = true;
		avg3DMetaData.HPPLELFEEAN = false;
		avg3DMetaData.KCNCLIHDLKJ = true;
		avg3DMetaData.EMHLEDFNBBD = FGGOFDJBDKM;
		KPMFMOHEAFP(avg3DMetaData);
		avg3DMetaData.KEJBAKJOBOF();
	}
}
