using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JLDADOPBPLH : IMessage<JLDADOPBPLH>, IMessage, IEquatable<JLDADOPBPLH>, IDeepCloneable<JLDADOPBPLH>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class NHDDLPFOEMK
	{
		public enum AIMEIDDBFEC
		{
			[OriginalName("Skill")]
			Skill,
			[OriginalName("MapSkill")]
			MapSkill,
			[OriginalName("Event")]
			Event,
			[OriginalName("Buff")]
			Buff,
			[OriginalName("Move")]
			Move,
			[OriginalName("StartRound")]
			StartRound,
			[OriginalName("SlgSettle")]
			SlgSettle,
			[OriginalName("GM")]
			Gm
		}

		public enum IILNCPKCDMB
		{
			[OriginalName("Order")]
			Order,
			[OriginalName("MonitorAtk")]
			MonitorAtk,
			[OriginalName("GridFunc")]
			GridFunc
		}

		public sealed class GILHBMOLCFH : IMessage<GILHBMOLCFH>, IMessage, IEquatable<GILHBMOLCFH>, IDeepCloneable<GILHBMOLCFH>, IBufferMessage
		{
			private static readonly MessageParser<GILHBMOLCFH> MMNJJHHIGGP = new MessageParser<GILHBMOLCFH>(() => new GILHBMOLCFH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NHBAGJPNKGC = 1;

			private AIMEIDDBFEC CBPIAKECMDB;

			public const int DDHAGAJKEMK = 2;

			private uint EEHKGPCDJJP;

			public const int NEMKHBIFJHI = 3;

			private ulong NJODIJFONLN;

			public const int BOEFLEFJBNO = 4;

			private bool FOAFKFMIAOE;

			public const int LOIGHAHBPJG = 5;

			private uint NPKEBGHPIPD;

			public const int HOACFIIJANL = 6;

			private IILNCPKCDMB IFDIDKAAOJG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<GILHBMOLCFH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JLDADOPBPLH.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AIMEIDDBFEC PGLFKGMIOIB
			{
				get
				{
					return CBPIAKECMDB;
				}
				set
				{
					CBPIAKECMDB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NKADKGAMLLJ
			{
				get
				{
					return EEHKGPCDJJP;
				}
				set
				{
					EEHKGPCDJJP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ulong LAOAOPACOIP
			{
				get
				{
					return NJODIJFONLN;
				}
				set
				{
					NJODIJFONLN = value;
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool MGIOCEAKMHB
			{
				get
				{
					return FOAFKFMIAOE;
				}
				set
				{
					FOAFKFMIAOE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BDOGLAMLBCD
			{
				get
				{
					return NPKEBGHPIPD;
				}
				set
				{
					NPKEBGHPIPD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IILNCPKCDMB MAAHNFPPCKM
			{
				get
				{
					return IFDIDKAAOJG;
				}
				set
				{
					IFDIDKAAOJG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(GILHBMOLCFH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.PGLFKGMIOIB != AIMEIDDBFEC.Skill)
					{
						PGLFKGMIOIB = FAGMGGJEEDO.PGLFKGMIOIB;
					}
					if (FAGMGGJEEDO.NKADKGAMLLJ != 0)
					{
						NKADKGAMLLJ = FAGMGGJEEDO.NKADKGAMLLJ;
					}
					if (FAGMGGJEEDO.LAOAOPACOIP != 0L)
					{
						LAOAOPACOIP = FAGMGGJEEDO.LAOAOPACOIP;
					}
					if (FAGMGGJEEDO.MGIOCEAKMHB)
					{
						MGIOCEAKMHB = FAGMGGJEEDO.MGIOCEAKMHB;
					}
					if (FAGMGGJEEDO.BDOGLAMLBCD != 0)
					{
						BDOGLAMLBCD = FAGMGGJEEDO.BDOGLAMLBCD;
					}
					if (FAGMGGJEEDO.MAAHNFPPCKM != IILNCPKCDMB.Order)
					{
						MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GILHBMOLCFH Clone()
			{
				return new GILHBMOLCFH(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						PGLFKGMIOIB = (AIMEIDDBFEC)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						NKADKGAMLLJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						LAOAOPACOIP = NJLELAOLJLP.ReadUInt64();
						break;
					case 32u:
						MGIOCEAKMHB = NJLELAOLJLP.ReadBool();
						break;
					case 40u:
						BDOGLAMLBCD = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						MAAHNFPPCKM = (IILNCPKCDMB)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (PGLFKGMIOIB != AIMEIDDBFEC.Skill)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)PGLFKGMIOIB);
				}
				if (NKADKGAMLLJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(NKADKGAMLLJ);
				}
				if (LAOAOPACOIP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt64(LAOAOPACOIP);
				}
				if (MGIOCEAKMHB)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteBool(MGIOCEAKMHB);
				}
				if (BDOGLAMLBCD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(BDOGLAMLBCD);
				}
				if (MAAHNFPPCKM != IILNCPKCDMB.Order)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (PGLFKGMIOIB != AIMEIDDBFEC.Skill)
				{
					num ^= PGLFKGMIOIB.GetHashCode();
				}
				if (NKADKGAMLLJ != 0)
				{
					num ^= NKADKGAMLLJ.GetHashCode();
				}
				if (LAOAOPACOIP != 0L)
				{
					num ^= LAOAOPACOIP.GetHashCode();
				}
				if (MGIOCEAKMHB)
				{
					num ^= MGIOCEAKMHB.GetHashCode();
				}
				if (BDOGLAMLBCD != 0)
				{
					num ^= BDOGLAMLBCD.GetHashCode();
				}
				if (MAAHNFPPCKM != IILNCPKCDMB.Order)
				{
					num ^= MAAHNFPPCKM.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GILHBMOLCFH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (PGLFKGMIOIB != FAGMGGJEEDO.PGLFKGMIOIB)
				{
					return false;
				}
				if (NKADKGAMLLJ != FAGMGGJEEDO.NKADKGAMLLJ)
				{
					return false;
				}
				if (LAOAOPACOIP != FAGMGGJEEDO.LAOAOPACOIP)
				{
					return false;
				}
				if (MGIOCEAKMHB != FAGMGGJEEDO.MGIOCEAKMHB)
				{
					return false;
				}
				if (BDOGLAMLBCD != FAGMGGJEEDO.BDOGLAMLBCD)
				{
					return false;
				}
				if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (PGLFKGMIOIB != AIMEIDDBFEC.Skill)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)PGLFKGMIOIB);
				}
				if (NKADKGAMLLJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NKADKGAMLLJ);
				}
				if (LAOAOPACOIP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(LAOAOPACOIP);
				}
				if (MGIOCEAKMHB)
				{
					num += 2;
				}
				if (BDOGLAMLBCD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BDOGLAMLBCD);
				}
				if (MAAHNFPPCKM != IILNCPKCDMB.Order)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GILHBMOLCFH);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GILHBMOLCFH(GILHBMOLCFH FAGMGGJEEDO)
				: this()
			{
				CBPIAKECMDB = FAGMGGJEEDO.CBPIAKECMDB;
				EEHKGPCDJJP = FAGMGGJEEDO.EEHKGPCDJJP;
				NJODIJFONLN = FAGMGGJEEDO.NJODIJFONLN;
				FOAFKFMIAOE = FAGMGGJEEDO.FOAFKFMIAOE;
				NPKEBGHPIPD = FAGMGGJEEDO.NPKEBGHPIPD;
				IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GILHBMOLCFH()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		public sealed class OJIKKMLHCDG : IMessage<OJIKKMLHCDG>, IMessage, IEquatable<OJIKKMLHCDG>, IDeepCloneable<OJIKKMLHCDG>, IBufferMessage
		{
			private static readonly MessageParser<OJIKKMLHCDG> MMNJJHHIGGP = new MessageParser<OJIKKMLHCDG>(() => new OJIKKMLHCDG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KCGNHHNOHCP = 1;

			private uint DBFPFCEBMKK;

			public const int GBDHDCOKKAH = 2;

			private uint HCOJDKJBFPP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<OJIKKMLHCDG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JLDADOPBPLH.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EECBBJOOFAC
			{
				get
				{
					return DBFPFCEBMKK;
				}
				set
				{
					DBFPFCEBMKK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EGMMPPMFOHG
			{
				get
				{
					return HCOJDKJBFPP;
				}
				set
				{
					HCOJDKJBFPP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (EECBBJOOFAC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EECBBJOOFAC);
				}
				if (EGMMPPMFOHG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(OJIKKMLHCDG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (EECBBJOOFAC != FAGMGGJEEDO.EECBBJOOFAC)
				{
					return false;
				}
				if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						EECBBJOOFAC = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OJIKKMLHCDG(OJIKKMLHCDG FAGMGGJEEDO)
				: this()
			{
				DBFPFCEBMKK = FAGMGGJEEDO.DBFPFCEBMKK;
				HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OJIKKMLHCDG()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(OJIKKMLHCDG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.EECBBJOOFAC != 0)
					{
						EECBBJOOFAC = FAGMGGJEEDO.EECBBJOOFAC;
					}
					if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
					{
						EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (EECBBJOOFAC != 0)
				{
					num ^= EECBBJOOFAC.GetHashCode();
				}
				if (EGMMPPMFOHG != 0)
				{
					num ^= EGMMPPMFOHG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OJIKKMLHCDG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (EECBBJOOFAC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(EECBBJOOFAC);
				}
				if (EGMMPPMFOHG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OJIKKMLHCDG Clone()
			{
				return new OJIKKMLHCDG(this);
			}
		}

		public sealed class BDFFPHHFJCI : IMessage<BDFFPHHFJCI>, IMessage, IEquatable<BDFFPHHFJCI>, IDeepCloneable<BDFFPHHFJCI>, IBufferMessage
		{
			public enum OPCJCPOBKBJ
			{
				None = 0,
				ShopOpen = 3,
				OrderUpgrade = 4,
				CoinChange = 5,
				ExchangePick = 6,
				CopyPick = 7,
				PropertyChange = 8,
				BuffChange = 9,
				Revive = 10,
				Battle = 11,
				Steal = 12,
				Occupy = 13,
				GridUpdate = 14,
				MultiPath = 15,
				RewardRepos = 16,
				RoadBlock = 17,
				BuffTrigger = 18,
				MoveStep = 19,
				RoundRoll = 20,
				RoundStatus = 21,
				ActionStatus = 22,
				GoalEvent = 23,
				MonsterBorn = 24,
				GridFunction = 25,
				WaitUseOrder = 26,
				RewardReachMax = 27,
				BattleResult = 28,
				ReviveTeammate = 29,
				EntityDead = 30,
				GameStatus = 31,
				UseOrder = 32,
				EntityBeAttak = 33,
				EventRand = 34,
				TransferResult = 35
			}

			private static readonly MessageParser<BDFFPHHFJCI> MMNJJHHIGGP = new MessageParser<BDFFPHHFJCI>(() => new BDFFPHHFJCI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CNCKLPIMNOL = 2;

			private GILHBMOLCFH HFKACJAKKFC;

			public const int MNJPDLCGPEB = 3;

			public const int BAJJDPIGJGI = 4;

			public const int FFFKOFKFJOL = 5;

			public const int JKGLHBMCFEB = 6;

			public const int OKKOGKMHCIH = 7;

			public const int BJPCGFDBFOA = 8;

			public const int KENNKMIMLJA = 9;

			public const int HMNGNGDOLBL = 10;

			public const int AIBDEODLPIP = 11;

			public const int LAGHMBINCII = 12;

			public const int JNJNENJPJAP = 13;

			public const int LKKJPIIOKKL = 14;

			public const int LIJPPLAAFNO = 15;

			public const int NLEOHLEACAK = 16;

			public const int CFEDBFBJOEE = 17;

			public const int OJECHPMHACE = 18;

			public const int PBBFOJAIDEI = 19;

			public const int OLFHONKKAGE = 20;

			public const int CFPNJPFMBHE = 21;

			public const int IENJHBACKHM = 22;

			public const int MJDBGIECAKG = 23;

			public const int CDMDNBLOBEK = 24;

			public const int FHPMIEFLAEM = 25;

			public const int EPKMBANHCND = 26;

			public const int PDEHCBCOJIL = 27;

			public const int MCNDBJMKOHK = 28;

			public const int HBFLPCAOHMO = 29;

			public const int IFBGPLFODNG = 30;

			public const int FCLDEFNPLPO = 31;

			public const int PECLFEMNJLK = 32;

			public const int JIPHOLINENB = 33;

			public const int BFPBMPDFHCG = 34;

			public const int PPPDBJMGMFD = 35;

			private object ADCPJPLDBEE;

			private OPCJCPOBKBJ FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<BDFFPHHFJCI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JLDADOPBPLH.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GILHBMOLCFH IHOOPKIBDDH
			{
				get
				{
					return HFKACJAKKFC;
				}
				set
				{
					HFKACJAKKFC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KKNHGNJKDHE MABECDBIBGA
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.ShopOpen)
					{
						return null;
					}
					return (KKNHGNJKDHE)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.ShopOpen : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DCKLIHCKNPA LNDKIBBGEIL
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.OrderUpgrade)
					{
						return null;
					}
					return (DCKLIHCKNPA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.OrderUpgrade : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HDOIFOOLPOP OMMDEJKNFNH
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.CoinChange)
					{
						return null;
					}
					return (HDOIFOOLPOP)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.CoinChange : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OBPEAEHJPAG LKLGKJGJDOG
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.ExchangePick)
					{
						return null;
					}
					return (OBPEAEHJPAG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.ExchangePick : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PHAAIIEBOLG OPACLGJGHOB
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.CopyPick)
					{
						return null;
					}
					return (PHAAIIEBOLG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.CopyPick : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ACGOIGDHNJK DMLLCKODJPJ
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.PropertyChange)
					{
						return null;
					}
					return (ACGOIGDHNJK)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.PropertyChange : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PKKDMCCJEBI LNNMAFKPKAK
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.BuffChange)
					{
						return null;
					}
					return (PKKDMCCJEBI)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.BuffChange : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FNLPDIDHJHM CFJCDKOALEN
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.Revive)
					{
						return null;
					}
					return (FNLPDIDHJHM)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.Revive : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NLMOCLEBNNK HJCHLNLOBIE
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.Battle)
					{
						return null;
					}
					return (NLMOCLEBNNK)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.Battle : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FOJACPHPGOI IGNIGEMFIAI
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.Steal)
					{
						return null;
					}
					return (FOJACPHPGOI)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.Steal : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FFOCOPAJPGA JNAKJGPPEMJ
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.Occupy)
					{
						return null;
					}
					return (FFOCOPAJPGA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.Occupy : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IBJMMHBLLHM JEBDMLBKLAI
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.GridUpdate)
					{
						return null;
					}
					return (IBJMMHBLLHM)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.GridUpdate : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LCMKAACMHBA AFGOGBPDPKC
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.MultiPath)
					{
						return null;
					}
					return (LCMKAACMHBA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.MultiPath : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EIBPEKIFNJA DFGPPCAMNPP
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.RewardRepos)
					{
						return null;
					}
					return (EIBPEKIFNJA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.RewardRepos : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EJADEDKNAOA AKDDOCGPBGC
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.RoadBlock)
					{
						return null;
					}
					return (EJADEDKNAOA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.RoadBlock : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MFOCBPNGPFI NDMLNFIJCLI
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.BuffTrigger)
					{
						return null;
					}
					return (MFOCBPNGPFI)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.BuffTrigger : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LCCLBIHPKIO EGEKPCPLEMH
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.MoveStep)
					{
						return null;
					}
					return (LCCLBIHPKIO)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.MoveStep : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ILIPOGONNGB NOPMMOCDFFJ
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.RoundRoll)
					{
						return null;
					}
					return (ILIPOGONNGB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.RoundRoll : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IMBKMJGFHGB HJJLEKCJFCC
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.RoundStatus)
					{
						return null;
					}
					return (IMBKMJGFHGB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.RoundStatus : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MMKHBMODPEG MLMOLICCKCA
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.ActionStatus)
					{
						return null;
					}
					return (MMKHBMODPEG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.ActionStatus : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NIFDFHLHMFE CCJPKCKKBJI
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.GoalEvent)
					{
						return null;
					}
					return (NIFDFHLHMFE)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.GoalEvent : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FNAIABLHJOB MHPDJFNKFAO
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.MonsterBorn)
					{
						return null;
					}
					return (FNAIABLHJOB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.MonsterBorn : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BNKLOLHCAJM JOEGOMGPLAE
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.GridFunction)
					{
						return null;
					}
					return (BNKLOLHCAJM)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.GridFunction : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PLPJMKLDPMH EINJCKLDING
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.WaitUseOrder)
					{
						return null;
					}
					return (PLPJMKLDPMH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.WaitUseOrder : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KLBNLBBEEPO KBDBBFCNLAG
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.RewardReachMax)
					{
						return null;
					}
					return (KLBNLBBEEPO)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.RewardReachMax : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EBJKJBGKGOH AKKIOHAPEMJ
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.BattleResult)
					{
						return null;
					}
					return (EBJKJBGKGOH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.BattleResult : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MCFJBLEDDLJ DFHJODPFAPG
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.ReviveTeammate)
					{
						return null;
					}
					return (MCFJBLEDDLJ)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.ReviveTeammate : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BAPAFIIIIIG LOFFDLGADJG
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.EntityDead)
					{
						return null;
					}
					return (BAPAFIIIIIG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.EntityDead : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KJJMJHEFOHN OBALCACONNM
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.GameStatus)
					{
						return null;
					}
					return (KJJMJHEFOHN)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.GameStatus : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DLNADMAFOEN ODHGAFCDHAA
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.UseOrder)
					{
						return null;
					}
					return (DLNADMAFOEN)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.UseOrder : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LCOONABNHCA ICBPDKFKBCP
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.EntityBeAttak)
					{
						return null;
					}
					return (LCOONABNHCA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.EntityBeAttak : OPCJCPOBKBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OJIKKMLHCDG OFPNLPIGHGI
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.EventRand)
					{
						return null;
					}
					return (OJIKKMLHCDG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.EventRand : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HAFBJCNCHML DIIFEOJMKLO
			{
				get
				{
					if (FMJKOJJGBMA != OPCJCPOBKBJ.TransferResult)
					{
						return null;
					}
					return (HAFBJCNCHML)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPCJCPOBKBJ.TransferResult : OPCJCPOBKBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OPCJCPOBKBJ OCBKOKIHDOB => FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 18u:
						if (HFKACJAKKFC == null)
						{
							IHOOPKIBDDH = new GILHBMOLCFH();
						}
						NJLELAOLJLP.ReadMessage(IHOOPKIBDDH);
						break;
					case 26u:
					{
						KKNHGNJKDHE kKNHGNJKDHE = new KKNHGNJKDHE();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.ShopOpen)
						{
							kKNHGNJKDHE.MergeFrom(MABECDBIBGA);
						}
						NJLELAOLJLP.ReadMessage(kKNHGNJKDHE);
						MABECDBIBGA = kKNHGNJKDHE;
						break;
					}
					case 34u:
					{
						DCKLIHCKNPA dCKLIHCKNPA = new DCKLIHCKNPA();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.OrderUpgrade)
						{
							dCKLIHCKNPA.MergeFrom(LNDKIBBGEIL);
						}
						NJLELAOLJLP.ReadMessage(dCKLIHCKNPA);
						LNDKIBBGEIL = dCKLIHCKNPA;
						break;
					}
					case 42u:
					{
						HDOIFOOLPOP hDOIFOOLPOP = new HDOIFOOLPOP();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.CoinChange)
						{
							hDOIFOOLPOP.MergeFrom(OMMDEJKNFNH);
						}
						NJLELAOLJLP.ReadMessage(hDOIFOOLPOP);
						OMMDEJKNFNH = hDOIFOOLPOP;
						break;
					}
					case 50u:
					{
						OBPEAEHJPAG oBPEAEHJPAG = new OBPEAEHJPAG();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.ExchangePick)
						{
							oBPEAEHJPAG.MergeFrom(LKLGKJGJDOG);
						}
						NJLELAOLJLP.ReadMessage(oBPEAEHJPAG);
						LKLGKJGJDOG = oBPEAEHJPAG;
						break;
					}
					case 58u:
					{
						PHAAIIEBOLG pHAAIIEBOLG = new PHAAIIEBOLG();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.CopyPick)
						{
							pHAAIIEBOLG.MergeFrom(OPACLGJGHOB);
						}
						NJLELAOLJLP.ReadMessage(pHAAIIEBOLG);
						OPACLGJGHOB = pHAAIIEBOLG;
						break;
					}
					case 66u:
					{
						ACGOIGDHNJK aCGOIGDHNJK = new ACGOIGDHNJK();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.PropertyChange)
						{
							aCGOIGDHNJK.MergeFrom(DMLLCKODJPJ);
						}
						NJLELAOLJLP.ReadMessage(aCGOIGDHNJK);
						DMLLCKODJPJ = aCGOIGDHNJK;
						break;
					}
					case 74u:
					{
						PKKDMCCJEBI pKKDMCCJEBI = new PKKDMCCJEBI();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.BuffChange)
						{
							pKKDMCCJEBI.MergeFrom(LNNMAFKPKAK);
						}
						NJLELAOLJLP.ReadMessage(pKKDMCCJEBI);
						LNNMAFKPKAK = pKKDMCCJEBI;
						break;
					}
					case 82u:
					{
						FNLPDIDHJHM fNLPDIDHJHM = new FNLPDIDHJHM();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.Revive)
						{
							fNLPDIDHJHM.MergeFrom(CFJCDKOALEN);
						}
						NJLELAOLJLP.ReadMessage(fNLPDIDHJHM);
						CFJCDKOALEN = fNLPDIDHJHM;
						break;
					}
					case 90u:
					{
						NLMOCLEBNNK nLMOCLEBNNK = new NLMOCLEBNNK();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.Battle)
						{
							nLMOCLEBNNK.MergeFrom(HJCHLNLOBIE);
						}
						NJLELAOLJLP.ReadMessage(nLMOCLEBNNK);
						HJCHLNLOBIE = nLMOCLEBNNK;
						break;
					}
					case 98u:
					{
						FOJACPHPGOI fOJACPHPGOI = new FOJACPHPGOI();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.Steal)
						{
							fOJACPHPGOI.MergeFrom(IGNIGEMFIAI);
						}
						NJLELAOLJLP.ReadMessage(fOJACPHPGOI);
						IGNIGEMFIAI = fOJACPHPGOI;
						break;
					}
					case 106u:
					{
						FFOCOPAJPGA fFOCOPAJPGA = new FFOCOPAJPGA();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.Occupy)
						{
							fFOCOPAJPGA.MergeFrom(JNAKJGPPEMJ);
						}
						NJLELAOLJLP.ReadMessage(fFOCOPAJPGA);
						JNAKJGPPEMJ = fFOCOPAJPGA;
						break;
					}
					case 114u:
					{
						IBJMMHBLLHM iBJMMHBLLHM = new IBJMMHBLLHM();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.GridUpdate)
						{
							iBJMMHBLLHM.MergeFrom(JEBDMLBKLAI);
						}
						NJLELAOLJLP.ReadMessage(iBJMMHBLLHM);
						JEBDMLBKLAI = iBJMMHBLLHM;
						break;
					}
					case 122u:
					{
						LCMKAACMHBA lCMKAACMHBA = new LCMKAACMHBA();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.MultiPath)
						{
							lCMKAACMHBA.MergeFrom(AFGOGBPDPKC);
						}
						NJLELAOLJLP.ReadMessage(lCMKAACMHBA);
						AFGOGBPDPKC = lCMKAACMHBA;
						break;
					}
					case 130u:
					{
						EIBPEKIFNJA eIBPEKIFNJA = new EIBPEKIFNJA();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.RewardRepos)
						{
							eIBPEKIFNJA.MergeFrom(DFGPPCAMNPP);
						}
						NJLELAOLJLP.ReadMessage(eIBPEKIFNJA);
						DFGPPCAMNPP = eIBPEKIFNJA;
						break;
					}
					case 138u:
					{
						EJADEDKNAOA eJADEDKNAOA = new EJADEDKNAOA();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.RoadBlock)
						{
							eJADEDKNAOA.MergeFrom(AKDDOCGPBGC);
						}
						NJLELAOLJLP.ReadMessage(eJADEDKNAOA);
						AKDDOCGPBGC = eJADEDKNAOA;
						break;
					}
					case 146u:
					{
						MFOCBPNGPFI mFOCBPNGPFI = new MFOCBPNGPFI();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.BuffTrigger)
						{
							mFOCBPNGPFI.MergeFrom(NDMLNFIJCLI);
						}
						NJLELAOLJLP.ReadMessage(mFOCBPNGPFI);
						NDMLNFIJCLI = mFOCBPNGPFI;
						break;
					}
					case 154u:
					{
						LCCLBIHPKIO lCCLBIHPKIO = new LCCLBIHPKIO();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.MoveStep)
						{
							lCCLBIHPKIO.MergeFrom(EGEKPCPLEMH);
						}
						NJLELAOLJLP.ReadMessage(lCCLBIHPKIO);
						EGEKPCPLEMH = lCCLBIHPKIO;
						break;
					}
					case 162u:
					{
						ILIPOGONNGB iLIPOGONNGB = new ILIPOGONNGB();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.RoundRoll)
						{
							iLIPOGONNGB.MergeFrom(NOPMMOCDFFJ);
						}
						NJLELAOLJLP.ReadMessage(iLIPOGONNGB);
						NOPMMOCDFFJ = iLIPOGONNGB;
						break;
					}
					case 170u:
					{
						IMBKMJGFHGB iMBKMJGFHGB = new IMBKMJGFHGB();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.RoundStatus)
						{
							iMBKMJGFHGB.MergeFrom(HJJLEKCJFCC);
						}
						NJLELAOLJLP.ReadMessage(iMBKMJGFHGB);
						HJJLEKCJFCC = iMBKMJGFHGB;
						break;
					}
					case 178u:
					{
						MMKHBMODPEG mMKHBMODPEG = new MMKHBMODPEG();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.ActionStatus)
						{
							mMKHBMODPEG.MergeFrom(MLMOLICCKCA);
						}
						NJLELAOLJLP.ReadMessage(mMKHBMODPEG);
						MLMOLICCKCA = mMKHBMODPEG;
						break;
					}
					case 186u:
					{
						NIFDFHLHMFE nIFDFHLHMFE = new NIFDFHLHMFE();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.GoalEvent)
						{
							nIFDFHLHMFE.MergeFrom(CCJPKCKKBJI);
						}
						NJLELAOLJLP.ReadMessage(nIFDFHLHMFE);
						CCJPKCKKBJI = nIFDFHLHMFE;
						break;
					}
					case 194u:
					{
						FNAIABLHJOB fNAIABLHJOB = new FNAIABLHJOB();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.MonsterBorn)
						{
							fNAIABLHJOB.MergeFrom(MHPDJFNKFAO);
						}
						NJLELAOLJLP.ReadMessage(fNAIABLHJOB);
						MHPDJFNKFAO = fNAIABLHJOB;
						break;
					}
					case 202u:
					{
						BNKLOLHCAJM bNKLOLHCAJM = new BNKLOLHCAJM();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.GridFunction)
						{
							bNKLOLHCAJM.MergeFrom(JOEGOMGPLAE);
						}
						NJLELAOLJLP.ReadMessage(bNKLOLHCAJM);
						JOEGOMGPLAE = bNKLOLHCAJM;
						break;
					}
					case 210u:
					{
						PLPJMKLDPMH pLPJMKLDPMH = new PLPJMKLDPMH();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.WaitUseOrder)
						{
							pLPJMKLDPMH.MergeFrom(EINJCKLDING);
						}
						NJLELAOLJLP.ReadMessage(pLPJMKLDPMH);
						EINJCKLDING = pLPJMKLDPMH;
						break;
					}
					case 218u:
					{
						KLBNLBBEEPO kLBNLBBEEPO = new KLBNLBBEEPO();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.RewardReachMax)
						{
							kLBNLBBEEPO.MergeFrom(KBDBBFCNLAG);
						}
						NJLELAOLJLP.ReadMessage(kLBNLBBEEPO);
						KBDBBFCNLAG = kLBNLBBEEPO;
						break;
					}
					case 226u:
					{
						EBJKJBGKGOH eBJKJBGKGOH = new EBJKJBGKGOH();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.BattleResult)
						{
							eBJKJBGKGOH.MergeFrom(AKKIOHAPEMJ);
						}
						NJLELAOLJLP.ReadMessage(eBJKJBGKGOH);
						AKKIOHAPEMJ = eBJKJBGKGOH;
						break;
					}
					case 234u:
					{
						MCFJBLEDDLJ mCFJBLEDDLJ = new MCFJBLEDDLJ();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.ReviveTeammate)
						{
							mCFJBLEDDLJ.MergeFrom(DFHJODPFAPG);
						}
						NJLELAOLJLP.ReadMessage(mCFJBLEDDLJ);
						DFHJODPFAPG = mCFJBLEDDLJ;
						break;
					}
					case 242u:
					{
						BAPAFIIIIIG bAPAFIIIIIG = new BAPAFIIIIIG();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.EntityDead)
						{
							bAPAFIIIIIG.MergeFrom(LOFFDLGADJG);
						}
						NJLELAOLJLP.ReadMessage(bAPAFIIIIIG);
						LOFFDLGADJG = bAPAFIIIIIG;
						break;
					}
					case 250u:
					{
						KJJMJHEFOHN kJJMJHEFOHN = new KJJMJHEFOHN();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.GameStatus)
						{
							kJJMJHEFOHN.MergeFrom(OBALCACONNM);
						}
						NJLELAOLJLP.ReadMessage(kJJMJHEFOHN);
						OBALCACONNM = kJJMJHEFOHN;
						break;
					}
					case 258u:
					{
						DLNADMAFOEN dLNADMAFOEN = new DLNADMAFOEN();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.UseOrder)
						{
							dLNADMAFOEN.MergeFrom(ODHGAFCDHAA);
						}
						NJLELAOLJLP.ReadMessage(dLNADMAFOEN);
						ODHGAFCDHAA = dLNADMAFOEN;
						break;
					}
					case 266u:
					{
						LCOONABNHCA lCOONABNHCA = new LCOONABNHCA();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.EntityBeAttak)
						{
							lCOONABNHCA.MergeFrom(ICBPDKFKBCP);
						}
						NJLELAOLJLP.ReadMessage(lCOONABNHCA);
						ICBPDKFKBCP = lCOONABNHCA;
						break;
					}
					case 274u:
					{
						OJIKKMLHCDG oJIKKMLHCDG = new OJIKKMLHCDG();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.EventRand)
						{
							oJIKKMLHCDG.MergeFrom(OFPNLPIGHGI);
						}
						NJLELAOLJLP.ReadMessage(oJIKKMLHCDG);
						OFPNLPIGHGI = oJIKKMLHCDG;
						break;
					}
					case 282u:
					{
						HAFBJCNCHML hAFBJCNCHML = new HAFBJCNCHML();
						if (FMJKOJJGBMA == OPCJCPOBKBJ.TransferResult)
						{
							hAFBJCNCHML.MergeFrom(DIIFEOJMKLO);
						}
						NJLELAOLJLP.ReadMessage(hAFBJCNCHML);
						DIIFEOJMKLO = hAFBJCNCHML;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BDFFPHHFJCI(BDFFPHHFJCI FAGMGGJEEDO)
				: this()
			{
				HFKACJAKKFC = ((FAGMGGJEEDO.HFKACJAKKFC != null) ? FAGMGGJEEDO.HFKACJAKKFC.Clone() : null);
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case OPCJCPOBKBJ.ShopOpen:
					MABECDBIBGA = FAGMGGJEEDO.MABECDBIBGA.Clone();
					break;
				case OPCJCPOBKBJ.OrderUpgrade:
					LNDKIBBGEIL = FAGMGGJEEDO.LNDKIBBGEIL.Clone();
					break;
				case OPCJCPOBKBJ.CoinChange:
					OMMDEJKNFNH = FAGMGGJEEDO.OMMDEJKNFNH.Clone();
					break;
				case OPCJCPOBKBJ.ExchangePick:
					LKLGKJGJDOG = FAGMGGJEEDO.LKLGKJGJDOG.Clone();
					break;
				case OPCJCPOBKBJ.CopyPick:
					OPACLGJGHOB = FAGMGGJEEDO.OPACLGJGHOB.Clone();
					break;
				case OPCJCPOBKBJ.PropertyChange:
					DMLLCKODJPJ = FAGMGGJEEDO.DMLLCKODJPJ.Clone();
					break;
				case OPCJCPOBKBJ.BuffChange:
					LNNMAFKPKAK = FAGMGGJEEDO.LNNMAFKPKAK.Clone();
					break;
				case OPCJCPOBKBJ.Revive:
					CFJCDKOALEN = FAGMGGJEEDO.CFJCDKOALEN.Clone();
					break;
				case OPCJCPOBKBJ.Battle:
					HJCHLNLOBIE = FAGMGGJEEDO.HJCHLNLOBIE.Clone();
					break;
				case OPCJCPOBKBJ.Steal:
					IGNIGEMFIAI = FAGMGGJEEDO.IGNIGEMFIAI.Clone();
					break;
				case OPCJCPOBKBJ.Occupy:
					JNAKJGPPEMJ = FAGMGGJEEDO.JNAKJGPPEMJ.Clone();
					break;
				case OPCJCPOBKBJ.GridUpdate:
					JEBDMLBKLAI = FAGMGGJEEDO.JEBDMLBKLAI.Clone();
					break;
				case OPCJCPOBKBJ.MultiPath:
					AFGOGBPDPKC = FAGMGGJEEDO.AFGOGBPDPKC.Clone();
					break;
				case OPCJCPOBKBJ.RewardRepos:
					DFGPPCAMNPP = FAGMGGJEEDO.DFGPPCAMNPP.Clone();
					break;
				case OPCJCPOBKBJ.RoadBlock:
					AKDDOCGPBGC = FAGMGGJEEDO.AKDDOCGPBGC.Clone();
					break;
				case OPCJCPOBKBJ.BuffTrigger:
					NDMLNFIJCLI = FAGMGGJEEDO.NDMLNFIJCLI.Clone();
					break;
				case OPCJCPOBKBJ.MoveStep:
					EGEKPCPLEMH = FAGMGGJEEDO.EGEKPCPLEMH.Clone();
					break;
				case OPCJCPOBKBJ.RoundRoll:
					NOPMMOCDFFJ = FAGMGGJEEDO.NOPMMOCDFFJ.Clone();
					break;
				case OPCJCPOBKBJ.RoundStatus:
					HJJLEKCJFCC = FAGMGGJEEDO.HJJLEKCJFCC.Clone();
					break;
				case OPCJCPOBKBJ.ActionStatus:
					MLMOLICCKCA = FAGMGGJEEDO.MLMOLICCKCA.Clone();
					break;
				case OPCJCPOBKBJ.GoalEvent:
					CCJPKCKKBJI = FAGMGGJEEDO.CCJPKCKKBJI.Clone();
					break;
				case OPCJCPOBKBJ.MonsterBorn:
					MHPDJFNKFAO = FAGMGGJEEDO.MHPDJFNKFAO.Clone();
					break;
				case OPCJCPOBKBJ.GridFunction:
					JOEGOMGPLAE = FAGMGGJEEDO.JOEGOMGPLAE.Clone();
					break;
				case OPCJCPOBKBJ.WaitUseOrder:
					EINJCKLDING = FAGMGGJEEDO.EINJCKLDING.Clone();
					break;
				case OPCJCPOBKBJ.RewardReachMax:
					KBDBBFCNLAG = FAGMGGJEEDO.KBDBBFCNLAG.Clone();
					break;
				case OPCJCPOBKBJ.BattleResult:
					AKKIOHAPEMJ = FAGMGGJEEDO.AKKIOHAPEMJ.Clone();
					break;
				case OPCJCPOBKBJ.ReviveTeammate:
					DFHJODPFAPG = FAGMGGJEEDO.DFHJODPFAPG.Clone();
					break;
				case OPCJCPOBKBJ.EntityDead:
					LOFFDLGADJG = FAGMGGJEEDO.LOFFDLGADJG.Clone();
					break;
				case OPCJCPOBKBJ.GameStatus:
					OBALCACONNM = FAGMGGJEEDO.OBALCACONNM.Clone();
					break;
				case OPCJCPOBKBJ.UseOrder:
					ODHGAFCDHAA = FAGMGGJEEDO.ODHGAFCDHAA.Clone();
					break;
				case OPCJCPOBKBJ.EntityBeAttak:
					ICBPDKFKBCP = FAGMGGJEEDO.ICBPDKFKBCP.Clone();
					break;
				case OPCJCPOBKBJ.EventRand:
					OFPNLPIGHGI = FAGMGGJEEDO.OFPNLPIGHGI.Clone();
					break;
				case OPCJCPOBKBJ.TransferResult:
					DIIFEOJMKLO = FAGMGGJEEDO.DIIFEOJMKLO.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (HFKACJAKKFC != null)
				{
					num ^= IHOOPKIBDDH.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ShopOpen)
				{
					num ^= MABECDBIBGA.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.OrderUpgrade)
				{
					num ^= LNDKIBBGEIL.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.CoinChange)
				{
					num ^= OMMDEJKNFNH.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ExchangePick)
				{
					num ^= LKLGKJGJDOG.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.CopyPick)
				{
					num ^= OPACLGJGHOB.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.PropertyChange)
				{
					num ^= DMLLCKODJPJ.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.BuffChange)
				{
					num ^= LNNMAFKPKAK.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Revive)
				{
					num ^= CFJCDKOALEN.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Battle)
				{
					num ^= HJCHLNLOBIE.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Steal)
				{
					num ^= IGNIGEMFIAI.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Occupy)
				{
					num ^= JNAKJGPPEMJ.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GridUpdate)
				{
					num ^= JEBDMLBKLAI.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.MultiPath)
				{
					num ^= AFGOGBPDPKC.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RewardRepos)
				{
					num ^= DFGPPCAMNPP.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RoadBlock)
				{
					num ^= AKDDOCGPBGC.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.BuffTrigger)
				{
					num ^= NDMLNFIJCLI.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.MoveStep)
				{
					num ^= EGEKPCPLEMH.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RoundRoll)
				{
					num ^= NOPMMOCDFFJ.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RoundStatus)
				{
					num ^= HJJLEKCJFCC.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ActionStatus)
				{
					num ^= MLMOLICCKCA.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GoalEvent)
				{
					num ^= CCJPKCKKBJI.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.MonsterBorn)
				{
					num ^= MHPDJFNKFAO.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GridFunction)
				{
					num ^= JOEGOMGPLAE.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.WaitUseOrder)
				{
					num ^= EINJCKLDING.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RewardReachMax)
				{
					num ^= KBDBBFCNLAG.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.BattleResult)
				{
					num ^= AKKIOHAPEMJ.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ReviveTeammate)
				{
					num ^= DFHJODPFAPG.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.EntityDead)
				{
					num ^= LOFFDLGADJG.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GameStatus)
				{
					num ^= OBALCACONNM.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.UseOrder)
				{
					num ^= ODHGAFCDHAA.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.EntityBeAttak)
				{
					num ^= ICBPDKFKBCP.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.EventRand)
				{
					num ^= OFPNLPIGHGI.GetHashCode();
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.TransferResult)
				{
					num ^= DIIFEOJMKLO.GetHashCode();
				}
				num ^= (int)FMJKOJJGBMA;
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BDFFPHHFJCI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.HFKACJAKKFC != null)
				{
					if (HFKACJAKKFC == null)
					{
						IHOOPKIBDDH = new GILHBMOLCFH();
					}
					IHOOPKIBDDH.MergeFrom(FAGMGGJEEDO.IHOOPKIBDDH);
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case OPCJCPOBKBJ.ShopOpen:
					if (MABECDBIBGA == null)
					{
						MABECDBIBGA = new KKNHGNJKDHE();
					}
					MABECDBIBGA.MergeFrom(FAGMGGJEEDO.MABECDBIBGA);
					break;
				case OPCJCPOBKBJ.OrderUpgrade:
					if (LNDKIBBGEIL == null)
					{
						LNDKIBBGEIL = new DCKLIHCKNPA();
					}
					LNDKIBBGEIL.MergeFrom(FAGMGGJEEDO.LNDKIBBGEIL);
					break;
				case OPCJCPOBKBJ.CoinChange:
					if (OMMDEJKNFNH == null)
					{
						OMMDEJKNFNH = new HDOIFOOLPOP();
					}
					OMMDEJKNFNH.MergeFrom(FAGMGGJEEDO.OMMDEJKNFNH);
					break;
				case OPCJCPOBKBJ.ExchangePick:
					if (LKLGKJGJDOG == null)
					{
						LKLGKJGJDOG = new OBPEAEHJPAG();
					}
					LKLGKJGJDOG.MergeFrom(FAGMGGJEEDO.LKLGKJGJDOG);
					break;
				case OPCJCPOBKBJ.CopyPick:
					if (OPACLGJGHOB == null)
					{
						OPACLGJGHOB = new PHAAIIEBOLG();
					}
					OPACLGJGHOB.MergeFrom(FAGMGGJEEDO.OPACLGJGHOB);
					break;
				case OPCJCPOBKBJ.PropertyChange:
					if (DMLLCKODJPJ == null)
					{
						DMLLCKODJPJ = new ACGOIGDHNJK();
					}
					DMLLCKODJPJ.MergeFrom(FAGMGGJEEDO.DMLLCKODJPJ);
					break;
				case OPCJCPOBKBJ.BuffChange:
					if (LNNMAFKPKAK == null)
					{
						LNNMAFKPKAK = new PKKDMCCJEBI();
					}
					LNNMAFKPKAK.MergeFrom(FAGMGGJEEDO.LNNMAFKPKAK);
					break;
				case OPCJCPOBKBJ.Revive:
					if (CFJCDKOALEN == null)
					{
						CFJCDKOALEN = new FNLPDIDHJHM();
					}
					CFJCDKOALEN.MergeFrom(FAGMGGJEEDO.CFJCDKOALEN);
					break;
				case OPCJCPOBKBJ.Battle:
					if (HJCHLNLOBIE == null)
					{
						HJCHLNLOBIE = new NLMOCLEBNNK();
					}
					HJCHLNLOBIE.MergeFrom(FAGMGGJEEDO.HJCHLNLOBIE);
					break;
				case OPCJCPOBKBJ.Steal:
					if (IGNIGEMFIAI == null)
					{
						IGNIGEMFIAI = new FOJACPHPGOI();
					}
					IGNIGEMFIAI.MergeFrom(FAGMGGJEEDO.IGNIGEMFIAI);
					break;
				case OPCJCPOBKBJ.Occupy:
					if (JNAKJGPPEMJ == null)
					{
						JNAKJGPPEMJ = new FFOCOPAJPGA();
					}
					JNAKJGPPEMJ.MergeFrom(FAGMGGJEEDO.JNAKJGPPEMJ);
					break;
				case OPCJCPOBKBJ.GridUpdate:
					if (JEBDMLBKLAI == null)
					{
						JEBDMLBKLAI = new IBJMMHBLLHM();
					}
					JEBDMLBKLAI.MergeFrom(FAGMGGJEEDO.JEBDMLBKLAI);
					break;
				case OPCJCPOBKBJ.MultiPath:
					if (AFGOGBPDPKC == null)
					{
						AFGOGBPDPKC = new LCMKAACMHBA();
					}
					AFGOGBPDPKC.MergeFrom(FAGMGGJEEDO.AFGOGBPDPKC);
					break;
				case OPCJCPOBKBJ.RewardRepos:
					if (DFGPPCAMNPP == null)
					{
						DFGPPCAMNPP = new EIBPEKIFNJA();
					}
					DFGPPCAMNPP.MergeFrom(FAGMGGJEEDO.DFGPPCAMNPP);
					break;
				case OPCJCPOBKBJ.RoadBlock:
					if (AKDDOCGPBGC == null)
					{
						AKDDOCGPBGC = new EJADEDKNAOA();
					}
					AKDDOCGPBGC.MergeFrom(FAGMGGJEEDO.AKDDOCGPBGC);
					break;
				case OPCJCPOBKBJ.BuffTrigger:
					if (NDMLNFIJCLI == null)
					{
						NDMLNFIJCLI = new MFOCBPNGPFI();
					}
					NDMLNFIJCLI.MergeFrom(FAGMGGJEEDO.NDMLNFIJCLI);
					break;
				case OPCJCPOBKBJ.MoveStep:
					if (EGEKPCPLEMH == null)
					{
						EGEKPCPLEMH = new LCCLBIHPKIO();
					}
					EGEKPCPLEMH.MergeFrom(FAGMGGJEEDO.EGEKPCPLEMH);
					break;
				case OPCJCPOBKBJ.RoundRoll:
					if (NOPMMOCDFFJ == null)
					{
						NOPMMOCDFFJ = new ILIPOGONNGB();
					}
					NOPMMOCDFFJ.MergeFrom(FAGMGGJEEDO.NOPMMOCDFFJ);
					break;
				case OPCJCPOBKBJ.RoundStatus:
					if (HJJLEKCJFCC == null)
					{
						HJJLEKCJFCC = new IMBKMJGFHGB();
					}
					HJJLEKCJFCC.MergeFrom(FAGMGGJEEDO.HJJLEKCJFCC);
					break;
				case OPCJCPOBKBJ.ActionStatus:
					if (MLMOLICCKCA == null)
					{
						MLMOLICCKCA = new MMKHBMODPEG();
					}
					MLMOLICCKCA.MergeFrom(FAGMGGJEEDO.MLMOLICCKCA);
					break;
				case OPCJCPOBKBJ.GoalEvent:
					if (CCJPKCKKBJI == null)
					{
						CCJPKCKKBJI = new NIFDFHLHMFE();
					}
					CCJPKCKKBJI.MergeFrom(FAGMGGJEEDO.CCJPKCKKBJI);
					break;
				case OPCJCPOBKBJ.MonsterBorn:
					if (MHPDJFNKFAO == null)
					{
						MHPDJFNKFAO = new FNAIABLHJOB();
					}
					MHPDJFNKFAO.MergeFrom(FAGMGGJEEDO.MHPDJFNKFAO);
					break;
				case OPCJCPOBKBJ.GridFunction:
					if (JOEGOMGPLAE == null)
					{
						JOEGOMGPLAE = new BNKLOLHCAJM();
					}
					JOEGOMGPLAE.MergeFrom(FAGMGGJEEDO.JOEGOMGPLAE);
					break;
				case OPCJCPOBKBJ.WaitUseOrder:
					if (EINJCKLDING == null)
					{
						EINJCKLDING = new PLPJMKLDPMH();
					}
					EINJCKLDING.MergeFrom(FAGMGGJEEDO.EINJCKLDING);
					break;
				case OPCJCPOBKBJ.RewardReachMax:
					if (KBDBBFCNLAG == null)
					{
						KBDBBFCNLAG = new KLBNLBBEEPO();
					}
					KBDBBFCNLAG.MergeFrom(FAGMGGJEEDO.KBDBBFCNLAG);
					break;
				case OPCJCPOBKBJ.BattleResult:
					if (AKKIOHAPEMJ == null)
					{
						AKKIOHAPEMJ = new EBJKJBGKGOH();
					}
					AKKIOHAPEMJ.MergeFrom(FAGMGGJEEDO.AKKIOHAPEMJ);
					break;
				case OPCJCPOBKBJ.ReviveTeammate:
					if (DFHJODPFAPG == null)
					{
						DFHJODPFAPG = new MCFJBLEDDLJ();
					}
					DFHJODPFAPG.MergeFrom(FAGMGGJEEDO.DFHJODPFAPG);
					break;
				case OPCJCPOBKBJ.EntityDead:
					if (LOFFDLGADJG == null)
					{
						LOFFDLGADJG = new BAPAFIIIIIG();
					}
					LOFFDLGADJG.MergeFrom(FAGMGGJEEDO.LOFFDLGADJG);
					break;
				case OPCJCPOBKBJ.GameStatus:
					if (OBALCACONNM == null)
					{
						OBALCACONNM = new KJJMJHEFOHN();
					}
					OBALCACONNM.MergeFrom(FAGMGGJEEDO.OBALCACONNM);
					break;
				case OPCJCPOBKBJ.UseOrder:
					if (ODHGAFCDHAA == null)
					{
						ODHGAFCDHAA = new DLNADMAFOEN();
					}
					ODHGAFCDHAA.MergeFrom(FAGMGGJEEDO.ODHGAFCDHAA);
					break;
				case OPCJCPOBKBJ.EntityBeAttak:
					if (ICBPDKFKBCP == null)
					{
						ICBPDKFKBCP = new LCOONABNHCA();
					}
					ICBPDKFKBCP.MergeFrom(FAGMGGJEEDO.ICBPDKFKBCP);
					break;
				case OPCJCPOBKBJ.EventRand:
					if (OFPNLPIGHGI == null)
					{
						OFPNLPIGHGI = new OJIKKMLHCDG();
					}
					OFPNLPIGHGI.MergeFrom(FAGMGGJEEDO.OFPNLPIGHGI);
					break;
				case OPCJCPOBKBJ.TransferResult:
					if (DIIFEOJMKLO == null)
					{
						DIIFEOJMKLO = new HAFBJCNCHML();
					}
					DIIFEOJMKLO.MergeFrom(FAGMGGJEEDO.DIIFEOJMKLO);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (HFKACJAKKFC != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(IHOOPKIBDDH);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ShopOpen)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MABECDBIBGA);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.OrderUpgrade)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LNDKIBBGEIL);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.CoinChange)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OMMDEJKNFNH);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ExchangePick)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LKLGKJGJDOG);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.CopyPick)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OPACLGJGHOB);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.PropertyChange)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(DMLLCKODJPJ);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.BuffChange)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LNNMAFKPKAK);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Revive)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CFJCDKOALEN);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Battle)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HJCHLNLOBIE);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Steal)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(IGNIGEMFIAI);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Occupy)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JNAKJGPPEMJ);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GridUpdate)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JEBDMLBKLAI);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.MultiPath)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(AFGOGBPDPKC);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RewardRepos)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(DFGPPCAMNPP);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RoadBlock)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(AKDDOCGPBGC);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.BuffTrigger)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(NDMLNFIJCLI);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.MoveStep)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(EGEKPCPLEMH);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RoundRoll)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(NOPMMOCDFFJ);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RoundStatus)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(HJJLEKCJFCC);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ActionStatus)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(MLMOLICCKCA);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GoalEvent)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(CCJPKCKKBJI);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.MonsterBorn)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(MHPDJFNKFAO);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GridFunction)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(JOEGOMGPLAE);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.WaitUseOrder)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(EINJCKLDING);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RewardReachMax)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(KBDBBFCNLAG);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.BattleResult)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(AKKIOHAPEMJ);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ReviveTeammate)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(DFHJODPFAPG);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.EntityDead)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(LOFFDLGADJG);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GameStatus)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(OBALCACONNM);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.UseOrder)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(ODHGAFCDHAA);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.EntityBeAttak)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(ICBPDKFKBCP);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.EventRand)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(OFPNLPIGHGI);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.TransferResult)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(DIIFEOJMKLO);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = OPCJCPOBKBJ.None;
				ADCPJPLDBEE = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HFKACJAKKFC != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(IHOOPKIBDDH);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ShopOpen)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(MABECDBIBGA);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.OrderUpgrade)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(LNDKIBBGEIL);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.CoinChange)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(OMMDEJKNFNH);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ExchangePick)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(LKLGKJGJDOG);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.CopyPick)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(OPACLGJGHOB);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.PropertyChange)
				{
					PIDKCNDGKEF.WriteRawTag(66);
					PIDKCNDGKEF.WriteMessage(DMLLCKODJPJ);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.BuffChange)
				{
					PIDKCNDGKEF.WriteRawTag(74);
					PIDKCNDGKEF.WriteMessage(LNNMAFKPKAK);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Revive)
				{
					PIDKCNDGKEF.WriteRawTag(82);
					PIDKCNDGKEF.WriteMessage(CFJCDKOALEN);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Battle)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(HJCHLNLOBIE);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Steal)
				{
					PIDKCNDGKEF.WriteRawTag(98);
					PIDKCNDGKEF.WriteMessage(IGNIGEMFIAI);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.Occupy)
				{
					PIDKCNDGKEF.WriteRawTag(106);
					PIDKCNDGKEF.WriteMessage(JNAKJGPPEMJ);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GridUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(114);
					PIDKCNDGKEF.WriteMessage(JEBDMLBKLAI);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.MultiPath)
				{
					PIDKCNDGKEF.WriteRawTag(122);
					PIDKCNDGKEF.WriteMessage(AFGOGBPDPKC);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RewardRepos)
				{
					PIDKCNDGKEF.WriteRawTag(130, 1);
					PIDKCNDGKEF.WriteMessage(DFGPPCAMNPP);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RoadBlock)
				{
					PIDKCNDGKEF.WriteRawTag(138, 1);
					PIDKCNDGKEF.WriteMessage(AKDDOCGPBGC);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.BuffTrigger)
				{
					PIDKCNDGKEF.WriteRawTag(146, 1);
					PIDKCNDGKEF.WriteMessage(NDMLNFIJCLI);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.MoveStep)
				{
					PIDKCNDGKEF.WriteRawTag(154, 1);
					PIDKCNDGKEF.WriteMessage(EGEKPCPLEMH);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RoundRoll)
				{
					PIDKCNDGKEF.WriteRawTag(162, 1);
					PIDKCNDGKEF.WriteMessage(NOPMMOCDFFJ);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RoundStatus)
				{
					PIDKCNDGKEF.WriteRawTag(170, 1);
					PIDKCNDGKEF.WriteMessage(HJJLEKCJFCC);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ActionStatus)
				{
					PIDKCNDGKEF.WriteRawTag(178, 1);
					PIDKCNDGKEF.WriteMessage(MLMOLICCKCA);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GoalEvent)
				{
					PIDKCNDGKEF.WriteRawTag(186, 1);
					PIDKCNDGKEF.WriteMessage(CCJPKCKKBJI);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.MonsterBorn)
				{
					PIDKCNDGKEF.WriteRawTag(194, 1);
					PIDKCNDGKEF.WriteMessage(MHPDJFNKFAO);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GridFunction)
				{
					PIDKCNDGKEF.WriteRawTag(202, 1);
					PIDKCNDGKEF.WriteMessage(JOEGOMGPLAE);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.WaitUseOrder)
				{
					PIDKCNDGKEF.WriteRawTag(210, 1);
					PIDKCNDGKEF.WriteMessage(EINJCKLDING);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.RewardReachMax)
				{
					PIDKCNDGKEF.WriteRawTag(218, 1);
					PIDKCNDGKEF.WriteMessage(KBDBBFCNLAG);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.BattleResult)
				{
					PIDKCNDGKEF.WriteRawTag(226, 1);
					PIDKCNDGKEF.WriteMessage(AKKIOHAPEMJ);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.ReviveTeammate)
				{
					PIDKCNDGKEF.WriteRawTag(234, 1);
					PIDKCNDGKEF.WriteMessage(DFHJODPFAPG);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.EntityDead)
				{
					PIDKCNDGKEF.WriteRawTag(242, 1);
					PIDKCNDGKEF.WriteMessage(LOFFDLGADJG);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.GameStatus)
				{
					PIDKCNDGKEF.WriteRawTag(250, 1);
					PIDKCNDGKEF.WriteMessage(OBALCACONNM);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.UseOrder)
				{
					PIDKCNDGKEF.WriteRawTag(130, 2);
					PIDKCNDGKEF.WriteMessage(ODHGAFCDHAA);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.EntityBeAttak)
				{
					PIDKCNDGKEF.WriteRawTag(138, 2);
					PIDKCNDGKEF.WriteMessage(ICBPDKFKBCP);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.EventRand)
				{
					PIDKCNDGKEF.WriteRawTag(146, 2);
					PIDKCNDGKEF.WriteMessage(OFPNLPIGHGI);
				}
				if (FMJKOJJGBMA == OPCJCPOBKBJ.TransferResult)
				{
					PIDKCNDGKEF.WriteRawTag(154, 2);
					PIDKCNDGKEF.WriteMessage(DIIFEOJMKLO);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BDFFPHHFJCI Clone()
			{
				return new BDFFPHHFJCI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BDFFPHHFJCI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(IHOOPKIBDDH, FAGMGGJEEDO.IHOOPKIBDDH))
				{
					return false;
				}
				if (!object.Equals(MABECDBIBGA, FAGMGGJEEDO.MABECDBIBGA))
				{
					return false;
				}
				if (!object.Equals(LNDKIBBGEIL, FAGMGGJEEDO.LNDKIBBGEIL))
				{
					return false;
				}
				if (!object.Equals(OMMDEJKNFNH, FAGMGGJEEDO.OMMDEJKNFNH))
				{
					return false;
				}
				if (!object.Equals(LKLGKJGJDOG, FAGMGGJEEDO.LKLGKJGJDOG))
				{
					return false;
				}
				if (!object.Equals(OPACLGJGHOB, FAGMGGJEEDO.OPACLGJGHOB))
				{
					return false;
				}
				if (!object.Equals(DMLLCKODJPJ, FAGMGGJEEDO.DMLLCKODJPJ))
				{
					return false;
				}
				if (!object.Equals(LNNMAFKPKAK, FAGMGGJEEDO.LNNMAFKPKAK))
				{
					return false;
				}
				if (!object.Equals(CFJCDKOALEN, FAGMGGJEEDO.CFJCDKOALEN))
				{
					return false;
				}
				if (!object.Equals(HJCHLNLOBIE, FAGMGGJEEDO.HJCHLNLOBIE))
				{
					return false;
				}
				if (!object.Equals(IGNIGEMFIAI, FAGMGGJEEDO.IGNIGEMFIAI))
				{
					return false;
				}
				if (!object.Equals(JNAKJGPPEMJ, FAGMGGJEEDO.JNAKJGPPEMJ))
				{
					return false;
				}
				if (!object.Equals(JEBDMLBKLAI, FAGMGGJEEDO.JEBDMLBKLAI))
				{
					return false;
				}
				if (!object.Equals(AFGOGBPDPKC, FAGMGGJEEDO.AFGOGBPDPKC))
				{
					return false;
				}
				if (!object.Equals(DFGPPCAMNPP, FAGMGGJEEDO.DFGPPCAMNPP))
				{
					return false;
				}
				if (!object.Equals(AKDDOCGPBGC, FAGMGGJEEDO.AKDDOCGPBGC))
				{
					return false;
				}
				if (!object.Equals(NDMLNFIJCLI, FAGMGGJEEDO.NDMLNFIJCLI))
				{
					return false;
				}
				if (!object.Equals(EGEKPCPLEMH, FAGMGGJEEDO.EGEKPCPLEMH))
				{
					return false;
				}
				if (!object.Equals(NOPMMOCDFFJ, FAGMGGJEEDO.NOPMMOCDFFJ))
				{
					return false;
				}
				if (!object.Equals(HJJLEKCJFCC, FAGMGGJEEDO.HJJLEKCJFCC))
				{
					return false;
				}
				if (!object.Equals(MLMOLICCKCA, FAGMGGJEEDO.MLMOLICCKCA))
				{
					return false;
				}
				if (!object.Equals(CCJPKCKKBJI, FAGMGGJEEDO.CCJPKCKKBJI))
				{
					return false;
				}
				if (!object.Equals(MHPDJFNKFAO, FAGMGGJEEDO.MHPDJFNKFAO))
				{
					return false;
				}
				if (!object.Equals(JOEGOMGPLAE, FAGMGGJEEDO.JOEGOMGPLAE))
				{
					return false;
				}
				if (!object.Equals(EINJCKLDING, FAGMGGJEEDO.EINJCKLDING))
				{
					return false;
				}
				if (!object.Equals(KBDBBFCNLAG, FAGMGGJEEDO.KBDBBFCNLAG))
				{
					return false;
				}
				if (!object.Equals(AKKIOHAPEMJ, FAGMGGJEEDO.AKKIOHAPEMJ))
				{
					return false;
				}
				if (!object.Equals(DFHJODPFAPG, FAGMGGJEEDO.DFHJODPFAPG))
				{
					return false;
				}
				if (!object.Equals(LOFFDLGADJG, FAGMGGJEEDO.LOFFDLGADJG))
				{
					return false;
				}
				if (!object.Equals(OBALCACONNM, FAGMGGJEEDO.OBALCACONNM))
				{
					return false;
				}
				if (!object.Equals(ODHGAFCDHAA, FAGMGGJEEDO.ODHGAFCDHAA))
				{
					return false;
				}
				if (!object.Equals(ICBPDKFKBCP, FAGMGGJEEDO.ICBPDKFKBCP))
				{
					return false;
				}
				if (!object.Equals(OFPNLPIGHGI, FAGMGGJEEDO.OFPNLPIGHGI))
				{
					return false;
				}
				if (!object.Equals(DIIFEOJMKLO, FAGMGGJEEDO.DIIFEOJMKLO))
				{
					return false;
				}
				if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BDFFPHHFJCI()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BDFFPHHFJCI);
			}
		}
	}

	private static readonly MessageParser<JLDADOPBPLH> MMNJJHHIGGP = new MessageParser<JLDADOPBPLH>(() => new JLDADOPBPLH());

	private UnknownFieldSet KJKHBLOGOJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JLDADOPBPLH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(59);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLDADOPBPLH(JLDADOPBPLH FAGMGGJEEDO)
		: this()
	{
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLDADOPBPLH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLDADOPBPLH Clone()
	{
		return new JLDADOPBPLH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JLDADOPBPLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JLDADOPBPLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLDADOPBPLH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
