using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using CommonFrameWork;
using GF2.BattleRecorder;
using GF2.Message;
using GF2.SDK;
using Google.Protobuf;
using Google.Protobuf.Collections;
using LitJson;
using LogEngine;
using MICASDK;
using NLPC;
using ProtoCsmsg;
using ProtoObject;
using StaticTable;
using UnityEngine;

public class AccountNetCmdHandler : Singleton<AccountNetCmdHandler>
{
	public enum BKPJNFMKPHD
	{
		eNone,
		ePrepareLogin,
		eLogin,
		eLogOut
	}

	public enum GAOFFMFLDNB
	{
		SSR = 1,
		NewBee,
		MainBattle,
		Vow,
		PVP,
		BuySkin
	}

	[CompilerGenerated]
	private sealed class NEKJLBKIHPK
	{
		public AccountNetCmdHandler _003C_003E4__this;

		public int value;

		internal void AAPJPPFPPHB(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.ALOIONOJCIM = value;
			}
		}

		public NEKJLBKIHPK()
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
	private sealed class FLOAAIKKMFL
	{
		public HNOIJIAPLAD stageData;

		public StageOther stageOther;

		public AccountNetCmdHandler _003C_003E4__this;

		internal void EBHPIDJJMLM()
		{
			if ((stageData.NLCEOGLCJCH == 44 || stageData.NLCEOGLCJCH == 43) && Singleton<BGOLELMCJCK>.Instance.MMBJJAKNAMP())
			{
				MessageBoxAction messageBoxAction = (object o) =>
				{
					Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new MMNHJKIJEJH(), (int ret) =>
					{
						if (ret == -1000001)
						{
							GameSettingConfig.SetInt("TurnBackTime", -1);
						}
					});
				};
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(195001), HOMJKCMHFCE.OEFJKLGKDEC(195002), MessageBox.MNHIMMPCGOE.eNone, messageBoxAction, messageBoxAction, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				return;
			}
			if (stageData.NLCEOGLCJCH == 50)
			{
				uint key = stageOther?.Unite?.PHFCPKNENHD ?? 0;
				if (Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN == null || !Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.ContainsKey(key))
				{
					MessageBoxAction messageBoxAction2 = (object o) =>
					{
					};
					MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(393019), HOMJKCMHFCE.OEFJKLGKDEC(393023), MessageBox.MNHIMMPCGOE.eNone, messageBoxAction2, messageBoxAction2, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
					return;
				}
			}
			OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(stageData) { ["StageData"] = stageData };
			if (stageData.ALJGEACFGAG == 1)
			{
				oEOEHHODOMN.HPBNKJPDKIC("BattleReconnect", (object)true);
			}
			object obj = _003C_003E4__this.FHOHODMBOJI(stageData.IHCHOJFOAAJ, stageOther);
			if (obj != null)
			{
				oEOEHHODOMN.HPBNKJPDKIC("SceneParams", obj);
			}
			_003C_003E4__this.GCNJLPMIPAI(oEOEHHODOMN, stageOther);
			OJKLJBHFLLF iMBDBDFDNLH = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(stageData.IHCHOJFOAAJ);
			oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)iMBDBDFDNLH);
			oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)stageOther);
			Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
		}

		public FLOAAIKKMFL()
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
	private sealed class NLINGGIMMOJ
	{
		public Action callback;

		public AccountNetCmdHandler _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__5;

		public MessageBoxAction _003C_003E9__4;

		public MessageBoxAction _003C_003E9__6;

		internal void EEIEIEJMOLC(int ret)
		{
			//IL_0016: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (nuint)checked((nint)/*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0004: Unknown opcode: 0xC5*/;
			}
			if ((int)/*Error near IL_0018: Stack underflow*/ > (int)checked((sbyte)/*Error near IL_0016: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ >= /*Error near IL_001d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			switch ((int)/*Error near IL_0025: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			}
		}

		public NLINGGIMMOJ()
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

		internal void GAEFMIMCCHN(int ret)
		{
			//IL_001b: Invalid comparison between Unknown and I4
			//IL_0020: Invalid comparison between Unknown and I4
			checked
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					_ = (ulong)(ushort)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0004: Unknown opcode: 0xC7*/;
				}
				if (/*Error near IL_0018: Stack underflow*/ == /*Error near IL_0018: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001a: Stack underflow*/ < /*Error near IL_001a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}
			if ((int)/*Error near IL_001d: Stack underflow*/ <= -1)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0022: Stack underflow*/ > 93)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0023: Stack underflow*/ >= /*Error near IL_0023: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0023: Read out of bounds.*/;
		}

		internal void MFCMEKOHBGF(object o)
		{
			callback?.Invoke();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new MMNHJKIJEJH(), (int ret) =>
			{
				//IL_0016: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					_ = (nuint)checked((nint)/*Error near IL_0003: Stack underflow*/);
					/*Error near IL_0004: Unknown opcode: 0xC5*/;
				}
				if ((int)/*Error near IL_0018: Stack underflow*/ > (int)checked((sbyte)/*Error near IL_0016: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001d: Stack underflow*/ >= /*Error near IL_001d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				switch ((int)/*Error near IL_0025: Stack underflow*/)
				{
				default:
					/*Error: End of method reached without returning.*/;
				}
			});
		}

		internal void AHPMELODOBK(int ret)
		{
			//IL_0016: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (nuint)checked((nint)/*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0004: Unknown opcode: 0xC5*/;
			}
			if ((int)/*Error near IL_0018: Stack underflow*/ > (int)checked((sbyte)/*Error near IL_0016: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ >= /*Error near IL_001d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			switch ((int)/*Error near IL_0025: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			}
		}

		internal void JPMNMJMNLCI(object o)
		{
			callback?.Invoke();
		}

		internal void JFOECIHCGEE(int ret)
		{
			//IL_001b: Invalid comparison between Unknown and I4
			//IL_0020: Invalid comparison between Unknown and I4
			checked
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					_ = (ulong)(ushort)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0004: Unknown opcode: 0xC7*/;
				}
				if (/*Error near IL_0018: Stack underflow*/ == /*Error near IL_0018: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001a: Stack underflow*/ < /*Error near IL_001a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}
			if ((int)/*Error near IL_001d: Stack underflow*/ <= -1)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0022: Stack underflow*/ > 93)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0023: Stack underflow*/ >= /*Error near IL_0023: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0023: Read out of bounds.*/;
		}
	}

	[CompilerGenerated]
	private sealed class PIGFGFEONBD
	{
		public HNOIJIAPLAD stageData;

		public NLINGGIMMOJ CS_0024_003C_003E8__locals1;

		public PIGFGFEONBD()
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

		internal void FCFGDPBIIIH()
		{
			if ((stageData.NLCEOGLCJCH == 44 || stageData.NLCEOGLCJCH == 43) && Singleton<BGOLELMCJCK>.Instance.MMBJJAKNAMP())
			{
				MessageBoxAction messageBoxAction = (object o) =>
				{
					CS_0024_003C_003E8__locals1.callback?.Invoke();
					Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new MMNHJKIJEJH(), (int ret) =>
					{
						//IL_0016: Invalid comparison between Unknown and I4
						if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
						{
							_ = (nuint)checked((nint)/*Error near IL_0003: Stack underflow*/);
							/*Error near IL_0004: Unknown opcode: 0xC5*/;
						}
						if ((int)/*Error near IL_0018: Stack underflow*/ > (int)checked((sbyte)/*Error near IL_0016: Stack underflow*/))
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_001d: Stack underflow*/ >= /*Error near IL_001d: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						switch ((int)/*Error near IL_0025: Stack underflow*/)
						{
						default:
							/*Error: End of method reached without returning.*/;
						}
					});
				};
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(195001), HOMJKCMHFCE.OEFJKLGKDEC(195002), MessageBox.MNHIMMPCGOE.eNone, messageBoxAction, messageBoxAction, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				return;
			}
			if (stageData.NLCEOGLCJCH == 50)
			{
				uint key = CS_0024_003C_003E8__locals1._003C_003E4__this.FLHHMBCCNEJ?.BPGBGHNBPBI?.Unite?.PHFCPKNENHD ?? 0;
				if (Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN == null || !Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.ContainsKey(key))
				{
					MessageBoxAction messageBoxAction2 = (object o) =>
					{
						CS_0024_003C_003E8__locals1.callback?.Invoke();
					};
					MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(393019), HOMJKCMHFCE.OEFJKLGKDEC(393023), MessageBox.MNHIMMPCGOE.eNone, messageBoxAction2, messageBoxAction2, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
					return;
				}
			}
			OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(stageData) { ["StageData"] = stageData };
			if (stageData.ALJGEACFGAG == 1)
			{
				oEOEHHODOMN.HPBNKJPDKIC("BattleReconnect", (object)true);
			}
			StageOther stageOther = CS_0024_003C_003E8__locals1._003C_003E4__this.FLHHMBCCNEJ?.BPGBGHNBPBI;
			object obj = CS_0024_003C_003E8__locals1._003C_003E4__this.FHOHODMBOJI(stageData.IHCHOJFOAAJ, stageOther);
			if (obj != null)
			{
				oEOEHHODOMN.HPBNKJPDKIC("SceneParams", obj);
			}
			CS_0024_003C_003E8__locals1._003C_003E4__this.GCNJLPMIPAI(oEOEHHODOMN, stageOther);
			if (stageOther != null && stageOther.OtherCase == StageOther.OtherOneofCase.Rouge)
			{
				JGLLMKIEDFI rouge = stageOther.Rouge;
				if (rouge != null && rouge.PFINJNBFBFG != 0)
				{
					IHNMOEOLPGL.HECCFFFHAPH(stageOther.Rouge.PFINJNBFBFG);
				}
			}
			OJKLJBHFLLF iMBDBDFDNLH = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(stageData.IHCHOJFOAAJ);
			oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)iMBDBDFDNLH);
			oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)stageOther);
			Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
		}
	}

	[CompilerGenerated]
	private sealed class BAAIAEKAPLD
	{
		public CNIHEGJDDHA story;

		public BAAIAEKAPLD()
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
	private sealed class MMEDDFPIELC
	{
		public HNOIJIAPLAD stageData;

		public OJKLJBHFLLF stageRecord;

		public BAAIAEKAPLD CS_0024_003C_003E8__locals2;

		internal void HJACDHFALJH()
		{
			Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(stageData, stageRecord, CS_0024_003C_003E8__locals2.story.IHCHOJFOAAJ);
		}

		public MMEDDFPIELC()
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
	private sealed class JPMHOAHEFKJ
	{
		public Action okCallBack;

		public uint avgId;

		public AccountNetCmdHandler _003C_003E4__this;

		public Action callback;

		public NBCRecorder recorder;

		public FPMEMJGMAJF _003C_003E9__2;

		internal void OCJLPONAHBG(object obj)
		{
			if (obj != null)
			{
				okCallBack?.Invoke();
			}
		}

		public JPMHOAHEFKJ()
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

		internal void IOPGDGLGAKJ(int ret)
		{
			if (ret == -1000001)
			{
				GameSettingConfig.SetInt("TurnBackTime", -1);
				callback?.Invoke();
			}
		}

		internal void PFCCGMKFMLG(object obj)
		{
			if (avgId != 0)
			{
				_003C_003E4__this.EMMOEJOIJDD.Remove(avgId);
				_003C_003E4__this.CFOFOOGPNDD();
				callback?.Invoke();
			}
			else
			{
				MMNHJKIJEJH dKMPBDOFJNA = new MMNHJKIJEJH();
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int ret) =>
				{
					if (ret == -1000001)
					{
						GameSettingConfig.SetInt("TurnBackTime", -1);
						callback?.Invoke();
					}
				});
			}
			if (obj is HNOIJIAPLAD hNOIJIAPLAD && recorder != null)
			{
				long dJAADHDCAFA = _003C_003E4__this.roleInfoData.LNLDCGMCFBL;
				BADJKKJLKNN bADJKKJLKNN = new BADJKKJLKNN(recorder.StageInto.Id, hNOIJIAPLAD.IHCHOJFOAAJ, (IPJEBGDPLAL)hNOIJIAPLAD.PAPJDGEPNMB, NODFEJPDEFA.DzDefault, 0u, 0u, 0, dJAADHDCAFA);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.CancelReconnectToBattle, null, bADJKKJLKNN);
			}
		}
	}

	[CompilerGenerated]
	private sealed class GFAEBPGHHMN
	{
		public JHJNJJHEGCO cmd;

		internal bool IKALJHJFNJI(uint id)
		{
			return id == cmd.MIGCHIKPBIL;
		}

		public GFAEBPGHHMN()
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

	public const string NBLBFFEKCCG = "uid";

	public const string CPBPBLAOKHK = "passward";

	public const string KPOMDHJCMLP = "localUID";

	public const string GIHCOAHIJEH = "rempassward";

	public const string AACLJELPIMH = "AvgRepetitionKey";

	public const string COFHLBEOONE = "AvgVoiceKey";

	public const string AGIPKOENNCA = "DownloadedVoicePackKey";

	public const string OLKBCKCNONI = "UAVHintKey";

	public const string BJDEEKLBLLB = "LongueKey";

	public const string MLHEOBLGGJO = "LastExitLoungeWayKey";

	public const string CAJCKNNILAO = "LoungeSortTypeKey";

	public const string ACKPEIBKMJF = "LoungeReverseSortKey";

	public const string JBHKOOMAGEH = "WeaponFilterType";

	public const string DBKPJFAHBJG = "WeaponPartFilterType";

	public const string BHHMGFFCDHK = "BarrackSkipKey";

	public const uint LLHLFEOMNHM = 9999999u;

	private uint INPECLJGNEO;

	private List<uint> ODADLPGOOCD = new List<uint>();

	public readonly Dictionary<DMKMMCGGAKC, string> DBJPDFFPKBF = new Dictionary<DMKMMCGGAKC, string>
	{
		{
			DMKMMCGGAKC.CN,
			"cn"
		},
		{
			DMKMMCGGAKC.JA_JP,
			"jp"
		},
		{
			DMKMMCGGAKC.KO_KR,
			"ko"
		},
		{
			DMKMMCGGAKC.EN_US,
			"en"
		},
		{
			DMKMMCGGAKC.ZH_TC,
			"tw"
		},
		{
			DMKMMCGGAKC.FR_FR,
			"fr"
		},
		{
			DMKMMCGGAKC.DE_DE,
			"de"
		},
		{
			DMKMMCGGAKC.ES_ES,
			"es"
		},
		{
			DMKMMCGGAKC.PT_PT,
			"pt"
		},
		{
			DMKMMCGGAKC.TH_TH,
			"th"
		},
		{
			DMKMMCGGAKC.VT_VI,
			"vt"
		}
	};

	[CompilerGenerated]
	private BKPJNFMKPHD LPDKBMBJGKB__BackingField;

	private string CAONMCNCBME;

	private string ENJPHACGPED;

	private RolePublicCmdData roleInfoData;

	private LGJFCFDAGDJ MJCCABIHPKF;

	private List<bool> GPFNIIEEBGP;

	public int[] JGAFJFMKEPL;

	public bool AGBGNEMJLMK;

	public bool FMKLGGOPFMO;

	public bool JPMNDAFOJKI;

	public bool DKKIEAJFEDL;

	private int ALOIONOJCIM;

	public int LGDMOBJGENG;

	private ulong NMIJCPDMCBM;

	private Dictionary<uint, bool> JGIKKHLHNMC;

	public List<uint> FGPAALCAOAD = new List<uint>();

	public List<uint> FCLJDLDHOAO = new List<uint>();

	public MapField<uint, long> EFAKHJGNFMI;

	private Dictionary<uint, int> EMMOEJOIJDD = new Dictionary<uint, int>();

	private List<uint> PPJABKIOHHB = new List<uint>();

	private List<uint> CFAJFIONGNM = new List<uint>();

	private List<uint> FKMEEHHAPKD = new List<uint>();

	private int EAHHOABCJFB;

	private int BEECBDHAEGD;

	private int GDOEMDKHJOF;

	private int PGBDIHPHPKH;

	private uint FBGDFDJKBDL;

	private int JGKMNEPNLAE;

	private int KMGKMKFAKIK;

	private int DKCEJAICGNE;

	private int HELKOOGBNPE;

	[CompilerGenerated]
	private JKOOCLMHKOP GOHHFEBNMIK__BackingField;

	private GFCIPKGKJGL FLHHMBCCNEJ;

	private GKNNEFKLFNH ODILDCBCICJ;

	[CompilerGenerated]
	private bool NPLDGAJODNI__BackingField;

	private uint ACHMOCHFMMA;

	private uint BINOGPENJGJ;

	private uint ABLGBKCNDAO;

	private uint AFBAFAKPKBD;

	private int KPFHAOJHHFC;

	public MMODCILHAIP NKNNIOEBJMM;

	public bool EIHKBNCHOHM;

	public uint JCBDECGKGCP;

	public int JNICOIFCCJK;

	public uint KNPHHFFGIBK;

	[CompilerGenerated]
	private uint LMCOCPLKGEN__BackingField;

	[CompilerGenerated]
	private bool MBIOELMKNPH__BackingField;

	private uint CILHOPAJFJG;

	private const uint IIAMKPAJJDM = 19000u;

	private Dictionary<OLBKJHFJCKP, object> FKHPJNJKGBH = new Dictionary<OLBKJHFJCKP, object>();

	private Dictionary<uint, List<uint>> KEGAAKOPOAF = new Dictionary<uint, List<uint>>();

	private HashSet<uint> BCMMIJLLKMB = new HashSet<uint>();

	public bool KGKJDNNMBJC;

	public uint GJFOIOJJPLG
	{
		get
		{
			if (INPECLJGNEO == 0)
			{
				INPECLJGNEO = (uint)LKPKEOCIFAI.HJEOEEHIBHG.GJFOIOJJPLG;
			}
			return INPECLJGNEO;
		}
	}

	public BKPJNFMKPHD PJKOKGNGKFF
	{
		[CompilerGenerated]
		get
		{
			return LPDKBMBJGKB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LPDKBMBJGKB__BackingField = value;
		}
	}

	public RolePublicCmdData LICNPMADMLO
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	public int CLPGOAKMEDD
	{
		get
		{
			return ALOIONOJCIM;
		}
		set
		{
			NEKJLBKIHPK CS_0024_003C_003E8__locals6 = new NEKJLBKIHPK();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CS_0024_003C_003E8__locals6.value = value;
			if (CS_0024_003C_003E8__locals6.value == ALOIONOJCIM)
			{
				return;
			}
			PCJFAOEAAJC(CS_0024_003C_003E8__locals6.value, (int ret) =>
			{
				if (ret == -1000001)
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.ALOIONOJCIM = CS_0024_003C_003E8__locals6.value;
				}
			});
		}
	}

	public string EEKPIJAHOFK => GetUID().ToString();

	public int HGDHIAKODJA
	{
		get
		{
			return EAHHOABCJFB;
		}
		set
		{
			EAHHOABCJFB = value;
		}
	}

	public int FMGODIJHCAL
	{
		get
		{
			if (!GameSettingConfig.CheckHasAttribute("AvgVoiceKey"))
			{
				BEECBDHAEGD = 1;
				GameSettingConfig.SetInt("AvgVoiceKey", BEECBDHAEGD);
			}
			else
			{
				BEECBDHAEGD = GameSettingConfig.GetInt("AvgVoiceKey");
			}
			return BEECBDHAEGD;
		}
		set
		{
			BEECBDHAEGD = value;
			GameSettingConfig.SetInt("AvgVoiceKey", value);
		}
	}

	public int GIPHJFCFLJC
	{
		get
		{
			if (!GameSettingConfig.CheckHasAttribute("DownloadedVoicePackKey"))
			{
				GDOEMDKHJOF = 1 << (int)GameRoot.Instance.LanguageType;
				GameSettingConfig.SetInt("DownloadedVoicePackKey", GDOEMDKHJOF);
			}
			else
			{
				GDOEMDKHJOF = GameSettingConfig.GetInt("DownloadedVoicePackKey");
			}
			return GDOEMDKHJOF;
		}
		set
		{
			GDOEMDKHJOF = value;
			GameSettingConfig.SetInt("DownloadedVoicePackKey", value);
		}
	}

	public int HIHBKEILDEA
	{
		get
		{
			if (!PlayerPrefs.HasKey("UAVHintKey"))
			{
				PGBDIHPHPKH = 0;
			}
			else
			{
				PGBDIHPHPKH = PlayerPrefs.GetInt("UAVHintKey");
			}
			return PGBDIHPHPKH;
		}
		set
		{
			PGBDIHPHPKH = value;
			PlayerPrefs.SetInt("UAVHintKey", value);
		}
	}

	public uint LBBACKBAOLM
	{
		get
		{
			if (ResUtils.AMCEDIBOBLD())
			{
				return 1u;
			}
			return FBGDFDJKBDL;
		}
		set
		{
			FBGDFDJKBDL = value;
		}
	}

	public int NACOEFKABMJ
	{
		get
		{
			if (!PlayerPrefs.HasKey("LongueKey" + EEKPIJAHOFK))
			{
				PlayerPrefs.SetInt("LongueKey" + EEKPIJAHOFK, 0);
			}
			else
			{
				JGKMNEPNLAE = PlayerPrefs.GetInt("LongueKey" + EEKPIJAHOFK);
			}
			return JGKMNEPNLAE;
		}
		set
		{
			JGKMNEPNLAE = value;
			PlayerPrefs.SetInt("LongueKey" + EEKPIJAHOFK, value);
		}
	}

	public int CLOMFJEIEPN
	{
		get
		{
			if (!PlayerPrefs.HasKey("LastExitLoungeWayKey" + EEKPIJAHOFK))
			{
				PlayerPrefs.SetInt("LastExitLoungeWayKey" + EEKPIJAHOFK, 0);
			}
			else
			{
				KMGKMKFAKIK = PlayerPrefs.GetInt("LastExitLoungeWayKey" + EEKPIJAHOFK);
			}
			return KMGKMKFAKIK;
		}
		set
		{
			KMGKMKFAKIK = value;
			PlayerPrefs.SetInt("LastExitLoungeWayKey" + EEKPIJAHOFK, value);
		}
	}

	public int JFEGFEGLHOA
	{
		get
		{
			if (!PlayerPrefs.HasKey("LoungeSortTypeKey"))
			{
				DKCEJAICGNE = 0;
			}
			else
			{
				DKCEJAICGNE = PlayerPrefs.GetInt("LoungeSortTypeKey");
			}
			return DKCEJAICGNE;
		}
		set
		{
			DKCEJAICGNE = value;
			PlayerPrefs.SetInt("LoungeSortTypeKey", value);
		}
	}

	public int DBGIMODCBJM
	{
		get
		{
			if (!PlayerPrefs.HasKey("LoungeReverseSortKey"))
			{
				HELKOOGBNPE = 0;
			}
			else
			{
				HELKOOGBNPE = PlayerPrefs.GetInt("LoungeReverseSortKey");
			}
			return HELKOOGBNPE;
		}
		set
		{
			HELKOOGBNPE = value;
			PlayerPrefs.SetInt("LoungeReverseSortKey", value);
		}
	}

	public ulong JOGLHHDALBE => (ulong)ODILDCBCICJ.ELNACDAMPEL.GOGMHCNMBBP;

	public ulong GFHAIGNPKOP => (ulong)ODILDCBCICJ.ELNACDAMPEL.OFCHBADIANN.GFHAIGNPKOP;

	public ulong BMMHNGOILAN => (ulong)ODILDCBCICJ.ELNACDAMPEL.OFCHBADIANN.BMMHNGOILAN;

	public JKOOCLMHKOP AJNIKHOFMBG
	{
		[CompilerGenerated]
		get
		{
			return GOHHFEBNMIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GOHHFEBNMIK__BackingField = value;
		}
	}

	public bool GFEEMLPBKOD
	{
		[CompilerGenerated]
		get
		{
			return NPLDGAJODNI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NPLDGAJODNI__BackingField = value;
		}
	}

	public uint AFIAENGJJKI
	{
		[CompilerGenerated]
		get
		{
			return LMCOCPLKGEN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LMCOCPLKGEN__BackingField = value;
		}
	}

	public uint MAACONMLGJM
	{
		get
		{
			LoggerHelper.Info($"[Tutorial] Get levelDelta:{CILHOPAJFJG}  Frame:{Time.frameCount}");
			return CILHOPAJFJG;
		}
		private set
		{
			CILHOPAJFJG = value;
			LoggerHelper.Info($"[Tutorial] Set levelDelta:{CILHOPAJFJG}  Frame:{Time.frameCount}");
		}
	}

	public bool BCCAFFCADKM
	{
		[CompilerGenerated]
		get
		{
			return MBIOELMKNPH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MBIOELMKNPH__BackingField = value;
		}
	}

	public uint LPFLAPNIOPI
	{
		get
		{
			if (roleInfoData != null)
			{
				return roleInfoData.BMNBBNBHDGD;
			}
			return 0u;
		}
	}

	public uint DBODCEDKDOB
	{
		get
		{
			if (roleInfoData != null)
			{
				return roleInfoData.CDLGLPAMBLK;
			}
			return 0u;
		}
	}

	public bool PBHJCLKMEIE(uint JBNLGMDCFFI)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool CFDEADGEOLG(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LoadingPicture, IHCHOJFOAAJ);
	}

	public bool GCLMANJJMGL(uint BIHGBDDFFIH)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.FCLJDLDHOAO.Contains(BIHGBDDFFIH))
		{
			return true;
		}
		return false;
	}

	public CKAPHICAFCE INKHHLBJPNH()
	{
		return roleInfoData?.FNECFFMCLPM ?? CKAPHICAFCE.Male;
	}

	public ulong BPBIPLODGKL()
	{
		return roleInfoData?.DCILJBPKDCB ?? 0;
	}

	public void PCJFAOEAAJC(int CEFNODENJHB, FPMEMJGMAJF LBMGENDDBAI)
	{
		FJDLBDKOCDG fJDLBDKOCDG = new FJDLBDKOCDG();
		fJDLBDKOCDG.FNECFFMCLPM = (CKAPHICAFCE)CEFNODENJHB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fJDLBDKOCDG, LBMGENDDBAI);
	}

	public ulong GetUID()
	{
		RolePublicCmdData rolePublicCmdData = roleInfoData;
		if (rolePublicCmdData == null)
		{
			if (!ulong.TryParse(CAONMCNCBME, out var result))
			{
				return 0uL;
			}
			return result;
		}
		return rolePublicCmdData.FMMHLGLPKKM;
	}

	private void JLJKGGEKACB(AHKANMMLGAK FJIJPJEHALB)
	{
		roleInfoData.MDEGFOMNGGA = FJIJPJEHALB.GOLAOIABNFD;
		Singleton<MessageSystemEx>.Instance.SendMessage(2020u, null);
	}

	public void FDFHANNPKPC()
	{
		ACHMOCHFMMA = LKPKEOCIFAI.HJEOEEHIBHG.OOMHDIEOHEA;
		BINOGPENJGJ = LKPKEOCIFAI.HJEOEEHIBHG.KHOKEBELKDA;
		ABLGBKCNDAO = LKPKEOCIFAI.HJEOEEHIBHG.KNAABIIDIIE;
		AFBAFAKPKBD = LKPKEOCIFAI.HJEOEEHIBHG.NLAOMNEIFFE;
		KPFHAOJHHFC = LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP;
	}

	public uint HBKAIPKJONM()
	{
		return roleInfoData.KAPPEHLAOFG;
	}

	public void JIGNMOFDMGC(uint OBILIFGDLMB)
	{
		roleInfoData.IJDGGJOLAAM.Add(OBILIFGDLMB);
	}

	private void BFCEFJAHHDH(BMDAKGOBGCJ FJIJPJEHALB)
	{
		roleInfoData.GFFKNBBOIJD = FJIJPJEHALB.GICFPAGICGE;
	}

	private void HIKDCKDJDGN(AGCFBNJBJOG POKMNNJGDAF)
	{
		if (ODILDCBCICJ.ELNACDAMPEL != null)
		{
			Singlet<PlatformLoginManager>.Instance.Track("role_create", ODILDCBCICJ.ELNACDAMPEL.MOLMKCBPIAH, ODILDCBCICJ.ELNACDAMPEL.EEKPIJAHOFK.ToString());
			Singlet<PlatformLoginManager>.Instance.TrackRegister(ODILDCBCICJ.ELNACDAMPEL.MOLMKCBPIAH);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OverSeaCreateUser, ODILDCBCICJ.ELNACDAMPEL.EEKPIJAHOFK.ToString(), null);
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.RegisterLogin, 0, 2, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
			DOIAAKIFOEE.JJFNGIMNJJM();
		}
	}

	public long KDGKIIHMNEL()
	{
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(9L);
		if (dataById == null)
		{
			return 0L;
		}
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(dataById.AGIAEBKPEIM);
		return BMCMJCACAKM((uint)list.get_Item(0).IMJMMNPMIEH)?.CDBNNOBMGMK ?? 0;
	}

	private void FELPJLDFJJH()
	{
		DOIAAKIFOEE.PCAKKGEOIDP = KEIHPCHHHFL(BLMMGGMMKEH.BackendBgmPlay);
		DOIAAKIFOEE.MKILGKBFCIO = KEIHPCHHHFL(BLMMGGMMKEH.CloseLoginVoice);
	}

	public void ENPBJFAKMEL(uint ACLCIKLAFPD)
	{
		switch (ACLCIKLAFPD)
		{
		case 14000u:
			Singleton<IPEDFCLPJCD>.Instance.BIFGKOMOHCN();
			break;
		case 20000u:
			Singleton<BJMKLHLNMJL>.Instance.ODAOALENHBN(0);
			Singleton<DMDCDBLCFBL>.Instance.HDPNBBAJCMG();
			break;
		case 21000u:
			Singleton<BPFIACAHPME>.Instance.NPLADIPBHDM();
			break;
		case 23000u:
			Singleton<CFJIDOGOJDE>.Instance.INBCJIDGFJL();
			Singleton<PDAFHONNGIH>.Instance.PFDFKEBDBFC();
			Singleton<PDAFHONNGIH>.Instance.FHOPDEEMBEG();
			Singleton<CFJIDOGOJDE>.Instance.FPMCBGEONOP();
			break;
		case 28000u:
		{
			GJMOCMIDCCI dataById = LKPKEOCIFAI.PIEAMNLKCIF.GetDataById(4L);
			if (dataById != null && Singleton<LCHCJLPEHJI>.Instance.IKCMPCMLOIO(dataById.DEFHJKLNAAJ) != null)
			{
				LPODCIIGHID.PJJDODHEOAJ(new KBOGDEGEBKD
				{
					JIJLACDOEAI = KBOGDEGEBKD.BEMKHJMDHMI.MAEJCCGCAGB.All
				}, null, FPDPCLKGMJF.Main);
			}
			break;
		}
		case 33001u:
			Singleton<KILGDGPEMBF>.Instance.EGAAOGADCGG();
			Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.ExpandStage);
			break;
		case 26002u:
			Singleton<BLFOMBOIOLM>.Instance.PODMEFKLNKI();
			break;
		case 11008u:
			Singleton<KILGDGPEMBF>.Instance.LKLNFMCJFAH();
			break;
		case 34001u:
			Singleton<JMFPODHBGBC>.Instance.CFFOIAHKENB();
			break;
		case 33004u:
			Singleton<PCJKIFLOMPO>.Instance.NNEMKBMFJDC();
			break;
		case 38003u:
			Singleton<MAIACLPCDLN>.Instance.HOEPCLKPICE();
			break;
		case 37001u:
			Singleton<IHNMOEOLPGL>.Instance.PJMAOHGEHLA();
			break;
		case 41002u:
			DMAIBPDOCDD.PLFEPCEOJHB.HMLIBPJIFDN();
			break;
		case 38005u:
			Singleton<OCOKBDONLOK>.Instance.OEMIEOCKPLK();
			break;
		case 11014u:
			Singleton<MNCPMBBNIBD>.Instance.BJKOOGPBLIA();
			Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.ExStage);
			break;
		case 38006u:
			Singleton<LIKELBFEHGG>.Instance.OLCGKBNACFC();
			break;
		case 17009u:
			Singleton<BBKGKPONGKH>.Instance.KDLCAGPFKCE();
			break;
		case 44001u:
			Singleton<NBKALKLCGJC>.Instance.GGMBBFPLMHH();
			Singleton<BFCFEOIOHLE>.Instance.BNFHKAAFANN();
			Singleton<ELCLECKEIGP>.Instance.PMDAJNFLJKP();
			Singleton<ELCLECKEIGP>.Instance.EIIHFHAJMCL();
			Singleton<ELCLECKEIGP>.Instance.MOHPAIPJLLC();
			Singleton<COGHNFFEMCF>.Instance.CFDOPCDBOAG();
			Singleton<BNBBMLJDNKF>.Instance.KGLFJNAKECB();
			Singleton<BMBOLPLPHGK>.Instance.FJMEKDNPGFL();
			Singleton<ELCLECKEIGP>.Instance.HEIPOHGMKDC();
			break;
		case 48001u:
			Singleton<CDKEAIBCBLG>.Instance.MDLDIHCANJM();
			Singleton<CDKEAIBCBLG>.Instance.EIKOBBLDNAN();
			Singleton<CHBCOICEBKF>.Instance.FCBGOGAEBGB();
			break;
		case 60000u:
			Singleton<MHJIIPMGNOD>.Instance.PCEDHGKBDBF();
			Singleton<MHJIIPMGNOD>.Instance.AHMDKBMNLNB();
			Singleton<MHJIIPMGNOD>.Instance.PBNIBOALCGD();
			break;
		case 60010u:
			Singleton<MHJIIPMGNOD>.Instance.PAHAEPDGOPE();
			break;
		case 60011u:
			Singleton<MHJIIPMGNOD>.Instance.OHFJCOIAHCL((int ret) =>
			{
				Singleton<MHJIIPMGNOD>.Instance.JDDNKMJFFLL();
			});
			break;
		case 60014u:
			Singleton<MHJIIPMGNOD>.Instance.FIKHIPDICKI();
			Singleton<MHJIIPMGNOD>.Instance.FDHIKLLIHJB();
			break;
		case 60008u:
			Singleton<MHJIIPMGNOD>.Instance.HPMKBJACNKJ();
			break;
		}
	}

	private bool GHDDDCAJNHJ(string JJHIEGJDPCP, long FIDIBMGCGNH)
	{
		MJCCABIHPKF.NKJOBOENLPI.TryGetValue(JJHIEGJDPCP, out var value);
		return value != (uint)FIDIBMGCGNH;
	}

	public void AGPLKBLPFOB()
	{
		GFEEMLPBKOD = false;
	}

	public MLKDHFOFLBM JIAGPBKNPFG(uint IHCHOJFOAAJ)
	{
		if (!BCHLNILEBOO(IHCHOJFOAAJ))
		{
			return null;
		}
		return LKPKEOCIFAI.KLJENOKHPAH.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
	}

	public uint OCNJHHBHGKN()
	{
		return MJCCABIHPKF.PEOJEGGDMPF;
	}

	private void DEPNDAJJGDG(KLIDCMEMJMH FJIJPJEHALB)
	{
		roleInfoData.PCAAEPIJLKM = FJIJPJEHALB.BNMIMODLHDJ;
		Singleton<MessageSystemEx>.Instance.SendMessage(2020u, null);
	}

	public string DBKICDCNIOJ()
	{
		return roleInfoData.PDHMHNHKIIP;
	}

	public bool KEIHPCHHHFL(BLMMGGMMKEH PAPJDGEPNMB)
	{
		return (MJCCABIHPKF.NDPPNIMHBJN & (uint)PAPJDGEPNMB) != 0;
	}

	public void KLKGFBMJMEF(bool LDPHPPDBCIP)
	{
		MJCCABIHPKF.ANFLLBBMCIC = LDPHPPDBCIP;
		CFOFOOGPNDD();
	}

	public void IBIPJOBLJEE(CADDBJOHIDE FJIJPJEHALB)
	{
		if (FJIJPJEHALB != null)
		{
			if (BCMMIJLLKMB == null)
			{
				BCMMIJLLKMB = new HashSet<uint>();
			}
			uint num = FJIJPJEHALB.MAAHNFPPCKM;
			if (num - 2 <= 4)
			{
				BCMMIJLLKMB.Add(FJIJPJEHALB.MAAHNFPPCKM);
			}
			else
			{
				BCIBJELENHA(FJIJPJEHALB.MAAHNFPPCKM);
			}
		}
	}

	private void PMEKFBGGPNG(HDNIBPEPGCH FJIJPJEHALB)
	{
		roleInfoData.GDCAAELMKBE = FJIJPJEHALB.GDCAAELMKBE;
		Singleton<MessageSystemEx>.Instance.SendMessage(5017u, null);
	}

	private void NGMJFGDOLPM()
	{
		MJCCABIHPKF.PLKEMDLEAEJ = Singleton<EDKIFPKEJCF>.Instance.GAACFDDABOI;
	}

	public void GJFMAHNBFLK()
	{
		if (MJCCABIHPKF == null)
		{
			return;
		}
		try
		{
			MJCCABIHPKF.PIJHJOEHEPJ.Clear();
			MJCCABIHPKF.PIJHJOEHEPJ.AddRange(Singleton<CBKFICBBIIB>.Instance.MFNDPPJGPKM());
			MCLGEOFIDDH mCLGEOFIDDH = new MCLGEOFIDDH();
			mCLGEOFIDDH.MDOEPDEILIN = LCDKGDCHAOO(MJCCABIHPKF);
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mCLGEOFIDDH, checked((int ret) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (nuint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Unknown opcode: 0xC1*/;
			}));
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[Lounge] Failed to upload repaired save data: {arg}");
		}
	}

	public RepeatedField<uint> GPLBMFIOCBK()
	{
		return roleInfoData.IJDGGJOLAAM;
	}

	public void HOEIOHJNNIN(uint IFPHLBGDADC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IGHDMGKHNPH iGHDMGKHNPH = new IGHDMGKHNPH();
		iGHDMGKHNPH.GOLAOIABNFD = IFPHLBGDADC;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iGHDMGKHNPH, JJKNCOLEFOO);
	}

	public void EFMPDALMPCE()
	{
		AFIAENGJJKI = 0u;
		MAACONMLGJM = 0u;
		EIHKBNCHOHM = false;
		ODADLPGOOCD.Clear();
		if (roleInfoData != null)
		{
			ODADLPGOOCD.Add(roleInfoData.CBLHHMLLKCE);
		}
	}

	public void LLBOBMOOPNH(uint GLMHFKJLMDP, uint GKKOHJFILPM)
	{
		MJCCABIHPKF.CJDHLAHEGHA[GLMHFKJLMDP] = GKKOHJFILPM;
		CFOFOOGPNDD();
	}

	public void MNGCGEGLBKB()
	{
		JCBDECGKGCP = roleInfoData.CBLHHMLLKCE;
	}

	private void FKKDKOEFAIN()
	{
		if (PJKOKGNGKFF == BKPJNFMKPHD.eLogin)
		{
			CriWareAudioController.AHLADIMICNF();
			CFOFOOGPNDD((int ret) =>
			{
				Singleton<OLOPEGPBALI>.Instance.PGJGFICIBHM();
				Singleton<OLOPEGPBALI>.Instance.ClearSysData();
			});
			Singleton<FBMILMFLJFI>.Instance.GAIIMOCPJBH();
			roleInfoData = null;
			PJKOKGNGKFF = BKPJNFMKPHD.eLogOut;
			GFEEMLPBKOD = false;
			EFMPDALMPCE();
			GameRoot.Instance.KEOFHCPAJHM(CPKOIADFCIL: true);
			PEBACJHJIMK();
		}
	}

	public string JJBDKECIDFO()
	{
		return roleInfoData.BIGPOFPLLLK;
	}

	public bool CMPGHPJCHDL(uint JBNLGMDCFFI)
	{
		if (MJCCABIHPKF == null)
		{
			return false;
		}
		if (CFAJFIONGNM == null || CFAJFIONGNM.Count == 0)
		{
			return false;
		}
		uint num = KPAEEGOFIFN(JBNLGMDCFFI);
		if (num == 0)
		{
			return false;
		}
		uint num2 = (num - 1) / 32;
		if (num2 >= CFAJFIONGNM.Count)
		{
			return false;
		}
		int oPADFCOKLIM = (int)((num - 1) % 32);
		return KBEBLHEANKM.KMNEKFMAEJL(CFAJFIONGNM.get_Item((int)num2), oPADFCOKLIM) == 1;
	}

	public bool EOOIAOKBHOM()
	{
		if (typeof(PlatformLoginManager).GetMethod("CheckIfNotifyPermissionEnabled") != null)
		{
			return typeof(PlatformLoginManager).GetMethod("OpenNotifyPermissionSettings") != null;
		}
		return false;
	}

	private void AOIIDJOFBED(MMODCILHAIP DMLAAAJAFLL)
	{
		LoggerHelper.Error("OnMsgGetCurrStage");
		NKNNIOEBJMM = DMLAAAJAFLL;
	}

	public void HEAIKAEBFFH(uint IHCHOJFOAAJ)
	{
		MJCCABIHPKF.PEOJEGGDMPF = IHCHOJFOAAJ;
		CFOFOOGPNDD();
	}

	public void INJIMFMPIFM(uint IHCHOJFOAAJ)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("IsNewLoadingPicture{0}", 1, IHCHOJFOAAJ);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Archives/ArchivesCenterAtlas/LoadingCG");
	}

	private void GCNJLPMIPAI(OEOEHHODOMN IAFDJEGAPCB, StageOther AKBBDBGCBGD)
	{
		if (IAFDJEGAPCB == null || AKBBDBGCBGD == null)
		{
			return;
		}
		if (AKBBDBGCBGD.OtherCase == StageOther.OtherOneofCase.Monopoly)
		{
			IAFDJEGAPCB.HPBNKJPDKIC("MonopolyThemID", (object)AKBBDBGCBGD.Monopoly.FHIJJKLFAHG);
		}
		if (AKBBDBGCBGD.OtherCase == StageOther.OtherOneofCase.Unite)
		{
			IAFDJEGAPCB.HPBNKJPDKIC("ExpandMissionID", (object)AKBBDBGCBGD.Unite.PHFCPKNENHD);
			IAFDJEGAPCB.HPBNKJPDKIC("ExpandMissionBuffIDs", (object)AKBBDBGCBGD.Unite.FLAMOBEPOGN);
			IAFDJEGAPCB.HPBNKJPDKIC("ExpandUniteChapterItemIndex", (object)(int)AKBBDBGCBGD.Unite.FJBHLDKGPEO);
			List<int> list = new List<int>(AKBBDBGCBGD.Unite.BJJGALGICKD.Count);
			List<List<uint>> list2 = new List<List<uint>>(AKBBDBGCBGD.Unite.BJJGALGICKD.Count);
			List<uint> list3 = new List<uint>(AKBBDBGCBGD.Unite.BJJGALGICKD.Count);
			foreach (EGHEMKJJCAM item in AKBBDBGCBGD.Unite.BJJGALGICKD)
			{
				list.Add((int)(item?.HMLOCELPAKD ?? 0));
				list3.Add(item?.OOPADFOEHKM ?? 0);
				List<uint> list4 = new List<uint>();
				if (item != null)
				{
					list4.AddRange(item.MBKDIPHKEFF);
				}
				list2.Add(list4);
			}
			IAFDJEGAPCB.HPBNKJPDKIC("ExpandUniteSupportFormationIds", (object)list);
			IAFDJEGAPCB.HPBNKJPDKIC("ExpandUniteLineUpGunIds", (object)list2);
			IAFDJEGAPCB.HPBNKJPDKIC("ExpandUniteFormationIds", (object)list3);
			if (AKBBDBGCBGD.Unite.AGLJALFIIIG != null && AKBBDBGCBGD.Unite.AGLJALFIIIG.Count > 1)
			{
				IAFDJEGAPCB.HPBNKJPDKIC("ExpandUniteOneBuffIds", (object)AKBBDBGCBGD.Unite.AGLJALFIIIG[0].FLAMOBEPOGN);
				IAFDJEGAPCB.HPBNKJPDKIC("ExpandUniteTwoBuffIds", (object)AKBBDBGCBGD.Unite.AGLJALFIIIG[1].FLAMOBEPOGN);
			}
		}
		if (AKBBDBGCBGD.OtherCase == StageOther.OtherOneofCase.ControlFight)
		{
			IAFDJEGAPCB.HPBNKJPDKIC("StageOther", (object)AKBBDBGCBGD);
		}
		if (AKBBDBGCBGD.OtherCase == StageOther.OtherOneofCase.SandBox)
		{
			IAFDJEGAPCB.HPBNKJPDKIC("SandboxThemeID", (object)AKBBDBGCBGD.SandBox.FHIJJKLFAHG);
			IAFDJEGAPCB.HPBNKJPDKIC("SandboxBattleType", (object)AKBBDBGCBGD.SandBox.APEDAHFFBEK);
			IAFDJEGAPCB.HPBNKJPDKIC("SandboxGridID", (object)AKBBDBGCBGD.SandBox.BMIIGAFHLBN);
			IAFDJEGAPCB.HPBNKJPDKIC("SandboxTicketGridID", (object)AKBBDBGCBGD.SandBox.AHNPMPEJNKA);
		}
		if (AKBBDBGCBGD.OtherCase == StageOther.OtherOneofCase.Score)
		{
			IAFDJEGAPCB.HPBNKJPDKIC("StageOther", (object)AKBBDBGCBGD);
		}
		if (AKBBDBGCBGD.OtherCase == StageOther.OtherOneofCase.Pazzle)
		{
			IAFDJEGAPCB.HPBNKJPDKIC("StageOther", (object)AKBBDBGCBGD);
		}
		if (AKBBDBGCBGD.OtherCase == StageOther.OtherOneofCase.Together)
		{
			IAFDJEGAPCB.HPBNKJPDKIC("StageOther", (object)AKBBDBGCBGD);
		}
		if (AKBBDBGCBGD.OtherCase == StageOther.OtherOneofCase.MythicHard)
		{
			IAFDJEGAPCB.HPBNKJPDKIC("ExpandMissionID", (object)AKBBDBGCBGD.MythicHard.PHFCPKNENHD);
			IAFDJEGAPCB.HPBNKJPDKIC("ExpandMissionBuffIDs", (object)AKBBDBGCBGD.MythicHard.FLAMOBEPOGN);
		}
	}

	public string BCBKJJMONKN()
	{
		CNIHEGJDDHA cNIHEGJDDHA = Singleton<ANLAMDLLMCM>.Instance.FGEGBIKBFHK();
		if (cNIHEGJDDHA != null)
		{
			return JPKBLHJDOAI.MEKONCAOKFG(cNIHEGJDDHA.CLPIBAHMDDP);
		}
		return "";
	}

	public uint BFFILEJKGMC()
	{
		return roleInfoData.GDCAAELMKBE;
	}

	public int CPJMPAJGJOB(uint JBNLGMDCFFI)
	{
		if (MJCCABIHPKF == null)
		{
			return 0;
		}
		if (!EMMOEJOIJDD.ContainsKey(JBNLGMDCFFI))
		{
			return 0;
		}
		return EMMOEJOIJDD.get_Item(JBNLGMDCFFI) + 1;
	}

	public void FNGNNHPPCEH()
	{
		string szAccount = GetUID().ToString();
		string szRoleId = GetUID().ToString();
		string szServerName = "pc";
		int nServerId = 1;
		string name = GetName();
		int level = (int)GetLevel();
		int nState = 1;
		if (LaunchStub.NEP_SetRoleInfo("1", szAccount, szRoleId, name, nServerId, szServerName, level, nState, new JsonData { ["gameVersion"] = "5.3.5" }.ToString()))
		{
			LoggerHelper.Info("设置成功");
		}
	}

	public bool LLJAKFJDHIL()
	{
		if (!ELCLECKEIGP.PCLGMFHGCAL())
		{
			return false;
		}
		if (!OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			return false;
		}
		if (MJCCABIHPKF == null)
		{
			return false;
		}
		LAPNJPBKAKB();
		if (GHDDDCAJNHJ("Map_LobbyInterType", LKPKEOCIFAI.CCIAMLCDBAA.Count))
		{
			return true;
		}
		return false;
	}

	private void OPPEPCLHHFI(POKEJNIMABP FJIJPJEHALB)
	{
		GPFNIIEEBGP.set_Item(8, FJIJPJEHALB.FHIDGGCMNPP);
	}

	private void HAIHLPPEBFI(GKNNEFKLFNH IHIJNGMLPPK)
	{
		ODILDCBCICJ = IHIJNGMLPPK;
		DKPKAKAEJLO.IMEHFOJFKKB.ACDHLDEMFBD(IHIJNGMLPPK.PHGOLNHHDLJ, IHIJNGMLPPK.EOHIOFAPALD);
		if (LKPKEOCIFAI.MBKHPJMFDEC != null && LKPKEOCIFAI.MBKHPJMFDEC.EEEFMEBCLKN == 1)
		{
			FOIKPMGIBBM fOIKPMGIBBM = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FOIKPMGIBBM>(LODPNJFOIBN.UIWatermarkPanel, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
			if (fOIKPMGIBBM != null)
			{
				fOIKPMGIBBM.OOBMAFNFHCM();
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(35, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
			}
		}
		AJNIKHOFMBG = ODILDCBCICJ.OFCHBADIANN;
		if (AJNIKHOFMBG != JKOOCLMHKOP.StatusNormal && AJNIKHOFMBG != JKOOCLMHKOP.StatusBattle)
		{
			DPBIGLDDAJC();
			return;
		}
		KGKJDNNMBJC = DMPFABIACCG(IHIJNGMLPPK.ELNACDAMPEL.EEKPIJAHOFK);
		FDFHANNPKPC();
		if (ODILDCBCICJ.ELNACDAMPEL != null)
		{
			Singlet<PlatformLoginManager>.Instance.Track("role_enter_game", ODILDCBCICJ.ELNACDAMPEL.MOLMKCBPIAH, ODILDCBCICJ.ELNACDAMPEL.EEKPIJAHOFK.ToString());
			Singlet<PlatformLoginManager>.Instance.TrackLogin(ODILDCBCICJ.ELNACDAMPEL.MOLMKCBPIAH);
			Singlet<PlatformLoginManager>.Instance.AccountAgent.SetPayBasicInfo(ODILDCBCICJ.ELNACDAMPEL.EEKPIJAHOFK.ToString(), ODILDCBCICJ.ELNACDAMPEL.CBLHHMLLKCE.ToString());
			typeof(PlatformLoginManager).GetMethod("QueryPendingTransaction")?.Invoke(Singlet<PlatformLoginManager>.Instance, new object[0]);
		}
	}

	public void HIEEPMPIBJD()
	{
		roleInfoData = null;
		MJCCABIHPKF = null;
		GPFNIIEEBGP = null;
		PPJABKIOHHB.Clear();
		CFAJFIONGNM.Clear();
		EMMOEJOIJDD.Clear();
		JGIKKHLHNMC?.Clear();
		FGPAALCAOAD?.Clear();
		FCLJDLDHOAO?.Clear();
		EFAKHJGNFMI?.Clear();
		KEGAAKOPOAF.Clear();
		HLDEPIPLHCH.DOHDINJABKO();
	}

	private static void PEBACJHJIMK()
	{
	}

	public GFCIPKGKJGL JJFFBKHJBHF()
	{
		return FLHHMBCCNEJ;
	}

	public void MBEJMLEEJLB(PIMBOIHDNAI HLIPHBIPNJE)
	{
		MBEJMLEEJLB((uint)HLIPHBIPNJE);
	}

	public void JBFMDLCHDPJ(string LOFOELMBDBM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HMBDKICLGBH hMBDKICLGBH = new HMBDKICLGBH();
		hMBDKICLGBH.MOLMKCBPIAH = LOFOELMBDBM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hMBDKICLGBH, JJKNCOLEFOO);
	}

	[CompilerGenerated]
	private void NNBBIPGMHML(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)(nuint)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public bool OIIGOCNEPFB(PIMBOIHDNAI BIHGBDDFFIH, bool CKNCOAIPHIN = false)
	{
		return OIIGOCNEPFB((uint)BIHGBDDFFIH, CKNCOAIPHIN);
	}

	public string MGBPDGJMPKF()
	{
		GKKGPDNIMGM dataById = LKPKEOCIFAI.DLAABDDFDDB.GetDataById(Singleton<BJMKLHLNMJL>.Instance.DPGJBMPAPLL.PJGABPILFEB);
		if (dataById.PAPJDGEPNMB == GLICENCLDEM.Gun)
		{
			return LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.GILKJABBCCK).LOFOELMBDBM.EFBNCCHMFCE;
		}
		if (dataById.PAPJDGEPNMB == GLICENCLDEM.Npc)
		{
			Debug.LogError("NPC数据已废弃");
		}
		return "";
	}

	public void LPGHBBNLIFA()
	{
		DNMBGNEOJPI();
		GFEEMLPBKOD = false;
		if (PlayerPrefs.HasKey("uid"))
		{
			CAONMCNCBME = PlayerPrefs.GetString("uid");
		}
		if (PlayerPrefs.HasKey("passward"))
		{
			ENJPHACGPED = PlayerPrefs.GetString("passward");
		}
		PJKOKGNGKFF = BKPJNFMKPHD.ePrepareLogin;
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Archives/ArchivesCenterAtlas/LoadingCG", OPANKCLPMJK);
	}

	private void DPBIGLDDAJC()
	{
		JKOOCLMHKOP jKOOCLMHKOP = AJNIKHOFMBG;
		if (jKOOCLMHKOP <= JKOOCLMHKOP.StatusGateRemain)
		{
			switch (jKOOCLMHKOP)
			{
			case JKOOCLMHKOP.StatusServerMaintain:
			case JKOOCLMHKOP.StatusServerReadTimeOut:
			case JKOOCLMHKOP.StatusMessageMaxFrequency:
			case JKOOCLMHKOP.StatusUserNotLogin:
			case JKOOCLMHKOP.StatusUserLogining:
			case JKOOCLMHKOP.StatusForbinDevLogin:
			case JKOOCLMHKOP.StatusUserLogined:
				return;
			}
			_ = 20;
			return;
		}
		switch (jKOOCLMHKOP)
		{
		case JKOOCLMHKOP.StatusInvalidGuest:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260060));
			break;
		case JKOOCLMHKOP.StatusInvalidGuestToken:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260061));
			break;
		case JKOOCLMHKOP.StatusInvalidUser:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260062));
			break;
		case JKOOCLMHKOP.StatusUserRealnameErr:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260063));
			break;
		case JKOOCLMHKOP.StatusInvalidUserToken:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260064));
			break;
		case JKOOCLMHKOP.StatusOpenidNotSame:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260065));
			break;
		case JKOOCLMHKOP.StatusInvalidToken:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260066));
			break;
		case JKOOCLMHKOP.StatusIsFreeze:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260015));
			break;
		case JKOOCLMHKOP.StatusOtherDevice:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(221));
			break;
		case JKOOCLMHKOP.StatusTouristReject:
			Logout();
			Singlet<PlatformLoginManager>.Instance.AttentionTimeOver();
			MessageBox.BOMHDLMBMBC(HOMJKCMHFCE.OEFJKLGKDEC(214), null);
			break;
		case JKOOCLMHKOP.StatusChildNormalReject:
			Logout();
			Singlet<PlatformLoginManager>.Instance.AttentionTimeOver();
			MessageBox.BOMHDLMBMBC(HOMJKCMHFCE.OEFJKLGKDEC(217), null);
			break;
		case JKOOCLMHKOP.StatusChildHolidayReject:
			Logout();
			Singlet<PlatformLoginManager>.Instance.AttentionTimeOver();
			MessageBox.BOMHDLMBMBC(HOMJKCMHFCE.OEFJKLGKDEC(218), null);
			break;
		case JKOOCLMHKOP.StatusChildNightReject:
			Logout();
			Singlet<PlatformLoginManager>.Instance.AttentionNonageCantPlay();
			MessageBox.BOMHDLMBMBC(HOMJKCMHFCE.OEFJKLGKDEC(216), null);
			break;
		}
	}

	public void BPDEEIPELBJ()
	{
		Logout();
	}

	public string IOPCLGBKGHP()
	{
		return roleInfoData.EIADDNIJOLC;
	}

	public void GALEIBKDPPL(GEBNBNLAFKL FJIJPJEHALB)
	{
		EFAKHJGNFMI[FJIJPJEHALB.BJHIGAPDGBP] = FJIJPJEHALB.FJGEBJEBPJG;
	}

	[CompilerGenerated]
	private void CLLODOBHIAP(int EPCMFJADIGC)
	{
		if (EPCMFJADIGC == -1000001 && (AJNIKHOFMBG == JKOOCLMHKOP.StatusNormal || AJNIKHOFMBG == JKOOCLMHKOP.StatusBattle))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1148u, null);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1149u, null);
		}
	}

	public bool ICBDHEBJOFE()
	{
		if (!ELCLECKEIGP.PCLGMFHGCAL())
		{
			return false;
		}
		if (!OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			return false;
		}
		if (MJCCABIHPKF == null)
		{
			return false;
		}
		CAEDICDJKKI();
		if (GHDDDCAJNHJ("LobbyRoom", LKPKEOCIFAI.JIBMJKOPLEJ.Count))
		{
			return true;
		}
		if (GHDDDCAJNHJ("LobbyInterType", LKPKEOCIFAI.CCIAMLCDBAA.Count))
		{
			return true;
		}
		if (GHDDDCAJNHJ("LobbyOutfit", LKPKEOCIFAI.HENHKMNDKJH.Count))
		{
			return true;
		}
		if (GHDDDCAJNHJ("HandmadeConfig", LKPKEOCIFAI.DAKKICCAGPI.Count))
		{
			return true;
		}
		if (GHDDDCAJNHJ("LobbyHandmade", LKPKEOCIFAI.DAMPFBEGHME.Count))
		{
			return true;
		}
		if (GHDDDCAJNHJ("LobbyAsmrGun", LKPKEOCIFAI.MLFLPKAFHGM.Count))
		{
			return true;
		}
		if (GHDDDCAJNHJ("LobbyPart", LKPKEOCIFAI.HBCIGLLEPJB.Count))
		{
			return true;
		}
		if (GHDDDCAJNHJ("LobbyCookBuff", LKPKEOCIFAI.MHFBFDBOKCF.Count))
		{
			return true;
		}
		if (GHDDDCAJNHJ("LobbyCafeBuff", LKPKEOCIFAI.HCDIEIJNCHP.Count))
		{
			return true;
		}
		if (GHDDDCAJNHJ("LobbyMinigameGameType", Enum.GetValues(typeof(KMAGFDJFJOP)).Length))
		{
			return true;
		}
		if (GHDDDCAJNHJ("LobbyAsmrScene", LKPKEOCIFAI.HFHLFPFBNEK.Count))
		{
			return true;
		}
		if (GHDDDCAJNHJ("LobbyDualInter", LKPKEOCIFAI.HNDHGACNFMG.Count))
		{
			return true;
		}
		return false;
	}

	public static T GIPNMGBCHHP<T>(byte[] CJDANNEABLA) where T : IMessage<T>, new()
	{
		if (CJDANNEABLA == null || CJDANNEABLA.Length == 0)
		{
			return new T();
		}
		T val = new T();
		val.MergeFrom(CJDANNEABLA);
		return val;
	}

	public uint OLMKDHDLKJO()
	{
		return JCBDECGKGCP;
	}

	public MapField<uint, uint> AEHAIBAJLAC()
	{
		return MJCCABIHPKF.CJDHLAHEGHA;
	}

	public void CFOFOOGPNDD(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (MJCCABIHPKF == null)
		{
			JJKNCOLEFOO?.Invoke(-1000001);
			return;
		}
		List<KeyValuePair<uint, int>> list = new List<KeyValuePair<uint, int>>();
		foreach (KeyValuePair<uint, int> item in MJCCABIHPKF.BCNMFCMMDIJ)
		{
			if (item.Key > 10000)
			{
				list.Add(item);
			}
		}
		foreach (KeyValuePair<uint, int> item2 in list)
		{
			LLPHMABKIKL dataById = LKPKEOCIFAI.JPFGLMGLLJH.GetDataById(item2.Key, ignoreEmpty: true);
			if (dataById != null)
			{
				MJCCABIHPKF.BCNMFCMMDIJ.Remove(item2.Key);
				MJCCABIHPKF.BCNMFCMMDIJ[dataById.DFBAFHBCNMN] = item2.Value;
			}
		}
		foreach (KeyValuePair<uint, int> item3 in EMMOEJOIJDD)
		{
			uint num = KPAEEGOFIFN(item3.Key);
			if (num != 0)
			{
				MJCCABIHPKF.BCNMFCMMDIJ[num] = item3.Value;
			}
		}
		HKOAJJIPBEJ();
		Singleton<BKIBOJKMDGF>.Instance.HIEEPMPIBJD();
		MJCCABIHPKF.PIJHJOEHEPJ.Clear();
		MJCCABIHPKF.PIJHJOEHEPJ.AddRange(Singleton<CBKFICBBIIB>.Instance.MFNDPPJGPKM());
		MJCCABIHPKF.JDFHMGKADFD.Clear();
		MJCCABIHPKF.JDFHMGKADFD.AddRange(Singleton<AOBGNMCNGKP>.Instance.DBJKLGINPBG());
		MJCCABIHPKF.DGMFAHHNFEN.Clear();
		MJCCABIHPKF.DGMFAHHNFEN.AddRange(Singleton<JPNCPBHPNLA>.Instance.CIBGEDOFJNA());
		MJCCABIHPKF.AMEFGHLGJAL.Clear();
		MJCCABIHPKF.AMEFGHLGJAL.AddRange(Singleton<ELCLECKEIGP>.Instance.LJKNHCGJBOO());
		MJCCABIHPKF.DGDILCLPBHC = Singleton<ELCLECKEIGP>.Instance.FDDAMBGENNH();
		NGMJFGDOLPM();
		NJMNNGINFGP();
		PFDHKPKCBII();
		MCLGEOFIDDH mCLGEOFIDDH = new MCLGEOFIDDH();
		ByteString iMBDBDFDNLH = LCDKGDCHAOO(MJCCABIHPKF);
		mCLGEOFIDDH.MDOEPDEILIN = iMBDBDFDNLH;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mCLGEOFIDDH, JJKNCOLEFOO);
	}

	public void EFNDLLGAHCI(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AEDMKMINGGK dKMPBDOFJNA = new AEDMKMINGGK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool CEJCFMIDNMF(PIMBOIHDNAI HLIPHBIPNJE)
	{
		return CEJCFMIDNMF((uint)HLIPHBIPNJE);
	}

	public bool AIBPGIFFPAI()
	{
		return MJCCABIHPKF.GMJJIBAHGKG;
	}

	public int PMOCKIFHFJP()
	{
		uint level = GetLevel();
		int num = PlayerPrefs.GetInt(PlayerPrefs.GetString("uid") + "nextQuestGroupID");
		if (num > LKPKEOCIFAI.JPHLLGPEOGN.Count + 100 || !OIIGOCNEPFB(PIMBOIHDNAI.Darkzone))
		{
			return 0;
		}
		if (!PlayerPrefs.HasKey(PlayerPrefs.GetString("uid") + "nextQuestGroupID"))
		{
			num = 101;
		}
		FKKLEDDACIL dataById = LKPKEOCIFAI.JPHLLGPEOGN.GetDataById(num);
		uint num2 = dataById.DNBADKPPECF;
		if (level >= num2)
		{
			return dataById.LGCEFMNGCIL.Count;
		}
		return 0;
	}

	private object FHOHODMBOJI(uint PAPNJOHELJJ, StageOther AKBBDBGCBGD)
	{
		if (AKBBDBGCBGD == null)
		{
			return null;
		}
		if (AKBBDBGCBGD.OtherCase == StageOther.OtherOneofCase.Weekly)
		{
			return new uint[4]
			{
				(uint)AKBBDBGCBGD.Weekly.OFCHBADIANN,
				AKBBDBGCBGD.Weekly.BJHIGAPDGBP,
				PAPNJOHELJJ,
				AKBBDBGCBGD.Weekly.EAGMCKIKIIG
			};
		}
		if (AKBBDBGCBGD.OtherCase == StageOther.OtherOneofCase.Mythic)
		{
			return new uint[3]
			{
				AKBBDBGCBGD.Mythic.MLFAJAPNCIG,
				AKBBDBGCBGD.Mythic.CBLHHMLLKCE,
				AKBBDBGCBGD.Mythic.ILHHEBJIMJJ
			};
		}
		return null;
	}

	public string OKBCKNCIIEB()
	{
		return roleInfoData.GPCAEFFCAME;
	}

	private void CAEDICDJKKI()
	{
		LKPKEOCIFAI.JIBMJKOPLEJ.ForcePreLoadAll();
		LKPKEOCIFAI.CCIAMLCDBAA.ForcePreLoadAll();
		LKPKEOCIFAI.HENHKMNDKJH.ForcePreLoadAll();
		LKPKEOCIFAI.DAKKICCAGPI.ForcePreLoadAll();
		LKPKEOCIFAI.DAMPFBEGHME.ForcePreLoadAll();
		LKPKEOCIFAI.MLFLPKAFHGM.ForcePreLoadAll();
		LKPKEOCIFAI.HBCIGLLEPJB.ForcePreLoadAll();
		LKPKEOCIFAI.MHFBFDBOKCF.ForcePreLoadAll();
		LKPKEOCIFAI.HCDIEIJNCHP.ForcePreLoadAll();
		LKPKEOCIFAI.HFHLFPFBNEK.ForcePreLoadAll();
		LKPKEOCIFAI.HNDHGACNFMG.ForcePreLoadAll();
	}

	public bool CBBDFEOEBCA()
	{
		return DMAIBPDOCDD.BNNAOFANOEO.EDBBLMABHAE();
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null)
		{
			JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP eCDGNHPHMDP = DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat);
			uint iHCHOJFOAAJ = DKMPBDOFJNA.NGKDJOAJPGD.OEBLPCEKBCC(0u);
			if (eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LoadingPicture)
			{
				INJIMFMPIFM(iHCHOJFOAAJ);
			}
		}
	}

	public void BMFPFENLLIL(BLMMGGMMKEH PAPJDGEPNMB, bool IMBDBDFDNLH)
	{
		int num = (int)MJCCABIHPKF.NDPPNIMHBJN & (int)PAPJDGEPNMB;
		uint num2 = (uint)(IMBDBDFDNLH ? PAPJDGEPNMB : ((BLMMGGMMKEH)0));
		if (num != (int)num2)
		{
			if (IMBDBDFDNLH)
			{
				MJCCABIHPKF.NDPPNIMHBJN |= (uint)PAPJDGEPNMB;
			}
			else
			{
				MJCCABIHPKF.NDPPNIMHBJN &= (uint)(~PAPJDGEPNMB);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(302061u, null, PAPJDGEPNMB);
			CFOFOOGPNDD();
		}
	}

	public long LILAFNKCHFK()
	{
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(8L);
		if (dataById == null)
		{
			return 0L;
		}
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(dataById.AGIAEBKPEIM);
		return BMCMJCACAKM((uint)list.get_Item(0).IMJMMNPMIEH)?.CDBNNOBMGMK ?? 0;
	}

	public int FJJKMLCPGFP()
	{
		return KPFHAOJHHFC;
	}

	public bool JFLEJFGMJMF()
	{
		if (MJCCABIHPKF.DDJBFCINEPG.Count <= 0)
		{
			return true;
		}
		return (MJCCABIHPKF.DDJBFCINEPG[0] & 1) == 0;
	}

	public ulong KNHAOEGOJJL()
	{
		if (roleInfoData == null)
		{
			return 0uL;
		}
		return roleInfoData.OJMMBKNFBDC.OFCHBADIANN.INKIPKFGMIG;
	}

	private void HEOKOAIPMLB(KHCAKNMEDLL BPNAMLNEDMJ)
	{
		ADGHGLGNLED(BPNAMLNEDMJ);
		Singleton<EEDEOLNDCFF>.Instance.CLBLAEDAENK();
		Singleton<MessageSystemEx>.Instance.SendMessage(35023u, BPNAMLNEDMJ);
	}

	public void HHKOFEJKHGG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BEGBNNFHKOA();
	}

	private void HBFDIKLKKKK(KICHDPECHBD FJIJPJEHALB)
	{
		roleInfoData.GAOMIEAAKID[FJIJPJEHALB.HFECNFHCGGM] = FJIJPJEHALB.NEJFFKHNOIK;
	}

	public void Kickout()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = checked((int)/*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void Logout()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = checked((int)/*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public int JKNINJEKBAD()
	{
		if (GameSettingConfig.CheckHasAttribute("AvgVoiceKey"))
		{
			return GameSettingConfig.GetInt("AvgVoiceKey");
		}
		return -1;
	}

	public void LMNOLKGBGCE()
	{
		CFOFOOGPNDD();
	}

	public void LHADHOMOPJJ(string LOFOELMBDBM, uint CEGHICPICDK, uint AAKJGIKOJIA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JMPGPKIAMLA jMPGPKIAMLA = new JMPGPKIAMLA();
		jMPGPKIAMLA.MOLMKCBPIAH = LOFOELMBDBM;
		jMPGPKIAMLA.FNECFFMCLPM = (CKAPHICAFCE)CEGHICPICDK;
		jMPGPKIAMLA.GIEEFIHLPFK = AAKJGIKOJIA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jMPGPKIAMLA, JJKNCOLEFOO);
	}

	public bool KCMCEAAIPKH(DPEHEKJACDO GMIPMGAEFIL, bool HOCFLLMOHIJ = false)
	{
		if (FKHPJNJKGBH.TryGetValue(OLBKJHFJCKP.CustomText, out var value) && value is HashSet<DPEHEKJACDO> hashSet && hashSet.Contains(GMIPMGAEFIL))
		{
			if (HOCFLLMOHIJ)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(399013));
			}
			return false;
		}
		return true;
	}

	private void HPJEFNCGMIE(EMAFBAPHDDL FJIJPJEHALB)
	{
		LoggerHelper.Error($"ServerResponseError: protocol_id:{FJIJPJEHALB.IMEGLDFKOOA},error_no:{FJIJPJEHALB.IBHNLJJEAMN},error_msg:{FJIJPJEHALB.KHFNKFFHFAL}");
	}

	public static ByteString LCDKGDCHAOO<T>(T BPNAMLNEDMJ) where T : IMessage<T>, new()
	{
		return BPNAMLNEDMJ.ToByteString();
	}

	private void JLJHKDHDIFP(GCBBFKJMOBD FJIJPJEHALB)
	{
		roleInfoData.KAPPEHLAOFG = FJIJPJEHALB.KAPPEHLAOFG;
		Singleton<MessageSystemEx>.Instance.SendMessage(5017u, null);
	}

	public bool IsLogin()
	{
		if (roleInfoData != null)
		{
			if (AJNIKHOFMBG != JKOOCLMHKOP.StatusBattle)
			{
				return AJNIKHOFMBG == JKOOCLMHKOP.StatusNormal;
			}
			return true;
		}
		return false;
	}

	public long GMFPGLCJCPC()
	{
		return roleInfoData?.CreateTime ?? 0;
	}

	private void GCGAGCCGKPC(HDFEGJBHOBN DMLAAAJAFLL)
	{
		AJNIKHOFMBG = DMLAAAJAFLL.MAAHNFPPCKM;
		Singleton<OLOPEGPBALI>.Instance.PGJGFICIBHM();
		switch (AJNIKHOFMBG)
		{
		case JKOOCLMHKOP.StatusChildHolidayReject:
			Singlet<PlatformLoginManager>.Instance.AttentionTimeOver();
			MessageBox.BOMHDLMBMBC(HOMJKCMHFCE.OEFJKLGKDEC(218), BPDEEIPELBJ);
			break;
		case JKOOCLMHKOP.StatusChildNormalReject:
			Singlet<PlatformLoginManager>.Instance.AttentionTimeOver();
			MessageBox.BOMHDLMBMBC(HOMJKCMHFCE.OEFJKLGKDEC(217), BPDEEIPELBJ);
			break;
		case JKOOCLMHKOP.StatusChildNightReject:
			Singlet<PlatformLoginManager>.Instance.AttentionNonageCantPlay();
			MessageBox.BOMHDLMBMBC(HOMJKCMHFCE.OEFJKLGKDEC(216), BPDEEIPELBJ);
			break;
		case JKOOCLMHKOP.StatusTouristReject:
			Singlet<PlatformLoginManager>.Instance.AttentionTimeOver();
			MessageBox.BOMHDLMBMBC(HOMJKCMHFCE.OEFJKLGKDEC(214), BPDEEIPELBJ);
			break;
		case JKOOCLMHKOP.StatusOtherDevice:
			BBNIKOAIGLB(HOMJKCMHFCE.OEFJKLGKDEC(221), IKCAOPOHFLF: false);
			break;
		case JKOOCLMHKOP.StatusServerAbnormal:
			BBNIKOAIGLB(HOMJKCMHFCE.OEFJKLGKDEC(222), IKCAOPOHFLF: false);
			break;
		case JKOOCLMHKOP.StatusServerMaintain:
			BBNIKOAIGLB(HOMJKCMHFCE.OEFJKLGKDEC(223), IKCAOPOHFLF: false);
			break;
		case JKOOCLMHKOP.StatusClientRequestError:
			BBNIKOAIGLB(HOMJKCMHFCE.OEFJKLGKDEC(224), IKCAOPOHFLF: false);
			break;
		case JKOOCLMHKOP.StatusUserNotLogin:
			BBNIKOAIGLB(HOMJKCMHFCE.OEFJKLGKDEC(224), IKCAOPOHFLF: false);
			break;
		case JKOOCLMHKOP.StatusIsFreeze:
			MessageBox.BOMHDLMBMBC(HOMJKCMHFCE.OEFJKLGKDEC(60055), BPDEEIPELBJ);
			break;
		default:
			BBNIKOAIGLB(HOMJKCMHFCE.OEFJKLGKDEC(260070) + ":" + (int)AJNIKHOFMBG, IKCAOPOHFLF: false);
			break;
		}
	}

	public uint IMLADKEHKMC()
	{
		return ACHMOCHFMMA;
	}

	private uint IIOJFLCOHDO(uint MKCJOCBBDMM)
	{
		return LKPKEOCIFAI.GOFGPGCBPDA.GetDataById(MKCJOCBBDMM)?.BJHIGAPDGBP[0] ?? 0;
	}

	private void HKOAJJIPBEJ()
	{
		MJCCABIHPKF.KHALEGLMNOF.Clear();
		MJCCABIHPKF.KHALEGLMNOF.Add(9999999u);
		MJCCABIHPKF.KHALEGLMNOF.AddRange(CFAJFIONGNM);
	}

	private void LAPNJPBKAKB()
	{
		LKPKEOCIFAI.CCIAMLCDBAA.ForcePreLoadAll();
	}

	public void BEGBNNFHKOA()
	{
		List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != null)
			{
				list.get_Item(i).HNOOPCAGNLB();
			}
		}
		KNPHHFFGIBK = roleInfoData.LDGIGHCJCIM;
	}

	private void LKMHFBOOMFM()
	{
		new Thread(FNGNNHPPCEH).Start();
		if (KBEBLHEANKM.INDIGNBMJMP())
		{
			AntiCheatTypeClass.AntiCheatStartLogin(isCN: true, GetName(), GetUID().ToString(), 0);
		}
		else if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			AntiCheatTypeClass.AntiCheatStartLogin(isCN: false, GetName(), GetUID().ToString(), 0);
		}
	}

	private void DKMBGFEDNIM(NOPMEABECMI FJIJPJEHALB)
	{
		if (JGIKKHLHNMC == null)
		{
			JGIKKHLHNMC = new Dictionary<uint, bool>();
		}
		bool flag = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(FJIJPJEHALB.MIGCHIKPBIL).KHGLOCJNNNC == 0;
		FCLJDLDHOAO.Add(FJIJPJEHALB.MIGCHIKPBIL);
		if (JGIKKHLHNMC.ContainsKey(FJIJPJEHALB.MIGCHIKPBIL))
		{
			JGIKKHLHNMC.set_Item(FJIJPJEHALB.MIGCHIKPBIL, flag);
		}
		else
		{
			JGIKKHLHNMC.Add(FJIJPJEHALB.MIGCHIKPBIL, flag);
		}
		if (!FGPAALCAOAD.Contains(FJIJPJEHALB.MIGCHIKPBIL) && !flag)
		{
			FGPAALCAOAD.Add(FJIJPJEHALB.MIGCHIKPBIL);
			FGPAALCAOAD.Sort(DPNNGKCCOLO);
		}
		NNCBMODHFBP();
		ENPBJFAKMEL(FJIJPJEHALB.MIGCHIKPBIL);
		Singleton<MessageSystemEx>.Instance.SendMessage(1045u, null, FJIJPJEHALB.MIGCHIKPBIL);
	}

	public int DPNNGKCCOLO(PIMBOIHDNAI ACCGGGPIHAM, PIMBOIHDNAI FMDHHEJLPML)
	{
		return DPNNGKCCOLO((uint)ACCGGGPIHAM, (uint)FMDHHEJLPML);
	}

	public MLKDHFOFLBM FEEPAFNLGHL(PIMBOIHDNAI BIHGBDDFFIH)
	{
		return LKPKEOCIFAI.KLJENOKHPAH.GetDataById((long)BIHGBDDFFIH);
	}

	private void NJMNNGINFGP()
	{
		MJCCABIHPKF.BHHMGFFCDHK = LBBACKBAOLM;
		MJCCABIHPKF.AACLJELPIMH = (uint)HGDHIAKODJA;
		if (DOIAAKIFOEE.EELNNCJFJGE == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, int> item in DOIAAKIFOEE.EELNNCJFJGE)
		{
			if (MJCCABIHPKF.DHONMIEKDLN.TryGetValue(item.Key, out var value))
			{
				if (value != item.Value)
				{
					MJCCABIHPKF.DHONMIEKDLN[item.Key] = item.Value;
				}
			}
			else
			{
				MJCCABIHPKF.DHONMIEKDLN.Add(item.Key, item.Value);
			}
		}
	}

	public KDPAGOKLCAH BMCMJCACAKM(uint IHCHOJFOAAJ)
	{
		KDPAGOKLCAH value = null;
		roleInfoData.GAOMIEAAKID.TryGetValue(IHCHOJFOAAJ, out value);
		return value;
	}

	public static MapField<ulong, FAKAOGGEFPN> APBOCMLFOAB(MapField<ulong, CAEGLBFAMDG> CBGJPGEAHKH)
	{
		MapField<ulong, FAKAOGGEFPN> mapField = new MapField<ulong, FAKAOGGEFPN>();
		foreach (ulong key in CBGJPGEAHKH.Keys)
		{
			FAKAOGGEFPN value = MBOFIKPHPBM(CBGJPGEAHKH[key]);
			mapField.Add(key, value);
		}
		return mapField;
	}

	public void BCIBJELENHA(uint MOCNOCHBIGD)
	{
		if (GameRoot.Instance.ChannelType == PlatformSetting.ChannelType.HaoPlay)
		{
			LoggerHelper.Info($"OnRatingPopup HaoPlay, reason {MOCNOCHBIGD}, do nothing");
		}
		else if (HAICIEFCEOB.KCEFMFILNGE())
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				LoggerHelper.Info($"OnRatingPopup OverSea Android, reason {MOCNOCHBIGD}");
				HAICIEFCEOB.CMNOLNILEEG();
			}
			else
			{
				LoggerHelper.Info($"OnRatingPopup OverSea IOS, reason {MOCNOCHBIGD}");
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComMobileRatingDialog);
			}
		}
	}

	private void GLFEHMDEJNG(BDOFBOBIKAP FJIJPJEHALB)
	{
		Singleton<HAICIEFCEOB>.Instance.LMFOPNLJLOP(FJIJPJEHALB.IEFCFMELAHH, FJIJPJEHALB.JEOOIECEMAO, FJIJPJEHALB.PEOLAACDBOE, FJIJPJEHALB.NOIONHMEMJM, FJIJPJEHALB.GAPDFJLGBDC);
		if (GPFNIIEEBGP == null)
		{
			GPFNIIEEBGP = new List<bool>();
		}
		GPFNIIEEBGP.Clear();
		int num = Enum.GetNames(CAILGALEEHI.NotFirstGacha.GetType()).Length;
		for (int i = 0; i < num; i++)
		{
			GPFNIIEEBGP.Add(item: false);
		}
		for (int j = 0; j < FJIJPJEHALB.NOIONHMEMJM.Count; j++)
		{
			GPFNIIEEBGP.set_Item(j, FJIJPJEHALB.NOIONHMEMJM[j]);
		}
		Singleton<DFPIPJGBAHF>.Instance.NNFDLOBNHFA(FJIJPJEHALB.HMNKDBFJBOF);
	}

	public void EAIDHDEOKHM(uint OAENJCJJELG, int HBPIDIGCCAA)
	{
		MJCCABIHPKF.LANELBJEDMP[OAENJCJJELG] = HBPIDIGCCAA;
		CFOFOOGPNDD();
	}

	private void MLJNDGFHLFF(LIFEPIAIJHA FJIJPJEHALB)
	{
		ALOIONOJCIM = (int)FJIJPJEHALB.FNECFFMCLPM;
		roleInfoData.FNECFFMCLPM = FJIJPJEHALB.FNECFFMCLPM;
		Singleton<MessageSystemEx>.Instance.SendMessage(2020u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyChangeRoleSex, null, null);
	}

	public Sprite IKBOHPBGJCE()
	{
		IJPAGDNBOOA dataById = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(21999L);
		return APCFNMEIDEM.LACOLGMKKAJ((INKHHLBJPNH() != CKAPHICAFCE.Female) ? dataById.GPCAEFFCAME : dataById.HKPDAKGPPEF);
	}

	public uint GetLevel()
	{
		return roleInfoData?.CBLHHMLLKCE ?? 0;
	}

	public void BBGLAGCIPBE(uint IHCHOJFOAAJ)
	{
		MJCCABIHPKF.OMPKIALFHKL = IHCHOJFOAAJ;
		CFOFOOGPNDD();
	}

	public void KMIICDCBGLE()
	{
		if (!MJCCABIHPKF.OECEKAMCCPL && KBEBLHEANKM.INDIGNBMJMP() && Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(1035L) != null)
		{
			FKICILOIMDJ.JIBCDPEOKFD(3701);
			MJCCABIHPKF.OECEKAMCCPL = true;
			CFOFOOGPNDD();
		}
	}

	public void SendDevReLogin()
	{
		if (string.IsNullOrEmpty(CAONMCNCBME))
		{
			return;
		}
		if (ulong.TryParse(CAONMCNCBME, out var result))
		{
			AFGECPAMMMN aFGECPAMMMN = new AFGECPAMMMN();
			aFGECPAMMMN.EEKPIJAHOFK = result;
			aFGECPAMMMN.CCGEGHCPBML = true;
			aFGECPAMMMN.PIAIAMFOEND = ClientConfig.StcTableVersion;
			aFGECPAMMMN.CCGEGHCPBML = true;
			aFGECPAMMMN.APCHGALNNDA = DeviceInfoHelper.JNLELPCELBP();
			aFGECPAMMMN.DPFDLMLLFFN = ONBHCLCNKEA.CHFKDJILNGC();
			aFGECPAMMMN.FJBDNEFBFDJ = DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType);
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aFGECPAMMMN, (int c) =>
			{
				if (c == -1000001)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1148u, null);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1149u, null);
				}
			});
		}
		else
		{
			Debug.LogError("SendDevReLogin 账号被清除 BUG");
		}
	}

	public void BJFLCFIHGBB(uint JBNLGMDCFFI, int DEFOAMHMDLH)
	{
		if (EMMOEJOIJDD.ContainsKey(JBNLGMDCFFI))
		{
			EMMOEJOIJDD.set_Item(JBNLGMDCFFI, DEFOAMHMDLH);
		}
		else
		{
			EMMOEJOIJDD.Add(JBNLGMDCFFI, DEFOAMHMDLH);
		}
		CFOFOOGPNDD();
	}

	public void EJBFFGNNGKE()
	{
		BCCAFFCADKM = false;
	}

	[CompilerGenerated]
	private void ANOLIEFGMNF(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)(nuint)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public bool MFJJBBMADLK(uint NEJIDECLNML)
	{
		foreach (uint item in Singleton<AccountNetCmdHandler>.Instance.FGPAALCAOAD)
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(item);
			if (!dataById.NIDDHCLKMLM && dataById.KHGLOCJNNNC == NEJIDECLNML)
			{
				return true;
			}
		}
		return false;
	}

	public bool BBMIIFMIFIC()
	{
		if (!OIIGOCNEPFB(PIMBOIHDNAI.ArchivesCharlsit))
		{
			return false;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.JBDODGGDMAE.GetDataById(1L).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (MMJMODIEKLM(repeatedField[i]))
			{
				return true;
			}
		}
		return false;
	}

	public bool JOAAOIPIDOF()
	{
		if (ODILDCBCICJ != null && ODILDCBCICJ.ELNACDAMPEL != null)
		{
			long kOBFELPLNJB = ODILDCBCICJ.ELNACDAMPEL.GOGMHCNMBBP;
			EHIMLDNAFOP eHIMLDNAFOP = new EHIMLDNAFOP();
			DKPKAKAEJLO.IMEHFOJFKKB.LDKNOKJMBIE(eHIMLDNAFOP, (ulong)kOBFELPLNJB);
			EHIMLDNAFOP eHIMLDNAFOP2 = DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG;
			if (eHIMLDNAFOP.KOEPFFMKOGI == eHIMLDNAFOP2.KOEPFFMKOGI && eHIMLDNAFOP.DIABDOHFGNK == eHIMLDNAFOP2.DIABDOHFGNK && eHIMLDNAFOP.HKGOGPJKHJK == eHIMLDNAFOP2.HKGOGPJKHJK)
			{
				return true;
			}
		}
		return false;
	}

	public void AHOIICACLOC(int DIICDNMFBKG)
	{
		MJCCABIHPKF.BGIMDPEOPBH = DIICDNMFBKG;
		CFOFOOGPNDD();
	}

	public uint HCJJGMOPBCC()
	{
		return MJCCABIHPKF.NKJEBCCEHCA;
	}

	public void JCLCCOICKMK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LGKFJDJFOIP dKMPBDOFJNA = new LGKFJDJFOIP();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void JJFFBKHJBHF(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LPODCIIGHID.PJJDODHEOAJ(new PEDJGMLDGJP(), JJKNCOLEFOO);
		LoggerHelper.Info("into stage!");
	}

	public string NOLFNJNENAN()
	{
		if (roleInfoData != null)
		{
			if (roleInfoData.CBLHHMLLKCE >= LKPKEOCIFAI.NFHGNKKDPII.BAOEPAKCDLP)
			{
				return string.Empty;
			}
			OMFMIFFICBG dataById = LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(roleInfoData.CBLHHMLLKCE + 1);
			if (dataById != null)
			{
				return roleInfoData.LDGIGHCJCIM + "/" + dataById.GOLBJICPKEE;
			}
		}
		return string.Empty;
	}

	private void NPAJHNAONAI(GLLPLFFAFOA FJIJPJEHALB)
	{
		GPFNIIEEBGP.set_Item((int)FJIJPJEHALB.NLCEOGLCJCH, true);
	}

	public bool KNKHBGHONKN()
	{
		return roleInfoData.KNKHBGHONKN();
	}

	public bool GBKJBBCKIDI(int PAPJDGEPNMB)
	{
		if (GPFNIIEEBGP == null)
		{
			return false;
		}
		return GPFNIIEEBGP.get_Item(PAPJDGEPNMB);
	}

	public int IJAPDNMHKBG()
	{
		return MJCCABIHPKF.BGIMDPEOPBH;
	}

	public uint NIKEECHJPLN()
	{
		return BINOGPENJGJ;
	}

	private void NLBOKPDIACF(int FBALCCPOKGO)
	{
		GFEEMLPBKOD = false;
		switch (FBALCCPOKGO)
		{
		case -1000001:
			if (AJNIKHOFMBG != JKOOCLMHKOP.StatusNormal && AJNIKHOFMBG != JKOOCLMHKOP.StatusBattle)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(35021u, null);
				Debug.LogError("登录失败！" + AJNIKHOFMBG);
				return;
			}
			HGCNLGPILLI();
			PlayerPrefs.SetString("uid", CAONMCNCBME);
			LoggerHelper.Info("登录成功！");
			PJKOKGNGKFF = BKPJNFMKPHD.eLogin;
			Singleton<MessageSystemEx>.Instance.SendMessage(35012u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OverSeaLoginSuccess, null, null);
			if (KBEBLHEANKM.LHPJEEKKJCE())
			{
				DABIKKGCMNF(ClientConfig.GetTagByLanguageType((int)GameRoot.Instance.LanguageType));
			}
			PEBACJHJIMK();
			return;
		case -10025:
			if (Singleton<FBMILMFLJFI>.Instance.GJFPFPPEKKF())
			{
				break;
			}
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(113L), null, (object ILNNHDBMNMF) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)(nuint)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}, null, -100, showCancelButton: false);
			break;
		}
		Debug.LogError("登录失败！");
		Singleton<MessageSystemEx>.Instance.SendMessage(35021u, null);
	}

	private void MIPPGGPNJKH(MNNFDGGBGKN FJIJPJEHALB)
	{
		if (MJCCABIHPKF == null)
		{
			MJCCABIHPKF = new LGJFCFDAGDJ();
		}
		byte[] cJDANNEABLA = FJIJPJEHALB.MDOEPDEILIN.ToByteArray();
		try
		{
			MJCCABIHPKF = GIPNMGBCHHP<LGJFCFDAGDJ>(cJDANNEABLA);
		}
		catch (Exception)
		{
			MJCCABIHPKF = new LGJFCFDAGDJ();
		}
		FIOGBKONOJF();
		bool flag = CMPGHPJCHDL((uint)LKPKEOCIFAI.HJEOEEHIBHG.HFJMMDLHNLI);
		LoggerHelper.Info($"登录指挥室视频：{(uint)LKPKEOCIFAI.HJEOEEHIBHG.HFJMMDLHNLI} 是否观看过：{flag}");
		bool flag2 = CMPGHPJCHDL((uint)LKPKEOCIFAI.HJEOEEHIBHG.GJFOIOJJPLG);
		LoggerHelper.Info($"登录整备室视频：{(uint)LKPKEOCIFAI.HJEOEEHIBHG.GJFOIOJJPLG} 是否观看过：{flag2}");
		Singleton<EDKIFPKEJCF>.Instance.PPHOFDFIPKM(MJCCABIHPKF);
		PHLGFIHMKEE(MJCCABIHPKF);
		bool flag3 = Singleton<CBKFICBBIIB>.Instance.BGHFHKPBNFP(MJCCABIHPKF.PIJHJOEHEPJ);
		Singleton<AOBGNMCNGKP>.Instance.HOGDLCPOPMO(MJCCABIHPKF.JDFHMGKADFD);
		Singleton<HAICIEFCEOB>.Instance.BJHJHDELJEI(MJCCABIHPKF.CAMFEKNPODP, MJCCABIHPKF.CAFDBPKBECA, MJCCABIHPKF.JHGDFCHIEFM);
		Singleton<ELCLECKEIGP>.Instance.MKODDFDCEPF(MJCCABIHPKF.AMEFGHLGJAL);
		Singleton<ELCLECKEIGP>.Instance.BJJOALAKANK(MJCCABIHPKF.DGDILCLPBHC);
		Singleton<JPNCPBHPNLA>.Instance.EBHMENPMJHF(MJCCABIHPKF.DGMFAHHNFEN);
		FELPJLDFJJH();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Archives/ArchivesCenterAtlas/LoadingCG");
		HLDEPIPLHCH.PMLDIIGMKLI();
		if (flag3)
		{
			GJFMAHNBFLK();
		}
	}

	public bool KMADLOMODBG(ulong FJLPDJOIEAI)
	{
		return GetUID() == FJLPDJOIEAI;
	}

	public void KGMCFBHGJAF(uint IHCHOJFOAAJ)
	{
		uint num = IHCHOJFOAAJ / 32;
		uint num2 = IHCHOJFOAAJ % 32;
		for (int i = MJCCABIHPKF.DDJBFCINEPG.Count; i <= num; i++)
		{
			MJCCABIHPKF.DDJBFCINEPG.Add(0u);
		}
		MJCCABIHPKF.DDJBFCINEPG[(int)num] &= (uint)(~(1 << (int)num2));
		CFOFOOGPNDD();
		Singleton<MessageSystemEx>.Instance.SendMessage(9012u, null, null);
	}

	public void DABIKKGCMNF(string OMFCLHCDGCB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BKJOBCMEKGP bKJOBCMEKGP = new BKJOBCMEKGP();
		bKJOBCMEKGP.FJBDNEFBFDJ = OMFCLHCDGCB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bKJOBCMEKGP, JJKNCOLEFOO);
	}

	public void JFOBDAPNCFB(uint EKJGADMFLCP)
	{
		PGCDLFJOLEL.JLMFMPLFJFL($"FestivalCare{EKJGADMFLCP}", 1);
		HLDEPIPLHCH.MGMEINMJFLM(EKJGADMFLCP);
	}

	private void DGANHLJCAFA(JHJNJJHEGCO FJIJPJEHALB)
	{
		GFAEBPGHHMN CS_0024_003C_003E8__locals7 = new GFAEBPGHHMN();
		CS_0024_003C_003E8__locals7.cmd = FJIJPJEHALB;
		FGPAALCAOAD.RemoveAll((uint id) => id == CS_0024_003C_003E8__locals7.cmd.MIGCHIKPBIL);
		if (!JGIKKHLHNMC.ContainsKey(CS_0024_003C_003E8__locals7.cmd.MIGCHIKPBIL))
		{
			JGIKKHLHNMC.Add(CS_0024_003C_003E8__locals7.cmd.MIGCHIKPBIL, value: true);
		}
		else
		{
			JGIKKHLHNMC.set_Item(CS_0024_003C_003E8__locals7.cmd.MIGCHIKPBIL, true);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1045u, null, CS_0024_003C_003E8__locals7.cmd.MIGCHIKPBIL);
		LoggerHelper.Info($"[Tutorial] SC_SystemUnlockRead {CS_0024_003C_003E8__locals7.cmd}    FrameCount:{Time.frameCount}");
	}

	public static FAKAOGGEFPN MBOFIKPHPBM(CAEGLBFAMDG CBGJPGEAHKH)
	{
		if (CBGJPGEAHKH != null)
		{
			return GIPNMGBCHHP<FAKAOGGEFPN>(CBGJPGEAHKH.MDOEPDEILIN.ToByteArray());
		}
		return null;
	}

	public uint LDNANNBGLLI()
	{
		/*Error: Invalid branch target*/;
	}

	public bool OIIGOCNEPFB(uint BIHGBDDFFIH, bool CKNCOAIPHIN = false)
	{
		if (JGIKKHLHNMC == null && (BIHGBDDFFIH == 44009 || BIHGBDDFFIH == 44008))
		{
			return false;
		}
		if (JGIKKHLHNMC == null || BIHGBDDFFIH == 0)
		{
			return true;
		}
		if (Singleton<AccountNetCmdHandler>.Instance.FGPAALCAOAD.Contains(BIHGBDDFFIH))
		{
			return true;
		}
		if (JGIKKHLHNMC.ContainsKey(BIHGBDDFFIH))
		{
			if (EFAKHJGNFMI != null && EFAKHJGNFMI.ContainsKey(BIHGBDDFFIH))
			{
				return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= EFAKHJGNFMI[BIHGBDDFFIH];
			}
			return JGIKKHLHNMC.get_Item(BIHGBDDFFIH);
		}
		if (CKNCOAIPHIN)
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(BIHGBDDFFIH, ignoreEmpty: true);
			if (dataById.KAABCJHOAGA == 0)
			{
				LMJGDLHMDPO dataById2 = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(BIHGBDDFFIH, ignoreEmpty: true);
				if (dataById2 == null && dataById.FJPEDDJOIPP.Count > 0)
				{
					dataById2 = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(dataById.FJPEDDJOIPP[0], ignoreEmpty: true);
				}
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(dataById2.LFGKLDPELDJ));
			}
			else
			{
				IOCMAIHBBPM dataById3 = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(BIHGBDDFFIH, ignoreEmpty: true);
				if (dataById3 == null && dataById.FJPEDDJOIPP.Count > 0)
				{
					dataById3 = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(dataById.FJPEDDJOIPP[0], ignoreEmpty: true);
				}
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(dataById3.LFGKLDPELDJ));
			}
		}
		return false;
	}

	public void DACBMJGCAPK()
	{
		JELBJONPGEB();
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Archives/ArchivesCenterAtlas/LoadingCG");
	}

	public uint LCIGCPDIAJL()
	{
		return MJCCABIHPKF.OMPKIALFHKL;
	}

	public void EPIPJFKCNAM(uint IHCHOJFOAAJ)
	{
		PGCDLFJOLEL.JPCNGMNFEIE("IsNewLoadingPicture{0}", IHCHOJFOAAJ);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Archives/ArchivesCenterAtlas/LoadingCG");
	}

	public int ILDAGHJCFOK()
	{
		RolePublicCmdData rolePublicCmdData = roleInfoData;
		if (rolePublicCmdData != null && rolePublicCmdData.CreateTime == 0)
		{
			return 0;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint num2 = (uint)((int)(GMFPGLCJCPC() / 86400) * 86400 - 10800);
		return (int)((num - num2) / 86400 + 1);
	}

	private void FIOGBKONOJF()
	{
		if (MJCCABIHPKF.KHALEGLMNOF.Count == 0)
		{
			return;
		}
		uint num = MJCCABIHPKF.KHALEGLMNOF[0];
		CFAJFIONGNM.Clear();
		if (num == 9999999)
		{
			int count = MJCCABIHPKF.KHALEGLMNOF.Count;
			RepeatedField<uint> repeatedField = MJCCABIHPKF.KHALEGLMNOF;
			for (int i = 1; i < count; i++)
			{
				CFAJFIONGNM.Add(repeatedField[i]);
			}
			return;
		}
		foreach (uint item in MJCCABIHPKF.KHALEGLMNOF)
		{
			uint mKCJOCBBDMM = item;
			if (item > 10000)
			{
				mKCJOCBBDMM = KPAEEGOFIFN(item);
			}
			HCGDNBPANJP(mKCJOCBBDMM);
		}
	}

	private void EGPDDICDGFO(AAFJFPCGFGF FJIJPJEHALB)
	{
		LoggerHelper.Error($"ServerResponseError: protocol_id:{FJIJPJEHALB.IMEGLDFKOOA},error_no:{FJIJPJEHALB.IBHNLJJEAMN},error_msg:{FJIJPJEHALB.KHFNKFFHFAL}");
		OLHJJEJJGNP(FJIJPJEHALB);
	}

	public MapField<uint, KDPAGOKLCAH> DBCJFCMEBJG()
	{
		return roleInfoData.GAOMIEAAKID;
	}

	public bool FOMOLCKAMHD(Action<bool> JJKNCOLEFOO)
	{
		MethodInfo method = typeof(PlatformLoginManager).GetMethod("CheckIfNotifyPermissionEnabled", BindingFlags.Instance | BindingFlags.Public);
		if (method == null)
		{
			return false;
		}
		method.Invoke(Singlet<PlatformLoginManager>.Instance, new object[1] { JJKNCOLEFOO });
		return true;
	}

	private void HCGDNBPANJP(uint MKCJOCBBDMM)
	{
		if (MKCJOCBBDMM != 0)
		{
			uint num = (MKCJOCBBDMM - 1) / 32;
			int oPADFCOKLIM = (int)((MKCJOCBBDMM - 1) % 32);
			while (num >= CFAJFIONGNM.Count)
			{
				CFAJFIONGNM.Add(0u);
			}
			uint value = KBEBLHEANKM.MKNCHLIILMH(CFAJFIONGNM.get_Item((int)num), oPADFCOKLIM, 1);
			CFAJFIONGNM.set_Item((int)num, value);
		}
	}

	public void LLBKPOMGMKF(JKOOCLMHKOP AJNIKHOFMBG)
	{
		this.AJNIKHOFMBG = AJNIKHOFMBG;
	}

	public void LGKODDCCNKH(GAOFFMFLDNB MOCNOCHBIGD)
	{
		if (BCMMIJLLKMB != null && (uint)(MOCNOCHBIGD - 2) <= 4u && BCMMIJLLKMB.Contains((uint)MOCNOCHBIGD))
		{
			BCMMIJLLKMB.Remove((uint)MOCNOCHBIGD);
			BCIBJELENHA((uint)MOCNOCHBIGD);
		}
	}

	public void HDFLEMLBHMN(bool LBPOJDPOEGD)
	{
		MJCCABIHPKF.GMJJIBAHGKG = LBPOJDPOEGD;
		CFOFOOGPNDD();
	}

	private void CBPOEJAKKBE(CIKCGFIOBGE FJIJPJEHALB)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1210u, FJIJPJEHALB.DANDKBPNACJ);
	}

	public void SendReqSDKReLogin(string token, string open_id)
	{
		ELOPIOJIODF eLOPIOJIODF = new ELOPIOJIODF();
		eLOPIOJIODF.OCNCJAOJOKJ = token;
		eLOPIOJIODF.JDONFFFMKPM = open_id;
		eLOPIOJIODF.PIAIAMFOEND = ClientConfig.StcTableVersion;
		eLOPIOJIODF.CCGEGHCPBML = true;
		eLOPIOJIODF.APCHGALNNDA = DeviceInfoHelper.JNLELPCELBP();
		eLOPIOJIODF.DPFDLMLLFFN = ONBHCLCNKEA.CHFKDJILNGC();
		eLOPIOJIODF.FJBDNEFBFDJ = DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eLOPIOJIODF, (int EPCMFJADIGC) =>
		{
			if (EPCMFJADIGC == -1000001 && (AJNIKHOFMBG == JKOOCLMHKOP.StatusNormal || AJNIKHOFMBG == JKOOCLMHKOP.StatusBattle))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1148u, null);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1149u, null);
			}
		});
	}

	private void DCDGILAPKND(PKMKLOLDCKN FJIJPJEHALB)
	{
		if (JGIKKHLHNMC == null)
		{
			JGIKKHLHNMC = new Dictionary<uint, bool>();
		}
		if (EFAKHJGNFMI == null)
		{
			EFAKHJGNFMI = new MapField<uint, long>();
		}
		JGIKKHLHNMC.Clear();
		FGPAALCAOAD.Clear();
		FCLJDLDHOAO.Clear();
		EFAKHJGNFMI = FJIJPJEHALB.PFCDBOJMLHB;
		foreach (uint key in FJIJPJEHALB.MCKCGJBCPHE.ACFAIEEBBEE.Keys)
		{
			JGIKKHLHNMC.Add(key, FJIJPJEHALB.MCKCGJBCPHE.ACFAIEEBBEE[key]);
			if (!FJIJPJEHALB.MCKCGJBCPHE.ACFAIEEBBEE[key])
			{
				FGPAALCAOAD.Add(key);
			}
			ENPBJFAKMEL(key);
		}
		FGPAALCAOAD.Sort(DPNNGKCCOLO);
		NNCBMODHFBP();
		Singleton<MessageSystemEx>.Instance.SendMessage(1046u, null, null);
	}

	public void MIPPGGPNJKH(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OOJIKEAGGMC dKMPBDOFJNA = new OOJIKEAGGMC();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void LJPCEGEOHCB(bool KENDHBLOKBB = false)
	{
		AFGECPAMMMN aFGECPAMMMN = new AFGECPAMMMN();
		long iMBDBDFDNLH;
		if (!ulong.TryParse(CAONMCNCBME, out var result))
		{
			iMBDBDFDNLH = 0L;
		}
		else
		{
			ulong num = (aFGECPAMMMN.EEKPIJAHOFK = result);
			iMBDBDFDNLH = (long)num;
		}
		aFGECPAMMMN.EEKPIJAHOFK = (ulong)iMBDBDFDNLH;
		aFGECPAMMMN.KOPEFMIMJMK = KENDHBLOKBB;
		aFGECPAMMMN.PIAIAMFOEND = ClientConfig.StcTableVersion;
		aFGECPAMMMN.APCHGALNNDA = DeviceInfoHelper.JNLELPCELBP();
		aFGECPAMMMN.DPFDLMLLFFN = ONBHCLCNKEA.CHFKDJILNGC();
		aFGECPAMMMN.FJBDNEFBFDJ = DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aFGECPAMMMN, NLBOKPDIACF);
	}

	public float FFOJLEHFFIM()
	{
		if (roleInfoData.CBLHHMLLKCE >= LKPKEOCIFAI.NFHGNKKDPII.BAOEPAKCDLP)
		{
			return 0f;
		}
		OMFMIFFICBG dataById = LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(JCBDECGKGCP + 1);
		if (dataById != null)
		{
			return (float)KNPHHFFGIBK / (float)dataById.GOLBJICPKEE;
		}
		return 0f;
	}

	public ulong HOEMHPKCMBO()
	{
		return NMIJCPDMCBM;
	}

	public bool GICKHHAJMMO()
	{
		return GameSettingConfig.CheckHasAttribute("DownloadedVoicePackKey");
	}

	private void ALJKDEDIJAL(KDOKEBAEGNG FJIJPJEHALB)
	{
		GPFNIIEEBGP.set_Item(7, FJIJPJEHALB.FHIDGGCMNPP);
	}

	public static RepeatedField<FAKAOGGEFPN> BFIAAPAFBHL(RepeatedField<CAEGLBFAMDG> CBGJPGEAHKH)
	{
		RepeatedField<FAKAOGGEFPN> repeatedField = new RepeatedField<FAKAOGGEFPN>();
		foreach (CAEGLBFAMDG item in CBGJPGEAHKH)
		{
			repeatedField.Add(MBOFIKPHPBM(item));
		}
		return repeatedField;
	}

	private void EPGJNIMHLPE(HNOIJIAPLAD PLIAKPIMEOB, uint KANBFHACCCK, Action CKKLOEEHGMF, Action JJKNCOLEFOO = null, NBCRecorder JEBLCNHOKLF = null)
	{
		JPMHOAHEFKJ CS_0024_003C_003E8__locals15 = new JPMHOAHEFKJ();
		CS_0024_003C_003E8__locals15.okCallBack = CKKLOEEHGMF;
		CS_0024_003C_003E8__locals15.avgId = KANBFHACCCK;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals15.recorder = JEBLCNHOKLF;
		if (PLIAKPIMEOB == null)
		{
			return;
		}
		JONJFFHMEJH dataById = LKPKEOCIFAI.IDMDCNJBCFG.GetDataById(PLIAKPIMEOB.NLCEOGLCJCH);
		if (!dataById.ALJGEACFGAG)
		{
			return;
		}
		string format = ((dataById.EIDINKKFLJE != 0) ? JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(dataById.EIDINKKFLJE).NHIJNFCHPLL) : JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(901073L).NHIJNFCHPLL));
		string arg = PLIAKPIMEOB.LOFOELMBDBM.EFBNCCHMFCE;
		if (PLIAKPIMEOB != null && PLIAKPIMEOB.NLCEOGLCJCH == 73 && FLHHMBCCNEJ != null && FLHHMBCCNEJ.BPGBGHNBPBI != null && FLHHMBCCNEJ.BPGBGHNBPBI.EndlessTower != null)
		{
			OLHHEFFNOKP dataById2 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(FLHHMBCCNEJ.BPGBGHNBPBI.EndlessTower.PHFCPKNENHD);
			if (dataById2 != null)
			{
				arg = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			}
		}
		format = string.Format(format, arg);
		MessageBox.FJCKNDEFDKB(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(901077L).NHIJNFCHPLL), format, PLIAKPIMEOB, (object obj) =>
		{
			if (obj != null)
			{
				CS_0024_003C_003E8__locals15.okCallBack?.Invoke();
			}
		}, (object obj) =>
		{
			if (CS_0024_003C_003E8__locals15.avgId != 0)
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.EMMOEJOIJDD.Remove(CS_0024_003C_003E8__locals15.avgId);
				CS_0024_003C_003E8__locals15._003C_003E4__this.CFOFOOGPNDD();
				CS_0024_003C_003E8__locals15.callback?.Invoke();
			}
			else
			{
				MMNHJKIJEJH dKMPBDOFJNA = new MMNHJKIJEJH();
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int ret) =>
				{
					if (ret == -1000001)
					{
						GameSettingConfig.SetInt("TurnBackTime", -1);
						CS_0024_003C_003E8__locals15.callback?.Invoke();
					}
				});
			}
			if (obj is HNOIJIAPLAD hNOIJIAPLAD && CS_0024_003C_003E8__locals15.recorder != null)
			{
				long dJAADHDCAFA = CS_0024_003C_003E8__locals15._003C_003E4__this.roleInfoData.LNLDCGMCFBL;
				BADJKKJLKNN bADJKKJLKNN = new BADJKKJLKNN(CS_0024_003C_003E8__locals15.recorder.StageInto.Id, hNOIJIAPLAD.IHCHOJFOAAJ, (IPJEBGDPLAL)hNOIJIAPLAD.PAPJDGEPNMB, NODFEJPDEFA.DzDefault, 0u, 0u, 0, dJAADHDCAFA);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.CancelReconnectToBattle, null, bADJKKJLKNN);
			}
		}, -10);
	}

	private void PFDHKPKCBII()
	{
		MJCCABIHPKF.CAMFEKNPODP = Singleton<HAICIEFCEOB>.Instance.CAMFEKNPODP;
		MJCCABIHPKF.CAFDBPKBECA = Singleton<HAICIEFCEOB>.Instance.CAFDBPKBECA;
		MJCCABIHPKF.JHGDFCHIEFM = Singleton<HAICIEFCEOB>.Instance.JHGDFCHIEFM;
	}

	public void MGGMGAOBDOC(uint IHCHOJFOAAJ)
	{
		MJCCABIHPKF.NKJEBCCEHCA = IHCHOJFOAAJ;
		CFOFOOGPNDD();
	}

	public void IEFNOKCGEIB(uint JBNLGMDCFFI)
	{
		if (MJCCABIHPKF != null)
		{
			uint mKCJOCBBDMM = KPAEEGOFIFN(JBNLGMDCFFI);
			HCGDNBPANJP(mKCJOCBBDMM);
			EMMOEJOIJDD.Remove(JBNLGMDCFFI);
			CFOFOOGPNDD();
			Singleton<MessageSystemEx>.Instance.SendMessage(1133u, JBNLGMDCFFI);
		}
	}

	public bool DLNJFFIFALO(Action JJKNCOLEFOO = null, bool LMHPDDMLPBM = false, bool IAAJJJKNHCJ = true, bool KOPEFMIMJMK = false)
	{
		if ((AJNIKHOFMBG == JKOOCLMHKOP.StatusBattle) | KOPEFMIMJMK)
		{
			GHFHPHDBMKO gHFHPHDBMKO = new GHFHPHDBMKO(FFHMEDHDOCG.AFCJHBHEIOE());
			NBCRecorder JEBLCNHOKLF = null;
			if (gHFHPHDBMKO.KHKKDBDAEGM(out JEBLCNHOKLF))
			{
				if (JEBLCNHOKLF.StageInto == null || JEBLCNHOKLF.StageStart == null)
				{
					return false;
				}
				StageBattle stageInto = JEBLCNHOKLF.StageInto;
				if ((FLHHMBCCNEJ != null) | KOPEFMIMJMK)
				{
					HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(stageInto.StcStageId);
					bool flag = LKPKEOCIFAI.IDMDCNJBCFG.GetDataById(dataById.NLCEOGLCJCH).ALJGEACFGAG && dataById.PCPCHNNNNKN != 0;
					if (dataById.NLCEOGLCJCH == 40)
					{
						return false;
					}
					if (KOPEFMIMJMK || (flag && FLHHMBCCNEJ.MKFKIGOPDGB.RandomSeed == stageInto.RandomSeed))
					{
						return true;
					}
				}
				return false;
			}
		}
		else if (IAAJJJKNHCJ)
		{
			foreach (KeyValuePair<uint, int> item in EMMOEJOIJDD)
			{
				foreach (POAGNKEACJG value in Enum.GetValues(typeof(POAGNKEACJG)))
				{
					if (value != POAGNKEACJG.EMBATTLE_BEFORE && value != POAGNKEACJG.EMBATTLE_AFTER)
					{
						continue;
					}
					LLPHMABKIKL dataById2 = LKPKEOCIFAI.JPFGLMGLLJH.GetDataById(item.Key);
					if (dataById2 == null || item.Value >= dataById2.DJAJFGJAAFC.Split(FOLNGIKNDAM.DLOCGCPIOLD).Length - 1)
					{
						continue;
					}
					uint num = item.Key / 100;
					CNIHEGJDDHA cNIHEGJDDHA = null;
					foreach (HFHNELNBBGO item2 in LKPKEOCIFAI.DHOMDOHFFCD.GetList())
					{
						foreach (uint item3 in item2.BJHIGAPDGBP)
						{
							CNIHEGJDDHA dataById3 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(item3);
							if (dataById3.AKLDKDNDKIP == num)
							{
								cNIHEGJDDHA = dataById3;
							}
						}
					}
					if (cNIHEGJDDHA != null)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void PLFJIHMFPOB()
	{
		if (NKNNIOEBJMM != null)
		{
			FLOAAIKKMFL CS_0024_003C_003E8__locals24 = new FLOAAIKKMFL();
			CS_0024_003C_003E8__locals24._003C_003E4__this = this;
			StageBattle stageBattle = NKNNIOEBJMM.MKFKIGOPDGB;
			CS_0024_003C_003E8__locals24.stageOther = NKNNIOEBJMM.BPGBGHNBPBI;
			CS_0024_003C_003E8__locals24.stageData = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(stageBattle.StcStageId);
			bool flag = LKPKEOCIFAI.IDMDCNJBCFG.GetDataById(CS_0024_003C_003E8__locals24.stageData.NLCEOGLCJCH).ALJGEACFGAG && CS_0024_003C_003E8__locals24.stageData.ALJGEACFGAG != 0;
			if (CS_0024_003C_003E8__locals24.stageData.NLCEOGLCJCH == 40)
			{
				return;
			}
			if (CS_0024_003C_003E8__locals24.stageData.NLCEOGLCJCH == 30 || CS_0024_003C_003E8__locals24.stageData.NLCEOGLCJCH == 35)
			{
				MMNHJKIJEJH dKMPBDOFJNA = new MMNHJKIJEJH();
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int ret) =>
				{
					if (ret == -1000001)
					{
						GameSettingConfig.SetInt("TurnBackTime", -1);
					}
				});
				return;
			}
			if (flag && CS_0024_003C_003E8__locals24.stageData.ALJGEACFGAG == 1)
			{
				Action cKKLOEEHGMF = () =>
				{
					if ((CS_0024_003C_003E8__locals24.stageData.NLCEOGLCJCH == 44 || CS_0024_003C_003E8__locals24.stageData.NLCEOGLCJCH == 43) && Singleton<BGOLELMCJCK>.Instance.MMBJJAKNAMP())
					{
						MessageBoxAction messageBoxAction = (object o) =>
						{
							Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new MMNHJKIJEJH(), (int ret) =>
							{
								if (ret == -1000001)
								{
									GameSettingConfig.SetInt("TurnBackTime", -1);
								}
							});
						};
						MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(195001), HOMJKCMHFCE.OEFJKLGKDEC(195002), MessageBox.MNHIMMPCGOE.eNone, messageBoxAction, messageBoxAction, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
					}
					else
					{
						if (CS_0024_003C_003E8__locals24.stageData.NLCEOGLCJCH == 50)
						{
							uint key = CS_0024_003C_003E8__locals24.stageOther?.Unite?.PHFCPKNENHD ?? 0;
							if (Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN == null || !Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.ContainsKey(key))
							{
								MessageBoxAction messageBoxAction2 = (object o) =>
								{
								};
								MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(393019), HOMJKCMHFCE.OEFJKLGKDEC(393023), MessageBox.MNHIMMPCGOE.eNone, messageBoxAction2, messageBoxAction2, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
								return;
							}
						}
						OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(CS_0024_003C_003E8__locals24.stageData) { ["StageData"] = CS_0024_003C_003E8__locals24.stageData };
						if (CS_0024_003C_003E8__locals24.stageData.ALJGEACFGAG == 1)
						{
							oEOEHHODOMN.HPBNKJPDKIC("BattleReconnect", (object)true);
						}
						object obj = CS_0024_003C_003E8__locals24._003C_003E4__this.FHOHODMBOJI(CS_0024_003C_003E8__locals24.stageData.IHCHOJFOAAJ, CS_0024_003C_003E8__locals24.stageOther);
						if (obj != null)
						{
							oEOEHHODOMN.HPBNKJPDKIC("SceneParams", obj);
						}
						CS_0024_003C_003E8__locals24._003C_003E4__this.GCNJLPMIPAI(oEOEHHODOMN, CS_0024_003C_003E8__locals24.stageOther);
						OJKLJBHFLLF iMBDBDFDNLH = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(CS_0024_003C_003E8__locals24.stageData.IHCHOJFOAAJ);
						oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)iMBDBDFDNLH);
						oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)CS_0024_003C_003E8__locals24.stageOther);
						Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
					}
				};
				EPGJNIMHLPE(CS_0024_003C_003E8__locals24.stageData, 0u, cKKLOEEHGMF);
				return;
			}
			MMNHJKIJEJH dKMPBDOFJNA2 = new MMNHJKIJEJH();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA2, (int ret) =>
			{
				if (ret == -1000001)
				{
					GameSettingConfig.SetInt("TurnBackTime", -1);
				}
			});
		}
		else
		{
			LoggerHelper.Error("currStageInfo == null in AccountNetCmdHandler.HandleBattleHasStartedError()");
		}
	}

	public void IFBNBGIHGBC(uint OIKEEFCKJFD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GIGKEBGELME gIGKEBGELME = new GIGKEBGELME();
		gIGKEBGELME.GIEEFIHLPFK = OIKEEFCKJFD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gIGKEBGELME, JJKNCOLEFOO);
	}

	public bool HIELFPOOGGN(Action JJKNCOLEFOO = null)
	{
		if (DMAIBPDOCDD.BNNAOFANOEO.EDBBLMABHAE())
		{
			DMAIBPDOCDD.BNNAOFANOEO.AHFHDMHCJGL(JJKNCOLEFOO);
			return true;
		}
		return false;
	}

	public void PNHGHLHGKFJ(uint NNEKJFHMKJF)
	{
		MJCCABIHPKF.AGELBDDCGJG = NNEKJFHMKJF;
		CFOFOOGPNDD();
	}

	public void PAFIFJJEJFA(uint JBNLGMDCFFI)
	{
	}

	public void PENFOJEHJPK()
	{
		typeof(PlatformLoginManager).GetMethod("OpenNotifyPermissionSettings", BindingFlags.Instance | BindingFlags.Public)?.Invoke(Singlet<PlatformLoginManager>.Instance, null);
	}

	public void BLOEFEILKOC(string GNKODMBIPPE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DIHCDACFLJD dIHCDACFLJD = new DIHCDACFLJD();
		dIHCDACFLJD.PDHMHNHKIIP = GNKODMBIPPE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dIHCDACFLJD, JJKNCOLEFOO);
	}

	public void MGDCKCCAOBF(GAOCOLLGCLH IHIJNGMLPPK)
	{
		foreach (KAHKLEMAHMF item in IHIJNGMLPPK.EGIMHLPJPGG)
		{
			OPEOMOHNECI(item);
		}
	}

	private void CGKGEMKDNBB(LPDNEMJCNIH FJIJPJEHALB)
	{
		roleInfoData.OJMMBKNFBDC.MOLMKCBPIAH = FJIJPJEHALB.MOLMKCBPIAH;
		Singleton<MessageSystemEx>.Instance.SendMessage(2020u, null);
	}

	public bool JKCKOJMEAHE(uint IHCHOJFOAAJ)
	{
		if (JFLEJFGMJMF())
		{
			return true;
		}
		int num = (int)(IHCHOJFOAAJ / 32);
		int num2 = (int)(IHCHOJFOAAJ % 32);
		if (MJCCABIHPKF.DDJBFCINEPG.Count > num)
		{
			return (MJCCABIHPKF.DDJBFCINEPG[num] & (uint)(1 << num2)) != 0;
		}
		return false;
	}

	public void SendReqSDKLogin(string token, string open_id)
	{
		GFEEMLPBKOD = true;
		ELOPIOJIODF eLOPIOJIODF = new ELOPIOJIODF();
		eLOPIOJIODF.OCNCJAOJOKJ = token;
		eLOPIOJIODF.PIAIAMFOEND = ClientConfig.StcTableVersion;
		eLOPIOJIODF.JDONFFFMKPM = open_id;
		eLOPIOJIODF.APCHGALNNDA = DeviceInfoHelper.JNLELPCELBP();
		eLOPIOJIODF.DPFDLMLLFFN = ONBHCLCNKEA.CHFKDJILNGC();
		eLOPIOJIODF.FJBDNEFBFDJ = DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eLOPIOJIODF, NLBOKPDIACF);
	}

	public void HDKCIAGMBDP(string CCAMBAOGBKJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OFKMMJODKCD oFKMMJODKCD = new OFKMMJODKCD();
		oFKMMJODKCD.FBKMKLDJLAB = CCAMBAOGBKJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oFKMMJODKCD, JJKNCOLEFOO);
	}

	public string DNIAMMNIHED()
	{
		return roleInfoData.EDOHJACMDAE;
	}

	public bool BCHLNILEBOO(uint IHCHOJFOAAJ)
	{
		if (19000 == IHCHOJFOAAJ && !Singleton<BGOLELMCJCK>.Instance.JOOBFFIAAOM())
		{
			return false;
		}
		if (LKPKEOCIFAI.KLJENOKHPAH.GetDataById(IHCHOJFOAAJ).KHGLOCJNNNC == 0)
		{
			return false;
		}
		return true;
	}

	public void BIJLLHAGPGP(uint NALOFALHICJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IKDHKOMAPLE iKDHKOMAPLE = new IKDHKOMAPLE();
		iKDHKOMAPLE.FGLOACBGDLF = NALOFALHICJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iKDHKOMAPLE, JJKNCOLEFOO);
	}

	private string EJGPMHJFEHI()
	{
		return "账户已登录";
	}

	public void IDNNEMDMNOB(IGJKFOCAPFF FJIJPJEHALB)
	{
		if (ResUtils.NPEHJKNKKEA(FJIJPJEHALB.LMOMEGOILHD))
		{
			ResUtils.BOODEJGGHLB();
			return;
		}
		ResUtils.MKCFABHIPHI = true;
		ResUtils.PNNALBIAHDM = FJIJPJEHALB.LMOMEGOILHD;
	}

	public void BIANPDOCGFK()
	{
		if (ELCLECKEIGP.PCLGMFHGCAL() && OIIGOCNEPFB(PIMBOIHDNAI.Lobby) && MJCCABIHPKF != null)
		{
			LAPNJPBKAKB();
			MJCCABIHPKF.NKJOBOENLPI["Map_LobbyInterType"] = (uint)LKPKEOCIFAI.CCIAMLCDBAA.Count;
			CFOFOOGPNDD();
		}
	}

	public uint AFHPCPOLGHK()
	{
		return AFBAFAKPKBD;
	}

	public uint CDLNHBMDPCC()
	{
		long id = (long)Mathf.Min(LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP, roleInfoData.CBLHHMLLKCE + 1);
		return LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(id)?.GOLBJICPKEE ?? 1;
	}

	public bool CEPEOFDIBDN(Action JJKNCOLEFOO = null, bool LMHPDDMLPBM = false, bool IAAJJJKNHCJ = true, bool KOPEFMIMJMK = false)
	{
		NLINGGIMMOJ CS_0024_003C_003E8__locals23 = new NLINGGIMMOJ();
		CS_0024_003C_003E8__locals23.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals23._003C_003E4__this = this;
		if ((AJNIKHOFMBG == JKOOCLMHKOP.StatusBattle) | KOPEFMIMJMK)
		{
			if ((new GHFHPHDBMKO(FFHMEDHDOCG.AFCJHBHEIOE()).KHKKDBDAEGM(out var JEBLCNHOKLF) && JEBLCNHOKLF.StageInto != null && FLHHMBCCNEJ != null) | KOPEFMIMJMK)
			{
				PIGFGFEONBD CS_0024_003C_003E8__locals40 = new PIGFGFEONBD();
				CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals23;
				StageBattle stageInto = JEBLCNHOKLF.StageInto;
				CS_0024_003C_003E8__locals40.stageData = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(stageInto.StcStageId);
				bool flag = LKPKEOCIFAI.IDMDCNJBCFG.GetDataById(CS_0024_003C_003E8__locals40.stageData.NLCEOGLCJCH).ALJGEACFGAG && CS_0024_003C_003E8__locals40.stageData.ALJGEACFGAG != 0;
				if (CS_0024_003C_003E8__locals40.stageData.NLCEOGLCJCH == 40)
				{
					return false;
				}
				if (!KOPEFMIMJMK && (CS_0024_003C_003E8__locals40.stageData.NLCEOGLCJCH == 30 || CS_0024_003C_003E8__locals40.stageData.NLCEOGLCJCH == 35))
				{
					MMNHJKIJEJH dKMPBDOFJNA = new MMNHJKIJEJH();
					Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int ret) =>
					{
						//IL_001b: Invalid comparison between Unknown and I4
						//IL_0020: Invalid comparison between Unknown and I4
						checked
						{
							if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
							{
								_ = (ulong)(ushort)/*Error near IL_0003: Stack underflow*/;
								/*Error near IL_0004: Unknown opcode: 0xC7*/;
							}
							if (/*Error near IL_0018: Stack underflow*/ == /*Error near IL_0018: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_001a: Stack underflow*/ < /*Error near IL_001a: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
						}
						if ((int)/*Error near IL_001d: Stack underflow*/ <= -1)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0022: Stack underflow*/ > 93)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0023: Stack underflow*/ >= /*Error near IL_0023: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0023: Read out of bounds.*/;
					});
					AJNIKHOFMBG = JKOOCLMHKOP.StatusNormal;
					return false;
				}
				if (CS_0024_003C_003E8__locals40.stageData.NLCEOGLCJCH == 71)
				{
					MMNHJKIJEJH mMNHJKIJEJH = new MMNHJKIJEJH();
					mMNHJKIJEJH.BFNMHCFDELN = EAPNFELCNGN.Restart;
					Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mMNHJKIJEJH, (int ret) =>
					{
						//IL_001b: Invalid comparison between Unknown and I4
						//IL_0020: Invalid comparison between Unknown and I4
						checked
						{
							if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
							{
								_ = (ulong)(ushort)/*Error near IL_0003: Stack underflow*/;
								/*Error near IL_0004: Unknown opcode: 0xC7*/;
							}
							if (/*Error near IL_0018: Stack underflow*/ == /*Error near IL_0018: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_001a: Stack underflow*/ < /*Error near IL_001a: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
						}
						if ((int)/*Error near IL_001d: Stack underflow*/ <= -1)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0022: Stack underflow*/ > 93)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0023: Stack underflow*/ >= /*Error near IL_0023: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0023: Read out of bounds.*/;
					});
					AJNIKHOFMBG = JKOOCLMHKOP.StatusNormal;
					return false;
				}
				if (KOPEFMIMJMK || (flag && CS_0024_003C_003E8__locals40.stageData.ALJGEACFGAG == 1 && FLHHMBCCNEJ.MKFKIGOPDGB.RandomSeed == stageInto.RandomSeed))
				{
					Action action = () =>
					{
						if ((CS_0024_003C_003E8__locals40.stageData.NLCEOGLCJCH == 44 || CS_0024_003C_003E8__locals40.stageData.NLCEOGLCJCH == 43) && Singleton<BGOLELMCJCK>.Instance.MMBJJAKNAMP())
						{
							MessageBoxAction messageBoxAction = (object o) =>
							{
								CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.callback?.Invoke();
								Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new MMNHJKIJEJH(), (int ret) =>
								{
									//IL_0016: Invalid comparison between Unknown and I4
									if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
									{
										_ = (nuint)checked((nint)/*Error near IL_0003: Stack underflow*/);
										/*Error near IL_0004: Unknown opcode: 0xC5*/;
									}
									if ((int)/*Error near IL_0018: Stack underflow*/ > (int)checked((sbyte)/*Error near IL_0016: Stack underflow*/))
									{
										/*Error: Invalid branch target*/;
									}
									if (/*Error near IL_001d: Stack underflow*/ >= /*Error near IL_001d: Stack underflow*/)
									{
										/*Error: Invalid branch target*/;
									}
									switch ((int)/*Error near IL_0025: Stack underflow*/)
									{
									default:
										/*Error: End of method reached without returning.*/;
									}
								});
							};
							MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(195001), HOMJKCMHFCE.OEFJKLGKDEC(195002), MessageBox.MNHIMMPCGOE.eNone, messageBoxAction, messageBoxAction, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
						}
						else
						{
							if (CS_0024_003C_003E8__locals40.stageData.NLCEOGLCJCH == 50)
							{
								uint key = CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1._003C_003E4__this.FLHHMBCCNEJ?.BPGBGHNBPBI?.Unite?.PHFCPKNENHD ?? 0;
								if (Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN == null || !Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.ContainsKey(key))
								{
									MessageBoxAction messageBoxAction2 = (object o) =>
									{
										CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.callback?.Invoke();
									};
									MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(393019), HOMJKCMHFCE.OEFJKLGKDEC(393023), MessageBox.MNHIMMPCGOE.eNone, messageBoxAction2, messageBoxAction2, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
									return;
								}
							}
							OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(CS_0024_003C_003E8__locals40.stageData) { ["StageData"] = CS_0024_003C_003E8__locals40.stageData };
							if (CS_0024_003C_003E8__locals40.stageData.ALJGEACFGAG == 1)
							{
								oEOEHHODOMN.HPBNKJPDKIC("BattleReconnect", (object)true);
							}
							StageOther stageOther = CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1._003C_003E4__this.FLHHMBCCNEJ?.BPGBGHNBPBI;
							object obj = CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1._003C_003E4__this.FHOHODMBOJI(CS_0024_003C_003E8__locals40.stageData.IHCHOJFOAAJ, stageOther);
							if (obj != null)
							{
								oEOEHHODOMN.HPBNKJPDKIC("SceneParams", obj);
							}
							CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1._003C_003E4__this.GCNJLPMIPAI(oEOEHHODOMN, stageOther);
							if (stageOther != null && stageOther.OtherCase == StageOther.OtherOneofCase.Rouge)
							{
								JGLLMKIEDFI rouge = stageOther.Rouge;
								if (rouge != null && rouge.PFINJNBFBFG != 0)
								{
									IHNMOEOLPGL.HECCFFFHAPH(stageOther.Rouge.PFINJNBFBFG);
								}
							}
							OJKLJBHFLLF iMBDBDFDNLH = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(CS_0024_003C_003E8__locals40.stageData.IHCHOJFOAAJ);
							oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)iMBDBDFDNLH);
							oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)stageOther);
							Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
						}
					};
					if (LMHPDDMLPBM)
					{
						action();
					}
					else
					{
						EPGJNIMHLPE(CS_0024_003C_003E8__locals40.stageData, 0u, action, CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.callback, JEBLCNHOKLF);
					}
					AJNIKHOFMBG = JKOOCLMHKOP.StatusNormal;
					return true;
				}
			}
			AJNIKHOFMBG = JKOOCLMHKOP.StatusNormal;
			MMNHJKIJEJH dKMPBDOFJNA2 = new MMNHJKIJEJH();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA2, (int ret) =>
			{
				//IL_0016: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					_ = (nuint)checked((nint)/*Error near IL_0003: Stack underflow*/);
					/*Error near IL_0004: Unknown opcode: 0xC5*/;
				}
				if ((int)/*Error near IL_0018: Stack underflow*/ > (int)checked((sbyte)/*Error near IL_0016: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001d: Stack underflow*/ >= /*Error near IL_001d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				switch ((int)/*Error near IL_0025: Stack underflow*/)
				{
				default:
					/*Error: End of method reached without returning.*/;
				}
			});
			return false;
		}
		if (IAAJJJKNHCJ)
		{
			foreach (KeyValuePair<uint, int> item in EMMOEJOIJDD)
			{
				foreach (POAGNKEACJG value in Enum.GetValues(typeof(POAGNKEACJG)))
				{
					if (value != POAGNKEACJG.EMBATTLE_BEFORE && value != POAGNKEACJG.EMBATTLE_AFTER)
					{
						continue;
					}
					LLPHMABKIKL dataById = LKPKEOCIFAI.JPFGLMGLLJH.GetDataById(item.Key);
					if (dataById == null || item.Value >= dataById.DJAJFGJAAFC.Split(FOLNGIKNDAM.DLOCGCPIOLD).Length - 1)
					{
						continue;
					}
					BAAIAEKAPLD bAAIAEKAPLD = new BAAIAEKAPLD();
					uint num = item.Key / 100;
					bAAIAEKAPLD.story = null;
					foreach (HFHNELNBBGO item2 in LKPKEOCIFAI.DHOMDOHFFCD.GetList())
					{
						foreach (uint item3 in item2.BJHIGAPDGBP)
						{
							CNIHEGJDDHA dataById2 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(item3);
							if (dataById2.AKLDKDNDKIP == num)
							{
								bAAIAEKAPLD.story = dataById2;
							}
						}
					}
					if (bAAIAEKAPLD.story != null)
					{
						MMEDDFPIELC CS_0024_003C_003E8__locals38 = new MMEDDFPIELC();
						CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals2 = bAAIAEKAPLD;
						CS_0024_003C_003E8__locals38.stageData = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals2.story.AKLDKDNDKIP);
						CS_0024_003C_003E8__locals38.stageRecord = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals2.story.AKLDKDNDKIP);
						EPGJNIMHLPE(CS_0024_003C_003E8__locals38.stageData, item.Key, () =>
						{
							Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(CS_0024_003C_003E8__locals38.stageData, CS_0024_003C_003E8__locals38.stageRecord, CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals2.story.IHCHOJFOAAJ);
						}, CS_0024_003C_003E8__locals23.callback);
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool PPBJMIGBHAO(uint JBNLGMDCFFI, POAGNKEACJG DCNCKLOKFJM)
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			return false;
		}
		int num = LKPKEOCIFAI.NFHGNKKDPII.LKMHABAAAAG;
		if (JBNLGMDCFFI == num && DCNCKLOKFJM == POAGNKEACJG.EMBATTLE_BEFORE)
		{
			return !CMPGHPJCHDL(EGEKMMDHLGO.PFJKCMHFELJ(JBNLGMDCFFI, DCNCKLOKFJM));
		}
		if (HGDHIAKODJA != 0)
		{
			return !CMPGHPJCHDL(EGEKMMDHLGO.PFJKCMHFELJ(JBNLGMDCFFI, DCNCKLOKFJM));
		}
		return true;
	}

	private int DPNNGKCCOLO(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(ACCGGGPIHAM);
		MLKDHFOFLBM dataById2 = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(FMDHHEJLPML);
		if (dataById.CKGCAOMHEGM != dataById2.CKGCAOMHEGM)
		{
			return (int)(dataById.CKGCAOMHEGM - dataById2.CKGCAOMHEGM);
		}
		return (int)(dataById.IHCHOJFOAAJ - dataById2.IHCHOJFOAAJ);
	}

	public uint BAMCABALKDF(uint HKNELNHFMEM)
	{
		MapField<uint, uint> mapField = MJCCABIHPKF.LOIGLOAPNDN;
		if (mapField == null)
		{
			return 0u;
		}
		if (!mapField.ContainsKey(HKNELNHFMEM))
		{
			return 0u;
		}
		return mapField[HKNELNHFMEM];
	}

	public void FONHMGIIMGH(uint NICODGJNKBK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HKKPGGAFDFK hKKPGGAFDFK = new HKKPGGAFDFK();
		hKKPGGAFDFK.GDCAAELMKBE = NICODGJNKBK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hKKPGGAFDFK, JJKNCOLEFOO);
	}

	public void SetLoginInfo(string _id, string password)
	{
		CAONMCNCBME = _id;
		if (!string.IsNullOrEmpty(password))
		{
			ENJPHACGPED = password;
		}
	}

	public void LFCDCCDIMCJ(uint IHCHOJFOAAJ)
	{
		uint num = IHCHOJFOAAJ / 32;
		uint num2 = IHCHOJFOAAJ % 32;
		for (int i = MJCCABIHPKF.DDJBFCINEPG.Count; i <= num; i++)
		{
			MJCCABIHPKF.DDJBFCINEPG.Add(0u);
		}
		MJCCABIHPKF.DDJBFCINEPG[(int)num] |= (uint)(1 << (int)num2);
		CFOFOOGPNDD();
		Singleton<MessageSystemEx>.Instance.SendMessage(9012u, null, null);
	}

	public uint JCLDHKLLOGP(uint MGGLMBMIOLE)
	{
		if (MGGLMBMIOLE > 120)
		{
			MGGLMBMIOLE = 120u;
		}
		uint num = 0u;
		for (int i = 1; i <= MGGLMBMIOLE; i++)
		{
			OMFMIFFICBG dataById = LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(i);
			num += dataById.GOLBJICPKEE;
		}
		return num;
	}

	public bool MOLJJPNBNEJ(uint EKJGADMFLCP)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE($"FestivalCare{EKJGADMFLCP}", 0) == 0;
	}

	public void EAJAJALHBLG(uint HKNELNHFMEM, uint NOENNADMEGA)
	{
		MJCCABIHPKF.LOIGLOAPNDN[HKNELNHFMEM] = NOENNADMEGA;
		CFOFOOGPNDD();
	}

	public bool MMJMODIEKLM(uint IHCHOJFOAAJ)
	{
		if (LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(IHCHOJFOAAJ).AOJLKMGGJCD == 0)
		{
			return false;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE("IsNewLoadingPicture{0}", 0, IHCHOJFOAAJ) > 0;
	}

	public void GFGEMIHDGJI(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EDKECFPEIAC dKMPBDOFJNA = new EDKECFPEIAC();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void CAHJGFAJPKN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LGKODDCCNKH(GAOFFMFLDNB.BuySkin);
	}

	private void JELBJONPGEB()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GKNNEFKLFNH>(AFKDMDMGOAJ.MsgScLogin, HAIHLPPEBFI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AGCFBNJBJOG>(AFKDMDMGOAJ.MsgScUserCreated, HIKDCKDJDGN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MBKJOEPFGBC>(AFKDMDMGOAJ.MsgScDevIsLogin, NKLHNDABGHH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KICHDPECHBD>(AFKDMDMGOAJ.MsgScMonthCardsUpdate, HBFDIKLKKKK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CIKCGFIOBGE>(AFKDMDMGOAJ.MsgScCdkRedeem, CBPOEJAKKBE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AKHBJNBNMLH>(AFKDMDMGOAJ.MsgScHeroModeMark, PIFLMHLFJPG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IGJKFOCAPFF>(AFKDMDMGOAJ.MsgScHotfixNotice, IDNNEMDMNOB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GAOCOLLGCLH>(AFKDMDMGOAJ.MsgScGetGmConfig, MGDCKCCAOBF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BOPMPCLLBKL>(AFKDMDMGOAJ.MsgScRefreshGmConfig, MNDDDIGGOGG);
		LPODCIIGHID.GGBAEPMBPOH<CEKIDEMFAKK>(AFKDMDMGOAJ.MsgScNewGun, NGGFKJLKOIO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110048u, HHKOFEJKHGG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, FGIGFEIJEMG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1383u, CAHJGFAJPKN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CADDBJOHIDE>(AFKDMDMGOAJ.MsgScRatingPopup, IBIPJOBLJEE);
	}

	private void DNMBGNEOJPI()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GKNNEFKLFNH>(AFKDMDMGOAJ.MsgScLogin, HAIHLPPEBFI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AGCFBNJBJOG>(AFKDMDMGOAJ.MsgScUserCreated, HIKDCKDJDGN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OHIHJGGGNAH>(AFKDMDMGOAJ.MsgScLevelUp, MAAAENCAOPC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PKMKLOLDCKN>(AFKDMDMGOAJ.MsgScSystemUnlocks, DCDGILAPKND);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NOPMEABECMI>(AFKDMDMGOAJ.MsgScSystemUnlock, DKMBGFEDNIM);
		LPODCIIGHID.LAJFHCIHOJL<GFCIPKGKJGL>(AFKDMDMGOAJ.MsgScStageInto, OLBGLAABAHH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MNNFDGGBGKN>(AFKDMDMGOAJ.MsgScClientDataGet, MIPPGGPNJKH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MBKJOEPFGBC>(AFKDMDMGOAJ.MsgScDevIsLogin, NKLHNDABGHH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BDOFBOBIKAP>(AFKDMDMGOAJ.MsgScRecord, GLFEHMDEJNG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GLLPLFFAFOA>(AFKDMDMGOAJ.MsgScRecordFlagUpdate, NPAJHNAONAI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KDOKEBAEGNG>(AFKDMDMGOAJ.MsgScUpdateSettingGacheAutoShare, ALJKDEDIJAL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<POKEJNIMABP>(AFKDMDMGOAJ.MsgScUpdateSettingEndlessTowerShare, OPPEPCLHHFI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KHCAKNMEDLL>(AFKDMDMGOAJ.MsgScReLogin, HEOKOAIPMLB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JHJNJJHEGCO>(AFKDMDMGOAJ.MsgScSystemUnlockRead, DGANHLJCAFA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BMDAKGOBGCJ>(AFKDMDMGOAJ.MsgScModCurrentStage, BFCEFJAHHDH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LPDNEMJCNIH>(AFKDMDMGOAJ.MsgScModName, CGKGEMKDNBB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LIFEPIAIJHA>(AFKDMDMGOAJ.MsgScModSex, MLJNDGFHLFF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HJALKFLPNKP>(AFKDMDMGOAJ.MsgScModPlayerMotto, JPOLOIDBPLF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HDNIBPEPGCH>(AFKDMDMGOAJ.MsgScModPortrait, PMEKFBGGPNG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GCBBFKJMOBD>(AFKDMDMGOAJ.MsgScModPortraitFrame, JLJHKDHDIFP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AHKANMMLGAK>(AFKDMDMGOAJ.MsgScModTitle, JLJKGGEKACB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IKNFBIFMLFJ>(AFKDMDMGOAJ.MsgScModMetal, BDAIEJCGDON);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KICHDPECHBD>(AFKDMDMGOAJ.MsgScMonthCardsUpdate, HBFDIKLKKKK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ODPLIEEDAIO>(AFKDMDMGOAJ.MsgScModBirthday, NIEGKBECGCP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KLIDCMEMJMH>(AFKDMDMGOAJ.MsgScModBirthdayHide, DEPNDAJJGDG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BMDAKGOBGCJ>(AFKDMDMGOAJ.MsgScModCurrentStage, BFCEFJAHHDH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HDFEGJBHOBN>(AFKDMDMGOAJ.MsgScLogout, GCGAGCCGKPC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MMODCILHAIP>(AFKDMDMGOAJ.MsgScGetCurrStage, AOIIDJOFBED);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CIKCGFIOBGE>(AFKDMDMGOAJ.MsgScCdkRedeem, CBPOEJAKKBE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GEBNBNLAFKL>(AFKDMDMGOAJ.MsgScSystemTimeUpdate, GALEIBKDPPL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AKHBJNBNMLH>(AFKDMDMGOAJ.MsgScHeroModeMark, PIFLMHLFJPG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IGJKFOCAPFF>(AFKDMDMGOAJ.MsgScHotfixNotice, IDNNEMDMNOB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GAOCOLLGCLH>(AFKDMDMGOAJ.MsgScGetGmConfig, MGDCKCCAOBF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BOPMPCLLBKL>(AFKDMDMGOAJ.MsgScRefreshGmConfig, MNDDDIGGOGG);
		LPODCIIGHID.LAJFHCIHOJL<CEKIDEMFAKK>(AFKDMDMGOAJ.MsgScNewGun, NGGFKJLKOIO);
		Singleton<MessageSystemEx>.Instance.AddListener(110048u, HHKOFEJKHGG);
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, FGIGFEIJEMG);
		Singleton<MessageSystemEx>.Instance.AddListener(1383u, CAHJGFAJPKN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CADDBJOHIDE>(AFKDMDMGOAJ.MsgScRatingPopup, IBIPJOBLJEE);
	}

	public void JIPNEDKCECP(bool DHIFDOKPELI)
	{
		if (MJCCABIHPKF.DDJBFCINEPG.Count <= 0)
		{
			MJCCABIHPKF.DDJBFCINEPG.Add(0u);
		}
		if (DHIFDOKPELI)
		{
			MJCCABIHPKF.DDJBFCINEPG[0] &= 4294967294u;
		}
		else
		{
			MJCCABIHPKF.DDJBFCINEPG[0] |= 1u;
		}
		CFOFOOGPNDD();
		Singleton<MessageSystemEx>.Instance.SendMessage(9012u, null, null);
	}

	public void MNDDDIGGOGG(BOPMPCLLBKL IHIJNGMLPPK)
	{
		OPEOMOHNECI(IHIJNGMLPPK.AKFBPHIKGDJ);
	}

	private void NGGFKJLKOIO(CEKIDEMFAKK FJIJPJEHALB)
	{
		if (FJIJPJEHALB.AFALBEJNOGK.BJHIGAPDGBP == 1035)
		{
			MJCCABIHPKF.OECEKAMCCPL = true;
			CFOFOOGPNDD();
		}
	}

	public bool IHIIGOEECNN()
	{
		if (Singlet<PlatformLoginManager>.Instance.AccountAgent == null)
		{
			return false;
		}
		return Singlet<PlatformLoginManager>.Instance.AccountAgent is SteamPCAccountAgent;
	}

	public List<uint> CJLFOJFEGOL()
	{
		FKMEEHHAPKD.Clear();
		if (MJCCABIHPKF == null)
		{
			return FKMEEHHAPKD;
		}
		foreach (uint item in LKPKEOCIFAI.JBDODGGDMAE.GetDataById(1L).BJHIGAPDGBP)
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.LoadingPic) && CFDEADGEOLG(item) && JKCKOJMEAHE(item))
			{
				FKMEEHHAPKD.Add(item);
			}
		}
		return FKMEEHHAPKD;
	}

	public uint IBNKKCGBOPB()
	{
		return roleInfoData.IBNKKCGBOPB;
	}

	private void OLBGLAABAHH(GFCIPKGKJGL CBJNHMPKKCN)
	{
		FLHHMBCCNEJ = CBJNHMPKKCN;
	}

	public RolePublicCmdData EPNDKOLOEAJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public void DNJOCOMFLKN(bool BLHNJHGKCPH, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JCHDGBCEBPI jCHDGBCEBPI = new JCHDGBCEBPI();
		jCHDGBCEBPI.BNMIMODLHDJ = BLHNJHGKCPH;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jCHDGBCEBPI, JJKNCOLEFOO);
	}

	public float DPAOBPBONMP()
	{
		if (roleInfoData != null)
		{
			if (roleInfoData.CBLHHMLLKCE >= LKPKEOCIFAI.NFHGNKKDPII.BAOEPAKCDLP)
			{
				return 0f;
			}
			OMFMIFFICBG dataById = LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(roleInfoData.CBLHHMLLKCE + 1);
			if (dataById != null)
			{
				return (float)roleInfoData.LDGIGHCJCIM / (float)dataById.GOLBJICPKEE;
			}
		}
		return 0f;
	}

	private void NNCBMODHFBP()
	{
		if (!Singleton<BLFOMBOIOLM>.Instance.FFEEMHFKNOI())
		{
			return;
		}
		foreach (uint item in FGPAALCAOAD)
		{
			if (JGIKKHLHNMC.ContainsKey(item))
			{
				JGIKKHLHNMC.set_Item(item, true);
			}
			else
			{
				JGIKKHLHNMC.Add(item, value: true);
			}
		}
		FGPAALCAOAD.Clear();
	}

	public void PABNHBPPHCJ()
	{
		if (ELCLECKEIGP.PCLGMFHGCAL() && OIIGOCNEPFB(PIMBOIHDNAI.Lobby) && MJCCABIHPKF != null)
		{
			CAEDICDJKKI();
			MJCCABIHPKF.NKJOBOENLPI["LobbyRoom"] = (uint)LKPKEOCIFAI.JIBMJKOPLEJ.Count;
			MJCCABIHPKF.NKJOBOENLPI["LobbyInterType"] = (uint)LKPKEOCIFAI.CCIAMLCDBAA.Count;
			MJCCABIHPKF.NKJOBOENLPI["LobbyOutfit"] = (uint)LKPKEOCIFAI.HENHKMNDKJH.Count;
			MJCCABIHPKF.NKJOBOENLPI["HandmadeConfig"] = (uint)LKPKEOCIFAI.DAKKICCAGPI.Count;
			MJCCABIHPKF.NKJOBOENLPI["LobbyHandmade"] = (uint)LKPKEOCIFAI.DAMPFBEGHME.Count;
			MJCCABIHPKF.NKJOBOENLPI["LobbyAsmrGun"] = (uint)LKPKEOCIFAI.MLFLPKAFHGM.Count;
			MJCCABIHPKF.NKJOBOENLPI["LobbyPart"] = (uint)LKPKEOCIFAI.HBCIGLLEPJB.Count;
			MJCCABIHPKF.NKJOBOENLPI["LobbyCookBuff"] = (uint)LKPKEOCIFAI.MHFBFDBOKCF.Count;
			MJCCABIHPKF.NKJOBOENLPI["LobbyCafeBuff"] = (uint)LKPKEOCIFAI.HCDIEIJNCHP.Count;
			MJCCABIHPKF.NKJOBOENLPI["LobbyMinigameGameType"] = (uint)Enum.GetValues(typeof(KMAGFDJFJOP)).Length;
			MJCCABIHPKF.NKJOBOENLPI["LobbyAsmrScene"] = (uint)LKPKEOCIFAI.HFHLFPFBNEK.Count;
			MJCCABIHPKF.NKJOBOENLPI["LobbyDualInter"] = (uint)LKPKEOCIFAI.HNDHGACNFMG.Count;
			CFOFOOGPNDD();
		}
	}

	private uint KPAEEGOFIFN(uint BHOGADKFOCF)
	{
		return LKPKEOCIFAI.JPFGLMGLLJH.GetDataById(BHOGADKFOCF, ignoreEmpty: true)?.DFBAFHBCNMN ?? 0;
	}

	public bool HNLNBLPJINH()
	{
		if (FGPAALCAOAD == null)
		{
			return true;
		}
		int num = FGPAALCAOAD.Count;
		foreach (uint item in FGPAALCAOAD)
		{
			if (!BCHLNILEBOO(item))
			{
				num--;
			}
		}
		return num <= 0;
	}

	[CompilerGenerated]
	private void ECBADIJANKA(object ILNNHDBMNMF)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)(nuint)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public bool CEJCFMIDNMF(uint BIHGBDDFFIH)
	{
		return !LKPKEOCIFAI.KLJENOKHPAH.GetDataById(BIHGBDDFFIH).NJDIDGHHPBM;
	}

	public uint DDJPHFIBOCN()
	{
		return roleInfoData?.LDGIGHCJCIM ?? 0;
	}

	public bool LBOPNICDPMG()
	{
		return MJCCABIHPKF.ANFLLBBMCIC;
	}

	private void HGCNLGPILLI()
	{
		if (ODILDCBCICJ != null)
		{
			AGBGNEMJLMK = !PlayerPrefs.HasKey("localUID");
			if (AGBGNEMJLMK)
			{
				PlayerPrefs.SetString("localUID", ODILDCBCICJ.ELNACDAMPEL.EEKPIJAHOFK.ToString());
				PlayerPrefs.Save();
			}
			PlayerPrefs.Save();
			NMIJCPDMCBM = ODILDCBCICJ.ELNACDAMPEL.EEKPIJAHOFK;
			roleInfoData = new RolePublicCmdData(ODILDCBCICJ.ELNACDAMPEL, 0L);
			KNPHHFFGIBK = roleInfoData.LDGIGHCJCIM;
			JCBDECGKGCP = roleInfoData.CBLHHMLLKCE;
			ODADLPGOOCD.Clear();
			ODADLPGOOCD.Add(roleInfoData.CBLHHMLLKCE);
			JNICOIFCCJK = BNGMAKOMKFF.NJCMLCPDGMK(101u);
			JGAFJFMKEPL = ODILDCBCICJ.HJLBDFBMDAO.ToArray();
			ALOIONOJCIM = (int)roleInfoData.FNECFFMCLPM;
			PGCDLFJOLEL.JOGAPCJPGCF();
			GameSettingConfig.SetString("PrevLoginUid", ODILDCBCICJ.ELNACDAMPEL.EEKPIJAHOFK.ToString());
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
			if (KBEBLHEANKM.BMFEIGNDHHH())
			{
				GameSettingConfig.SetString("SDKLogin", "True");
			}
			LKMHFBOOMFM();
		}
	}

	public void SendDevIsLogin()
	{
		GFEEMLPBKOD = true;
		if (!string.IsNullOrEmpty(CAONMCNCBME))
		{
			if (ulong.TryParse(CAONMCNCBME, out var result))
			{
				ODNILEJLGMI oDNILEJLGMI = new ODNILEJLGMI();
				oDNILEJLGMI.EEKPIJAHOFK = result;
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oDNILEJLGMI);
			}
			else
			{
				GFEEMLPBKOD = false;
				MessageBox.BOMHDLMBMBC("账号只能是数字，谢谢！", null);
			}
		}
	}

	private void OLHJJEJJGNP(AAFJFPCGFGF FJIJPJEHALB)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0xCC*/;
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EFNDLLGAHCI((int code) =>
		{
			if (code == -1000001)
			{
				Singleton<AGGGDPHMFMI>.Instance.KIKMDEMJPLI(HDHHDNACNBA: true, GIKPFGHJPDO: false);
				Singleton<FKFBKLPKHDB>.Instance.LAENPEDPEMM();
			}
		});
		Singleton<OILGONAIODM>.Instance.BGGEILMNFNL();
		Singleton<NHMFHBPOCJF>.Instance.FLHIGMLLANG();
		Singleton<IPOOJMGOLIE>.Instance.DOOOMLHMEEG();
		Singleton<IPOOJMGOLIE>.Instance.GJODNKEHNDI();
		Singleton<OMLINPOIFFF>.Instance.OCNAKPBPGKK();
		Singleton<KOBBPNOHLFJ>.Instance.JIMJAFIEBDG();
		Singleton<JIOGEJPBIEP>.Instance.HMCHLCOPJCB();
	}

	public void PNIIGKDJKCO()
	{
		FKKDKOEFAIN();
		Singlet<PlatformLoginManager>.Instance.LogOut();
	}

	private void NKLHNDABGHH(MBKJOEPFGBC FJIJPJEHALB)
	{
		if (Input.GetKey(KeyCode.LeftControl))
		{
			Singleton<AccountNetCmdHandler>.Instance.LJPCEGEOHCB(GameRoot.Instance.FullCharacterTest);
		}
		else if (FJIJPJEHALB.DHCBJLGCBBP)
		{
			GFEEMLPBKOD = false;
			PDOCNHDPILG.DLPJCGHFIBL(EJGPMHJFEHI());
		}
		else
		{
			Singleton<AccountNetCmdHandler>.Instance.LJPCEGEOHCB(GameRoot.Instance.FullCharacterTest);
		}
	}

	public void EFNDLLGAHCI(uint ACLCIKLAFPD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CNHILCELPCD cNHILCELPCD = new CNHILCELPCD();
		cNHILCELPCD.MIGCHIKPBIL = ACLCIKLAFPD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cNHILCELPCD, JJKNCOLEFOO);
	}

	public string GKADDKCAKHN(object BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI == null)
		{
			Debug.LogError("Account Prefs param Can Not Is NUll");
			return string.Empty;
		}
		return $"{EEKPIJAHOFK}_playerdata_{BLBAOLKJKLI}";
	}

	public void CFHKCAAIPCA(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			return;
		}
		List<uint> list = Singleton<APJIDFBGOHG>.Instance.KBCFFJFFLJK(13);
		RepeatedField<int> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.LKDIFPAKHEG;
		HNOIJIAPLAD hNOIJIAPLAD = null;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = (uint)repeatedField[i];
			if (!list.Contains(num))
			{
				hNOIJIAPLAD = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
				if (hNOIJIAPLAD == null)
				{
					LoggerHelper.Error("配置表中不存在对应的 stageId：" + num);
				}
				break;
			}
		}
		if (hNOIJIAPLAD != null)
		{
			Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(hNOIJIAPLAD);
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.HallScene);
		}
	}

	private void JPOLOIDBPLF(HJALKFLPNKP FJIJPJEHALB)
	{
		roleInfoData.PDHMHNHKIIP = FJIJPJEHALB.PDHMHNHKIIP;
	}

	public bool AAKHFCJBCFP(KOPMICJCOBG PAPJDGEPNMB)
	{
		return KEGAAKOPOAF.ContainsKey((uint)PAPJDGEPNMB);
	}

	public void AACCNKHKJNC(uint OMDCINJJPHK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PLNKDPMAKGO pLNKDPMAKGO = new PLNKDPMAKGO();
		pLNKDPMAKGO.KAPPEHLAOFG = OMDCINJJPHK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pLNKDPMAKGO, JJKNCOLEFOO);
	}

	private void NIEGKBECGCP(ODPLIEEDAIO FJIJPJEHALB)
	{
		roleInfoData.IBNKKCGBOPB = FJIJPJEHALB.GIEEFIHLPFK;
		Singleton<MessageSystemEx>.Instance.SendMessage(2020u, null);
	}

	public void MBEJMLEEJLB(uint BIHGBDDFFIH)
	{
		MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(BIHGBDDFFIH);
		if (dataById != null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById));
		}
	}

	public uint CGDOOKIHHFP()
	{
		return Singleton<ANLAMDLLMCM>.Instance.KHHHDNEHNGH(1L, 0u, FKGIIAFJCAB: true)?.IHCHOJFOAAJ ?? 0;
	}

	public bool AAKHFCJBCFP(KOPMICJCOBG PAPJDGEPNMB, uint IHCHOJFOAAJ)
	{
		if (KEGAAKOPOAF.TryGetValue((uint)PAPJDGEPNMB, out var value))
		{
			return value.Contains(IHCHOJFOAAJ);
		}
		return false;
	}

	public uint LPJBPGMHPIG()
	{
		return ABLGBKCNDAO;
	}

	private int OPANKCLPMJK(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!BBMIIFMIFIC())
		{
			return 0;
		}
		return 1;
	}

	public string GetName()
	{
		return roleInfoData?.MOLMKCBPIAH;
	}

	private void OPEOMOHNECI(KAHKLEMAHMF OHOBGIGFMNL)
	{
		switch (OHOBGIGFMNL.EEIHHPDOLBF)
		{
		case OLBKJHFJCKP.CustomText:
		{
			HashSet<DPEHEKJACDO> hashSet = new HashSet<DPEHEKJACDO>();
			if (OHOBGIGFMNL.IFJKLPKEAHI?.HBIIGNEPLPK != null)
			{
				foreach (DPEHEKJACDO item in OHOBGIGFMNL.IFJKLPKEAHI.HBIIGNEPLPK)
				{
					hashSet.Add(item);
				}
			}
			FKHPJNJKGBH.set_Item(OLBKJHFJCKP.CustomText, (object)hashSet);
			break;
		}
		case OLBKJHFJCKP.CloseFunctions:
			foreach (KeyValuePair<uint, List<uint>> item2 in KEGAAKOPOAF)
			{
				item2.Value.Clear();
			}
			{
				foreach (KeyValuePair<uint, NKLEGIEMJLB> item3 in OHOBGIGFMNL.CKDEHKLDBMI.CKDEHKLDBMI)
				{
					if (KEGAAKOPOAF.TryGetValue(item3.Key, out var value))
					{
						value.AddRange(item3.Value.AILLJFKNAEJ);
					}
					else
					{
						value = new List<uint>(item3.Value.AILLJFKNAEJ);
						KEGAAKOPOAF.Add(item3.Key, value);
					}
					if (item3.Key == 9)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(3000603u);
					}
				}
				break;
			}
		}
	}

	private void BDAIEJCGDON(IKNFBIFMLFJ FJIJPJEHALB)
	{
		roleInfoData.CKENMDODMMH = FJIJPJEHALB.FGLOACBGDLF;
		Singleton<MessageSystemEx>.Instance.SendMessage(2020u, null);
	}

	public void PHLGFIHMKEE(LGJFCFDAGDJ MJCCABIHPKF)
	{
		LBBACKBAOLM = MJCCABIHPKF.BHHMGFFCDHK;
		HGDHIAKODJA = (int)MJCCABIHPKF.AACLJELPIMH;
		DOIAAKIFOEE.JNAEIACLFFA(MJCCABIHPKF.DHONMIEKDLN);
	}

	public void EOIJJFDJMBA(int CEFNODENJHB)
	{
		ALOIONOJCIM = CEFNODENJHB;
	}

	private void PIFLMHLFJPG(AKHBJNBNMLH FJIJPJEHALB)
	{
		roleInfoData.OJMMBKNFBDC.KMBKBHEANKH = FJIJPJEHALB.IOAGMPDHOMG;
	}

	public int DDEGMMKPAKN(uint OAENJCJJELG)
	{
		if (MJCCABIHPKF == null)
		{
			return 0;
		}
		MJCCABIHPKF.LANELBJEDMP.TryGetValue(OAENJCJJELG, out var value);
		return value;
	}

	[CompilerGenerated]
	private void MECFILAOLFJ(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)(nuint)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void ADGHGLGNLED(KHCAKNMEDLL DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			roleInfoData = new RolePublicCmdData(DMLAAAJAFLL.ELNACDAMPEL, 0L);
			KNPHHFFGIBK = roleInfoData.LDGIGHCJCIM;
			JCBDECGKGCP = roleInfoData.CBLHHMLLKCE;
			ODADLPGOOCD.Clear();
			ODADLPGOOCD.Add(roleInfoData.CBLHHMLLKCE);
			ALOIONOJCIM = (int)roleInfoData.FNECFFMCLPM;
		}
	}

	public void BBNIKOAIGLB(string IHIJNGMLPPK, bool IKCAOPOHFLF = true)
	{
		string fGEANDDHBBM = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(64L).NHIJNFCHPLL);
		if (IKCAOPOHFLF)
		{
			MessageBox.FJCKNDEFDKB(fGEANDDHBBM, IHIJNGMLPPK, null, (object BPNAMLNEDMJ) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)(nuint)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}, (object BPNAMLNEDMJ) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)(nuint)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo, BOGGAFBDAMH: true);
			return;
		}
		MessageBox.FJCKNDEFDKB(fGEANDDHBBM, IHIJNGMLPPK, null, (object BPNAMLNEDMJ) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)(nuint)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}, ONFDAMPJGNA: true, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo, AMCPJADIKIH: true);
	}

	private void MAAAENCAOPC(OHIHJGGGNAH FJIJPJEHALB)
	{
		BCCAFFCADKM = true;
		if (roleInfoData != null)
		{
			BEGBNNFHKOA();
			JNICOIFCCJK = BNGMAKOMKFF.NJCMLCPDGMK(101u);
			if (roleInfoData.LDGIGHCJCIM != FJIJPJEHALB.LDGIGHCJCIM)
			{
				KNPHHFFGIBK = roleInfoData.LDGIGHCJCIM;
				AFIAENGJJKI = FJIJPJEHALB.LDGIGHCJCIM - roleInfoData.LDGIGHCJCIM;
				LoggerHelper.Info("[Tutorial] 玩家经验更新：从：" + roleInfoData.LDGIGHCJCIM + "到：" + FJIJPJEHALB.LDGIGHCJCIM + "    FrameCount:" + Time.frameCount);
				roleInfoData.LDGIGHCJCIM = FJIJPJEHALB.LDGIGHCJCIM;
			}
			if (roleInfoData.CBLHHMLLKCE != FJIJPJEHALB.CBLHHMLLKCE)
			{
				ODADLPGOOCD.Add(FJIJPJEHALB.CBLHHMLLKCE);
				JCBDECGKGCP = ODADLPGOOCD.get_Item(0);
				EIHKBNCHOHM = true;
				MAACONMLGJM = FJIJPJEHALB.CBLHHMLLKCE - ODADLPGOOCD.get_Item(0);
				LoggerHelper.Info("[Tutorial] 玩家等级更新：从：" + roleInfoData.CBLHHMLLKCE + "到：" + FJIJPJEHALB.CBLHHMLLKCE + "    FrameCount:" + Time.frameCount);
				roleInfoData.CBLHHMLLKCE = FJIJPJEHALB.CBLHHMLLKCE;
			}
			Singleton<KMGAMKPNMOB>.Instance.OCMLNBLEIBA.CNOJEBGJKCK();
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OnLevelUpLog, null, roleInfoData.CBLHHMLLKCE);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OverSeaLevelUp, null, roleInfoData.CBLHHMLLKCE);
		}
		else
		{
			LoggerHelper.Error("玩家信息不存在！");
		}
	}

	private bool DMPFABIACCG(ulong FJLPDJOIEAI)
	{
		ulong uLong = GameSettingConfig.GetULong("UID", 0uL);
		if (uLong == 0L)
		{
			GameSettingConfig.SetULong("UID", FJLPDJOIEAI);
			GameSettingConfig.SetString("SortType", "3,1");
			return true;
		}
		if (uLong == FJLPDJOIEAI)
		{
			return false;
		}
		GameSettingConfig.SetULong("UID", FJLPDJOIEAI);
		GameSettingConfig.SetString("SortType", "3,1");
		return true;
	}
}
