using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using ProtoObject;

public sealed class GBDDENNDLIH : IMessage<GBDDENNDLIH>, IMessage, IEquatable<GBDDENNDLIH>, IDeepCloneable<GBDDENNDLIH>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class AHMHENJLGLJ
	{
		public sealed class IBFKLKEPDHF : IMessage<IBFKLKEPDHF>, IMessage, IEquatable<IBFKLKEPDHF>, IDeepCloneable<IBFKLKEPDHF>, IBufferMessage
		{
			public enum IJKBBPLAMEF
			{
				None = 0,
				All = 2,
				Sync = 3,
				AreaId = 10,
				Leader = 11,
				State = 12,
				Ip = 14,
				MaxProp = 15,
				CurrProp = 16,
				Bullet = 17,
				Equips = 18,
				Bags = 19,
				Buff = 20,
				DispelBuff = 21,
				RmBuff = 25,
				TickBuff = 24,
				Counter = 22,
				TrUpdate = 23,
				QuestTarget = 30,
				Fuel = 31,
				Uav = 32,
				Current = 13,
				TimeFreeze = 33,
				AttrPack = 34,
				ActionState = 35,
				RefreshBuff = 36,
				QuestCount = 37,
				QuestCountUpdate = 38,
				TimeFreezeValue = 39,
				BeaconNum = 40,
				NewBeaconId = 41,
				StateAction = 42,
				FuncState = 43,
				Quests = 44,
				QuestUpdate = 45,
				RevivePoint = 46,
				AssistNpc = 47,
				DishBag = 48
			}

			private static readonly MessageParser<IBFKLKEPDHF> MMNJJHHIGGP = new MessageParser<IBFKLKEPDHF>(() => new IBFKLKEPDHF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PAIMCPPOHAI = 1;

			private ulong BCMPLBCHPBF;

			public const int LANOGKAMNIM = 2;

			public const int JLMJIKIGANJ = 3;

			public const int KDFOIHFAAOO = 10;

			public const int DGCFEKDPCGF = 11;

			public const int LHJBCCHLLHB = 12;

			public const int DONENAMGJOF = 14;

			public const int FDBOGIBANPO = 15;

			public const int LDHHPJDJBHG = 16;

			public const int FFDGBFNLDNE = 17;

			public const int JEOLHCBJKEK = 18;

			public const int FBIBFPJCEAE = 19;

			public const int AFDLJKJACPF = 20;

			public const int IFPHAMDFPIK = 21;

			public const int GCEOEKPKGHA = 25;

			public const int ECOKBEHHMDJ = 24;

			public const int BAMMLPEEBMM = 22;

			public const int KLAAGIFEECB = 23;

			public const int IPLBIMJHMNN = 30;

			public const int NPKLAHMNFOC = 31;

			public const int GFKLECCBDGP = 32;

			public const int IPFLCKFIDLB = 13;

			public const int JPGPGKJKPOD = 33;

			public const int HFKJPGDDDAA = 34;

			public const int ABELAFHBPPM = 35;

			public const int HMHDGNMBNBI = 36;

			public const int KCHIBCNHCEB = 37;

			public const int CFNNHGMCFIF = 38;

			public const int NPPMKKFGKAF = 39;

			public const int CKEOHDNIBHP = 40;

			public const int FMFPFFOOGAJ = 41;

			public const int KAGDFLCONDP = 42;

			public const int FFGNPFJBGHH = 43;

			public const int HKGBIMMJFME = 44;

			public const int EMACBNFNBHG = 45;

			public const int IOACPGGBLHF = 46;

			public const int LOIFLJAKGMB = 47;

			public const int JPIDHACPFGK = 48;

			private object ADCPJPLDBEE;

			private IJKBBPLAMEF FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IBFKLKEPDHF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong EEKPIJAHOFK
			{
				get
				{
					return BCMPLBCHPBF;
				}
				set
				{
					BCMPLBCHPBF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GBDDENNDLIH LIHJJMOOKNP
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.All)
					{
						return null;
					}
					return (GBDDENNDLIH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.All : IJKBBPLAMEF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AKBDGCIIOLM COLDJCAAFOG
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Sync)
					{
						return null;
					}
					return (AKBDGCIIOLM)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.Sync : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint IFAGJBMDIEC
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.AreaId)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = IJKBBPLAMEF.AreaId;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NJPHIOHJBJJ
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Leader)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = IJKBBPLAMEF.Leader;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int BFNMHCFDELN
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.State)
					{
						return 0;
					}
					return (int)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = IJKBBPLAMEF.State;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BEGFJNKLGDG NBPPJHMEIBG
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Ip)
					{
						return null;
					}
					return (BEGFJNKLGDG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.Ip : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PEDCMHDPNEP KEEAGLCHGEK
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.MaxProp)
					{
						return null;
					}
					return (PEDCMHDPNEP)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.MaxProp : IJKBBPLAMEF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PEDCMHDPNEP GKKILNPNIFD
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.CurrProp)
					{
						return null;
					}
					return (PEDCMHDPNEP)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.CurrProp : IJKBBPLAMEF.None);
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GAFKJDFDCBF OKPIFHHGFAN
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Bullet)
					{
						return null;
					}
					return (GAFKJDFDCBF)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.Bullet : IJKBBPLAMEF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JPOGFDNBHAP GJOCDJLDMNJ
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Equips)
					{
						return null;
					}
					return (JPOGFDNBHAP)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.Equips : IJKBBPLAMEF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AAOGAKBJMDP.BHHMOKJPJHJ.HGHLOGIMDBJ JMHCNFGHNCJ
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Bags)
					{
						return null;
					}
					return (AAOGAKBJMDP.BHHMOKJPJHJ.HGHLOGIMDBJ)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.Bags : IJKBBPLAMEF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BCPLHJFCHMC JECALPKCGAH
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Buff)
					{
						return null;
					}
					return (BCPLHJFCHMC)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.Buff : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OBFMNGPKLEG
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.DispelBuff)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = IJKBBPLAMEF.DispelBuff;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FNLHEOGEFKA LCLKLBLINLP
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.RmBuff)
					{
						return null;
					}
					return (FNLHEOGEFKA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.RmBuff : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FEHPCGMNBKH
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.TickBuff)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = IJKBBPLAMEF.TickBuff;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BKMMCBDKIPL JHMIBOOBGDB
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Counter)
					{
						return null;
					}
					return (BKMMCBDKIPL)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.Counter : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			[Obsolete]
			public OHDDODKMLMF.HAICCPHCJMB.BNKNONKAMGH OCDDHINCLBM
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.TrUpdate)
					{
						return null;
					}
					return (OHDDODKMLMF.HAICCPHCJMB.BNKNONKAMGH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.TrUpdate : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LBNFEEKLLMG ICNJCAACLLK
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.QuestTarget)
					{
						return null;
					}
					return (LBNFEEKLLMG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.QuestTarget : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			[Obsolete]
			public uint JKENOPCEFFC
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Fuel)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = IJKBBPLAMEF.Fuel;
				}
			}

			[GeneratedCode("protoc", null)]
			[Obsolete]
			[DebuggerNonUserCode]
			public IAAIIPFKNBD CACGPGKNONM
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Uav)
					{
						return null;
					}
					return (IAAIIPFKNBD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.Uav : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[Obsolete]
			[DebuggerNonUserCode]
			public FCBAIIPIBMH CPBCCELOMJJ
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Current)
					{
						return null;
					}
					return (FCBAIIPIBMH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.Current : IJKBBPLAMEF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int FBMJALKPMIK
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.TimeFreeze)
					{
						return 0;
					}
					return (int)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = IJKBBPLAMEF.TimeFreeze;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE KMAJHNNEGKF
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.AttrPack)
					{
						return null;
					}
					return (HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.AttrPack : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int EACNPMBLDPG
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.ActionState)
					{
						return 0;
					}
					return (int)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = IJKBBPLAMEF.ActionState;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IJANNLDNHMP CCDHPLPGNNC
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.RefreshBuff)
					{
						return null;
					}
					return (IJANNLDNHMP)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.RefreshBuff : IJKBBPLAMEF.None);
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AOGHKBBKKJA PKNPBBIHKJL
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.QuestCount)
					{
						return null;
					}
					return (AOGHKBBKKJA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.QuestCount : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[Obsolete]
			[DebuggerNonUserCode]
			public AOGHKBBKKJA.NFJBICJFHHL.MAMAGALNENF PAKAIKMKEBI
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.QuestCountUpdate)
					{
						return null;
					}
					return (AOGHKBBKKJA.NFJBICJFHHL.MAMAGALNENF)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.QuestCountUpdate : IJKBBPLAMEF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KFGGBNMINDH MLBFIPMPIIB
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.TimeFreezeValue)
					{
						return null;
					}
					return (KFGGBNMINDH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.TimeFreezeValue : IJKBBPLAMEF.None);
				}
			}

			[DebuggerNonUserCode]
			[Obsolete]
			[GeneratedCode("protoc", null)]
			public KFGGBNMINDH PCDKIACELCN
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.BeaconNum)
					{
						return null;
					}
					return (KFGGBNMINDH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.BeaconNum : IJKBBPLAMEF.None);
				}
			}

			[DebuggerNonUserCode]
			[Obsolete]
			[GeneratedCode("protoc", null)]
			public NCOGIGFMLJG.BGBGAHNLOEM.KFAELPFEJIJ GJNNJNMIMIJ
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.NewBeaconId)
					{
						return null;
					}
					return (NCOGIGFMLJG.BGBGAHNLOEM.KFAELPFEJIJ)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.NewBeaconId : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KFGGBNMINDH JEIKCAMJDDD
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.StateAction)
					{
						return null;
					}
					return (KFGGBNMINDH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.StateAction : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KFGGBNMINDH LNKHCJAGNPJ
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.FuncState)
					{
						return null;
					}
					return (KFGGBNMINDH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.FuncState : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OIOMFKJHHKK BKBOJJGDJMC
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.Quests)
					{
						return null;
					}
					return (OIOMFKJHHKK)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.Quests : IJKBBPLAMEF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AOGHKBBKKJA KKONIEAEAFC
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.QuestUpdate)
					{
						return null;
					}
					return (AOGHKBBKKJA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.QuestUpdate : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ECFHAPCIIDG
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.RevivePoint)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = IJKBBPLAMEF.RevivePoint;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC APBADAPCBIH
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.AssistNpc)
					{
						return null;
					}
					return (PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.AssistNpc : IJKBBPLAMEF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CNBHDHJFNKP MGPPBBEBIFC
			{
				get
				{
					if (FMJKOJJGBMA != IJKBBPLAMEF.DishBag)
					{
						return null;
					}
					return (CNBHDHJFNKP)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? IJKBBPLAMEF.DishBag : IJKBBPLAMEF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IJKBBPLAMEF OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = IJKBBPLAMEF.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (EEKPIJAHOFK != 0L)
				{
					num ^= EEKPIJAHOFK.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.All)
				{
					num ^= LIHJJMOOKNP.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Sync)
				{
					num ^= COLDJCAAFOG.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.AreaId)
				{
					num ^= IFAGJBMDIEC.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Leader)
				{
					num ^= NJPHIOHJBJJ.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.State)
				{
					num ^= BFNMHCFDELN.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Ip)
				{
					num ^= NBPPJHMEIBG.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.MaxProp)
				{
					num ^= KEEAGLCHGEK.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.CurrProp)
				{
					num ^= GKKILNPNIFD.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Bullet)
				{
					num ^= OKPIFHHGFAN.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Equips)
				{
					num ^= GJOCDJLDMNJ.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Bags)
				{
					num ^= JMHCNFGHNCJ.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Buff)
				{
					num ^= JECALPKCGAH.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.DispelBuff)
				{
					num ^= OBFMNGPKLEG.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.RmBuff)
				{
					num ^= LCLKLBLINLP.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TickBuff)
				{
					num ^= FEHPCGMNBKH.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Counter)
				{
					num ^= JHMIBOOBGDB.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TrUpdate)
				{
					num ^= OCDDHINCLBM.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestTarget)
				{
					num ^= ICNJCAACLLK.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Fuel)
				{
					num ^= JKENOPCEFFC.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Uav)
				{
					num ^= CACGPGKNONM.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Current)
				{
					num ^= CPBCCELOMJJ.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TimeFreeze)
				{
					num ^= FBMJALKPMIK.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.AttrPack)
				{
					num ^= KMAJHNNEGKF.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.ActionState)
				{
					num ^= EACNPMBLDPG.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.RefreshBuff)
				{
					num ^= CCDHPLPGNNC.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestCount)
				{
					num ^= PKNPBBIHKJL.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestCountUpdate)
				{
					num ^= PAKAIKMKEBI.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TimeFreezeValue)
				{
					num ^= MLBFIPMPIIB.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.BeaconNum)
				{
					num ^= PCDKIACELCN.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.NewBeaconId)
				{
					num ^= GJNNJNMIMIJ.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.StateAction)
				{
					num ^= JEIKCAMJDDD.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.FuncState)
				{
					num ^= LNKHCJAGNPJ.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Quests)
				{
					num ^= BKBOJJGDJMC.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestUpdate)
				{
					num ^= KKONIEAEAFC.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.RevivePoint)
				{
					num ^= ECFHAPCIIDG.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.AssistNpc)
				{
					num ^= APBADAPCBIH.GetHashCode();
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.DishBag)
				{
					num ^= MGPPBBEBIFC.GetHashCode();
				}
				num ^= (int)FMJKOJJGBMA;
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(IBFKLKEPDHF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
				{
					EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case IJKBBPLAMEF.All:
					if (LIHJJMOOKNP == null)
					{
						LIHJJMOOKNP = new GBDDENNDLIH();
					}
					LIHJJMOOKNP.MergeFrom(FAGMGGJEEDO.LIHJJMOOKNP);
					break;
				case IJKBBPLAMEF.Sync:
					if (COLDJCAAFOG == null)
					{
						COLDJCAAFOG = new AKBDGCIIOLM();
					}
					COLDJCAAFOG.MergeFrom(FAGMGGJEEDO.COLDJCAAFOG);
					break;
				case IJKBBPLAMEF.AreaId:
					IFAGJBMDIEC = FAGMGGJEEDO.IFAGJBMDIEC;
					break;
				case IJKBBPLAMEF.Leader:
					NJPHIOHJBJJ = FAGMGGJEEDO.NJPHIOHJBJJ;
					break;
				case IJKBBPLAMEF.State:
					BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
					break;
				case IJKBBPLAMEF.Ip:
					if (NBPPJHMEIBG == null)
					{
						NBPPJHMEIBG = new BEGFJNKLGDG();
					}
					NBPPJHMEIBG.MergeFrom(FAGMGGJEEDO.NBPPJHMEIBG);
					break;
				case IJKBBPLAMEF.MaxProp:
					if (KEEAGLCHGEK == null)
					{
						KEEAGLCHGEK = new PEDCMHDPNEP();
					}
					KEEAGLCHGEK.MergeFrom(FAGMGGJEEDO.KEEAGLCHGEK);
					break;
				case IJKBBPLAMEF.CurrProp:
					if (GKKILNPNIFD == null)
					{
						GKKILNPNIFD = new PEDCMHDPNEP();
					}
					GKKILNPNIFD.MergeFrom(FAGMGGJEEDO.GKKILNPNIFD);
					break;
				case IJKBBPLAMEF.Bullet:
					if (OKPIFHHGFAN == null)
					{
						OKPIFHHGFAN = new GAFKJDFDCBF();
					}
					OKPIFHHGFAN.MergeFrom(FAGMGGJEEDO.OKPIFHHGFAN);
					break;
				case IJKBBPLAMEF.Equips:
					if (GJOCDJLDMNJ == null)
					{
						GJOCDJLDMNJ = new JPOGFDNBHAP();
					}
					GJOCDJLDMNJ.MergeFrom(FAGMGGJEEDO.GJOCDJLDMNJ);
					break;
				case IJKBBPLAMEF.Bags:
					if (JMHCNFGHNCJ == null)
					{
						JMHCNFGHNCJ = new AAOGAKBJMDP.BHHMOKJPJHJ.HGHLOGIMDBJ();
					}
					JMHCNFGHNCJ.MergeFrom(FAGMGGJEEDO.JMHCNFGHNCJ);
					break;
				case IJKBBPLAMEF.Buff:
					if (JECALPKCGAH == null)
					{
						JECALPKCGAH = new BCPLHJFCHMC();
					}
					JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
					break;
				case IJKBBPLAMEF.DispelBuff:
					OBFMNGPKLEG = FAGMGGJEEDO.OBFMNGPKLEG;
					break;
				case IJKBBPLAMEF.RmBuff:
					if (LCLKLBLINLP == null)
					{
						LCLKLBLINLP = new FNLHEOGEFKA();
					}
					LCLKLBLINLP.MergeFrom(FAGMGGJEEDO.LCLKLBLINLP);
					break;
				case IJKBBPLAMEF.TickBuff:
					FEHPCGMNBKH = FAGMGGJEEDO.FEHPCGMNBKH;
					break;
				case IJKBBPLAMEF.Counter:
					if (JHMIBOOBGDB == null)
					{
						JHMIBOOBGDB = new BKMMCBDKIPL();
					}
					JHMIBOOBGDB.MergeFrom(FAGMGGJEEDO.JHMIBOOBGDB);
					break;
				case IJKBBPLAMEF.TrUpdate:
					if (OCDDHINCLBM == null)
					{
						OCDDHINCLBM = new OHDDODKMLMF.HAICCPHCJMB.BNKNONKAMGH();
					}
					OCDDHINCLBM.MergeFrom(FAGMGGJEEDO.OCDDHINCLBM);
					break;
				case IJKBBPLAMEF.QuestTarget:
					if (ICNJCAACLLK == null)
					{
						ICNJCAACLLK = new LBNFEEKLLMG();
					}
					ICNJCAACLLK.MergeFrom(FAGMGGJEEDO.ICNJCAACLLK);
					break;
				case IJKBBPLAMEF.Fuel:
					JKENOPCEFFC = FAGMGGJEEDO.JKENOPCEFFC;
					break;
				case IJKBBPLAMEF.Uav:
					if (CACGPGKNONM == null)
					{
						CACGPGKNONM = new IAAIIPFKNBD();
					}
					CACGPGKNONM.MergeFrom(FAGMGGJEEDO.CACGPGKNONM);
					break;
				case IJKBBPLAMEF.Current:
					if (CPBCCELOMJJ == null)
					{
						CPBCCELOMJJ = new FCBAIIPIBMH();
					}
					CPBCCELOMJJ.MergeFrom(FAGMGGJEEDO.CPBCCELOMJJ);
					break;
				case IJKBBPLAMEF.TimeFreeze:
					FBMJALKPMIK = FAGMGGJEEDO.FBMJALKPMIK;
					break;
				case IJKBBPLAMEF.AttrPack:
					if (KMAJHNNEGKF == null)
					{
						KMAJHNNEGKF = new HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE();
					}
					KMAJHNNEGKF.MergeFrom(FAGMGGJEEDO.KMAJHNNEGKF);
					break;
				case IJKBBPLAMEF.ActionState:
					EACNPMBLDPG = FAGMGGJEEDO.EACNPMBLDPG;
					break;
				case IJKBBPLAMEF.RefreshBuff:
					if (CCDHPLPGNNC == null)
					{
						CCDHPLPGNNC = new IJANNLDNHMP();
					}
					CCDHPLPGNNC.MergeFrom(FAGMGGJEEDO.CCDHPLPGNNC);
					break;
				case IJKBBPLAMEF.QuestCount:
					if (PKNPBBIHKJL == null)
					{
						PKNPBBIHKJL = new AOGHKBBKKJA();
					}
					PKNPBBIHKJL.MergeFrom(FAGMGGJEEDO.PKNPBBIHKJL);
					break;
				case IJKBBPLAMEF.QuestCountUpdate:
					if (PAKAIKMKEBI == null)
					{
						PAKAIKMKEBI = new AOGHKBBKKJA.NFJBICJFHHL.MAMAGALNENF();
					}
					PAKAIKMKEBI.MergeFrom(FAGMGGJEEDO.PAKAIKMKEBI);
					break;
				case IJKBBPLAMEF.TimeFreezeValue:
					if (MLBFIPMPIIB == null)
					{
						MLBFIPMPIIB = new KFGGBNMINDH();
					}
					MLBFIPMPIIB.MergeFrom(FAGMGGJEEDO.MLBFIPMPIIB);
					break;
				case IJKBBPLAMEF.BeaconNum:
					if (PCDKIACELCN == null)
					{
						PCDKIACELCN = new KFGGBNMINDH();
					}
					PCDKIACELCN.MergeFrom(FAGMGGJEEDO.PCDKIACELCN);
					break;
				case IJKBBPLAMEF.NewBeaconId:
					if (GJNNJNMIMIJ == null)
					{
						GJNNJNMIMIJ = new NCOGIGFMLJG.BGBGAHNLOEM.KFAELPFEJIJ();
					}
					GJNNJNMIMIJ.MergeFrom(FAGMGGJEEDO.GJNNJNMIMIJ);
					break;
				case IJKBBPLAMEF.StateAction:
					if (JEIKCAMJDDD == null)
					{
						JEIKCAMJDDD = new KFGGBNMINDH();
					}
					JEIKCAMJDDD.MergeFrom(FAGMGGJEEDO.JEIKCAMJDDD);
					break;
				case IJKBBPLAMEF.FuncState:
					if (LNKHCJAGNPJ == null)
					{
						LNKHCJAGNPJ = new KFGGBNMINDH();
					}
					LNKHCJAGNPJ.MergeFrom(FAGMGGJEEDO.LNKHCJAGNPJ);
					break;
				case IJKBBPLAMEF.Quests:
					if (BKBOJJGDJMC == null)
					{
						BKBOJJGDJMC = new OIOMFKJHHKK();
					}
					BKBOJJGDJMC.MergeFrom(FAGMGGJEEDO.BKBOJJGDJMC);
					break;
				case IJKBBPLAMEF.QuestUpdate:
					if (KKONIEAEAFC == null)
					{
						KKONIEAEAFC = new AOGHKBBKKJA();
					}
					KKONIEAEAFC.MergeFrom(FAGMGGJEEDO.KKONIEAEAFC);
					break;
				case IJKBBPLAMEF.RevivePoint:
					ECFHAPCIIDG = FAGMGGJEEDO.ECFHAPCIIDG;
					break;
				case IJKBBPLAMEF.AssistNpc:
					if (APBADAPCBIH == null)
					{
						APBADAPCBIH = new PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC();
					}
					APBADAPCBIH.MergeFrom(FAGMGGJEEDO.APBADAPCBIH);
					break;
				case IJKBBPLAMEF.DishBag:
					if (MGPPBBEBIFC == null)
					{
						MGPPBBEBIFC = new CNBHDHJFNKP();
					}
					MGPPBBEBIFC.MergeFrom(FAGMGGJEEDO.MGPPBBEBIFC);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IBFKLKEPDHF);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (EEKPIJAHOFK != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.All)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LIHJJMOOKNP);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Sync)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(COLDJCAAFOG);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.AreaId)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IFAGJBMDIEC);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Leader)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NJPHIOHJBJJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.State)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BFNMHCFDELN);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Ip)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NBPPJHMEIBG);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.MaxProp)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(KEEAGLCHGEK);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.CurrProp)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(GKKILNPNIFD);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Bullet)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(OKPIFHHGFAN);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Equips)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(GJOCDJLDMNJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Bags)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(JMHCNFGHNCJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Buff)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.DispelBuff)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(OBFMNGPKLEG);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.RmBuff)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(LCLKLBLINLP);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TickBuff)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(FEHPCGMNBKH);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Counter)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(JHMIBOOBGDB);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TrUpdate)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(OCDDHINCLBM);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestTarget)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(ICNJCAACLLK);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Fuel)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(JKENOPCEFFC);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Uav)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(CACGPGKNONM);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Current)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CPBCCELOMJJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TimeFreeze)
				{
					num += 2 + CodedOutputStream.ComputeInt32Size(FBMJALKPMIK);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.AttrPack)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(KMAJHNNEGKF);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.ActionState)
				{
					num += 2 + CodedOutputStream.ComputeInt32Size(EACNPMBLDPG);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.RefreshBuff)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(CCDHPLPGNNC);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestCount)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(PKNPBBIHKJL);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestCountUpdate)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(PAKAIKMKEBI);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TimeFreezeValue)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(MLBFIPMPIIB);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.BeaconNum)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(PCDKIACELCN);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.NewBeaconId)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(GJNNJNMIMIJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.StateAction)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(JEIKCAMJDDD);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.FuncState)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(LNKHCJAGNPJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Quests)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(BKBOJJGDJMC);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestUpdate)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(KKONIEAEAFC);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.RevivePoint)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(ECFHAPCIIDG);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.AssistNpc)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(APBADAPCBIH);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.DishBag)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(MGPPBBEBIFC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (EEKPIJAHOFK != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.All)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(LIHJJMOOKNP);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Sync)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(COLDJCAAFOG);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.AreaId)
				{
					PIDKCNDGKEF.WriteRawTag(80);
					PIDKCNDGKEF.WriteUInt32(IFAGJBMDIEC);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Leader)
				{
					PIDKCNDGKEF.WriteRawTag(88);
					PIDKCNDGKEF.WriteUInt32(NJPHIOHJBJJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.State)
				{
					PIDKCNDGKEF.WriteRawTag(96);
					PIDKCNDGKEF.WriteInt32(BFNMHCFDELN);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Current)
				{
					PIDKCNDGKEF.WriteRawTag(106);
					PIDKCNDGKEF.WriteMessage(CPBCCELOMJJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Ip)
				{
					PIDKCNDGKEF.WriteRawTag(114);
					PIDKCNDGKEF.WriteMessage(NBPPJHMEIBG);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.MaxProp)
				{
					PIDKCNDGKEF.WriteRawTag(122);
					PIDKCNDGKEF.WriteMessage(KEEAGLCHGEK);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.CurrProp)
				{
					PIDKCNDGKEF.WriteRawTag(130, 1);
					PIDKCNDGKEF.WriteMessage(GKKILNPNIFD);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Bullet)
				{
					PIDKCNDGKEF.WriteRawTag(138, 1);
					PIDKCNDGKEF.WriteMessage(OKPIFHHGFAN);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Equips)
				{
					PIDKCNDGKEF.WriteRawTag(146, 1);
					PIDKCNDGKEF.WriteMessage(GJOCDJLDMNJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Bags)
				{
					PIDKCNDGKEF.WriteRawTag(154, 1);
					PIDKCNDGKEF.WriteMessage(JMHCNFGHNCJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Buff)
				{
					PIDKCNDGKEF.WriteRawTag(162, 1);
					PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.DispelBuff)
				{
					PIDKCNDGKEF.WriteRawTag(168, 1);
					PIDKCNDGKEF.WriteUInt32(OBFMNGPKLEG);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Counter)
				{
					PIDKCNDGKEF.WriteRawTag(178, 1);
					PIDKCNDGKEF.WriteMessage(JHMIBOOBGDB);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TrUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(186, 1);
					PIDKCNDGKEF.WriteMessage(OCDDHINCLBM);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TickBuff)
				{
					PIDKCNDGKEF.WriteRawTag(192, 1);
					PIDKCNDGKEF.WriteUInt32(FEHPCGMNBKH);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.RmBuff)
				{
					PIDKCNDGKEF.WriteRawTag(202, 1);
					PIDKCNDGKEF.WriteMessage(LCLKLBLINLP);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestTarget)
				{
					PIDKCNDGKEF.WriteRawTag(242, 1);
					PIDKCNDGKEF.WriteMessage(ICNJCAACLLK);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Fuel)
				{
					PIDKCNDGKEF.WriteRawTag(248, 1);
					PIDKCNDGKEF.WriteUInt32(JKENOPCEFFC);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Uav)
				{
					PIDKCNDGKEF.WriteRawTag(130, 2);
					PIDKCNDGKEF.WriteMessage(CACGPGKNONM);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TimeFreeze)
				{
					PIDKCNDGKEF.WriteRawTag(136, 2);
					PIDKCNDGKEF.WriteInt32(FBMJALKPMIK);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.AttrPack)
				{
					PIDKCNDGKEF.WriteRawTag(146, 2);
					PIDKCNDGKEF.WriteMessage(KMAJHNNEGKF);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.ActionState)
				{
					PIDKCNDGKEF.WriteRawTag(152, 2);
					PIDKCNDGKEF.WriteInt32(EACNPMBLDPG);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.RefreshBuff)
				{
					PIDKCNDGKEF.WriteRawTag(162, 2);
					PIDKCNDGKEF.WriteMessage(CCDHPLPGNNC);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestCount)
				{
					PIDKCNDGKEF.WriteRawTag(170, 2);
					PIDKCNDGKEF.WriteMessage(PKNPBBIHKJL);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestCountUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(178, 2);
					PIDKCNDGKEF.WriteMessage(PAKAIKMKEBI);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.TimeFreezeValue)
				{
					PIDKCNDGKEF.WriteRawTag(186, 2);
					PIDKCNDGKEF.WriteMessage(MLBFIPMPIIB);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.BeaconNum)
				{
					PIDKCNDGKEF.WriteRawTag(194, 2);
					PIDKCNDGKEF.WriteMessage(PCDKIACELCN);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.NewBeaconId)
				{
					PIDKCNDGKEF.WriteRawTag(202, 2);
					PIDKCNDGKEF.WriteMessage(GJNNJNMIMIJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.StateAction)
				{
					PIDKCNDGKEF.WriteRawTag(210, 2);
					PIDKCNDGKEF.WriteMessage(JEIKCAMJDDD);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.FuncState)
				{
					PIDKCNDGKEF.WriteRawTag(218, 2);
					PIDKCNDGKEF.WriteMessage(LNKHCJAGNPJ);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.Quests)
				{
					PIDKCNDGKEF.WriteRawTag(226, 2);
					PIDKCNDGKEF.WriteMessage(BKBOJJGDJMC);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.QuestUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(234, 2);
					PIDKCNDGKEF.WriteMessage(KKONIEAEAFC);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.RevivePoint)
				{
					PIDKCNDGKEF.WriteRawTag(240, 2);
					PIDKCNDGKEF.WriteUInt32(ECFHAPCIIDG);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.AssistNpc)
				{
					PIDKCNDGKEF.WriteRawTag(250, 2);
					PIDKCNDGKEF.WriteMessage(APBADAPCBIH);
				}
				if (FMJKOJJGBMA == IJKBBPLAMEF.DishBag)
				{
					PIDKCNDGKEF.WriteRawTag(130, 3);
					PIDKCNDGKEF.WriteMessage(MGPPBBEBIFC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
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
					case 8u:
						EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
						break;
					case 18u:
					{
						GBDDENNDLIH gBDDENNDLIH = new GBDDENNDLIH();
						if (FMJKOJJGBMA == IJKBBPLAMEF.All)
						{
							gBDDENNDLIH.MergeFrom(LIHJJMOOKNP);
						}
						NJLELAOLJLP.ReadMessage(gBDDENNDLIH);
						LIHJJMOOKNP = gBDDENNDLIH;
						break;
					}
					case 26u:
					{
						AKBDGCIIOLM aKBDGCIIOLM = new AKBDGCIIOLM();
						if (FMJKOJJGBMA == IJKBBPLAMEF.Sync)
						{
							aKBDGCIIOLM.MergeFrom(COLDJCAAFOG);
						}
						NJLELAOLJLP.ReadMessage(aKBDGCIIOLM);
						COLDJCAAFOG = aKBDGCIIOLM;
						break;
					}
					case 80u:
						IFAGJBMDIEC = NJLELAOLJLP.ReadUInt32();
						break;
					case 88u:
						NJPHIOHJBJJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 96u:
						BFNMHCFDELN = NJLELAOLJLP.ReadInt32();
						break;
					case 106u:
					{
						FCBAIIPIBMH fCBAIIPIBMH = new FCBAIIPIBMH();
						if (FMJKOJJGBMA == IJKBBPLAMEF.Current)
						{
							fCBAIIPIBMH.MergeFrom(CPBCCELOMJJ);
						}
						NJLELAOLJLP.ReadMessage(fCBAIIPIBMH);
						CPBCCELOMJJ = fCBAIIPIBMH;
						break;
					}
					case 114u:
					{
						BEGFJNKLGDG bEGFJNKLGDG = new BEGFJNKLGDG();
						if (FMJKOJJGBMA == IJKBBPLAMEF.Ip)
						{
							bEGFJNKLGDG.MergeFrom(NBPPJHMEIBG);
						}
						NJLELAOLJLP.ReadMessage(bEGFJNKLGDG);
						NBPPJHMEIBG = bEGFJNKLGDG;
						break;
					}
					case 122u:
					{
						PEDCMHDPNEP pEDCMHDPNEP2 = new PEDCMHDPNEP();
						if (FMJKOJJGBMA == IJKBBPLAMEF.MaxProp)
						{
							pEDCMHDPNEP2.MergeFrom(KEEAGLCHGEK);
						}
						NJLELAOLJLP.ReadMessage(pEDCMHDPNEP2);
						KEEAGLCHGEK = pEDCMHDPNEP2;
						break;
					}
					case 130u:
					{
						PEDCMHDPNEP pEDCMHDPNEP = new PEDCMHDPNEP();
						if (FMJKOJJGBMA == IJKBBPLAMEF.CurrProp)
						{
							pEDCMHDPNEP.MergeFrom(GKKILNPNIFD);
						}
						NJLELAOLJLP.ReadMessage(pEDCMHDPNEP);
						GKKILNPNIFD = pEDCMHDPNEP;
						break;
					}
					case 138u:
					{
						GAFKJDFDCBF gAFKJDFDCBF = new GAFKJDFDCBF();
						if (FMJKOJJGBMA == IJKBBPLAMEF.Bullet)
						{
							gAFKJDFDCBF.MergeFrom(OKPIFHHGFAN);
						}
						NJLELAOLJLP.ReadMessage(gAFKJDFDCBF);
						OKPIFHHGFAN = gAFKJDFDCBF;
						break;
					}
					case 146u:
					{
						JPOGFDNBHAP jPOGFDNBHAP = new JPOGFDNBHAP();
						if (FMJKOJJGBMA == IJKBBPLAMEF.Equips)
						{
							jPOGFDNBHAP.MergeFrom(GJOCDJLDMNJ);
						}
						NJLELAOLJLP.ReadMessage(jPOGFDNBHAP);
						GJOCDJLDMNJ = jPOGFDNBHAP;
						break;
					}
					case 154u:
					{
						AAOGAKBJMDP.BHHMOKJPJHJ.HGHLOGIMDBJ hGHLOGIMDBJ = new AAOGAKBJMDP.BHHMOKJPJHJ.HGHLOGIMDBJ();
						if (FMJKOJJGBMA == IJKBBPLAMEF.Bags)
						{
							hGHLOGIMDBJ.MergeFrom(JMHCNFGHNCJ);
						}
						NJLELAOLJLP.ReadMessage(hGHLOGIMDBJ);
						JMHCNFGHNCJ = hGHLOGIMDBJ;
						break;
					}
					case 162u:
					{
						BCPLHJFCHMC bCPLHJFCHMC = new BCPLHJFCHMC();
						if (FMJKOJJGBMA == IJKBBPLAMEF.Buff)
						{
							bCPLHJFCHMC.MergeFrom(JECALPKCGAH);
						}
						NJLELAOLJLP.ReadMessage(bCPLHJFCHMC);
						JECALPKCGAH = bCPLHJFCHMC;
						break;
					}
					case 168u:
						OBFMNGPKLEG = NJLELAOLJLP.ReadUInt32();
						break;
					case 178u:
					{
						BKMMCBDKIPL bKMMCBDKIPL = new BKMMCBDKIPL();
						if (FMJKOJJGBMA == IJKBBPLAMEF.Counter)
						{
							bKMMCBDKIPL.MergeFrom(JHMIBOOBGDB);
						}
						NJLELAOLJLP.ReadMessage(bKMMCBDKIPL);
						JHMIBOOBGDB = bKMMCBDKIPL;
						break;
					}
					case 186u:
					{
						OHDDODKMLMF.HAICCPHCJMB.BNKNONKAMGH bNKNONKAMGH = new OHDDODKMLMF.HAICCPHCJMB.BNKNONKAMGH();
						if (FMJKOJJGBMA == IJKBBPLAMEF.TrUpdate)
						{
							bNKNONKAMGH.MergeFrom(OCDDHINCLBM);
						}
						NJLELAOLJLP.ReadMessage(bNKNONKAMGH);
						OCDDHINCLBM = bNKNONKAMGH;
						break;
					}
					case 192u:
						FEHPCGMNBKH = NJLELAOLJLP.ReadUInt32();
						break;
					case 202u:
					{
						FNLHEOGEFKA fNLHEOGEFKA = new FNLHEOGEFKA();
						if (FMJKOJJGBMA == IJKBBPLAMEF.RmBuff)
						{
							fNLHEOGEFKA.MergeFrom(LCLKLBLINLP);
						}
						NJLELAOLJLP.ReadMessage(fNLHEOGEFKA);
						LCLKLBLINLP = fNLHEOGEFKA;
						break;
					}
					case 242u:
					{
						LBNFEEKLLMG lBNFEEKLLMG = new LBNFEEKLLMG();
						if (FMJKOJJGBMA == IJKBBPLAMEF.QuestTarget)
						{
							lBNFEEKLLMG.MergeFrom(ICNJCAACLLK);
						}
						NJLELAOLJLP.ReadMessage(lBNFEEKLLMG);
						ICNJCAACLLK = lBNFEEKLLMG;
						break;
					}
					case 248u:
						JKENOPCEFFC = NJLELAOLJLP.ReadUInt32();
						break;
					case 258u:
					{
						IAAIIPFKNBD iAAIIPFKNBD = new IAAIIPFKNBD();
						if (FMJKOJJGBMA == IJKBBPLAMEF.Uav)
						{
							iAAIIPFKNBD.MergeFrom(CACGPGKNONM);
						}
						NJLELAOLJLP.ReadMessage(iAAIIPFKNBD);
						CACGPGKNONM = iAAIIPFKNBD;
						break;
					}
					case 264u:
						FBMJALKPMIK = NJLELAOLJLP.ReadInt32();
						break;
					case 274u:
					{
						HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE nPGCAFNECLE = new HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE();
						if (FMJKOJJGBMA == IJKBBPLAMEF.AttrPack)
						{
							nPGCAFNECLE.MergeFrom(KMAJHNNEGKF);
						}
						NJLELAOLJLP.ReadMessage(nPGCAFNECLE);
						KMAJHNNEGKF = nPGCAFNECLE;
						break;
					}
					case 280u:
						EACNPMBLDPG = NJLELAOLJLP.ReadInt32();
						break;
					case 290u:
					{
						IJANNLDNHMP iJANNLDNHMP = new IJANNLDNHMP();
						if (FMJKOJJGBMA == IJKBBPLAMEF.RefreshBuff)
						{
							iJANNLDNHMP.MergeFrom(CCDHPLPGNNC);
						}
						NJLELAOLJLP.ReadMessage(iJANNLDNHMP);
						CCDHPLPGNNC = iJANNLDNHMP;
						break;
					}
					case 298u:
					{
						AOGHKBBKKJA aOGHKBBKKJA2 = new AOGHKBBKKJA();
						if (FMJKOJJGBMA == IJKBBPLAMEF.QuestCount)
						{
							aOGHKBBKKJA2.MergeFrom(PKNPBBIHKJL);
						}
						NJLELAOLJLP.ReadMessage(aOGHKBBKKJA2);
						PKNPBBIHKJL = aOGHKBBKKJA2;
						break;
					}
					case 306u:
					{
						AOGHKBBKKJA.NFJBICJFHHL.MAMAGALNENF mAMAGALNENF = new AOGHKBBKKJA.NFJBICJFHHL.MAMAGALNENF();
						if (FMJKOJJGBMA == IJKBBPLAMEF.QuestCountUpdate)
						{
							mAMAGALNENF.MergeFrom(PAKAIKMKEBI);
						}
						NJLELAOLJLP.ReadMessage(mAMAGALNENF);
						PAKAIKMKEBI = mAMAGALNENF;
						break;
					}
					case 314u:
					{
						KFGGBNMINDH kFGGBNMINDH4 = new KFGGBNMINDH();
						if (FMJKOJJGBMA == IJKBBPLAMEF.TimeFreezeValue)
						{
							kFGGBNMINDH4.MergeFrom(MLBFIPMPIIB);
						}
						NJLELAOLJLP.ReadMessage(kFGGBNMINDH4);
						MLBFIPMPIIB = kFGGBNMINDH4;
						break;
					}
					case 322u:
					{
						KFGGBNMINDH kFGGBNMINDH3 = new KFGGBNMINDH();
						if (FMJKOJJGBMA == IJKBBPLAMEF.BeaconNum)
						{
							kFGGBNMINDH3.MergeFrom(PCDKIACELCN);
						}
						NJLELAOLJLP.ReadMessage(kFGGBNMINDH3);
						PCDKIACELCN = kFGGBNMINDH3;
						break;
					}
					case 330u:
					{
						NCOGIGFMLJG.BGBGAHNLOEM.KFAELPFEJIJ kFAELPFEJIJ = new NCOGIGFMLJG.BGBGAHNLOEM.KFAELPFEJIJ();
						if (FMJKOJJGBMA == IJKBBPLAMEF.NewBeaconId)
						{
							kFAELPFEJIJ.MergeFrom(GJNNJNMIMIJ);
						}
						NJLELAOLJLP.ReadMessage(kFAELPFEJIJ);
						GJNNJNMIMIJ = kFAELPFEJIJ;
						break;
					}
					case 338u:
					{
						KFGGBNMINDH kFGGBNMINDH2 = new KFGGBNMINDH();
						if (FMJKOJJGBMA == IJKBBPLAMEF.StateAction)
						{
							kFGGBNMINDH2.MergeFrom(JEIKCAMJDDD);
						}
						NJLELAOLJLP.ReadMessage(kFGGBNMINDH2);
						JEIKCAMJDDD = kFGGBNMINDH2;
						break;
					}
					case 346u:
					{
						KFGGBNMINDH kFGGBNMINDH = new KFGGBNMINDH();
						if (FMJKOJJGBMA == IJKBBPLAMEF.FuncState)
						{
							kFGGBNMINDH.MergeFrom(LNKHCJAGNPJ);
						}
						NJLELAOLJLP.ReadMessage(kFGGBNMINDH);
						LNKHCJAGNPJ = kFGGBNMINDH;
						break;
					}
					case 354u:
					{
						OIOMFKJHHKK oIOMFKJHHKK = new OIOMFKJHHKK();
						if (FMJKOJJGBMA == IJKBBPLAMEF.Quests)
						{
							oIOMFKJHHKK.MergeFrom(BKBOJJGDJMC);
						}
						NJLELAOLJLP.ReadMessage(oIOMFKJHHKK);
						BKBOJJGDJMC = oIOMFKJHHKK;
						break;
					}
					case 362u:
					{
						AOGHKBBKKJA aOGHKBBKKJA = new AOGHKBBKKJA();
						if (FMJKOJJGBMA == IJKBBPLAMEF.QuestUpdate)
						{
							aOGHKBBKKJA.MergeFrom(KKONIEAEAFC);
						}
						NJLELAOLJLP.ReadMessage(aOGHKBBKKJA);
						KKONIEAEAFC = aOGHKBBKKJA;
						break;
					}
					case 368u:
						ECFHAPCIIDG = NJLELAOLJLP.ReadUInt32();
						break;
					case 378u:
					{
						PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC iMHMOIGOLNC = new PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC();
						if (FMJKOJJGBMA == IJKBBPLAMEF.AssistNpc)
						{
							iMHMOIGOLNC.MergeFrom(APBADAPCBIH);
						}
						NJLELAOLJLP.ReadMessage(iMHMOIGOLNC);
						APBADAPCBIH = iMHMOIGOLNC;
						break;
					}
					case 386u:
					{
						CNBHDHJFNKP cNBHDHJFNKP = new CNBHDHJFNKP();
						if (FMJKOJJGBMA == IJKBBPLAMEF.DishBag)
						{
							cNBHDHJFNKP.MergeFrom(MGPPBBEBIFC);
						}
						NJLELAOLJLP.ReadMessage(cNBHDHJFNKP);
						MGPPBBEBIFC = cNBHDHJFNKP;
						break;
					}
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IBFKLKEPDHF Clone()
			{
				return new IBFKLKEPDHF(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(IBFKLKEPDHF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
				{
					return false;
				}
				if (!object.Equals(LIHJJMOOKNP, FAGMGGJEEDO.LIHJJMOOKNP))
				{
					return false;
				}
				if (!object.Equals(COLDJCAAFOG, FAGMGGJEEDO.COLDJCAAFOG))
				{
					return false;
				}
				if (IFAGJBMDIEC != FAGMGGJEEDO.IFAGJBMDIEC)
				{
					return false;
				}
				if (NJPHIOHJBJJ != FAGMGGJEEDO.NJPHIOHJBJJ)
				{
					return false;
				}
				if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
				{
					return false;
				}
				if (!object.Equals(NBPPJHMEIBG, FAGMGGJEEDO.NBPPJHMEIBG))
				{
					return false;
				}
				if (!object.Equals(KEEAGLCHGEK, FAGMGGJEEDO.KEEAGLCHGEK))
				{
					return false;
				}
				if (!object.Equals(GKKILNPNIFD, FAGMGGJEEDO.GKKILNPNIFD))
				{
					return false;
				}
				if (!object.Equals(OKPIFHHGFAN, FAGMGGJEEDO.OKPIFHHGFAN))
				{
					return false;
				}
				if (!object.Equals(GJOCDJLDMNJ, FAGMGGJEEDO.GJOCDJLDMNJ))
				{
					return false;
				}
				if (!object.Equals(JMHCNFGHNCJ, FAGMGGJEEDO.JMHCNFGHNCJ))
				{
					return false;
				}
				if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
				{
					return false;
				}
				if (OBFMNGPKLEG != FAGMGGJEEDO.OBFMNGPKLEG)
				{
					return false;
				}
				if (!object.Equals(LCLKLBLINLP, FAGMGGJEEDO.LCLKLBLINLP))
				{
					return false;
				}
				if (FEHPCGMNBKH != FAGMGGJEEDO.FEHPCGMNBKH)
				{
					return false;
				}
				if (!object.Equals(JHMIBOOBGDB, FAGMGGJEEDO.JHMIBOOBGDB))
				{
					return false;
				}
				if (!object.Equals(OCDDHINCLBM, FAGMGGJEEDO.OCDDHINCLBM))
				{
					return false;
				}
				if (!object.Equals(ICNJCAACLLK, FAGMGGJEEDO.ICNJCAACLLK))
				{
					return false;
				}
				if (JKENOPCEFFC != FAGMGGJEEDO.JKENOPCEFFC)
				{
					return false;
				}
				if (!object.Equals(CACGPGKNONM, FAGMGGJEEDO.CACGPGKNONM))
				{
					return false;
				}
				if (!object.Equals(CPBCCELOMJJ, FAGMGGJEEDO.CPBCCELOMJJ))
				{
					return false;
				}
				if (FBMJALKPMIK != FAGMGGJEEDO.FBMJALKPMIK)
				{
					return false;
				}
				if (!object.Equals(KMAJHNNEGKF, FAGMGGJEEDO.KMAJHNNEGKF))
				{
					return false;
				}
				if (EACNPMBLDPG != FAGMGGJEEDO.EACNPMBLDPG)
				{
					return false;
				}
				if (!object.Equals(CCDHPLPGNNC, FAGMGGJEEDO.CCDHPLPGNNC))
				{
					return false;
				}
				if (!object.Equals(PKNPBBIHKJL, FAGMGGJEEDO.PKNPBBIHKJL))
				{
					return false;
				}
				if (!object.Equals(PAKAIKMKEBI, FAGMGGJEEDO.PAKAIKMKEBI))
				{
					return false;
				}
				if (!object.Equals(MLBFIPMPIIB, FAGMGGJEEDO.MLBFIPMPIIB))
				{
					return false;
				}
				if (!object.Equals(PCDKIACELCN, FAGMGGJEEDO.PCDKIACELCN))
				{
					return false;
				}
				if (!object.Equals(GJNNJNMIMIJ, FAGMGGJEEDO.GJNNJNMIMIJ))
				{
					return false;
				}
				if (!object.Equals(JEIKCAMJDDD, FAGMGGJEEDO.JEIKCAMJDDD))
				{
					return false;
				}
				if (!object.Equals(LNKHCJAGNPJ, FAGMGGJEEDO.LNKHCJAGNPJ))
				{
					return false;
				}
				if (!object.Equals(BKBOJJGDJMC, FAGMGGJEEDO.BKBOJJGDJMC))
				{
					return false;
				}
				if (!object.Equals(KKONIEAEAFC, FAGMGGJEEDO.KKONIEAEAFC))
				{
					return false;
				}
				if (ECFHAPCIIDG != FAGMGGJEEDO.ECFHAPCIIDG)
				{
					return false;
				}
				if (!object.Equals(APBADAPCBIH, FAGMGGJEEDO.APBADAPCBIH))
				{
					return false;
				}
				if (!object.Equals(MGPPBBEBIFC, FAGMGGJEEDO.MGPPBBEBIFC))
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
			public IBFKLKEPDHF()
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
			public IBFKLKEPDHF(IBFKLKEPDHF FAGMGGJEEDO)
				: this()
			{
				BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case IJKBBPLAMEF.All:
					LIHJJMOOKNP = FAGMGGJEEDO.LIHJJMOOKNP.Clone();
					break;
				case IJKBBPLAMEF.Sync:
					COLDJCAAFOG = FAGMGGJEEDO.COLDJCAAFOG.Clone();
					break;
				case IJKBBPLAMEF.AreaId:
					IFAGJBMDIEC = FAGMGGJEEDO.IFAGJBMDIEC;
					break;
				case IJKBBPLAMEF.Leader:
					NJPHIOHJBJJ = FAGMGGJEEDO.NJPHIOHJBJJ;
					break;
				case IJKBBPLAMEF.State:
					BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
					break;
				case IJKBBPLAMEF.Ip:
					NBPPJHMEIBG = FAGMGGJEEDO.NBPPJHMEIBG.Clone();
					break;
				case IJKBBPLAMEF.MaxProp:
					KEEAGLCHGEK = FAGMGGJEEDO.KEEAGLCHGEK.Clone();
					break;
				case IJKBBPLAMEF.CurrProp:
					GKKILNPNIFD = FAGMGGJEEDO.GKKILNPNIFD.Clone();
					break;
				case IJKBBPLAMEF.Bullet:
					OKPIFHHGFAN = FAGMGGJEEDO.OKPIFHHGFAN.Clone();
					break;
				case IJKBBPLAMEF.Equips:
					GJOCDJLDMNJ = FAGMGGJEEDO.GJOCDJLDMNJ.Clone();
					break;
				case IJKBBPLAMEF.Bags:
					JMHCNFGHNCJ = FAGMGGJEEDO.JMHCNFGHNCJ.Clone();
					break;
				case IJKBBPLAMEF.Buff:
					JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH.Clone();
					break;
				case IJKBBPLAMEF.DispelBuff:
					OBFMNGPKLEG = FAGMGGJEEDO.OBFMNGPKLEG;
					break;
				case IJKBBPLAMEF.RmBuff:
					LCLKLBLINLP = FAGMGGJEEDO.LCLKLBLINLP.Clone();
					break;
				case IJKBBPLAMEF.TickBuff:
					FEHPCGMNBKH = FAGMGGJEEDO.FEHPCGMNBKH;
					break;
				case IJKBBPLAMEF.Counter:
					JHMIBOOBGDB = FAGMGGJEEDO.JHMIBOOBGDB.Clone();
					break;
				case IJKBBPLAMEF.TrUpdate:
					OCDDHINCLBM = FAGMGGJEEDO.OCDDHINCLBM.Clone();
					break;
				case IJKBBPLAMEF.QuestTarget:
					ICNJCAACLLK = FAGMGGJEEDO.ICNJCAACLLK.Clone();
					break;
				case IJKBBPLAMEF.Fuel:
					JKENOPCEFFC = FAGMGGJEEDO.JKENOPCEFFC;
					break;
				case IJKBBPLAMEF.Uav:
					CACGPGKNONM = FAGMGGJEEDO.CACGPGKNONM.Clone();
					break;
				case IJKBBPLAMEF.Current:
					CPBCCELOMJJ = FAGMGGJEEDO.CPBCCELOMJJ.Clone();
					break;
				case IJKBBPLAMEF.TimeFreeze:
					FBMJALKPMIK = FAGMGGJEEDO.FBMJALKPMIK;
					break;
				case IJKBBPLAMEF.AttrPack:
					KMAJHNNEGKF = FAGMGGJEEDO.KMAJHNNEGKF.Clone();
					break;
				case IJKBBPLAMEF.ActionState:
					EACNPMBLDPG = FAGMGGJEEDO.EACNPMBLDPG;
					break;
				case IJKBBPLAMEF.RefreshBuff:
					CCDHPLPGNNC = FAGMGGJEEDO.CCDHPLPGNNC.Clone();
					break;
				case IJKBBPLAMEF.QuestCount:
					PKNPBBIHKJL = FAGMGGJEEDO.PKNPBBIHKJL.Clone();
					break;
				case IJKBBPLAMEF.QuestCountUpdate:
					PAKAIKMKEBI = FAGMGGJEEDO.PAKAIKMKEBI.Clone();
					break;
				case IJKBBPLAMEF.TimeFreezeValue:
					MLBFIPMPIIB = FAGMGGJEEDO.MLBFIPMPIIB.Clone();
					break;
				case IJKBBPLAMEF.BeaconNum:
					PCDKIACELCN = FAGMGGJEEDO.PCDKIACELCN.Clone();
					break;
				case IJKBBPLAMEF.NewBeaconId:
					GJNNJNMIMIJ = FAGMGGJEEDO.GJNNJNMIMIJ.Clone();
					break;
				case IJKBBPLAMEF.StateAction:
					JEIKCAMJDDD = FAGMGGJEEDO.JEIKCAMJDDD.Clone();
					break;
				case IJKBBPLAMEF.FuncState:
					LNKHCJAGNPJ = FAGMGGJEEDO.LNKHCJAGNPJ.Clone();
					break;
				case IJKBBPLAMEF.Quests:
					BKBOJJGDJMC = FAGMGGJEEDO.BKBOJJGDJMC.Clone();
					break;
				case IJKBBPLAMEF.QuestUpdate:
					KKONIEAEAFC = FAGMGGJEEDO.KKONIEAEAFC.Clone();
					break;
				case IJKBBPLAMEF.RevivePoint:
					ECFHAPCIIDG = FAGMGGJEEDO.ECFHAPCIIDG;
					break;
				case IJKBBPLAMEF.AssistNpc:
					APBADAPCBIH = FAGMGGJEEDO.APBADAPCBIH.Clone();
					break;
				case IJKBBPLAMEF.DishBag:
					MGPPBBEBIFC = FAGMGGJEEDO.MGPPBBEBIFC.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class OIOMFKJHHKK : IMessage<OIOMFKJHHKK>, IMessage, IEquatable<OIOMFKJHHKK>, IDeepCloneable<OIOMFKJHHKK>, IBufferMessage
		{
			private static readonly MessageParser<OIOMFKJHHKK> MMNJJHHIGGP = new MessageParser<OIOMFKJHHKK>(() => new OIOMFKJHHKK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HKGBIMMJFME = 1;

			private static readonly FieldCodec<AOGHKBBKKJA> JPGGFCGHLMJ = FieldCodec.ForMessage(10u, AOGHKBBKKJA.IDHIIDONIOL);

			private readonly RepeatedField<AOGHKBBKKJA> EJLBNPGPJAF = new RepeatedField<AOGHKBBKKJA>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<OIOMFKJHHKK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<AOGHKBBKKJA> BKBOJJGDJMC => EJLBNPGPJAF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += EJLBNPGPJAF.CalculateSize(JPGGFCGHLMJ);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(OIOMFKJHHKK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					EJLBNPGPJAF.Add(FAGMGGJEEDO.EJLBNPGPJAF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OIOMFKJHHKK Clone()
			{
				return new OIOMFKJHHKK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(OIOMFKJHHKK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!EJLBNPGPJAF.Equals(FAGMGGJEEDO.EJLBNPGPJAF))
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						EJLBNPGPJAF.AddEntriesFrom(ref NJLELAOLJLP, JPGGFCGHLMJ);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OIOMFKJHHKK(OIOMFKJHHKK FAGMGGJEEDO)
				: this()
			{
				EJLBNPGPJAF = FAGMGGJEEDO.EJLBNPGPJAF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OIOMFKJHHKK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				EJLBNPGPJAF.WriteTo(ref PIDKCNDGKEF, JPGGFCGHLMJ);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= EJLBNPGPJAF.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OIOMFKJHHKK()
			{
			}
		}

		public sealed class IJANNLDNHMP : IMessage<IJANNLDNHMP>, IMessage, IEquatable<IJANNLDNHMP>, IDeepCloneable<IJANNLDNHMP>, IBufferMessage
		{
			private static readonly MessageParser<IJANNLDNHMP> MMNJJHHIGGP = new MessageParser<IJANNLDNHMP>(() => new IJANNLDNHMP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OAGMJJIGLHF = 1;

			private uint EMPOALIKOMG;

			public const int NBOOAHDCEKD = 2;

			private uint EHCKIMFKAOK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<IJANNLDNHMP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MCECGOJNAPA
			{
				get
				{
					return EMPOALIKOMG;
				}
				set
				{
					EMPOALIKOMG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HBLLANIANHO
			{
				get
				{
					return EHCKIMFKAOK;
				}
				set
				{
					EHCKIMFKAOK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IJANNLDNHMP Clone()
			{
				return new IJANNLDNHMP(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IJANNLDNHMP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(IJANNLDNHMP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MCECGOJNAPA != 0)
					{
						MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
					}
					if (FAGMGGJEEDO.HBLLANIANHO != 0)
					{
						HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IJANNLDNHMP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
				{
					return false;
				}
				if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
					case 8u:
						MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						HBLLANIANHO = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (MCECGOJNAPA != 0)
				{
					num ^= MCECGOJNAPA.GetHashCode();
				}
				if (HBLLANIANHO != 0)
				{
					num ^= HBLLANIANHO.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MCECGOJNAPA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
				}
				if (HBLLANIANHO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(HBLLANIANHO);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IJANNLDNHMP()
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
			public int CalculateSize()
			{
				int num = 0;
				if (MCECGOJNAPA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
				}
				if (HBLLANIANHO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HBLLANIANHO);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IJANNLDNHMP(IJANNLDNHMP FAGMGGJEEDO)
				: this()
			{
				EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
				EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class FNLHEOGEFKA : IMessage<FNLHEOGEFKA>, IMessage, IEquatable<FNLHEOGEFKA>, IDeepCloneable<FNLHEOGEFKA>, IBufferMessage
		{
			private static readonly MessageParser<FNLHEOGEFKA> MMNJJHHIGGP = new MessageParser<FNLHEOGEFKA>(() => new FNLHEOGEFKA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IFPHAMDFPIK = 1;

			private uint DCGIOPDAHED;

			public const int MBKDANLEPDK = 2;

			private int GCMIOPOCHGH;

			public const int NBOOAHDCEKD = 3;

			private uint EHCKIMFKAOK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FNLHEOGEFKA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OBFMNGPKLEG
			{
				get
				{
					return DCGIOPDAHED;
				}
				set
				{
					DCGIOPDAHED = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int NLCEOGLCJCH
			{
				get
				{
					return GCMIOPOCHGH;
				}
				set
				{
					GCMIOPOCHGH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HBLLANIANHO
			{
				get
				{
					return EHCKIMFKAOK;
				}
				set
				{
					EHCKIMFKAOK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(FNLHEOGEFKA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OBFMNGPKLEG != FAGMGGJEEDO.OBFMNGPKLEG)
				{
					return false;
				}
				if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
				{
					return false;
				}
				if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FNLHEOGEFKA Clone()
			{
				return new FNLHEOGEFKA(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FNLHEOGEFKA()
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (OBFMNGPKLEG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OBFMNGPKLEG);
				}
				if (NLCEOGLCJCH != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
				}
				if (HBLLANIANHO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HBLLANIANHO);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OBFMNGPKLEG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OBFMNGPKLEG);
				}
				if (NLCEOGLCJCH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
				}
				if (HBLLANIANHO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(HBLLANIANHO);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FNLHEOGEFKA);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (OBFMNGPKLEG != 0)
				{
					num ^= OBFMNGPKLEG.GetHashCode();
				}
				if (NLCEOGLCJCH != 0)
				{
					num ^= NLCEOGLCJCH.GetHashCode();
				}
				if (HBLLANIANHO != 0)
				{
					num ^= HBLLANIANHO.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(FNLHEOGEFKA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OBFMNGPKLEG != 0)
					{
						OBFMNGPKLEG = FAGMGGJEEDO.OBFMNGPKLEG;
					}
					if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
					{
						NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
					}
					if (FAGMGGJEEDO.HBLLANIANHO != 0)
					{
						HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FNLHEOGEFKA(FNLHEOGEFKA FAGMGGJEEDO)
				: this()
			{
				DCGIOPDAHED = FAGMGGJEEDO.DCGIOPDAHED;
				GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
				EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						OBFMNGPKLEG = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						HBLLANIANHO = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		[Obsolete]
		public sealed class IAAIIPFKNBD : IMessage<IAAIIPFKNBD>, IMessage, IEquatable<IAAIIPFKNBD>, IDeepCloneable<IAAIIPFKNBD>, IBufferMessage
		{
			private static readonly MessageParser<IAAIIPFKNBD> MMNJJHHIGGP = new MessageParser<IAAIIPFKNBD>(() => new IAAIIPFKNBD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NPKLAHMNFOC = 1;

			private uint AACEEMADAMI;

			public const int MBKDANLEPDK = 2;

			private int GCMIOPOCHGH;

			public const int NKPBEELGDOC = 3;

			private uint DLMAGDAGBEE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IAAIIPFKNBD> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JKENOPCEFFC
			{
				get
				{
					return AACEEMADAMI;
				}
				set
				{
					AACEEMADAMI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int NLCEOGLCJCH
			{
				get
				{
					return GCMIOPOCHGH;
				}
				set
				{
					GCMIOPOCHGH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GJFKAOAFPGN
			{
				get
				{
					return DLMAGDAGBEE;
				}
				set
				{
					DLMAGDAGBEE = value;
				}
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
					case 8u:
						JKENOPCEFFC = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						GJFKAOAFPGN = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IAAIIPFKNBD(IAAIIPFKNBD FAGMGGJEEDO)
				: this()
			{
				AACEEMADAMI = FAGMGGJEEDO.AACEEMADAMI;
				GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
				DLMAGDAGBEE = FAGMGGJEEDO.DLMAGDAGBEE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (JKENOPCEFFC != 0)
				{
					num ^= JKENOPCEFFC.GetHashCode();
				}
				if (NLCEOGLCJCH != 0)
				{
					num ^= NLCEOGLCJCH.GetHashCode();
				}
				if (GJFKAOAFPGN != 0)
				{
					num ^= GJFKAOAFPGN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IAAIIPFKNBD()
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IAAIIPFKNBD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JKENOPCEFFC != FAGMGGJEEDO.JKENOPCEFFC)
				{
					return false;
				}
				if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
				{
					return false;
				}
				if (GJFKAOAFPGN != FAGMGGJEEDO.GJFKAOAFPGN)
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
				if (JKENOPCEFFC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JKENOPCEFFC);
				}
				if (NLCEOGLCJCH != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
				}
				if (GJFKAOAFPGN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GJFKAOAFPGN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IAAIIPFKNBD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JKENOPCEFFC != 0)
					{
						JKENOPCEFFC = FAGMGGJEEDO.JKENOPCEFFC;
					}
					if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
					{
						NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
					}
					if (FAGMGGJEEDO.GJFKAOAFPGN != 0)
					{
						GJFKAOAFPGN = FAGMGGJEEDO.GJFKAOAFPGN;
					}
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IAAIIPFKNBD);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IAAIIPFKNBD Clone()
			{
				return new IAAIIPFKNBD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (JKENOPCEFFC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(JKENOPCEFFC);
				}
				if (NLCEOGLCJCH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
				}
				if (GJFKAOAFPGN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(GJFKAOAFPGN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class GAFKJDFDCBF : IMessage<GAFKJDFDCBF>, IMessage, IEquatable<GAFKJDFDCBF>, IDeepCloneable<GAFKJDFDCBF>, IBufferMessage
		{
			private static readonly MessageParser<GAFKJDFDCBF> MMNJJHHIGGP = new MessageParser<GAFKJDFDCBF>(() => new GAFKJDFDCBF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int FFDGBFNLDNE = 2;

			private uint DBEBALPKLMK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GAFKJDFDCBF> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BJHIGAPDGBP
			{
				get
				{
					return NAJBBPEDLOM;
				}
				set
				{
					NAJBBPEDLOM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OKPIFHHGFAN
			{
				get
				{
					return DBEBALPKLMK;
				}
				set
				{
					DBEBALPKLMK = value;
				}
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						OKPIFHHGFAN = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(GAFKJDFDCBF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.OKPIFHHGFAN != 0)
					{
						OKPIFHHGFAN = FAGMGGJEEDO.OKPIFHHGFAN;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GAFKJDFDCBF()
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
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (OKPIFHHGFAN != 0)
				{
					num ^= OKPIFHHGFAN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GAFKJDFDCBF);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GAFKJDFDCBF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				if (OKPIFHHGFAN != FAGMGGJEEDO.OKPIFHHGFAN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (OKPIFHHGFAN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OKPIFHHGFAN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GAFKJDFDCBF(GAFKJDFDCBF FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				DBEBALPKLMK = FAGMGGJEEDO.DBEBALPKLMK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GAFKJDFDCBF Clone()
			{
				return new GAFKJDFDCBF(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (OKPIFHHGFAN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OKPIFHHGFAN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
		}

		public sealed class BEGFJNKLGDG : IMessage<BEGFJNKLGDG>, IMessage, IEquatable<BEGFJNKLGDG>, IDeepCloneable<BEGFJNKLGDG>, IBufferMessage
		{
			private static readonly MessageParser<BEGFJNKLGDG> MMNJJHHIGGP = new MessageParser<BEGFJNKLGDG>(() => new BEGFJNKLGDG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int DONENAMGJOF = 2;

			private InheritProperty OKAHPFHGICI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BEGFJNKLGDG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BJHIGAPDGBP
			{
				get
				{
					return NAJBBPEDLOM;
				}
				set
				{
					NAJBBPEDLOM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public InheritProperty NBPPJHMEIBG
			{
				get
				{
					return OKAHPFHGICI;
				}
				set
				{
					OKAHPFHGICI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BEGFJNKLGDG Clone()
			{
				return new BEGFJNKLGDG(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (OKAHPFHGICI != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NBPPJHMEIBG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						if (OKAHPFHGICI == null)
						{
							NBPPJHMEIBG = new InheritProperty();
						}
						NJLELAOLJLP.ReadMessage(NBPPJHMEIBG);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BEGFJNKLGDG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BEGFJNKLGDG()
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
			public bool Equals(BEGFJNKLGDG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				if (!object.Equals(NBPPJHMEIBG, FAGMGGJEEDO.NBPPJHMEIBG))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(BEGFJNKLGDG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.OKAHPFHGICI != null)
				{
					if (OKAHPFHGICI == null)
					{
						NBPPJHMEIBG = new InheritProperty();
					}
					NBPPJHMEIBG.MergeFrom(FAGMGGJEEDO.NBPPJHMEIBG);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (OKAHPFHGICI != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(NBPPJHMEIBG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BEGFJNKLGDG(BEGFJNKLGDG FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				OKAHPFHGICI = ((FAGMGGJEEDO.OKAHPFHGICI != null) ? FAGMGGJEEDO.OKAHPFHGICI.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (OKAHPFHGICI != null)
				{
					num ^= NBPPJHMEIBG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class PEDCMHDPNEP : IMessage<PEDCMHDPNEP>, IMessage, IEquatable<PEDCMHDPNEP>, IDeepCloneable<PEDCMHDPNEP>, IBufferMessage
		{
			private static readonly MessageParser<PEDCMHDPNEP> MMNJJHHIGGP = new MessageParser<PEDCMHDPNEP>(() => new PEDCMHDPNEP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int OCGHPKAEPFL = 2;

			private int AADOIBGMNHK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PEDCMHDPNEP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BJHIGAPDGBP
			{
				get
				{
					return NAJBBPEDLOM;
				}
				set
				{
					NAJBBPEDLOM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int DNKINNAGKKE
			{
				get
				{
					return AADOIBGMNHK;
				}
				set
				{
					AADOIBGMNHK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (DNKINNAGKKE != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(DNKINNAGKKE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PEDCMHDPNEP(PEDCMHDPNEP FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
					case 8u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (DNKINNAGKKE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(DNKINNAGKKE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(PEDCMHDPNEP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (DNKINNAGKKE != 0)
				{
					num ^= DNKINNAGKKE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PEDCMHDPNEP Clone()
			{
				return new PEDCMHDPNEP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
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
				return Equals(FAGMGGJEEDO as PEDCMHDPNEP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PEDCMHDPNEP()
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
			public void MergeFrom(PEDCMHDPNEP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.DNKINNAGKKE != 0)
					{
						DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}

		public sealed class NEENLNEMEPJ : IMessage<NEENLNEMEPJ>, IMessage, IEquatable<NEENLNEMEPJ>, IDeepCloneable<NEENLNEMEPJ>, IBufferMessage
		{
			private static readonly MessageParser<NEENLNEMEPJ> MMNJJHHIGGP = new MessageParser<NEENLNEMEPJ>(() => new NEENLNEMEPJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GAONLKEMEMH = 4;

			private Timestamp AJDCDDPNLNL;

			public const int NCINFPFKICI = 2;

			private FCBAIIPIBMH JIOBJNKOKNA;

			public const int IBDANEAIKPI = 3;

			private int JFCMEMECAFO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NEENLNEMEPJ> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Timestamp GDFGOLLMMHI
			{
				get
				{
					return AJDCDDPNLNL;
				}
				set
				{
					AJDCDDPNLNL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FCBAIIPIBMH BMPKMJAHGJB
			{
				get
				{
					return JIOBJNKOKNA;
				}
				set
				{
					JIOBJNKOKNA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int JENMMJFKBCO
			{
				get
				{
					return JFCMEMECAFO;
				}
				set
				{
					JFCMEMECAFO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (AJDCDDPNLNL != null)
				{
					num ^= GDFGOLLMMHI.GetHashCode();
				}
				if (JIOBJNKOKNA != null)
				{
					num ^= BMPKMJAHGJB.GetHashCode();
				}
				if (JENMMJFKBCO != 0)
				{
					num ^= JENMMJFKBCO.GetHashCode();
				}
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 18u:
						if (JIOBJNKOKNA == null)
						{
							BMPKMJAHGJB = new FCBAIIPIBMH();
						}
						NJLELAOLJLP.ReadMessage(BMPKMJAHGJB);
						break;
					case 24u:
						JENMMJFKBCO = NJLELAOLJLP.ReadInt32();
						break;
					case 34u:
						if (AJDCDDPNLNL == null)
						{
							GDFGOLLMMHI = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(GDFGOLLMMHI);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEENLNEMEPJ Clone()
			{
				return new NEENLNEMEPJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (AJDCDDPNLNL != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GDFGOLLMMHI);
				}
				if (JIOBJNKOKNA != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BMPKMJAHGJB);
				}
				if (JENMMJFKBCO != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(JENMMJFKBCO);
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (JIOBJNKOKNA != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(BMPKMJAHGJB);
				}
				if (JENMMJFKBCO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(JENMMJFKBCO);
				}
				if (AJDCDDPNLNL != null)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(GDFGOLLMMHI);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEENLNEMEPJ(NEENLNEMEPJ FAGMGGJEEDO)
				: this()
			{
				AJDCDDPNLNL = ((FAGMGGJEEDO.AJDCDDPNLNL != null) ? FAGMGGJEEDO.AJDCDDPNLNL.Clone() : null);
				JIOBJNKOKNA = ((FAGMGGJEEDO.JIOBJNKOKNA != null) ? FAGMGGJEEDO.JIOBJNKOKNA.Clone() : null);
				JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEENLNEMEPJ()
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NEENLNEMEPJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.AJDCDDPNLNL != null)
				{
					if (AJDCDDPNLNL == null)
					{
						GDFGOLLMMHI = new Timestamp();
					}
					GDFGOLLMMHI.MergeFrom(FAGMGGJEEDO.GDFGOLLMMHI);
				}
				if (FAGMGGJEEDO.JIOBJNKOKNA != null)
				{
					if (JIOBJNKOKNA == null)
					{
						BMPKMJAHGJB = new FCBAIIPIBMH();
					}
					BMPKMJAHGJB.MergeFrom(FAGMGGJEEDO.BMPKMJAHGJB);
				}
				if (FAGMGGJEEDO.JENMMJFKBCO != 0)
				{
					JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NEENLNEMEPJ);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NEENLNEMEPJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(GDFGOLLMMHI, FAGMGGJEEDO.GDFGOLLMMHI))
				{
					return false;
				}
				if (!object.Equals(BMPKMJAHGJB, FAGMGGJEEDO.BMPKMJAHGJB))
				{
					return false;
				}
				if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class HOLFINOIBLP : IMessage<HOLFINOIBLP>, IMessage, IEquatable<HOLFINOIBLP>, IDeepCloneable<HOLFINOIBLP>, IBufferMessage
		{
			private static readonly MessageParser<HOLFINOIBLP> MMNJJHHIGGP = new MessageParser<HOLFINOIBLP>(() => new HOLFINOIBLP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MLHNPMKKCGL = 1;

			private long HOCOELALJCN;

			public const int DMOFCIEGJMJ = 2;

			private long JIMKFPAPJNE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HOLFINOIBLP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(9);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long GKAJGGPDEPI
			{
				get
				{
					return HOCOELALJCN;
				}
				set
				{
					HOCOELALJCN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long CIHOBLAFLGL
			{
				get
				{
					return JIMKFPAPJNE;
				}
				set
				{
					JIMKFPAPJNE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HOLFINOIBLP Clone()
			{
				return new HOLFINOIBLP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HOLFINOIBLP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GKAJGGPDEPI != FAGMGGJEEDO.GKAJGGPDEPI)
				{
					return false;
				}
				if (CIHOBLAFLGL != FAGMGGJEEDO.CIHOBLAFLGL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HOLFINOIBLP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HOLFINOIBLP(HOLFINOIBLP FAGMGGJEEDO)
				: this()
			{
				HOCOELALJCN = FAGMGGJEEDO.HOCOELALJCN;
				JIMKFPAPJNE = FAGMGGJEEDO.JIMKFPAPJNE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HOLFINOIBLP()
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
				if (GKAJGGPDEPI != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt64(GKAJGGPDEPI);
				}
				if (CIHOBLAFLGL != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt64(CIHOBLAFLGL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HOLFINOIBLP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GKAJGGPDEPI != 0L)
					{
						GKAJGGPDEPI = FAGMGGJEEDO.GKAJGGPDEPI;
					}
					if (FAGMGGJEEDO.CIHOBLAFLGL != 0L)
					{
						CIHOBLAFLGL = FAGMGGJEEDO.CIHOBLAFLGL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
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
						GKAJGGPDEPI = NJLELAOLJLP.ReadInt64();
						break;
					case 16u:
						CIHOBLAFLGL = NJLELAOLJLP.ReadInt64();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (GKAJGGPDEPI != 0L)
				{
					num ^= GKAJGGPDEPI.GetHashCode();
				}
				if (CIHOBLAFLGL != 0L)
				{
					num ^= CIHOBLAFLGL.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (GKAJGGPDEPI != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(GKAJGGPDEPI);
				}
				if (CIHOBLAFLGL != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(CIHOBLAFLGL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class JPOGFDNBHAP : IMessage<JPOGFDNBHAP>, IMessage, IEquatable<JPOGFDNBHAP>, IDeepCloneable<JPOGFDNBHAP>, IBufferMessage
		{
			private static readonly MessageParser<JPOGFDNBHAP> MMNJJHHIGGP = new MessageParser<JPOGFDNBHAP>(() => new JPOGFDNBHAP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EJANAKEKJFC = 1;

			private static readonly FieldCodec<ulong> ABIMNBNHMJD = FieldCodec.ForUInt64(10u);

			private readonly RepeatedField<ulong> IIDPMHDJDCO = new RepeatedField<ulong>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<JPOGFDNBHAP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(10);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<ulong> NLJPADCHLFI => IIDPMHDJDCO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JPOGFDNBHAP()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				IIDPMHDJDCO.WriteTo(ref PIDKCNDGKEF, ABIMNBNHMJD);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JPOGFDNBHAP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					IIDPMHDJDCO.Add(FAGMGGJEEDO.IIDPMHDJDCO);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JPOGFDNBHAP Clone()
			{
				return new JPOGFDNBHAP(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JPOGFDNBHAP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						IIDPMHDJDCO.AddEntriesFrom(ref NJLELAOLJLP, ABIMNBNHMJD);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += IIDPMHDJDCO.CalculateSize(ABIMNBNHMJD);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= IIDPMHDJDCO.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JPOGFDNBHAP(JPOGFDNBHAP FAGMGGJEEDO)
				: this()
			{
				IIDPMHDJDCO = FAGMGGJEEDO.IIDPMHDJDCO.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JPOGFDNBHAP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!IIDPMHDJDCO.Equals(FAGMGGJEEDO.IIDPMHDJDCO))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class LBNFEEKLLMG : IMessage<LBNFEEKLLMG>, IMessage, IEquatable<LBNFEEKLLMG>, IDeepCloneable<LBNFEEKLLMG>, IBufferMessage
		{
			private static readonly MessageParser<LBNFEEKLLMG> MMNJJHHIGGP = new MessageParser<LBNFEEKLLMG>(() => new LBNFEEKLLMG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int GMIJBHMMJPH = 2;

			private uint JCBGFDPAJJD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LBNFEEKLLMG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GBDDENNDLIH.AJBGJDMNCDO.NestedTypes.get_Item(11);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BJHIGAPDGBP
			{
				get
				{
					return NAJBBPEDLOM;
				}
				set
				{
					NAJBBPEDLOM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DLNMMODBIIJ
			{
				get
				{
					return JCBGFDPAJJD;
				}
				set
				{
					JCBGFDPAJJD = value;
				}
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
						break;
					}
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
			public LBNFEEKLLMG Clone()
			{
				return new LBNFEEKLLMG(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(LBNFEEKLLMG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LBNFEEKLLMG(LBNFEEKLLMG FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (DLNMMODBIIJ != 0)
				{
					num ^= DLNMMODBIIJ.GetHashCode();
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
				return Equals(FAGMGGJEEDO as LBNFEEKLLMG);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (DLNMMODBIIJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LBNFEEKLLMG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
					{
						DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LBNFEEKLLMG()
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (DLNMMODBIIJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<GBDDENNDLIH> MMNJJHHIGGP = new MessageParser<GBDDENNDLIH>(() => new GBDDENNDLIH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PAIMCPPOHAI = 2;

	private ulong BCMPLBCHPBF;

	public const int JCJOABIDPPM = 3;

	private uint ILKIBLGFBHE;

	public const int AIDBLANNAOA = 4;

	private Timestamp JIDBDKIKDKD;

	public const int KENMCMOHGLD = 5;

	private CHFAHGALBGD DIKJFGNCKIM;

	public const int JIBGFBNFPFJ = 6;

	private static readonly FieldCodec<int> DBMALECHMFN = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> GPKAINFKDHH = new RepeatedField<int>();

	public const int LENAAAHIAME = 7;

	private ByteString FIKJDBNENNB = ByteString.Empty;

	public const int KDFOIHFAAOO = 10;

	private uint NPLLNEFOLKK;

	public const int JGGGFLKIDGM = 11;

	private uint PFILIFOKECD;

	public const int LHJBCCHLLHB = 12;

	private int OABFILPBLDD;

	public const int IPFLCKFIDLB = 13;

	private FCBAIIPIBMH BADEPGACCMI;

	public const int JMCJEGIBDFJ = 14;

	private AAOGAKBJMDP ENNAGGKPKNC;

	public const int JEOLHCBJKEK = 15;

	private AHMHENJLGLJ.JPOGFDNBHAP IIDPMHDJDCO;

	public const int PCEPILDPCCE = 16;

	private static readonly MapField<uint, InheritProperty>.Codec GCDJBPMEGBA = new MapField<uint, InheritProperty>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, InheritProperty.Parser), 130u);

	private readonly MapField<uint, InheritProperty> JDGAFPGDOAI = new MapField<uint, InheritProperty>();

	public const int ILKFOANEHLO = 17;

	private static readonly FieldCodec<int> CDFGAGIMJCN = FieldCodec.ForInt32(138u);

	private readonly RepeatedField<int> EPNEOKHCBOA = new RepeatedField<int>();

	public const int HNBDODFOFJP = 18;

	private static readonly FieldCodec<int> LCGAFPBOFLM = FieldCodec.ForInt32(146u);

	private readonly RepeatedField<int> KOLIFBGGMKG = new RepeatedField<int>();

	public const int BIEOJOFPEEH = 19;

	private static readonly FieldCodec<BCPLHJFCHMC> MHMDCOCEGBC = FieldCodec.ForMessage(154u, BCPLHJFCHMC.IDHIIDONIOL);

	private readonly RepeatedField<BCPLHJFCHMC> MJOHDLJGANJ = new RepeatedField<BCPLHJFCHMC>();

	public const int FICDMFOMPHF = 20;

	private static readonly MapField<uint, int>.Codec OILNKKKEGKC = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 162u);

	private readonly MapField<uint, int> FJMLFEMHABN = new MapField<uint, int>();

	public const int ACIGNEGFJEL = 21;

	private static readonly FieldCodec<JGKHEECBAEC> MMBIJGOIDJF = FieldCodec.ForMessage(170u, JGKHEECBAEC.IDHIIDONIOL);

	private readonly RepeatedField<JGKHEECBAEC> DFOOPEKDBPB = new RepeatedField<JGKHEECBAEC>();

	public const int PIPIHIGOOKO = 22;

	private static readonly FieldCodec<OHDDODKMLMF> MDGGKJCNDAP = FieldCodec.ForMessage(178u, OHDDODKMLMF.IDHIIDONIOL);

	private readonly RepeatedField<OHDDODKMLMF> KMHBADJJCNP = new RepeatedField<OHDDODKMLMF>();

	public const int HKGBIMMJFME = 30;

	private static readonly FieldCodec<HKMLENGALDP> JPGGFCGHLMJ = FieldCodec.ForMessage(242u, HKMLENGALDP.IDHIIDONIOL);

	private readonly RepeatedField<HKMLENGALDP> EJLBNPGPJAF = new RepeatedField<HKMLENGALDP>();

	public const int JHLHDDBHILL = 31;

	private BCJHIPAHACF KGLLOKPPJNP;

	public const int ABELAFHBPPM = 32;

	private int CFECNLDGAHC;

	public const int FFGNPFJBGHH = 39;

	private int PICHNKJHGFN;

	public const int IGIDLMCJPGK = 33;

	private int KAFNPOMGOAN;

	public const int MDLJAIHEOHB = 34;

	private NCOGIGFMLJG LGELENIKBNK;

	public const int HBEIPIKPHNC = 35;

	private NCOGIGFMLJG PFCMADDLFMG;

	public const int CKEOHDNIBHP = 36;

	private KFGGBNMINDH EDLODJCPIFC;

	public const int PPOHAOMCGOL = 37;

	private static readonly FieldCodec<uint> NGEDICKLHDD = FieldCodec.ForUInt32(298u);

	private readonly RepeatedField<uint> FLDGDEIFOPA = new RepeatedField<uint>();

	public const int LIBANPBHOCE = 38;

	private string JAJJKNBLKKM = "";

	public const int IOACPGGBLHF = 40;

	private uint LLBJGCMHGNB;

	public const int LOIFLJAKGMB = 41;

	private PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC DHEEHHKIOII;

	public const int HJBJNINBLDH = 42;

	private static readonly FieldCodec<uint> AIOIFJNIHEM = FieldCodec.ForUInt32(338u);

	private readonly RepeatedField<uint> CKJADDOFCEI = new RepeatedField<uint>();

	public const int JPIDHACPFGK = 43;

	private CNBHDHJFNKP LOHKCKJENOF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GBDDENNDLIH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(23);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DLEKOMJHMGP
	{
		get
		{
			return ILKIBLGFBHE;
		}
		set
		{
			ILKIBLGFBHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Timestamp CNECOPBOMLA
	{
		get
		{
			return JIDBDKIKDKD;
		}
		set
		{
			JIDBDKIKDKD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CHFAHGALBGD DPFEACHMAFD
	{
		get
		{
			return DIKJFGNCKIM;
		}
		set
		{
			DIKJFGNCKIM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> KNOEFAFNKCP => GPKAINFKDHH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public ByteString IKOAFFHEJKN
	{
		get
		{
			return FIKJDBNENNB;
		}
		set
		{
			FIKJDBNENNB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IFAGJBMDIEC
	{
		get
		{
			return NPLLNEFOLKK;
		}
		set
		{
			NPLLNEFOLKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GMGEDDECHJL
	{
		get
		{
			return PFILIFOKECD;
		}
		set
		{
			PFILIFOKECD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCBAIIPIBMH CPBCCELOMJJ
	{
		get
		{
			return BADEPGACCMI;
		}
		set
		{
			BADEPGACCMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAOGAKBJMDP HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHMHENJLGLJ.JPOGFDNBHAP GJOCDJLDMNJ
	{
		get
		{
			return IIDPMHDJDCO;
		}
		set
		{
			IIDPMHDJDCO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, InheritProperty> IMFNALHEDLN => JDGAFPGDOAI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FPDNFPAIMCN => EPNEOKHCBOA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> EGLOBKBDODO => KOLIFBGGMKG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<BCPLHJFCHMC> DIKIAIPKKEG => MJOHDLJGANJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> BMFAOGJCOKA => FJMLFEMHABN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JGKHEECBAEC> NDHPAOLAAIL => DFOOPEKDBPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<OHDDODKMLMF> KGCGOMHGGGG => KMHBADJJCNP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HKMLENGALDP> BKBOJJGDJMC => EJLBNPGPJAF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BCJHIPAHACF JGCAHNDNPEB
	{
		get
		{
			return KGLLOKPPJNP;
		}
		set
		{
			KGLLOKPPJNP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int EACNPMBLDPG
	{
		get
		{
			return CFECNLDGAHC;
		}
		set
		{
			CFECNLDGAHC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int LNKHCJAGNPJ
	{
		get
		{
			return PICHNKJHGFN;
		}
		set
		{
			PICHNKJHGFN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OFNOEMPJMJD
	{
		get
		{
			return KAFNPOMGOAN;
		}
		set
		{
			KAFNPOMGOAN = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NCOGIGFMLJG MNIBEJBOGDE
	{
		get
		{
			return LGELENIKBNK;
		}
		set
		{
			LGELENIKBNK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public NCOGIGFMLJG FCIBFKJFFLA
	{
		get
		{
			return PFCMADDLFMG;
		}
		set
		{
			PFCMADDLFMG = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFGGBNMINDH PCDKIACELCN
	{
		get
		{
			return EDLODJCPIFC;
		}
		set
		{
			EDLODJCPIFC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<uint> IEJOEEMOMJG => FLDGDEIFOPA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PIAIAMFOEND
	{
		get
		{
			return JAJJKNBLKKM;
		}
		set
		{
			JAJJKNBLKKM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ECFHAPCIIDG
	{
		get
		{
			return LLBJGCMHGNB;
		}
		set
		{
			LLBJGCMHGNB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC APBADAPCBIH
	{
		get
		{
			return DHEEHHKIOII;
		}
		set
		{
			DHEEHHKIOII = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FFEKGHBPMJC => CKJADDOFCEI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNBHDHJFNKP MGPPBBEBIFC
	{
		get
		{
			return LOHKCKJENOF;
		}
		set
		{
			LOHKCKJENOF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBDDENNDLIH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (DLEKOMJHMGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLEKOMJHMGP);
		}
		if (JIDBDKIKDKD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CNECOPBOMLA);
		}
		if (DIKJFGNCKIM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DPFEACHMAFD);
		}
		num += GPKAINFKDHH.CalculateSize(DBMALECHMFN);
		if (IKOAFFHEJKN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(IKOAFFHEJKN);
		}
		if (IFAGJBMDIEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFAGJBMDIEC);
		}
		if (GMGEDDECHJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMGEDDECHJL);
		}
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BFNMHCFDELN);
		}
		if (BADEPGACCMI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CPBCCELOMJJ);
		}
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (IIDPMHDJDCO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GJOCDJLDMNJ);
		}
		num += JDGAFPGDOAI.CalculateSize(GCDJBPMEGBA);
		num += EPNEOKHCBOA.CalculateSize(CDFGAGIMJCN);
		num += KOLIFBGGMKG.CalculateSize(LCGAFPBOFLM);
		num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
		num += FJMLFEMHABN.CalculateSize(OILNKKKEGKC);
		num += DFOOPEKDBPB.CalculateSize(MMBIJGOIDJF);
		num += KMHBADJJCNP.CalculateSize(MDGGKJCNDAP);
		num += EJLBNPGPJAF.CalculateSize(JPGGFCGHLMJ);
		if (KGLLOKPPJNP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JGCAHNDNPEB);
		}
		if (EACNPMBLDPG != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EACNPMBLDPG);
		}
		if (LNKHCJAGNPJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LNKHCJAGNPJ);
		}
		if (OFNOEMPJMJD != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OFNOEMPJMJD);
		}
		if (LGELENIKBNK != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MNIBEJBOGDE);
		}
		if (PFCMADDLFMG != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FCIBFKJFFLA);
		}
		if (EDLODJCPIFC != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PCDKIACELCN);
		}
		num += FLDGDEIFOPA.CalculateSize(NGEDICKLHDD);
		if (PIAIAMFOEND.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PIAIAMFOEND);
		}
		if (ECFHAPCIIDG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ECFHAPCIIDG);
		}
		if (DHEEHHKIOII != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(APBADAPCBIH);
		}
		num += CKJADDOFCEI.CalculateSize(AIOIFJNIHEM);
		if (LOHKCKJENOF != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MGPPBBEBIFC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBDDENNDLIH Clone()
	{
		return new GBDDENNDLIH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (DLEKOMJHMGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DLEKOMJHMGP);
		}
		if (JIDBDKIKDKD != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CNECOPBOMLA);
		}
		if (DIKJFGNCKIM != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(DPFEACHMAFD);
		}
		GPKAINFKDHH.WriteTo(ref PIDKCNDGKEF, DBMALECHMFN);
		if (IKOAFFHEJKN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteBytes(IKOAFFHEJKN);
		}
		if (IFAGJBMDIEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IFAGJBMDIEC);
		}
		if (GMGEDDECHJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(GMGEDDECHJL);
		}
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(BFNMHCFDELN);
		}
		if (BADEPGACCMI != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(CPBCCELOMJJ);
		}
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		if (IIDPMHDJDCO != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(GJOCDJLDMNJ);
		}
		JDGAFPGDOAI.WriteTo(ref PIDKCNDGKEF, GCDJBPMEGBA);
		EPNEOKHCBOA.WriteTo(ref PIDKCNDGKEF, CDFGAGIMJCN);
		KOLIFBGGMKG.WriteTo(ref PIDKCNDGKEF, LCGAFPBOFLM);
		MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
		FJMLFEMHABN.WriteTo(ref PIDKCNDGKEF, OILNKKKEGKC);
		DFOOPEKDBPB.WriteTo(ref PIDKCNDGKEF, MMBIJGOIDJF);
		KMHBADJJCNP.WriteTo(ref PIDKCNDGKEF, MDGGKJCNDAP);
		EJLBNPGPJAF.WriteTo(ref PIDKCNDGKEF, JPGGFCGHLMJ);
		if (KGLLOKPPJNP != null)
		{
			PIDKCNDGKEF.WriteRawTag(250, 1);
			PIDKCNDGKEF.WriteMessage(JGCAHNDNPEB);
		}
		if (EACNPMBLDPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteInt32(EACNPMBLDPG);
		}
		if (OFNOEMPJMJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 2);
			PIDKCNDGKEF.WriteInt32(OFNOEMPJMJD);
		}
		if (LGELENIKBNK != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 2);
			PIDKCNDGKEF.WriteMessage(MNIBEJBOGDE);
		}
		if (PFCMADDLFMG != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 2);
			PIDKCNDGKEF.WriteMessage(FCIBFKJFFLA);
		}
		if (EDLODJCPIFC != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 2);
			PIDKCNDGKEF.WriteMessage(PCDKIACELCN);
		}
		FLDGDEIFOPA.WriteTo(ref PIDKCNDGKEF, NGEDICKLHDD);
		if (PIAIAMFOEND.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(178, 2);
			PIDKCNDGKEF.WriteString(PIAIAMFOEND);
		}
		if (LNKHCJAGNPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 2);
			PIDKCNDGKEF.WriteInt32(LNKHCJAGNPJ);
		}
		if (ECFHAPCIIDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 2);
			PIDKCNDGKEF.WriteUInt32(ECFHAPCIIDG);
		}
		if (DHEEHHKIOII != null)
		{
			PIDKCNDGKEF.WriteRawTag(202, 2);
			PIDKCNDGKEF.WriteMessage(APBADAPCBIH);
		}
		CKJADDOFCEI.WriteTo(ref PIDKCNDGKEF, AIOIFJNIHEM);
		if (LOHKCKJENOF != null)
		{
			PIDKCNDGKEF.WriteRawTag(218, 2);
			PIDKCNDGKEF.WriteMessage(MGPPBBEBIFC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GBDDENNDLIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (DLEKOMJHMGP != FAGMGGJEEDO.DLEKOMJHMGP)
		{
			return false;
		}
		if (!object.Equals(CNECOPBOMLA, FAGMGGJEEDO.CNECOPBOMLA))
		{
			return false;
		}
		if (!object.Equals(DPFEACHMAFD, FAGMGGJEEDO.DPFEACHMAFD))
		{
			return false;
		}
		if (!GPKAINFKDHH.Equals(FAGMGGJEEDO.GPKAINFKDHH))
		{
			return false;
		}
		if (IKOAFFHEJKN != FAGMGGJEEDO.IKOAFFHEJKN)
		{
			return false;
		}
		if (IFAGJBMDIEC != FAGMGGJEEDO.IFAGJBMDIEC)
		{
			return false;
		}
		if (GMGEDDECHJL != FAGMGGJEEDO.GMGEDDECHJL)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (!object.Equals(CPBCCELOMJJ, FAGMGGJEEDO.CPBCCELOMJJ))
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!object.Equals(GJOCDJLDMNJ, FAGMGGJEEDO.GJOCDJLDMNJ))
		{
			return false;
		}
		if (!IMFNALHEDLN.Equals(FAGMGGJEEDO.IMFNALHEDLN))
		{
			return false;
		}
		if (!EPNEOKHCBOA.Equals(FAGMGGJEEDO.EPNEOKHCBOA))
		{
			return false;
		}
		if (!KOLIFBGGMKG.Equals(FAGMGGJEEDO.KOLIFBGGMKG))
		{
			return false;
		}
		if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
		{
			return false;
		}
		if (!BMFAOGJCOKA.Equals(FAGMGGJEEDO.BMFAOGJCOKA))
		{
			return false;
		}
		if (!DFOOPEKDBPB.Equals(FAGMGGJEEDO.DFOOPEKDBPB))
		{
			return false;
		}
		if (!KMHBADJJCNP.Equals(FAGMGGJEEDO.KMHBADJJCNP))
		{
			return false;
		}
		if (!EJLBNPGPJAF.Equals(FAGMGGJEEDO.EJLBNPGPJAF))
		{
			return false;
		}
		if (!object.Equals(JGCAHNDNPEB, FAGMGGJEEDO.JGCAHNDNPEB))
		{
			return false;
		}
		if (EACNPMBLDPG != FAGMGGJEEDO.EACNPMBLDPG)
		{
			return false;
		}
		if (LNKHCJAGNPJ != FAGMGGJEEDO.LNKHCJAGNPJ)
		{
			return false;
		}
		if (OFNOEMPJMJD != FAGMGGJEEDO.OFNOEMPJMJD)
		{
			return false;
		}
		if (!object.Equals(MNIBEJBOGDE, FAGMGGJEEDO.MNIBEJBOGDE))
		{
			return false;
		}
		if (!object.Equals(FCIBFKJFFLA, FAGMGGJEEDO.FCIBFKJFFLA))
		{
			return false;
		}
		if (!object.Equals(PCDKIACELCN, FAGMGGJEEDO.PCDKIACELCN))
		{
			return false;
		}
		if (!FLDGDEIFOPA.Equals(FAGMGGJEEDO.FLDGDEIFOPA))
		{
			return false;
		}
		if (PIAIAMFOEND != FAGMGGJEEDO.PIAIAMFOEND)
		{
			return false;
		}
		if (ECFHAPCIIDG != FAGMGGJEEDO.ECFHAPCIIDG)
		{
			return false;
		}
		if (!object.Equals(APBADAPCBIH, FAGMGGJEEDO.APBADAPCBIH))
		{
			return false;
		}
		if (!CKJADDOFCEI.Equals(FAGMGGJEEDO.CKJADDOFCEI))
		{
			return false;
		}
		if (!object.Equals(MGPPBBEBIFC, FAGMGGJEEDO.MGPPBBEBIFC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				DLEKOMJHMGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (JIDBDKIKDKD == null)
				{
					CNECOPBOMLA = new Timestamp();
				}
				NJLELAOLJLP.ReadMessage(CNECOPBOMLA);
				break;
			case 42u:
				if (DIKJFGNCKIM == null)
				{
					DPFEACHMAFD = new CHFAHGALBGD();
				}
				NJLELAOLJLP.ReadMessage(DPFEACHMAFD);
				break;
			case 48u:
			case 50u:
				GPKAINFKDHH.AddEntriesFrom(ref NJLELAOLJLP, DBMALECHMFN);
				break;
			case 58u:
				IKOAFFHEJKN = NJLELAOLJLP.ReadBytes();
				break;
			case 80u:
				IFAGJBMDIEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				GMGEDDECHJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				BFNMHCFDELN = NJLELAOLJLP.ReadInt32();
				break;
			case 106u:
				if (BADEPGACCMI == null)
				{
					CPBCCELOMJJ = new FCBAIIPIBMH();
				}
				NJLELAOLJLP.ReadMessage(CPBCCELOMJJ);
				break;
			case 114u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new AAOGAKBJMDP();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 122u:
				if (IIDPMHDJDCO == null)
				{
					GJOCDJLDMNJ = new AHMHENJLGLJ.JPOGFDNBHAP();
				}
				NJLELAOLJLP.ReadMessage(GJOCDJLDMNJ);
				break;
			case 130u:
				JDGAFPGDOAI.AddEntriesFrom(ref NJLELAOLJLP, GCDJBPMEGBA);
				break;
			case 136u:
			case 138u:
				EPNEOKHCBOA.AddEntriesFrom(ref NJLELAOLJLP, CDFGAGIMJCN);
				break;
			case 144u:
			case 146u:
				KOLIFBGGMKG.AddEntriesFrom(ref NJLELAOLJLP, LCGAFPBOFLM);
				break;
			case 154u:
				MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
				break;
			case 162u:
				FJMLFEMHABN.AddEntriesFrom(ref NJLELAOLJLP, OILNKKKEGKC);
				break;
			case 170u:
				DFOOPEKDBPB.AddEntriesFrom(ref NJLELAOLJLP, MMBIJGOIDJF);
				break;
			case 178u:
				KMHBADJJCNP.AddEntriesFrom(ref NJLELAOLJLP, MDGGKJCNDAP);
				break;
			case 242u:
				EJLBNPGPJAF.AddEntriesFrom(ref NJLELAOLJLP, JPGGFCGHLMJ);
				break;
			case 250u:
				if (KGLLOKPPJNP == null)
				{
					JGCAHNDNPEB = new BCJHIPAHACF();
				}
				NJLELAOLJLP.ReadMessage(JGCAHNDNPEB);
				break;
			case 256u:
				EACNPMBLDPG = NJLELAOLJLP.ReadInt32();
				break;
			case 264u:
				OFNOEMPJMJD = NJLELAOLJLP.ReadInt32();
				break;
			case 274u:
				if (LGELENIKBNK == null)
				{
					MNIBEJBOGDE = new NCOGIGFMLJG();
				}
				NJLELAOLJLP.ReadMessage(MNIBEJBOGDE);
				break;
			case 282u:
				if (PFCMADDLFMG == null)
				{
					FCIBFKJFFLA = new NCOGIGFMLJG();
				}
				NJLELAOLJLP.ReadMessage(FCIBFKJFFLA);
				break;
			case 290u:
				if (EDLODJCPIFC == null)
				{
					PCDKIACELCN = new KFGGBNMINDH();
				}
				NJLELAOLJLP.ReadMessage(PCDKIACELCN);
				break;
			case 296u:
			case 298u:
				FLDGDEIFOPA.AddEntriesFrom(ref NJLELAOLJLP, NGEDICKLHDD);
				break;
			case 306u:
				PIAIAMFOEND = NJLELAOLJLP.ReadString();
				break;
			case 312u:
				LNKHCJAGNPJ = NJLELAOLJLP.ReadInt32();
				break;
			case 320u:
				ECFHAPCIIDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 330u:
				if (DHEEHHKIOII == null)
				{
					APBADAPCBIH = new PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC();
				}
				NJLELAOLJLP.ReadMessage(APBADAPCBIH);
				break;
			case 336u:
			case 338u:
				CKJADDOFCEI.AddEntriesFrom(ref NJLELAOLJLP, AIOIFJNIHEM);
				break;
			case 346u:
				if (LOHKCKJENOF == null)
				{
					MGPPBBEBIFC = new CNBHDHJFNKP();
				}
				NJLELAOLJLP.ReadMessage(MGPPBBEBIFC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBDDENNDLIH(GBDDENNDLIH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
		JIDBDKIKDKD = ((FAGMGGJEEDO.JIDBDKIKDKD != null) ? FAGMGGJEEDO.JIDBDKIKDKD.Clone() : null);
		DIKJFGNCKIM = ((FAGMGGJEEDO.DIKJFGNCKIM != null) ? FAGMGGJEEDO.DIKJFGNCKIM.Clone() : null);
		GPKAINFKDHH = FAGMGGJEEDO.GPKAINFKDHH.Clone();
		FIKJDBNENNB = FAGMGGJEEDO.FIKJDBNENNB;
		NPLLNEFOLKK = FAGMGGJEEDO.NPLLNEFOLKK;
		PFILIFOKECD = FAGMGGJEEDO.PFILIFOKECD;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		BADEPGACCMI = ((FAGMGGJEEDO.BADEPGACCMI != null) ? FAGMGGJEEDO.BADEPGACCMI.Clone() : null);
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		IIDPMHDJDCO = ((FAGMGGJEEDO.IIDPMHDJDCO != null) ? FAGMGGJEEDO.IIDPMHDJDCO.Clone() : null);
		JDGAFPGDOAI = FAGMGGJEEDO.JDGAFPGDOAI.Clone();
		EPNEOKHCBOA = FAGMGGJEEDO.EPNEOKHCBOA.Clone();
		KOLIFBGGMKG = FAGMGGJEEDO.KOLIFBGGMKG.Clone();
		MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
		FJMLFEMHABN = FAGMGGJEEDO.FJMLFEMHABN.Clone();
		DFOOPEKDBPB = FAGMGGJEEDO.DFOOPEKDBPB.Clone();
		KMHBADJJCNP = FAGMGGJEEDO.KMHBADJJCNP.Clone();
		EJLBNPGPJAF = FAGMGGJEEDO.EJLBNPGPJAF.Clone();
		KGLLOKPPJNP = ((FAGMGGJEEDO.KGLLOKPPJNP != null) ? FAGMGGJEEDO.KGLLOKPPJNP.Clone() : null);
		CFECNLDGAHC = FAGMGGJEEDO.CFECNLDGAHC;
		PICHNKJHGFN = FAGMGGJEEDO.PICHNKJHGFN;
		KAFNPOMGOAN = FAGMGGJEEDO.KAFNPOMGOAN;
		LGELENIKBNK = ((FAGMGGJEEDO.LGELENIKBNK != null) ? FAGMGGJEEDO.LGELENIKBNK.Clone() : null);
		PFCMADDLFMG = ((FAGMGGJEEDO.PFCMADDLFMG != null) ? FAGMGGJEEDO.PFCMADDLFMG.Clone() : null);
		EDLODJCPIFC = ((FAGMGGJEEDO.EDLODJCPIFC != null) ? FAGMGGJEEDO.EDLODJCPIFC.Clone() : null);
		FLDGDEIFOPA = FAGMGGJEEDO.FLDGDEIFOPA.Clone();
		JAJJKNBLKKM = FAGMGGJEEDO.JAJJKNBLKKM;
		LLBJGCMHGNB = FAGMGGJEEDO.LLBJGCMHGNB;
		DHEEHHKIOII = ((FAGMGGJEEDO.DHEEHHKIOII != null) ? FAGMGGJEEDO.DHEEHHKIOII.Clone() : null);
		CKJADDOFCEI = FAGMGGJEEDO.CKJADDOFCEI.Clone();
		LOHKCKJENOF = ((FAGMGGJEEDO.LOHKCKJENOF != null) ? FAGMGGJEEDO.LOHKCKJENOF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBDDENNDLIH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GBDDENNDLIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.DLEKOMJHMGP != 0)
		{
			DLEKOMJHMGP = FAGMGGJEEDO.DLEKOMJHMGP;
		}
		if (FAGMGGJEEDO.JIDBDKIKDKD != null)
		{
			if (JIDBDKIKDKD == null)
			{
				CNECOPBOMLA = new Timestamp();
			}
			CNECOPBOMLA.MergeFrom(FAGMGGJEEDO.CNECOPBOMLA);
		}
		if (FAGMGGJEEDO.DIKJFGNCKIM != null)
		{
			if (DIKJFGNCKIM == null)
			{
				DPFEACHMAFD = new CHFAHGALBGD();
			}
			DPFEACHMAFD.MergeFrom(FAGMGGJEEDO.DPFEACHMAFD);
		}
		GPKAINFKDHH.Add(FAGMGGJEEDO.GPKAINFKDHH);
		if (FAGMGGJEEDO.IKOAFFHEJKN.Length != 0)
		{
			IKOAFFHEJKN = FAGMGGJEEDO.IKOAFFHEJKN;
		}
		if (FAGMGGJEEDO.IFAGJBMDIEC != 0)
		{
			IFAGJBMDIEC = FAGMGGJEEDO.IFAGJBMDIEC;
		}
		if (FAGMGGJEEDO.GMGEDDECHJL != 0)
		{
			GMGEDDECHJL = FAGMGGJEEDO.GMGEDDECHJL;
		}
		if (FAGMGGJEEDO.BFNMHCFDELN != 0)
		{
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
		}
		if (FAGMGGJEEDO.BADEPGACCMI != null)
		{
			if (BADEPGACCMI == null)
			{
				CPBCCELOMJJ = new FCBAIIPIBMH();
			}
			CPBCCELOMJJ.MergeFrom(FAGMGGJEEDO.CPBCCELOMJJ);
		}
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new AAOGAKBJMDP();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		if (FAGMGGJEEDO.IIDPMHDJDCO != null)
		{
			if (IIDPMHDJDCO == null)
			{
				GJOCDJLDMNJ = new AHMHENJLGLJ.JPOGFDNBHAP();
			}
			GJOCDJLDMNJ.MergeFrom(FAGMGGJEEDO.GJOCDJLDMNJ);
		}
		JDGAFPGDOAI.Add(FAGMGGJEEDO.JDGAFPGDOAI);
		EPNEOKHCBOA.Add(FAGMGGJEEDO.EPNEOKHCBOA);
		KOLIFBGGMKG.Add(FAGMGGJEEDO.KOLIFBGGMKG);
		MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
		FJMLFEMHABN.Add(FAGMGGJEEDO.FJMLFEMHABN);
		DFOOPEKDBPB.Add(FAGMGGJEEDO.DFOOPEKDBPB);
		KMHBADJJCNP.Add(FAGMGGJEEDO.KMHBADJJCNP);
		EJLBNPGPJAF.Add(FAGMGGJEEDO.EJLBNPGPJAF);
		if (FAGMGGJEEDO.KGLLOKPPJNP != null)
		{
			if (KGLLOKPPJNP == null)
			{
				JGCAHNDNPEB = new BCJHIPAHACF();
			}
			JGCAHNDNPEB.MergeFrom(FAGMGGJEEDO.JGCAHNDNPEB);
		}
		if (FAGMGGJEEDO.EACNPMBLDPG != 0)
		{
			EACNPMBLDPG = FAGMGGJEEDO.EACNPMBLDPG;
		}
		if (FAGMGGJEEDO.LNKHCJAGNPJ != 0)
		{
			LNKHCJAGNPJ = FAGMGGJEEDO.LNKHCJAGNPJ;
		}
		if (FAGMGGJEEDO.OFNOEMPJMJD != 0)
		{
			OFNOEMPJMJD = FAGMGGJEEDO.OFNOEMPJMJD;
		}
		if (FAGMGGJEEDO.LGELENIKBNK != null)
		{
			if (LGELENIKBNK == null)
			{
				MNIBEJBOGDE = new NCOGIGFMLJG();
			}
			MNIBEJBOGDE.MergeFrom(FAGMGGJEEDO.MNIBEJBOGDE);
		}
		if (FAGMGGJEEDO.PFCMADDLFMG != null)
		{
			if (PFCMADDLFMG == null)
			{
				FCIBFKJFFLA = new NCOGIGFMLJG();
			}
			FCIBFKJFFLA.MergeFrom(FAGMGGJEEDO.FCIBFKJFFLA);
		}
		if (FAGMGGJEEDO.EDLODJCPIFC != null)
		{
			if (EDLODJCPIFC == null)
			{
				PCDKIACELCN = new KFGGBNMINDH();
			}
			PCDKIACELCN.MergeFrom(FAGMGGJEEDO.PCDKIACELCN);
		}
		FLDGDEIFOPA.Add(FAGMGGJEEDO.FLDGDEIFOPA);
		if (FAGMGGJEEDO.PIAIAMFOEND.Length != 0)
		{
			PIAIAMFOEND = FAGMGGJEEDO.PIAIAMFOEND;
		}
		if (FAGMGGJEEDO.ECFHAPCIIDG != 0)
		{
			ECFHAPCIIDG = FAGMGGJEEDO.ECFHAPCIIDG;
		}
		if (FAGMGGJEEDO.DHEEHHKIOII != null)
		{
			if (DHEEHHKIOII == null)
			{
				APBADAPCBIH = new PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC();
			}
			APBADAPCBIH.MergeFrom(FAGMGGJEEDO.APBADAPCBIH);
		}
		CKJADDOFCEI.Add(FAGMGGJEEDO.CKJADDOFCEI);
		if (FAGMGGJEEDO.LOHKCKJENOF != null)
		{
			if (LOHKCKJENOF == null)
			{
				MGPPBBEBIFC = new CNBHDHJFNKP();
			}
			MGPPBBEBIFC.MergeFrom(FAGMGGJEEDO.MGPPBBEBIFC);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (DLEKOMJHMGP != 0)
		{
			num ^= DLEKOMJHMGP.GetHashCode();
		}
		if (JIDBDKIKDKD != null)
		{
			num ^= CNECOPBOMLA.GetHashCode();
		}
		if (DIKJFGNCKIM != null)
		{
			num ^= DPFEACHMAFD.GetHashCode();
		}
		num ^= GPKAINFKDHH.GetHashCode();
		if (IKOAFFHEJKN.Length != 0)
		{
			num ^= IKOAFFHEJKN.GetHashCode();
		}
		if (IFAGJBMDIEC != 0)
		{
			num ^= IFAGJBMDIEC.GetHashCode();
		}
		if (GMGEDDECHJL != 0)
		{
			num ^= GMGEDDECHJL.GetHashCode();
		}
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (BADEPGACCMI != null)
		{
			num ^= CPBCCELOMJJ.GetHashCode();
		}
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (IIDPMHDJDCO != null)
		{
			num ^= GJOCDJLDMNJ.GetHashCode();
		}
		num ^= IMFNALHEDLN.GetHashCode();
		num ^= EPNEOKHCBOA.GetHashCode();
		num ^= KOLIFBGGMKG.GetHashCode();
		num ^= MJOHDLJGANJ.GetHashCode();
		num ^= BMFAOGJCOKA.GetHashCode();
		num ^= DFOOPEKDBPB.GetHashCode();
		num ^= KMHBADJJCNP.GetHashCode();
		num ^= EJLBNPGPJAF.GetHashCode();
		if (KGLLOKPPJNP != null)
		{
			num ^= JGCAHNDNPEB.GetHashCode();
		}
		if (EACNPMBLDPG != 0)
		{
			num ^= EACNPMBLDPG.GetHashCode();
		}
		if (LNKHCJAGNPJ != 0)
		{
			num ^= LNKHCJAGNPJ.GetHashCode();
		}
		if (OFNOEMPJMJD != 0)
		{
			num ^= OFNOEMPJMJD.GetHashCode();
		}
		if (LGELENIKBNK != null)
		{
			num ^= MNIBEJBOGDE.GetHashCode();
		}
		if (PFCMADDLFMG != null)
		{
			num ^= FCIBFKJFFLA.GetHashCode();
		}
		if (EDLODJCPIFC != null)
		{
			num ^= PCDKIACELCN.GetHashCode();
		}
		num ^= FLDGDEIFOPA.GetHashCode();
		if (PIAIAMFOEND.Length != 0)
		{
			num ^= PIAIAMFOEND.GetHashCode();
		}
		if (ECFHAPCIIDG != 0)
		{
			num ^= ECFHAPCIIDG.GetHashCode();
		}
		if (DHEEHHKIOII != null)
		{
			num ^= APBADAPCBIH.GetHashCode();
		}
		num ^= CKJADDOFCEI.GetHashCode();
		if (LOHKCKJENOF != null)
		{
			num ^= MGPPBBEBIFC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
