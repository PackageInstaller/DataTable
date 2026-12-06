using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AMJELKLFJNE : IMessage<AMJELKLFJNE>, IMessage, IEquatable<AMJELKLFJNE>, IDeepCloneable<AMJELKLFJNE>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class FJENOBPJDDE
	{
		public enum AEFJBLMNFME
		{
			[OriginalName("Instruction")]
			Instruction,
			[OriginalName("Points")]
			Points,
			[OriginalName("Item")]
			Item,
			[OriginalName("Buff")]
			Buff
		}

		public enum KLIBFCBBNMM
		{
			[OriginalName("wait_gain_order")]
			WaitGainOrder,
			[OriginalName("wait_use_order")]
			WaitUseOrder,
			[OriginalName("wait_function_grid")]
			WaitFunctionGrid,
			[OriginalName("wait_select_direction")]
			WaitSelectDirection,
			[OriginalName("wait_slg_start")]
			WaitSlgStart,
			[OriginalName("wait_slg_settle")]
			WaitSlgSettle,
			[OriginalName("wait_gene")]
			WaitGene,
			[OriginalName("wait_monopoly_settle")]
			WaitMonopolySettle,
			[OriginalName("wait_op_finish")]
			WaitOpFinish,
			[OriginalName("wait_reward_pick")]
			WaitRewardPick,
			[OriginalName("wait_shop_open")]
			WaitShopOpen,
			[OriginalName("wait_exchange_order_pick")]
			WaitExchangeOrderPick,
			[OriginalName("wait_copy_order_pick")]
			WaitCopyOrderPick,
			[OriginalName("wait_steal_order_confirm")]
			WaitStealOrderConfirm,
			[OriginalName("wait_pick_reward_exchange")]
			WaitPickRewardExchange
		}

		public sealed class NAEGJNMKPDH : IMessage<NAEGJNMKPDH>, IMessage, IEquatable<NAEGJNMKPDH>, IDeepCloneable<NAEGJNMKPDH>, IBufferMessage
		{
			public enum BJCJKGPJILB
			{
				None = 0,
				All = 2,
				Instructions = 4,
				Ip = 5,
				InstructionId = 6,
				Item = 7,
				RewardList = 8,
				Route = 9,
				Team = 10,
				Shop = 11,
				Points = 13,
				BuffInfo = 14,
				MovePoints = 15,
				Round = 16,
				MonsterUpdate = 17,
				Monsters = 18,
				Goal = 19,
				StoreRefresh = 20,
				Grid = 21,
				Buff = 22,
				Instruction = 23,
				RemoveBuff = 24,
				Storage = 25
			}

			private static readonly MessageParser<NAEGJNMKPDH> MMNJJHHIGGP = new MessageParser<NAEGJNMKPDH>(() => new NAEGJNMKPDH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PAIMCPPOHAI = 1;

			private ulong BCMPLBCHPBF;

			public const int LANOGKAMNIM = 2;

			public const int JKHDCDDCLIC = 4;

			public const int DONENAMGJOF = 5;

			public const int FFPHKHGLGBH = 6;

			public const int ADPDJHAPKEB = 7;

			public const int HEJDNPFJAJD = 8;

			public const int KFMBMDDLIFG = 9;

			public const int MAPKMMIKJBB = 10;

			public const int FKEALLLPKMK = 11;

			public const int AHPCCAMPION = 13;

			public const int GFEPDLLMBIK = 14;

			public const int ECBJCJOPLDE = 15;

			public const int PONOKGEPKOG = 16;

			public const int JMCAOKENOEC = 17;

			public const int JAKGCPPDEKM = 18;

			public const int FMBMGCKALLD = 19;

			public const int NIDBFGKJEAA = 20;

			public const int BJDGGEFLBFF = 21;

			public const int AFDLJKJACPF = 22;

			public const int KFIDDGKOIJC = 23;

			public const int KFKDFFEFFFO = 24;

			public const int OLELFKJAJEO = 25;

			private object ADCPJPLDBEE;

			private BJCJKGPJILB FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NAEGJNMKPDH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => AMJELKLFJNE.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public AMJELKLFJNE LIHJJMOOKNP
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.All)
					{
						return null;
					}
					return (AMJELKLFJNE)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.All : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HINKEGGBKIA CLHOJKCECPD
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Instructions)
					{
						return null;
					}
					return (HINKEGGBKIA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Instructions : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KKHIALHCCFB NBPPJHMEIBG
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Ip)
					{
						return null;
					}
					return (KKHIALHCCFB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Ip : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KJDBNLHLKAJ
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.InstructionId)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = BJCJKGPJILB.InstructionId;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CKNBAEMJBAB BBIPLPPPFFN
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Item)
					{
						return null;
					}
					return (CKNBAEMJBAB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Item : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LOIGDJFLABA BAAFFGEDLBK
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.RewardList)
					{
						return null;
					}
					return (LOIGDJFLABA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.RewardList : BJCJKGPJILB.None);
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GIBAHFAHIFM MGDMLAGADBO
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Route)
					{
						return null;
					}
					return (GIBAHFAHIFM)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Route : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FKAPKKPOBDI FABFCJJJIHG
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Team)
					{
						return null;
					}
					return (FKAPKKPOBDI)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Team : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DIEBPLOKCEJ FLJMCLFIJNB
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Shop)
					{
						return null;
					}
					return (DIEBPLOKCEJ)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Shop : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NFKDCNHLAJH IJKEAFKNBND
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Points)
					{
						return null;
					}
					return (NFKDCNHLAJH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Points : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KDIKNDHONGM EKKCDMOBMPC
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.BuffInfo)
					{
						return null;
					}
					return (KDIKNDHONGM)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.BuffInfo : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EDLDMMMNDDL
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.MovePoints)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = BJCJKGPJILB.MovePoints;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KKKCENBMFKI
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Round)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = BJCJKGPJILB.Round;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HJLOMHGHACH.FNJJJBEMOAE.CCMGJNFIAAL AILGFLEJKPK
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.MonsterUpdate)
					{
						return null;
					}
					return (HJLOMHGHACH.FNJJJBEMOAE.CCMGJNFIAAL)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.MonsterUpdate : BJCJKGPJILB.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FFMKCHHLDGJ IBPMKGLKAGO
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Monsters)
					{
						return null;
					}
					return (FFMKCHHLDGJ)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Monsters : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KFDPKLOJMOH CKODOHIKMIF
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Goal)
					{
						return null;
					}
					return (KFDPKLOJMOH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Goal : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BJMPIBMLOCE
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.StoreRefresh)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = BJCJKGPJILB.StoreRefresh;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BHHDFGNPJGE
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Grid)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = BJCJKGPJILB.Grid;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MFOCBPNGPFI JECALPKCGAH
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Buff)
					{
						return null;
					}
					return (MFOCBPNGPFI)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Buff : BJCJKGPJILB.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AGOHJMPIPLI BJCJGFONDCH
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Instruction)
					{
						return null;
					}
					return (AGOHJMPIPLI)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Instruction : BJCJKGPJILB.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MFOCBPNGPFI LLKMDLBHLIO
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.RemoveBuff)
					{
						return null;
					}
					return (MFOCBPNGPFI)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.RemoveBuff : BJCJKGPJILB.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DCOHEBDOAEK HJPKPEDKABM
			{
				get
				{
					if (FMJKOJJGBMA != BJCJKGPJILB.Storage)
					{
						return null;
					}
					return (DCOHEBDOAEK)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BJCJKGPJILB.Storage : BJCJKGPJILB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BJCJKGPJILB OCBKOKIHDOB => FMJKOJJGBMA;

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
						EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
						break;
					case 18u:
					{
						AMJELKLFJNE aMJELKLFJNE = new AMJELKLFJNE();
						if (FMJKOJJGBMA == BJCJKGPJILB.All)
						{
							aMJELKLFJNE.MergeFrom(LIHJJMOOKNP);
						}
						NJLELAOLJLP.ReadMessage(aMJELKLFJNE);
						LIHJJMOOKNP = aMJELKLFJNE;
						break;
					}
					case 34u:
					{
						HINKEGGBKIA hINKEGGBKIA = new HINKEGGBKIA();
						if (FMJKOJJGBMA == BJCJKGPJILB.Instructions)
						{
							hINKEGGBKIA.MergeFrom(CLHOJKCECPD);
						}
						NJLELAOLJLP.ReadMessage(hINKEGGBKIA);
						CLHOJKCECPD = hINKEGGBKIA;
						break;
					}
					case 42u:
					{
						KKHIALHCCFB kKHIALHCCFB = new KKHIALHCCFB();
						if (FMJKOJJGBMA == BJCJKGPJILB.Ip)
						{
							kKHIALHCCFB.MergeFrom(NBPPJHMEIBG);
						}
						NJLELAOLJLP.ReadMessage(kKHIALHCCFB);
						NBPPJHMEIBG = kKHIALHCCFB;
						break;
					}
					case 48u:
						KJDBNLHLKAJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 58u:
					{
						CKNBAEMJBAB cKNBAEMJBAB = new CKNBAEMJBAB();
						if (FMJKOJJGBMA == BJCJKGPJILB.Item)
						{
							cKNBAEMJBAB.MergeFrom(BBIPLPPPFFN);
						}
						NJLELAOLJLP.ReadMessage(cKNBAEMJBAB);
						BBIPLPPPFFN = cKNBAEMJBAB;
						break;
					}
					case 66u:
					{
						LOIGDJFLABA lOIGDJFLABA = new LOIGDJFLABA();
						if (FMJKOJJGBMA == BJCJKGPJILB.RewardList)
						{
							lOIGDJFLABA.MergeFrom(BAAFFGEDLBK);
						}
						NJLELAOLJLP.ReadMessage(lOIGDJFLABA);
						BAAFFGEDLBK = lOIGDJFLABA;
						break;
					}
					case 74u:
					{
						GIBAHFAHIFM gIBAHFAHIFM = new GIBAHFAHIFM();
						if (FMJKOJJGBMA == BJCJKGPJILB.Route)
						{
							gIBAHFAHIFM.MergeFrom(MGDMLAGADBO);
						}
						NJLELAOLJLP.ReadMessage(gIBAHFAHIFM);
						MGDMLAGADBO = gIBAHFAHIFM;
						break;
					}
					case 82u:
					{
						FKAPKKPOBDI fKAPKKPOBDI = new FKAPKKPOBDI();
						if (FMJKOJJGBMA == BJCJKGPJILB.Team)
						{
							fKAPKKPOBDI.MergeFrom(FABFCJJJIHG);
						}
						NJLELAOLJLP.ReadMessage(fKAPKKPOBDI);
						FABFCJJJIHG = fKAPKKPOBDI;
						break;
					}
					case 90u:
					{
						DIEBPLOKCEJ dIEBPLOKCEJ = new DIEBPLOKCEJ();
						if (FMJKOJJGBMA == BJCJKGPJILB.Shop)
						{
							dIEBPLOKCEJ.MergeFrom(FLJMCLFIJNB);
						}
						NJLELAOLJLP.ReadMessage(dIEBPLOKCEJ);
						FLJMCLFIJNB = dIEBPLOKCEJ;
						break;
					}
					case 106u:
					{
						NFKDCNHLAJH nFKDCNHLAJH = new NFKDCNHLAJH();
						if (FMJKOJJGBMA == BJCJKGPJILB.Points)
						{
							nFKDCNHLAJH.MergeFrom(IJKEAFKNBND);
						}
						NJLELAOLJLP.ReadMessage(nFKDCNHLAJH);
						IJKEAFKNBND = nFKDCNHLAJH;
						break;
					}
					case 114u:
					{
						KDIKNDHONGM kDIKNDHONGM = new KDIKNDHONGM();
						if (FMJKOJJGBMA == BJCJKGPJILB.BuffInfo)
						{
							kDIKNDHONGM.MergeFrom(EKKCDMOBMPC);
						}
						NJLELAOLJLP.ReadMessage(kDIKNDHONGM);
						EKKCDMOBMPC = kDIKNDHONGM;
						break;
					}
					case 120u:
						EDLDMMMNDDL = NJLELAOLJLP.ReadUInt32();
						break;
					case 128u:
						KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
						break;
					case 138u:
					{
						HJLOMHGHACH.FNJJJBEMOAE.CCMGJNFIAAL cCMGJNFIAAL = new HJLOMHGHACH.FNJJJBEMOAE.CCMGJNFIAAL();
						if (FMJKOJJGBMA == BJCJKGPJILB.MonsterUpdate)
						{
							cCMGJNFIAAL.MergeFrom(AILGFLEJKPK);
						}
						NJLELAOLJLP.ReadMessage(cCMGJNFIAAL);
						AILGFLEJKPK = cCMGJNFIAAL;
						break;
					}
					case 146u:
					{
						FFMKCHHLDGJ fFMKCHHLDGJ = new FFMKCHHLDGJ();
						if (FMJKOJJGBMA == BJCJKGPJILB.Monsters)
						{
							fFMKCHHLDGJ.MergeFrom(IBPMKGLKAGO);
						}
						NJLELAOLJLP.ReadMessage(fFMKCHHLDGJ);
						IBPMKGLKAGO = fFMKCHHLDGJ;
						break;
					}
					case 154u:
					{
						KFDPKLOJMOH kFDPKLOJMOH = new KFDPKLOJMOH();
						if (FMJKOJJGBMA == BJCJKGPJILB.Goal)
						{
							kFDPKLOJMOH.MergeFrom(CKODOHIKMIF);
						}
						NJLELAOLJLP.ReadMessage(kFDPKLOJMOH);
						CKODOHIKMIF = kFDPKLOJMOH;
						break;
					}
					case 160u:
						BJMPIBMLOCE = NJLELAOLJLP.ReadUInt32();
						break;
					case 168u:
						BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
						break;
					case 178u:
					{
						MFOCBPNGPFI mFOCBPNGPFI2 = new MFOCBPNGPFI();
						if (FMJKOJJGBMA == BJCJKGPJILB.Buff)
						{
							mFOCBPNGPFI2.MergeFrom(JECALPKCGAH);
						}
						NJLELAOLJLP.ReadMessage(mFOCBPNGPFI2);
						JECALPKCGAH = mFOCBPNGPFI2;
						break;
					}
					case 186u:
					{
						AGOHJMPIPLI aGOHJMPIPLI = new AGOHJMPIPLI();
						if (FMJKOJJGBMA == BJCJKGPJILB.Instruction)
						{
							aGOHJMPIPLI.MergeFrom(BJCJGFONDCH);
						}
						NJLELAOLJLP.ReadMessage(aGOHJMPIPLI);
						BJCJGFONDCH = aGOHJMPIPLI;
						break;
					}
					case 194u:
					{
						MFOCBPNGPFI mFOCBPNGPFI = new MFOCBPNGPFI();
						if (FMJKOJJGBMA == BJCJKGPJILB.RemoveBuff)
						{
							mFOCBPNGPFI.MergeFrom(LLKMDLBHLIO);
						}
						NJLELAOLJLP.ReadMessage(mFOCBPNGPFI);
						LLKMDLBHLIO = mFOCBPNGPFI;
						break;
					}
					case 202u:
					{
						DCOHEBDOAEK dCOHEBDOAEK = new DCOHEBDOAEK();
						if (FMJKOJJGBMA == BJCJKGPJILB.Storage)
						{
							dCOHEBDOAEK.MergeFrom(HJPKPEDKABM);
						}
						NJLELAOLJLP.ReadMessage(dCOHEBDOAEK);
						HJPKPEDKABM = dCOHEBDOAEK;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NAEGJNMKPDH FAGMGGJEEDO)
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
				if (!object.Equals(CLHOJKCECPD, FAGMGGJEEDO.CLHOJKCECPD))
				{
					return false;
				}
				if (!object.Equals(NBPPJHMEIBG, FAGMGGJEEDO.NBPPJHMEIBG))
				{
					return false;
				}
				if (KJDBNLHLKAJ != FAGMGGJEEDO.KJDBNLHLKAJ)
				{
					return false;
				}
				if (!object.Equals(BBIPLPPPFFN, FAGMGGJEEDO.BBIPLPPPFFN))
				{
					return false;
				}
				if (!object.Equals(BAAFFGEDLBK, FAGMGGJEEDO.BAAFFGEDLBK))
				{
					return false;
				}
				if (!object.Equals(MGDMLAGADBO, FAGMGGJEEDO.MGDMLAGADBO))
				{
					return false;
				}
				if (!object.Equals(FABFCJJJIHG, FAGMGGJEEDO.FABFCJJJIHG))
				{
					return false;
				}
				if (!object.Equals(FLJMCLFIJNB, FAGMGGJEEDO.FLJMCLFIJNB))
				{
					return false;
				}
				if (!object.Equals(IJKEAFKNBND, FAGMGGJEEDO.IJKEAFKNBND))
				{
					return false;
				}
				if (!object.Equals(EKKCDMOBMPC, FAGMGGJEEDO.EKKCDMOBMPC))
				{
					return false;
				}
				if (EDLDMMMNDDL != FAGMGGJEEDO.EDLDMMMNDDL)
				{
					return false;
				}
				if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
				{
					return false;
				}
				if (!object.Equals(AILGFLEJKPK, FAGMGGJEEDO.AILGFLEJKPK))
				{
					return false;
				}
				if (!object.Equals(IBPMKGLKAGO, FAGMGGJEEDO.IBPMKGLKAGO))
				{
					return false;
				}
				if (!object.Equals(CKODOHIKMIF, FAGMGGJEEDO.CKODOHIKMIF))
				{
					return false;
				}
				if (BJMPIBMLOCE != FAGMGGJEEDO.BJMPIBMLOCE)
				{
					return false;
				}
				if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
				{
					return false;
				}
				if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
				{
					return false;
				}
				if (!object.Equals(BJCJGFONDCH, FAGMGGJEEDO.BJCJGFONDCH))
				{
					return false;
				}
				if (!object.Equals(LLKMDLBHLIO, FAGMGGJEEDO.LLKMDLBHLIO))
				{
					return false;
				}
				if (!object.Equals(HJPKPEDKABM, FAGMGGJEEDO.HJPKPEDKABM))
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
			public NAEGJNMKPDH(NAEGJNMKPDH FAGMGGJEEDO)
				: this()
			{
				BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case BJCJKGPJILB.All:
					LIHJJMOOKNP = FAGMGGJEEDO.LIHJJMOOKNP.Clone();
					break;
				case BJCJKGPJILB.Instructions:
					CLHOJKCECPD = FAGMGGJEEDO.CLHOJKCECPD.Clone();
					break;
				case BJCJKGPJILB.Ip:
					NBPPJHMEIBG = FAGMGGJEEDO.NBPPJHMEIBG.Clone();
					break;
				case BJCJKGPJILB.InstructionId:
					KJDBNLHLKAJ = FAGMGGJEEDO.KJDBNLHLKAJ;
					break;
				case BJCJKGPJILB.Item:
					BBIPLPPPFFN = FAGMGGJEEDO.BBIPLPPPFFN.Clone();
					break;
				case BJCJKGPJILB.RewardList:
					BAAFFGEDLBK = FAGMGGJEEDO.BAAFFGEDLBK.Clone();
					break;
				case BJCJKGPJILB.Route:
					MGDMLAGADBO = FAGMGGJEEDO.MGDMLAGADBO.Clone();
					break;
				case BJCJKGPJILB.Team:
					FABFCJJJIHG = FAGMGGJEEDO.FABFCJJJIHG.Clone();
					break;
				case BJCJKGPJILB.Shop:
					FLJMCLFIJNB = FAGMGGJEEDO.FLJMCLFIJNB.Clone();
					break;
				case BJCJKGPJILB.Points:
					IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND.Clone();
					break;
				case BJCJKGPJILB.BuffInfo:
					EKKCDMOBMPC = FAGMGGJEEDO.EKKCDMOBMPC.Clone();
					break;
				case BJCJKGPJILB.MovePoints:
					EDLDMMMNDDL = FAGMGGJEEDO.EDLDMMMNDDL;
					break;
				case BJCJKGPJILB.Round:
					KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
					break;
				case BJCJKGPJILB.MonsterUpdate:
					AILGFLEJKPK = FAGMGGJEEDO.AILGFLEJKPK.Clone();
					break;
				case BJCJKGPJILB.Monsters:
					IBPMKGLKAGO = FAGMGGJEEDO.IBPMKGLKAGO.Clone();
					break;
				case BJCJKGPJILB.Goal:
					CKODOHIKMIF = FAGMGGJEEDO.CKODOHIKMIF.Clone();
					break;
				case BJCJKGPJILB.StoreRefresh:
					BJMPIBMLOCE = FAGMGGJEEDO.BJMPIBMLOCE;
					break;
				case BJCJKGPJILB.Grid:
					BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
					break;
				case BJCJKGPJILB.Buff:
					JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH.Clone();
					break;
				case BJCJKGPJILB.Instruction:
					BJCJGFONDCH = FAGMGGJEEDO.BJCJGFONDCH.Clone();
					break;
				case BJCJKGPJILB.RemoveBuff:
					LLKMDLBHLIO = FAGMGGJEEDO.LLKMDLBHLIO.Clone();
					break;
				case BJCJKGPJILB.Storage:
					HJPKPEDKABM = FAGMGGJEEDO.HJPKPEDKABM.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NAEGJNMKPDH Clone()
			{
				return new NAEGJNMKPDH(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (EEKPIJAHOFK != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.All)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(LIHJJMOOKNP);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Instructions)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(CLHOJKCECPD);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Ip)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(NBPPJHMEIBG);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.InstructionId)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(KJDBNLHLKAJ);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Item)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(BBIPLPPPFFN);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.RewardList)
				{
					PIDKCNDGKEF.WriteRawTag(66);
					PIDKCNDGKEF.WriteMessage(BAAFFGEDLBK);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Route)
				{
					PIDKCNDGKEF.WriteRawTag(74);
					PIDKCNDGKEF.WriteMessage(MGDMLAGADBO);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Team)
				{
					PIDKCNDGKEF.WriteRawTag(82);
					PIDKCNDGKEF.WriteMessage(FABFCJJJIHG);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Shop)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(FLJMCLFIJNB);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Points)
				{
					PIDKCNDGKEF.WriteRawTag(106);
					PIDKCNDGKEF.WriteMessage(IJKEAFKNBND);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.BuffInfo)
				{
					PIDKCNDGKEF.WriteRawTag(114);
					PIDKCNDGKEF.WriteMessage(EKKCDMOBMPC);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.MovePoints)
				{
					PIDKCNDGKEF.WriteRawTag(120);
					PIDKCNDGKEF.WriteUInt32(EDLDMMMNDDL);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Round)
				{
					PIDKCNDGKEF.WriteRawTag(128, 1);
					PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.MonsterUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(138, 1);
					PIDKCNDGKEF.WriteMessage(AILGFLEJKPK);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Monsters)
				{
					PIDKCNDGKEF.WriteRawTag(146, 1);
					PIDKCNDGKEF.WriteMessage(IBPMKGLKAGO);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Goal)
				{
					PIDKCNDGKEF.WriteRawTag(154, 1);
					PIDKCNDGKEF.WriteMessage(CKODOHIKMIF);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.StoreRefresh)
				{
					PIDKCNDGKEF.WriteRawTag(160, 1);
					PIDKCNDGKEF.WriteUInt32(BJMPIBMLOCE);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Grid)
				{
					PIDKCNDGKEF.WriteRawTag(168, 1);
					PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Buff)
				{
					PIDKCNDGKEF.WriteRawTag(178, 1);
					PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Instruction)
				{
					PIDKCNDGKEF.WriteRawTag(186, 1);
					PIDKCNDGKEF.WriteMessage(BJCJGFONDCH);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.RemoveBuff)
				{
					PIDKCNDGKEF.WriteRawTag(194, 1);
					PIDKCNDGKEF.WriteMessage(LLKMDLBHLIO);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Storage)
				{
					PIDKCNDGKEF.WriteRawTag(202, 1);
					PIDKCNDGKEF.WriteMessage(HJPKPEDKABM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NAEGJNMKPDH FAGMGGJEEDO)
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
				case BJCJKGPJILB.All:
					if (LIHJJMOOKNP == null)
					{
						LIHJJMOOKNP = new AMJELKLFJNE();
					}
					LIHJJMOOKNP.MergeFrom(FAGMGGJEEDO.LIHJJMOOKNP);
					break;
				case BJCJKGPJILB.Instructions:
					if (CLHOJKCECPD == null)
					{
						CLHOJKCECPD = new HINKEGGBKIA();
					}
					CLHOJKCECPD.MergeFrom(FAGMGGJEEDO.CLHOJKCECPD);
					break;
				case BJCJKGPJILB.Ip:
					if (NBPPJHMEIBG == null)
					{
						NBPPJHMEIBG = new KKHIALHCCFB();
					}
					NBPPJHMEIBG.MergeFrom(FAGMGGJEEDO.NBPPJHMEIBG);
					break;
				case BJCJKGPJILB.InstructionId:
					KJDBNLHLKAJ = FAGMGGJEEDO.KJDBNLHLKAJ;
					break;
				case BJCJKGPJILB.Item:
					if (BBIPLPPPFFN == null)
					{
						BBIPLPPPFFN = new CKNBAEMJBAB();
					}
					BBIPLPPPFFN.MergeFrom(FAGMGGJEEDO.BBIPLPPPFFN);
					break;
				case BJCJKGPJILB.RewardList:
					if (BAAFFGEDLBK == null)
					{
						BAAFFGEDLBK = new LOIGDJFLABA();
					}
					BAAFFGEDLBK.MergeFrom(FAGMGGJEEDO.BAAFFGEDLBK);
					break;
				case BJCJKGPJILB.Route:
					if (MGDMLAGADBO == null)
					{
						MGDMLAGADBO = new GIBAHFAHIFM();
					}
					MGDMLAGADBO.MergeFrom(FAGMGGJEEDO.MGDMLAGADBO);
					break;
				case BJCJKGPJILB.Team:
					if (FABFCJJJIHG == null)
					{
						FABFCJJJIHG = new FKAPKKPOBDI();
					}
					FABFCJJJIHG.MergeFrom(FAGMGGJEEDO.FABFCJJJIHG);
					break;
				case BJCJKGPJILB.Shop:
					if (FLJMCLFIJNB == null)
					{
						FLJMCLFIJNB = new DIEBPLOKCEJ();
					}
					FLJMCLFIJNB.MergeFrom(FAGMGGJEEDO.FLJMCLFIJNB);
					break;
				case BJCJKGPJILB.Points:
					if (IJKEAFKNBND == null)
					{
						IJKEAFKNBND = new NFKDCNHLAJH();
					}
					IJKEAFKNBND.MergeFrom(FAGMGGJEEDO.IJKEAFKNBND);
					break;
				case BJCJKGPJILB.BuffInfo:
					if (EKKCDMOBMPC == null)
					{
						EKKCDMOBMPC = new KDIKNDHONGM();
					}
					EKKCDMOBMPC.MergeFrom(FAGMGGJEEDO.EKKCDMOBMPC);
					break;
				case BJCJKGPJILB.MovePoints:
					EDLDMMMNDDL = FAGMGGJEEDO.EDLDMMMNDDL;
					break;
				case BJCJKGPJILB.Round:
					KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
					break;
				case BJCJKGPJILB.MonsterUpdate:
					if (AILGFLEJKPK == null)
					{
						AILGFLEJKPK = new HJLOMHGHACH.FNJJJBEMOAE.CCMGJNFIAAL();
					}
					AILGFLEJKPK.MergeFrom(FAGMGGJEEDO.AILGFLEJKPK);
					break;
				case BJCJKGPJILB.Monsters:
					if (IBPMKGLKAGO == null)
					{
						IBPMKGLKAGO = new FFMKCHHLDGJ();
					}
					IBPMKGLKAGO.MergeFrom(FAGMGGJEEDO.IBPMKGLKAGO);
					break;
				case BJCJKGPJILB.Goal:
					if (CKODOHIKMIF == null)
					{
						CKODOHIKMIF = new KFDPKLOJMOH();
					}
					CKODOHIKMIF.MergeFrom(FAGMGGJEEDO.CKODOHIKMIF);
					break;
				case BJCJKGPJILB.StoreRefresh:
					BJMPIBMLOCE = FAGMGGJEEDO.BJMPIBMLOCE;
					break;
				case BJCJKGPJILB.Grid:
					BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
					break;
				case BJCJKGPJILB.Buff:
					if (JECALPKCGAH == null)
					{
						JECALPKCGAH = new MFOCBPNGPFI();
					}
					JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
					break;
				case BJCJKGPJILB.Instruction:
					if (BJCJGFONDCH == null)
					{
						BJCJGFONDCH = new AGOHJMPIPLI();
					}
					BJCJGFONDCH.MergeFrom(FAGMGGJEEDO.BJCJGFONDCH);
					break;
				case BJCJKGPJILB.RemoveBuff:
					if (LLKMDLBHLIO == null)
					{
						LLKMDLBHLIO = new MFOCBPNGPFI();
					}
					LLKMDLBHLIO.MergeFrom(FAGMGGJEEDO.LLKMDLBHLIO);
					break;
				case BJCJKGPJILB.Storage:
					if (HJPKPEDKABM == null)
					{
						HJPKPEDKABM = new DCOHEBDOAEK();
					}
					HJPKPEDKABM.MergeFrom(FAGMGGJEEDO.HJPKPEDKABM);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NAEGJNMKPDH()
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
				if (EEKPIJAHOFK != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.All)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LIHJJMOOKNP);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Instructions)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CLHOJKCECPD);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Ip)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NBPPJHMEIBG);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.InstructionId)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KJDBNLHLKAJ);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Item)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BBIPLPPPFFN);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.RewardList)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BAAFFGEDLBK);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Route)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MGDMLAGADBO);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Team)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FABFCJJJIHG);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Shop)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FLJMCLFIJNB);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Points)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(IJKEAFKNBND);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.BuffInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(EKKCDMOBMPC);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.MovePoints)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EDLDMMMNDDL);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Round)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.MonsterUpdate)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(AILGFLEJKPK);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Monsters)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(IBPMKGLKAGO);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Goal)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(CKODOHIKMIF);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.StoreRefresh)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(BJMPIBMLOCE);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Grid)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Buff)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Instruction)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(BJCJGFONDCH);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.RemoveBuff)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(LLKMDLBHLIO);
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Storage)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(HJPKPEDKABM);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = BJCJKGPJILB.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (EEKPIJAHOFK != 0L)
				{
					num ^= EEKPIJAHOFK.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.All)
				{
					num ^= LIHJJMOOKNP.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Instructions)
				{
					num ^= CLHOJKCECPD.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Ip)
				{
					num ^= NBPPJHMEIBG.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.InstructionId)
				{
					num ^= KJDBNLHLKAJ.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Item)
				{
					num ^= BBIPLPPPFFN.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.RewardList)
				{
					num ^= BAAFFGEDLBK.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Route)
				{
					num ^= MGDMLAGADBO.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Team)
				{
					num ^= FABFCJJJIHG.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Shop)
				{
					num ^= FLJMCLFIJNB.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Points)
				{
					num ^= IJKEAFKNBND.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.BuffInfo)
				{
					num ^= EKKCDMOBMPC.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.MovePoints)
				{
					num ^= EDLDMMMNDDL.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Round)
				{
					num ^= KKKCENBMFKI.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.MonsterUpdate)
				{
					num ^= AILGFLEJKPK.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Monsters)
				{
					num ^= IBPMKGLKAGO.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Goal)
				{
					num ^= CKODOHIKMIF.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.StoreRefresh)
				{
					num ^= BJMPIBMLOCE.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Grid)
				{
					num ^= BHHDFGNPJGE.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Buff)
				{
					num ^= JECALPKCGAH.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Instruction)
				{
					num ^= BJCJGFONDCH.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.RemoveBuff)
				{
					num ^= LLKMDLBHLIO.GetHashCode();
				}
				if (FMJKOJJGBMA == BJCJKGPJILB.Storage)
				{
					num ^= HJPKPEDKABM.GetHashCode();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NAEGJNMKPDH);
			}
		}

		public sealed class HINKEGGBKIA : IMessage<HINKEGGBKIA>, IMessage, IEquatable<HINKEGGBKIA>, IDeepCloneable<HINKEGGBKIA>, IBufferMessage
		{
			private static readonly MessageParser<HINKEGGBKIA> MMNJJHHIGGP = new MessageParser<HINKEGGBKIA>(() => new HINKEGGBKIA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JKHDCDDCLIC = 1;

			private static readonly FieldCodec<uint> IAEBOBEBGLC = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> OBNEIOFKDFF = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HINKEGGBKIA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => AMJELKLFJNE.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> CLHOJKCECPD => OBNEIOFKDFF;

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HINKEGGBKIA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!OBNEIOFKDFF.Equals(FAGMGGJEEDO.OBNEIOFKDFF))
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						OBNEIOFKDFF.AddEntriesFrom(ref NJLELAOLJLP, IAEBOBEBGLC);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HINKEGGBKIA Clone()
			{
				return new HINKEGGBKIA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HINKEGGBKIA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					OBNEIOFKDFF.Add(FAGMGGJEEDO.OBNEIOFKDFF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HINKEGGBKIA(HINKEGGBKIA FAGMGGJEEDO)
				: this()
			{
				OBNEIOFKDFF = FAGMGGJEEDO.OBNEIOFKDFF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= OBNEIOFKDFF.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				OBNEIOFKDFF.WriteTo(ref PIDKCNDGKEF, IAEBOBEBGLC);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HINKEGGBKIA);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HINKEGGBKIA()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += OBNEIOFKDFF.CalculateSize(IAEBOBEBGLC);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class DGBEGKFOMKA : IMessage<DGBEGKFOMKA>, IMessage, IEquatable<DGBEGKFOMKA>, IDeepCloneable<DGBEGKFOMKA>, IBufferMessage
		{
			private static readonly MessageParser<DGBEGKFOMKA> MMNJJHHIGGP = new MessageParser<DGBEGKFOMKA>(() => new DGBEGKFOMKA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MBKDANLEPDK = 1;

			private AEFJBLMNFME GCMIOPOCHGH;

			public const int ADPDJHAPKEB = 2;

			private CKNBAEMJBAB OCFEFLMNFDH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DGBEGKFOMKA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => AMJELKLFJNE.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AEFJBLMNFME NLCEOGLCJCH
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
			public CKNBAEMJBAB BBIPLPPPFFN
			{
				get
				{
					return OCFEFLMNFDH;
				}
				set
				{
					OCFEFLMNFDH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DGBEGKFOMKA()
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
				if (NLCEOGLCJCH != AEFJBLMNFME.Instruction)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
				}
				if (OCFEFLMNFDH != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(BBIPLPPPFFN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (NLCEOGLCJCH != AEFJBLMNFME.Instruction)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
				}
				if (OCFEFLMNFDH != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BBIPLPPPFFN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (NLCEOGLCJCH != AEFJBLMNFME.Instruction)
				{
					num ^= NLCEOGLCJCH.GetHashCode();
				}
				if (OCFEFLMNFDH != null)
				{
					num ^= BBIPLPPPFFN.GetHashCode();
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DGBEGKFOMKA(DGBEGKFOMKA FAGMGGJEEDO)
				: this()
			{
				GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
				OCFEFLMNFDH = ((FAGMGGJEEDO.OCFEFLMNFDH != null) ? FAGMGGJEEDO.OCFEFLMNFDH.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DGBEGKFOMKA);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DGBEGKFOMKA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.NLCEOGLCJCH != AEFJBLMNFME.Instruction)
				{
					NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
				}
				if (FAGMGGJEEDO.OCFEFLMNFDH != null)
				{
					if (OCFEFLMNFDH == null)
					{
						BBIPLPPPFFN = new CKNBAEMJBAB();
					}
					BBIPLPPPFFN.MergeFrom(FAGMGGJEEDO.BBIPLPPPFFN);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DGBEGKFOMKA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
				{
					return false;
				}
				if (!object.Equals(BBIPLPPPFFN, FAGMGGJEEDO.BBIPLPPPFFN))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DGBEGKFOMKA Clone()
			{
				return new DGBEGKFOMKA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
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
						NLCEOGLCJCH = (AEFJBLMNFME)NJLELAOLJLP.ReadEnum();
						break;
					case 18u:
						if (OCFEFLMNFDH == null)
						{
							BBIPLPPPFFN = new CKNBAEMJBAB();
						}
						NJLELAOLJLP.ReadMessage(BBIPLPPPFFN);
						break;
					}
				}
			}
		}

		public sealed class LOIGDJFLABA : IMessage<LOIGDJFLABA>, IMessage, IEquatable<LOIGDJFLABA>, IDeepCloneable<LOIGDJFLABA>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class ECJCEJANEPJ
			{
				public enum AMIAEODOOIA
				{
					[OriginalName("Instruction")]
					Instruction,
					[OriginalName("Random")]
					Random
				}
			}

			private static readonly MessageParser<LOIGDJFLABA> MMNJJHHIGGP = new MessageParser<LOIGDJFLABA>(() => new LOIGDJFLABA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KKJHBHBHHGC = 1;

			private ECJCEJANEPJ.AMIAEODOOIA EJANLFAKBLK;

			public const int OKMLHDAHKMB = 2;

			private static readonly FieldCodec<DGBEGKFOMKA> LPNPPHKNEAC = FieldCodec.ForMessage(18u, DGBEGKFOMKA.IDHIIDONIOL);

			private readonly RepeatedField<DGBEGKFOMKA> NGCHFKAFNBN = new RepeatedField<DGBEGKFOMKA>();

			public const int PPOJAAIGJIF = 3;

			private bool FMNDONKDHIH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LOIGDJFLABA> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => AMJELKLFJNE.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ECJCEJANEPJ.AMIAEODOOIA OBMPCABEPHF
			{
				get
				{
					return EJANLFAKBLK;
				}
				set
				{
					EJANLFAKBLK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<DGBEGKFOMKA> CDLGLPAMBLK => NGCHFKAFNBN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool CBCIIOBDHCN
			{
				get
				{
					return FMNDONKDHIH;
				}
				set
				{
					FMNDONKDHIH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (OBMPCABEPHF != ECJCEJANEPJ.AMIAEODOOIA.Instruction)
				{
					num ^= OBMPCABEPHF.GetHashCode();
				}
				num ^= NGCHFKAFNBN.GetHashCode();
				if (CBCIIOBDHCN)
				{
					num ^= CBCIIOBDHCN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (OBMPCABEPHF != ECJCEJANEPJ.AMIAEODOOIA.Instruction)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)OBMPCABEPHF);
				}
				num += NGCHFKAFNBN.CalculateSize(LPNPPHKNEAC);
				if (CBCIIOBDHCN)
				{
					num += 2;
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
			public LOIGDJFLABA(LOIGDJFLABA FAGMGGJEEDO)
				: this()
			{
				EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
				NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
				FMNDONKDHIH = FAGMGGJEEDO.FMNDONKDHIH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LOIGDJFLABA()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(LOIGDJFLABA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
				{
					return false;
				}
				if (!NGCHFKAFNBN.Equals(FAGMGGJEEDO.NGCHFKAFNBN))
				{
					return false;
				}
				if (CBCIIOBDHCN != FAGMGGJEEDO.CBCIIOBDHCN)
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
						OBMPCABEPHF = (ECJCEJANEPJ.AMIAEODOOIA)NJLELAOLJLP.ReadEnum();
						break;
					case 18u:
						NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, LPNPPHKNEAC);
						break;
					case 24u:
						CBCIIOBDHCN = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LOIGDJFLABA Clone()
			{
				return new LOIGDJFLABA(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public void MergeFrom(LOIGDJFLABA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OBMPCABEPHF != ECJCEJANEPJ.AMIAEODOOIA.Instruction)
					{
						OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
					}
					NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
					if (FAGMGGJEEDO.CBCIIOBDHCN)
					{
						CBCIIOBDHCN = FAGMGGJEEDO.CBCIIOBDHCN;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LOIGDJFLABA);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OBMPCABEPHF != ECJCEJANEPJ.AMIAEODOOIA.Instruction)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)OBMPCABEPHF);
				}
				NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, LPNPPHKNEAC);
				if (CBCIIOBDHCN)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(CBCIIOBDHCN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class DIEBPLOKCEJ : IMessage<DIEBPLOKCEJ>, IMessage, IEquatable<DIEBPLOKCEJ>, IDeepCloneable<DIEBPLOKCEJ>, IBufferMessage
		{
			private static readonly MessageParser<DIEBPLOKCEJ> MMNJJHHIGGP = new MessageParser<DIEBPLOKCEJ>(() => new DIEBPLOKCEJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int LKOGKOHIKOL = 2;

			private static readonly FieldCodec<KAADODNOHMP> LAMGBLKFCIE = FieldCodec.ForMessage(18u, KAADODNOHMP.IDHIIDONIOL);

			private readonly RepeatedField<KAADODNOHMP> AAMBJCCDHAK = new RepeatedField<KAADODNOHMP>();

			public const int CDNLFJIEKBA = 3;

			private bool COKENBDOPOD;

			public const int DDIPCFLPIII = 4;

			private bool FPKKGNBMFGL;

			public const int BBNEFFIGHID = 5;

			private uint BEHLCBFKKAP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DIEBPLOKCEJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => AMJELKLFJNE.AJBGJDMNCDO.NestedTypes.get_Item(4);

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
			public RepeatedField<KAADODNOHMP> AHAJGMLIJFK => AAMBJCCDHAK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool MBIOBHIEBGK
			{
				get
				{
					return COKENBDOPOD;
				}
				set
				{
					COKENBDOPOD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool GADDIIBEHDM
			{
				get
				{
					return FPKKGNBMFGL;
				}
				set
				{
					FPKKGNBMFGL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FLJIBJPOFDB
			{
				get
				{
					return BEHLCBFKKAP;
				}
				set
				{
					BEHLCBFKKAP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DIEBPLOKCEJ);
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
					case 18u:
						AAMBJCCDHAK.AddEntriesFrom(ref NJLELAOLJLP, LAMGBLKFCIE);
						break;
					case 24u:
						MBIOBHIEBGK = NJLELAOLJLP.ReadBool();
						break;
					case 32u:
						GADDIIBEHDM = NJLELAOLJLP.ReadBool();
						break;
					case 40u:
						FLJIBJPOFDB = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DIEBPLOKCEJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					AAMBJCCDHAK.Add(FAGMGGJEEDO.AAMBJCCDHAK);
					if (FAGMGGJEEDO.MBIOBHIEBGK)
					{
						MBIOBHIEBGK = FAGMGGJEEDO.MBIOBHIEBGK;
					}
					if (FAGMGGJEEDO.GADDIIBEHDM)
					{
						GADDIIBEHDM = FAGMGGJEEDO.GADDIIBEHDM;
					}
					if (FAGMGGJEEDO.FLJIBJPOFDB != 0)
					{
						FLJIBJPOFDB = FAGMGGJEEDO.FLJIBJPOFDB;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DIEBPLOKCEJ()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				num ^= AAMBJCCDHAK.GetHashCode();
				if (MBIOBHIEBGK)
				{
					num ^= MBIOBHIEBGK.GetHashCode();
				}
				if (GADDIIBEHDM)
				{
					num ^= GADDIIBEHDM.GetHashCode();
				}
				if (FLJIBJPOFDB != 0)
				{
					num ^= FLJIBJPOFDB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DIEBPLOKCEJ(DIEBPLOKCEJ FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				AAMBJCCDHAK = FAGMGGJEEDO.AAMBJCCDHAK.Clone();
				COKENBDOPOD = FAGMGGJEEDO.COKENBDOPOD;
				FPKKGNBMFGL = FAGMGGJEEDO.FPKKGNBMFGL;
				BEHLCBFKKAP = FAGMGGJEEDO.BEHLCBFKKAP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DIEBPLOKCEJ FAGMGGJEEDO)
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
				if (!AAMBJCCDHAK.Equals(FAGMGGJEEDO.AAMBJCCDHAK))
				{
					return false;
				}
				if (MBIOBHIEBGK != FAGMGGJEEDO.MBIOBHIEBGK)
				{
					return false;
				}
				if (GADDIIBEHDM != FAGMGGJEEDO.GADDIIBEHDM)
				{
					return false;
				}
				if (FLJIBJPOFDB != FAGMGGJEEDO.FLJIBJPOFDB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DIEBPLOKCEJ Clone()
			{
				return new DIEBPLOKCEJ(this);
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
				num += AAMBJCCDHAK.CalculateSize(LAMGBLKFCIE);
				if (MBIOBHIEBGK)
				{
					num += 2;
				}
				if (GADDIIBEHDM)
				{
					num += 2;
				}
				if (FLJIBJPOFDB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FLJIBJPOFDB);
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				AAMBJCCDHAK.WriteTo(ref PIDKCNDGKEF, LAMGBLKFCIE);
				if (MBIOBHIEBGK)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(MBIOBHIEBGK);
				}
				if (GADDIIBEHDM)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteBool(GADDIIBEHDM);
				}
				if (FLJIBJPOFDB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(FLJIBJPOFDB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class KAADODNOHMP : IMessage<KAADODNOHMP>, IMessage, IEquatable<KAADODNOHMP>, IDeepCloneable<KAADODNOHMP>, IBufferMessage
		{
			private static readonly MessageParser<KAADODNOHMP> MMNJJHHIGGP = new MessageParser<KAADODNOHMP>(() => new KAADODNOHMP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int KCLKLCIGNEM = 2;

			private uint CJDMNHDHKLE;

			public const int KKOMPCNADMC = 3;

			private uint GBMIEMFFMLF;

			public const int HNPGJLBJCIO = 4;

			private uint FDFLNENFINM;

			public const int PJONMCCCBBM = 5;

			private uint APJLOOIEFKI;

			public const int OIMEDAIIGBC = 6;

			private bool DGHIABGMADP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KAADODNOHMP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => AMJELKLFJNE.AJBGJDMNCDO.NestedTypes.get_Item(5);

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
			[Obsolete]
			public uint PHFLBOFBCPL
			{
				get
				{
					return CJDMNHDHKLE;
				}
				set
				{
					CJDMNHDHKLE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JEOOIECEMAO
			{
				get
				{
					return GBMIEMFFMLF;
				}
				set
				{
					GBMIEMFFMLF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FDGIKCFGPLB
			{
				get
				{
					return FDFLNENFINM;
				}
				set
				{
					FDFLNENFINM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MFBEFLKHIHE
			{
				get
				{
					return APJLOOIEFKI;
				}
				set
				{
					APJLOOIEFKI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool FODBJDFHHJC
			{
				get
				{
					return DGHIABGMADP;
				}
				set
				{
					DGHIABGMADP = value;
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
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (PHFLBOFBCPL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PHFLBOFBCPL);
				}
				if (JEOOIECEMAO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JEOOIECEMAO);
				}
				if (FDGIKCFGPLB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FDGIKCFGPLB);
				}
				if (MFBEFLKHIHE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MFBEFLKHIHE);
				}
				if (FODBJDFHHJC)
				{
					num += 2;
				}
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (PHFLBOFBCPL != 0)
				{
					num ^= PHFLBOFBCPL.GetHashCode();
				}
				if (JEOOIECEMAO != 0)
				{
					num ^= JEOOIECEMAO.GetHashCode();
				}
				if (FDGIKCFGPLB != 0)
				{
					num ^= FDGIKCFGPLB.GetHashCode();
				}
				if (MFBEFLKHIHE != 0)
				{
					num ^= MFBEFLKHIHE.GetHashCode();
				}
				if (FODBJDFHHJC)
				{
					num ^= FODBJDFHHJC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KAADODNOHMP()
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KAADODNOHMP(KAADODNOHMP FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				CJDMNHDHKLE = FAGMGGJEEDO.CJDMNHDHKLE;
				GBMIEMFFMLF = FAGMGGJEEDO.GBMIEMFFMLF;
				FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM;
				APJLOOIEFKI = FAGMGGJEEDO.APJLOOIEFKI;
				DGHIABGMADP = FAGMGGJEEDO.DGHIABGMADP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (PHFLBOFBCPL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PHFLBOFBCPL);
				}
				if (JEOOIECEMAO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(JEOOIECEMAO);
				}
				if (FDGIKCFGPLB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(FDGIKCFGPLB);
				}
				if (MFBEFLKHIHE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(MFBEFLKHIHE);
				}
				if (FODBJDFHHJC)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteBool(FODBJDFHHJC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KAADODNOHMP Clone()
			{
				return new KAADODNOHMP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KAADODNOHMP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.PHFLBOFBCPL != 0)
					{
						PHFLBOFBCPL = FAGMGGJEEDO.PHFLBOFBCPL;
					}
					if (FAGMGGJEEDO.JEOOIECEMAO != 0)
					{
						JEOOIECEMAO = FAGMGGJEEDO.JEOOIECEMAO;
					}
					if (FAGMGGJEEDO.FDGIKCFGPLB != 0)
					{
						FDGIKCFGPLB = FAGMGGJEEDO.FDGIKCFGPLB;
					}
					if (FAGMGGJEEDO.MFBEFLKHIHE != 0)
					{
						MFBEFLKHIHE = FAGMGGJEEDO.MFBEFLKHIHE;
					}
					if (FAGMGGJEEDO.FODBJDFHHJC)
					{
						FODBJDFHHJC = FAGMGGJEEDO.FODBJDFHHJC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(KAADODNOHMP FAGMGGJEEDO)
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
				if (PHFLBOFBCPL != FAGMGGJEEDO.PHFLBOFBCPL)
				{
					return false;
				}
				if (JEOOIECEMAO != FAGMGGJEEDO.JEOOIECEMAO)
				{
					return false;
				}
				if (FDGIKCFGPLB != FAGMGGJEEDO.FDGIKCFGPLB)
				{
					return false;
				}
				if (MFBEFLKHIHE != FAGMGGJEEDO.MFBEFLKHIHE)
				{
					return false;
				}
				if (FODBJDFHHJC != FAGMGGJEEDO.FODBJDFHHJC)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KAADODNOHMP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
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
						PHFLBOFBCPL = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						JEOOIECEMAO = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						FDGIKCFGPLB = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						MFBEFLKHIHE = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						FODBJDFHHJC = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}
		}

		public sealed class DAOLHODEBIN : IMessage<DAOLHODEBIN>, IMessage, IEquatable<DAOLHODEBIN>, IDeepCloneable<DAOLHODEBIN>, IBufferMessage
		{
			private static readonly MessageParser<DAOLHODEBIN> MMNJJHHIGGP = new MessageParser<DAOLHODEBIN>(() => new DAOLHODEBIN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JKHDCDDCLIC = 1;

			private static readonly FieldCodec<uint> IAEBOBEBGLC = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> OBNEIOFKDFF = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DAOLHODEBIN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => AMJELKLFJNE.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> CLHOJKCECPD => OBNEIOFKDFF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DAOLHODEBIN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					OBNEIOFKDFF.Add(FAGMGGJEEDO.OBNEIOFKDFF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DAOLHODEBIN Clone()
			{
				return new DAOLHODEBIN(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(DAOLHODEBIN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!OBNEIOFKDFF.Equals(FAGMGGJEEDO.OBNEIOFKDFF))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DAOLHODEBIN()
			{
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
				num += OBNEIOFKDFF.CalculateSize(IAEBOBEBGLC);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DAOLHODEBIN(DAOLHODEBIN FAGMGGJEEDO)
				: this()
			{
				OBNEIOFKDFF = FAGMGGJEEDO.OBNEIOFKDFF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DAOLHODEBIN);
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
				OBNEIOFKDFF.WriteTo(ref PIDKCNDGKEF, IAEBOBEBGLC);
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
				num ^= OBNEIOFKDFF.GetHashCode();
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						OBNEIOFKDFF.AddEntriesFrom(ref NJLELAOLJLP, IAEBOBEBGLC);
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

		public sealed class DCOHEBDOAEK : IMessage<DCOHEBDOAEK>, IMessage, IEquatable<DCOHEBDOAEK>, IDeepCloneable<DCOHEBDOAEK>, IBufferMessage
		{
			private static readonly MessageParser<DCOHEBDOAEK> MMNJJHHIGGP = new MessageParser<DCOHEBDOAEK>(() => new DCOHEBDOAEK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AGNPGPHKLIE = 1;

			private static readonly MapField<uint, uint>.Codec PEACOKGJPPJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> IMBJECEMFPI = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DCOHEBDOAEK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => AMJELKLFJNE.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> OLDCFFCHHMK => IMBJECEMFPI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, PEACOKGJPPJ);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DCOHEBDOAEK Clone()
			{
				return new DCOHEBDOAEK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= OLDCFFCHHMK.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DCOHEBDOAEK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!OLDCFFCHHMK.Equals(FAGMGGJEEDO.OLDCFFCHHMK))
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DCOHEBDOAEK(DCOHEBDOAEK FAGMGGJEEDO)
				: this()
			{
				IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
						IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, PEACOKGJPPJ);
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DCOHEBDOAEK);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DCOHEBDOAEK()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += IMBJECEMFPI.CalculateSize(PEACOKGJPPJ);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DCOHEBDOAEK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}
	}

	private static readonly MessageParser<AMJELKLFJNE> MMNJJHHIGGP = new MessageParser<AMJELKLFJNE>(() => new AMJELKLFJNE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int MAPKMMIKJBB = 3;

	private FKAPKKPOBDI EGIKDHJPDMN;

	public const int PONOKGEPKOG = 4;

	private uint ANKENFMPIKA;

	public const int GANJKIFJGNL = 5;

	private uint HMDNPLIMFDN;

	public const int CGNGAMBBICN = 6;

	private uint LANJDJMLNKF;

	public const int ADPDJHAPKEB = 7;

	private static readonly FieldCodec<CKNBAEMJBAB> HMLFHPEPKOI = FieldCodec.ForMessage(58u, CKNBAEMJBAB.IDHIIDONIOL);

	private readonly RepeatedField<CKNBAEMJBAB> OCFEFLMNFDH = new RepeatedField<CKNBAEMJBAB>();

	public const int JMOCKICGPNB = 8;

	private static readonly FieldCodec<uint> JFDMAOJPKGL = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> PKHCBCIBKOD = new RepeatedField<uint>();

	public const int JKHDCDDCLIC = 9;

	private static readonly FieldCodec<uint> IAEBOBEBGLC = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> OBNEIOFKDFF = new RepeatedField<uint>();

	public const int BAELFLINIAC = 10;

	private static readonly FieldCodec<FJENOBPJDDE.DGBEGKFOMKA> DPCEBLJEAHD = FieldCodec.ForMessage(82u, FJENOBPJDDE.DGBEGKFOMKA.IDHIIDONIOL);

	private readonly RepeatedField<FJENOBPJDDE.DGBEGKFOMKA> IOIMLFGKLIJ = new RepeatedField<FJENOBPJDDE.DGBEGKFOMKA>();

	public const int ACIGNEGFJEL = 11;

	private static readonly FieldCodec<JGKHEECBAEC> MMBIJGOIDJF = FieldCodec.ForMessage(90u, JGKHEECBAEC.IDHIIDONIOL);

	private readonly RepeatedField<JGKHEECBAEC> DFOOPEKDBPB = new RepeatedField<JGKHEECBAEC>();

	public const int JKDGDJHFNIG = 12;

	private static readonly MapField<uint, bool>.Codec OAMJOOIKIEM = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 98u);

	private readonly MapField<uint, bool> NNAGJJOIFLE = new MapField<uint, bool>();

	public const int BBNEFFIGHID = 13;

	private uint BEHLCBFKKAP;

	public const int AHPCCAMPION = 14;

	private uint FGKHLDKKLJL;

	public const int FKEALLLPKMK = 15;

	private FJENOBPJDDE.DIEBPLOKCEJ MMGAMBLJGNH;

	public const int CAJJHEILAHO = 16;

	private GDLIIIJNPAE MAGNBNPIICL;

	public const int FMBMGCKALLD = 17;

	private static readonly MapField<uint, KFDPKLOJMOH>.Codec LEBOCLCDPEF = new MapField<uint, KFDPKLOJMOH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KFDPKLOJMOH.IDHIIDONIOL), 138u);

	private readonly MapField<uint, KFDPKLOJMOH> JNMOLEMNPNA = new MapField<uint, KFDPKLOJMOH>();

	public const int OKDOOFDKOFB = 18;

	private KJOLMJKDCJN IHPOIMEJOBI;

	public const int CIGENIDCKCI = 19;

	private static readonly MapField<uint, uint>.Codec OPEMPIDACDM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 154u);

	private readonly MapField<uint, uint> FDDKEIPFAOG = new MapField<uint, uint>();

	public const int GHEHHNHKNJD = 20;

	private FJENOBPJDDE.KLIBFCBBNMM CMNEFBBBOJJ;

	public const int GMIKCKLFMIK = 21;

	private uint ODHNKHDHIAI;

	public const int NHGMAAAJAAP = 22;

	private ulong FGAPMLHADHP;

	public const int JACCKLLGAKF = 23;

	private bool KGBFKELODJA;

	public const int PDHKMBGJFPN = 24;

	private bool IIDDJNLBKKE;

	public const int MBHAEAPBFIE = 25;

	private uint CIDJNEGLKNG;

	public const int FDILKABAPEP = 26;

	private DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB FMDJAPHMJHM;

	public const int OEJGECFMCOE = 27;

	private static readonly MapField<uint, uint>.Codec JHJDPHGNOOO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 218u);

	private readonly MapField<uint, uint> ACOGPALPAFG = new MapField<uint, uint>();

	public const int IMKJMAJKCPG = 28;

	private uint CDAOJCAMICB;

	public const int ABNNNOALAPN = 29;

	private JLDADOPBPLH.NHDDLPFOEMK.BDFFPHHFJCI EALCCLEBALE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AMJELKLFJNE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(21);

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKAPKKPOBDI FABFCJJJIHG
	{
		get
		{
			return EGIKDHJPDMN;
		}
		set
		{
			EGIKDHJPDMN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint KKKCENBMFKI
	{
		get
		{
			return ANKENFMPIKA;
		}
		set
		{
			ANKENFMPIKA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HOIIAPEPJDH
	{
		get
		{
			return LANJDJMLNKF;
		}
		set
		{
			LANJDJMLNKF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CKNBAEMJBAB> BBIPLPPPFFN => OCFEFLMNFDH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FNOJBNFCHLC => PKHCBCIBKOD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CLHOJKCECPD => OBNEIOFKDFF;

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FJENOBPJDDE.DGBEGKFOMKA> MCDAPJLMLJG => IOIMLFGKLIJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JGKHEECBAEC> NDHPAOLAAIL => DFOOPEKDBPB;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public MapField<uint, bool> PAAJNOONAOC => NNAGJJOIFLE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint FLJIBJPOFDB
	{
		get
		{
			return BEHLCBFKKAP;
		}
		set
		{
			BEHLCBFKKAP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IJKEAFKNBND
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FJENOBPJDDE.DIEBPLOKCEJ FLJMCLFIJNB
	{
		get
		{
			return MMGAMBLJGNH;
		}
		set
		{
			MMGAMBLJGNH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDLIIIJNPAE CIDJMOHOENG
	{
		get
		{
			return MAGNBNPIICL;
		}
		set
		{
			MAGNBNPIICL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, KFDPKLOJMOH> CKODOHIKMIF => JNMOLEMNPNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJOLMJKDCJN MPPCHJCKPJI
	{
		get
		{
			return IHPOIMEJOBI;
		}
		set
		{
			IHPOIMEJOBI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OCPEOEKKGDG => FDDKEIPFAOG;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FJENOBPJDDE.KLIBFCBBNMM HOKAIEECPAM
	{
		get
		{
			return CMNEFBBBOJJ;
		}
		set
		{
			CMNEFBBBOJJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public uint FFEIELHODCB
	{
		get
		{
			return ODHNKHDHIAI;
		}
		set
		{
			ODHNKHDHIAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong AKKIFAGKJCC
	{
		get
		{
			return FGAPMLHADHP;
		}
		set
		{
			FGAPMLHADHP = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MIKCCNEDDPH
	{
		get
		{
			return KGBFKELODJA;
		}
		set
		{
			KGBFKELODJA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ANNFMKALHIH
	{
		get
		{
			return IIDDJNLBKKE;
		}
		set
		{
			IIDDJNLBKKE = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AGDGOLDIADA
	{
		get
		{
			return CIDJNEGLKNG;
		}
		set
		{
			CIDJNEGLKNG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB DNJPONIKOGD
	{
		get
		{
			return FMDJAPHMJHM;
		}
		set
		{
			FMDJAPHMJHM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> PBOAIIHLMIN => ACOGPALPAFG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DOEEOAKCNIO
	{
		get
		{
			return CDAOJCAMICB;
		}
		set
		{
			CDAOJCAMICB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLDADOPBPLH.NHDDLPFOEMK.BDFFPHHFJCI KCEJNELBHEC
	{
		get
		{
			return EALCCLEBALE;
		}
		set
		{
			EALCCLEBALE = value;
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
	public AMJELKLFJNE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMJELKLFJNE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AMJELKLFJNE Clone()
	{
		return new AMJELKLFJNE(this);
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
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (EGIKDHJPDMN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FABFCJJJIHG);
		}
		if (KKKCENBMFKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		if (HOIIAPEPJDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOIIAPEPJDH);
		}
		num += OCFEFLMNFDH.CalculateSize(HMLFHPEPKOI);
		num += PKHCBCIBKOD.CalculateSize(JFDMAOJPKGL);
		num += OBNEIOFKDFF.CalculateSize(IAEBOBEBGLC);
		num += IOIMLFGKLIJ.CalculateSize(DPCEBLJEAHD);
		num += DFOOPEKDBPB.CalculateSize(MMBIJGOIDJF);
		num += NNAGJJOIFLE.CalculateSize(OAMJOOIKIEM);
		if (FLJIBJPOFDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLJIBJPOFDB);
		}
		if (IJKEAFKNBND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJKEAFKNBND);
		}
		if (MMGAMBLJGNH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FLJMCLFIJNB);
		}
		if (MAGNBNPIICL != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CIDJMOHOENG);
		}
		num += JNMOLEMNPNA.CalculateSize(LEBOCLCDPEF);
		if (IHPOIMEJOBI != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MPPCHJCKPJI);
		}
		num += FDDKEIPFAOG.CalculateSize(OPEMPIDACDM);
		if (HOKAIEECPAM != FJENOBPJDDE.KLIBFCBBNMM.WaitGainOrder)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)HOKAIEECPAM);
		}
		if (FFEIELHODCB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FFEIELHODCB);
		}
		if (AKKIFAGKJCC != 0L)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(AKKIFAGKJCC);
		}
		if (MIKCCNEDDPH)
		{
			num += 3;
		}
		if (ANNFMKALHIH)
		{
			num += 3;
		}
		if (AGDGOLDIADA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AGDGOLDIADA);
		}
		if (DNJPONIKOGD != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)DNJPONIKOGD);
		}
		num += ACOGPALPAFG.CalculateSize(JHJDPHGNOOO);
		if (DOEEOAKCNIO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DOEEOAKCNIO);
		}
		if (EALCCLEBALE != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KCEJNELBHEC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
			case 8u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (EGIKDHJPDMN == null)
				{
					FABFCJJJIHG = new FKAPKKPOBDI();
				}
				NJLELAOLJLP.ReadMessage(FABFCJJJIHG);
				break;
			case 32u:
				KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HOIIAPEPJDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				OCFEFLMNFDH.AddEntriesFrom(ref NJLELAOLJLP, HMLFHPEPKOI);
				break;
			case 64u:
			case 66u:
				PKHCBCIBKOD.AddEntriesFrom(ref NJLELAOLJLP, JFDMAOJPKGL);
				break;
			case 72u:
			case 74u:
				OBNEIOFKDFF.AddEntriesFrom(ref NJLELAOLJLP, IAEBOBEBGLC);
				break;
			case 82u:
				IOIMLFGKLIJ.AddEntriesFrom(ref NJLELAOLJLP, DPCEBLJEAHD);
				break;
			case 90u:
				DFOOPEKDBPB.AddEntriesFrom(ref NJLELAOLJLP, MMBIJGOIDJF);
				break;
			case 98u:
				NNAGJJOIFLE.AddEntriesFrom(ref NJLELAOLJLP, OAMJOOIKIEM);
				break;
			case 104u:
				FLJIBJPOFDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				IJKEAFKNBND = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				if (MMGAMBLJGNH == null)
				{
					FLJMCLFIJNB = new FJENOBPJDDE.DIEBPLOKCEJ();
				}
				NJLELAOLJLP.ReadMessage(FLJMCLFIJNB);
				break;
			case 130u:
				if (MAGNBNPIICL == null)
				{
					CIDJMOHOENG = new GDLIIIJNPAE();
				}
				NJLELAOLJLP.ReadMessage(CIDJMOHOENG);
				break;
			case 138u:
				JNMOLEMNPNA.AddEntriesFrom(ref NJLELAOLJLP, LEBOCLCDPEF);
				break;
			case 146u:
				if (IHPOIMEJOBI == null)
				{
					MPPCHJCKPJI = new KJOLMJKDCJN();
				}
				NJLELAOLJLP.ReadMessage(MPPCHJCKPJI);
				break;
			case 154u:
				FDDKEIPFAOG.AddEntriesFrom(ref NJLELAOLJLP, OPEMPIDACDM);
				break;
			case 160u:
				HOKAIEECPAM = (FJENOBPJDDE.KLIBFCBBNMM)NJLELAOLJLP.ReadEnum();
				break;
			case 168u:
				FFEIELHODCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				AKKIFAGKJCC = NJLELAOLJLP.ReadUInt64();
				break;
			case 184u:
				MIKCCNEDDPH = NJLELAOLJLP.ReadBool();
				break;
			case 192u:
				ANNFMKALHIH = NJLELAOLJLP.ReadBool();
				break;
			case 200u:
				AGDGOLDIADA = NJLELAOLJLP.ReadUInt32();
				break;
			case 208u:
				DNJPONIKOGD = (DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB)NJLELAOLJLP.ReadEnum();
				break;
			case 218u:
				ACOGPALPAFG.AddEntriesFrom(ref NJLELAOLJLP, JHJDPHGNOOO);
				break;
			case 224u:
				DOEEOAKCNIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 234u:
				if (EALCCLEBALE == null)
				{
					KCEJNELBHEC = new JLDADOPBPLH.NHDDLPFOEMK.BDFFPHHFJCI();
				}
				NJLELAOLJLP.ReadMessage(KCEJNELBHEC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AMJELKLFJNE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.EGIKDHJPDMN != null)
		{
			if (EGIKDHJPDMN == null)
			{
				FABFCJJJIHG = new FKAPKKPOBDI();
			}
			FABFCJJJIHG.MergeFrom(FAGMGGJEEDO.FABFCJJJIHG);
		}
		if (FAGMGGJEEDO.KKKCENBMFKI != 0)
		{
			KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
		}
		if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
		{
			BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
		}
		if (FAGMGGJEEDO.HOIIAPEPJDH != 0)
		{
			HOIIAPEPJDH = FAGMGGJEEDO.HOIIAPEPJDH;
		}
		OCFEFLMNFDH.Add(FAGMGGJEEDO.OCFEFLMNFDH);
		PKHCBCIBKOD.Add(FAGMGGJEEDO.PKHCBCIBKOD);
		OBNEIOFKDFF.Add(FAGMGGJEEDO.OBNEIOFKDFF);
		IOIMLFGKLIJ.Add(FAGMGGJEEDO.IOIMLFGKLIJ);
		DFOOPEKDBPB.Add(FAGMGGJEEDO.DFOOPEKDBPB);
		NNAGJJOIFLE.Add(FAGMGGJEEDO.NNAGJJOIFLE);
		if (FAGMGGJEEDO.FLJIBJPOFDB != 0)
		{
			FLJIBJPOFDB = FAGMGGJEEDO.FLJIBJPOFDB;
		}
		if (FAGMGGJEEDO.IJKEAFKNBND != 0)
		{
			IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
		}
		if (FAGMGGJEEDO.MMGAMBLJGNH != null)
		{
			if (MMGAMBLJGNH == null)
			{
				FLJMCLFIJNB = new FJENOBPJDDE.DIEBPLOKCEJ();
			}
			FLJMCLFIJNB.MergeFrom(FAGMGGJEEDO.FLJMCLFIJNB);
		}
		if (FAGMGGJEEDO.MAGNBNPIICL != null)
		{
			if (MAGNBNPIICL == null)
			{
				CIDJMOHOENG = new GDLIIIJNPAE();
			}
			CIDJMOHOENG.MergeFrom(FAGMGGJEEDO.CIDJMOHOENG);
		}
		JNMOLEMNPNA.Add(FAGMGGJEEDO.JNMOLEMNPNA);
		if (FAGMGGJEEDO.IHPOIMEJOBI != null)
		{
			if (IHPOIMEJOBI == null)
			{
				MPPCHJCKPJI = new KJOLMJKDCJN();
			}
			MPPCHJCKPJI.MergeFrom(FAGMGGJEEDO.MPPCHJCKPJI);
		}
		FDDKEIPFAOG.Add(FAGMGGJEEDO.FDDKEIPFAOG);
		if (FAGMGGJEEDO.HOKAIEECPAM != FJENOBPJDDE.KLIBFCBBNMM.WaitGainOrder)
		{
			HOKAIEECPAM = FAGMGGJEEDO.HOKAIEECPAM;
		}
		if (FAGMGGJEEDO.FFEIELHODCB != 0)
		{
			FFEIELHODCB = FAGMGGJEEDO.FFEIELHODCB;
		}
		if (FAGMGGJEEDO.AKKIFAGKJCC != 0L)
		{
			AKKIFAGKJCC = FAGMGGJEEDO.AKKIFAGKJCC;
		}
		if (FAGMGGJEEDO.MIKCCNEDDPH)
		{
			MIKCCNEDDPH = FAGMGGJEEDO.MIKCCNEDDPH;
		}
		if (FAGMGGJEEDO.ANNFMKALHIH)
		{
			ANNFMKALHIH = FAGMGGJEEDO.ANNFMKALHIH;
		}
		if (FAGMGGJEEDO.AGDGOLDIADA != 0)
		{
			AGDGOLDIADA = FAGMGGJEEDO.AGDGOLDIADA;
		}
		if (FAGMGGJEEDO.DNJPONIKOGD != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
		{
			DNJPONIKOGD = FAGMGGJEEDO.DNJPONIKOGD;
		}
		ACOGPALPAFG.Add(FAGMGGJEEDO.ACOGPALPAFG);
		if (FAGMGGJEEDO.DOEEOAKCNIO != 0)
		{
			DOEEOAKCNIO = FAGMGGJEEDO.DOEEOAKCNIO;
		}
		if (FAGMGGJEEDO.EALCCLEBALE != null)
		{
			if (EALCCLEBALE == null)
			{
				KCEJNELBHEC = new JLDADOPBPLH.NHDDLPFOEMK.BDFFPHHFJCI();
			}
			KCEJNELBHEC.MergeFrom(FAGMGGJEEDO.KCEJNELBHEC);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AMJELKLFJNE(AMJELKLFJNE FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		EGIKDHJPDMN = ((FAGMGGJEEDO.EGIKDHJPDMN != null) ? FAGMGGJEEDO.EGIKDHJPDMN.Clone() : null);
		ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		LANJDJMLNKF = FAGMGGJEEDO.LANJDJMLNKF;
		OCFEFLMNFDH = FAGMGGJEEDO.OCFEFLMNFDH.Clone();
		PKHCBCIBKOD = FAGMGGJEEDO.PKHCBCIBKOD.Clone();
		OBNEIOFKDFF = FAGMGGJEEDO.OBNEIOFKDFF.Clone();
		IOIMLFGKLIJ = FAGMGGJEEDO.IOIMLFGKLIJ.Clone();
		DFOOPEKDBPB = FAGMGGJEEDO.DFOOPEKDBPB.Clone();
		NNAGJJOIFLE = FAGMGGJEEDO.NNAGJJOIFLE.Clone();
		BEHLCBFKKAP = FAGMGGJEEDO.BEHLCBFKKAP;
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		MMGAMBLJGNH = ((FAGMGGJEEDO.MMGAMBLJGNH != null) ? FAGMGGJEEDO.MMGAMBLJGNH.Clone() : null);
		MAGNBNPIICL = ((FAGMGGJEEDO.MAGNBNPIICL != null) ? FAGMGGJEEDO.MAGNBNPIICL.Clone() : null);
		JNMOLEMNPNA = FAGMGGJEEDO.JNMOLEMNPNA.Clone();
		IHPOIMEJOBI = ((FAGMGGJEEDO.IHPOIMEJOBI != null) ? FAGMGGJEEDO.IHPOIMEJOBI.Clone() : null);
		FDDKEIPFAOG = FAGMGGJEEDO.FDDKEIPFAOG.Clone();
		CMNEFBBBOJJ = FAGMGGJEEDO.CMNEFBBBOJJ;
		ODHNKHDHIAI = FAGMGGJEEDO.ODHNKHDHIAI;
		FGAPMLHADHP = FAGMGGJEEDO.FGAPMLHADHP;
		KGBFKELODJA = FAGMGGJEEDO.KGBFKELODJA;
		IIDDJNLBKKE = FAGMGGJEEDO.IIDDJNLBKKE;
		CIDJNEGLKNG = FAGMGGJEEDO.CIDJNEGLKNG;
		FMDJAPHMJHM = FAGMGGJEEDO.FMDJAPHMJHM;
		ACOGPALPAFG = FAGMGGJEEDO.ACOGPALPAFG.Clone();
		CDAOJCAMICB = FAGMGGJEEDO.CDAOJCAMICB;
		EALCCLEBALE = ((FAGMGGJEEDO.EALCCLEBALE != null) ? FAGMGGJEEDO.EALCCLEBALE.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (EGIKDHJPDMN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FABFCJJJIHG);
		}
		if (KKKCENBMFKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		if (HOIIAPEPJDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HOIIAPEPJDH);
		}
		OCFEFLMNFDH.WriteTo(ref PIDKCNDGKEF, HMLFHPEPKOI);
		PKHCBCIBKOD.WriteTo(ref PIDKCNDGKEF, JFDMAOJPKGL);
		OBNEIOFKDFF.WriteTo(ref PIDKCNDGKEF, IAEBOBEBGLC);
		IOIMLFGKLIJ.WriteTo(ref PIDKCNDGKEF, DPCEBLJEAHD);
		DFOOPEKDBPB.WriteTo(ref PIDKCNDGKEF, MMBIJGOIDJF);
		NNAGJJOIFLE.WriteTo(ref PIDKCNDGKEF, OAMJOOIKIEM);
		if (FLJIBJPOFDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(FLJIBJPOFDB);
		}
		if (IJKEAFKNBND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(IJKEAFKNBND);
		}
		if (MMGAMBLJGNH != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(FLJMCLFIJNB);
		}
		if (MAGNBNPIICL != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(CIDJMOHOENG);
		}
		JNMOLEMNPNA.WriteTo(ref PIDKCNDGKEF, LEBOCLCDPEF);
		if (IHPOIMEJOBI != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(MPPCHJCKPJI);
		}
		FDDKEIPFAOG.WriteTo(ref PIDKCNDGKEF, OPEMPIDACDM);
		if (HOKAIEECPAM != FJENOBPJDDE.KLIBFCBBNMM.WaitGainOrder)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteEnum((int)HOKAIEECPAM);
		}
		if (FFEIELHODCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(FFEIELHODCB);
		}
		if (AKKIFAGKJCC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt64(AKKIFAGKJCC);
		}
		if (MIKCCNEDDPH)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteBool(MIKCCNEDDPH);
		}
		if (ANNFMKALHIH)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteBool(ANNFMKALHIH);
		}
		if (AGDGOLDIADA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(AGDGOLDIADA);
		}
		if (DNJPONIKOGD != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteEnum((int)DNJPONIKOGD);
		}
		ACOGPALPAFG.WriteTo(ref PIDKCNDGKEF, JHJDPHGNOOO);
		if (DOEEOAKCNIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(DOEEOAKCNIO);
		}
		if (EALCCLEBALE != null)
		{
			PIDKCNDGKEF.WriteRawTag(234, 1);
			PIDKCNDGKEF.WriteMessage(KCEJNELBHEC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AMJELKLFJNE FAGMGGJEEDO)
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
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!object.Equals(FABFCJJJIHG, FAGMGGJEEDO.FABFCJJJIHG))
		{
			return false;
		}
		if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		if (HOIIAPEPJDH != FAGMGGJEEDO.HOIIAPEPJDH)
		{
			return false;
		}
		if (!OCFEFLMNFDH.Equals(FAGMGGJEEDO.OCFEFLMNFDH))
		{
			return false;
		}
		if (!PKHCBCIBKOD.Equals(FAGMGGJEEDO.PKHCBCIBKOD))
		{
			return false;
		}
		if (!OBNEIOFKDFF.Equals(FAGMGGJEEDO.OBNEIOFKDFF))
		{
			return false;
		}
		if (!IOIMLFGKLIJ.Equals(FAGMGGJEEDO.IOIMLFGKLIJ))
		{
			return false;
		}
		if (!DFOOPEKDBPB.Equals(FAGMGGJEEDO.DFOOPEKDBPB))
		{
			return false;
		}
		if (!PAAJNOONAOC.Equals(FAGMGGJEEDO.PAAJNOONAOC))
		{
			return false;
		}
		if (FLJIBJPOFDB != FAGMGGJEEDO.FLJIBJPOFDB)
		{
			return false;
		}
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		if (!object.Equals(FLJMCLFIJNB, FAGMGGJEEDO.FLJMCLFIJNB))
		{
			return false;
		}
		if (!object.Equals(CIDJMOHOENG, FAGMGGJEEDO.CIDJMOHOENG))
		{
			return false;
		}
		if (!CKODOHIKMIF.Equals(FAGMGGJEEDO.CKODOHIKMIF))
		{
			return false;
		}
		if (!object.Equals(MPPCHJCKPJI, FAGMGGJEEDO.MPPCHJCKPJI))
		{
			return false;
		}
		if (!OCPEOEKKGDG.Equals(FAGMGGJEEDO.OCPEOEKKGDG))
		{
			return false;
		}
		if (HOKAIEECPAM != FAGMGGJEEDO.HOKAIEECPAM)
		{
			return false;
		}
		if (FFEIELHODCB != FAGMGGJEEDO.FFEIELHODCB)
		{
			return false;
		}
		if (AKKIFAGKJCC != FAGMGGJEEDO.AKKIFAGKJCC)
		{
			return false;
		}
		if (MIKCCNEDDPH != FAGMGGJEEDO.MIKCCNEDDPH)
		{
			return false;
		}
		if (ANNFMKALHIH != FAGMGGJEEDO.ANNFMKALHIH)
		{
			return false;
		}
		if (AGDGOLDIADA != FAGMGGJEEDO.AGDGOLDIADA)
		{
			return false;
		}
		if (DNJPONIKOGD != FAGMGGJEEDO.DNJPONIKOGD)
		{
			return false;
		}
		if (!PBOAIIHLMIN.Equals(FAGMGGJEEDO.PBOAIIHLMIN))
		{
			return false;
		}
		if (DOEEOAKCNIO != FAGMGGJEEDO.DOEEOAKCNIO)
		{
			return false;
		}
		if (!object.Equals(KCEJNELBHEC, FAGMGGJEEDO.KCEJNELBHEC))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (EGIKDHJPDMN != null)
		{
			num ^= FABFCJJJIHG.GetHashCode();
		}
		if (KKKCENBMFKI != 0)
		{
			num ^= KKKCENBMFKI.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		if (HOIIAPEPJDH != 0)
		{
			num ^= HOIIAPEPJDH.GetHashCode();
		}
		num ^= OCFEFLMNFDH.GetHashCode();
		num ^= PKHCBCIBKOD.GetHashCode();
		num ^= OBNEIOFKDFF.GetHashCode();
		num ^= IOIMLFGKLIJ.GetHashCode();
		num ^= DFOOPEKDBPB.GetHashCode();
		num ^= PAAJNOONAOC.GetHashCode();
		if (FLJIBJPOFDB != 0)
		{
			num ^= FLJIBJPOFDB.GetHashCode();
		}
		if (IJKEAFKNBND != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		if (MMGAMBLJGNH != null)
		{
			num ^= FLJMCLFIJNB.GetHashCode();
		}
		if (MAGNBNPIICL != null)
		{
			num ^= CIDJMOHOENG.GetHashCode();
		}
		num ^= CKODOHIKMIF.GetHashCode();
		if (IHPOIMEJOBI != null)
		{
			num ^= MPPCHJCKPJI.GetHashCode();
		}
		num ^= OCPEOEKKGDG.GetHashCode();
		if (HOKAIEECPAM != FJENOBPJDDE.KLIBFCBBNMM.WaitGainOrder)
		{
			num ^= HOKAIEECPAM.GetHashCode();
		}
		if (FFEIELHODCB != 0)
		{
			num ^= FFEIELHODCB.GetHashCode();
		}
		if (AKKIFAGKJCC != 0L)
		{
			num ^= AKKIFAGKJCC.GetHashCode();
		}
		if (MIKCCNEDDPH)
		{
			num ^= MIKCCNEDDPH.GetHashCode();
		}
		if (ANNFMKALHIH)
		{
			num ^= ANNFMKALHIH.GetHashCode();
		}
		if (AGDGOLDIADA != 0)
		{
			num ^= AGDGOLDIADA.GetHashCode();
		}
		if (DNJPONIKOGD != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
		{
			num ^= DNJPONIKOGD.GetHashCode();
		}
		num ^= PBOAIIHLMIN.GetHashCode();
		if (DOEEOAKCNIO != 0)
		{
			num ^= DOEEOAKCNIO.GetHashCode();
		}
		if (EALCCLEBALE != null)
		{
			num ^= KCEJNELBHEC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
