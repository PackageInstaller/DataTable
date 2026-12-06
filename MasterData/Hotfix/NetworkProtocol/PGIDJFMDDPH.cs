using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using ProtoObject;

public sealed class PGIDJFMDDPH : IMessage<PGIDJFMDDPH>, IMessage, IEquatable<PGIDJFMDDPH>, IDeepCloneable<PGIDJFMDDPH>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class IBFLKBGCOKM
	{
		public enum NEFDFKFLPFO
		{
			[OriginalName("Normal")]
			Normal,
			[OriginalName("RecnnFullMapAOIEnd")]
			RecnnFullMapAoiend
		}

		public sealed class DJFICEOMFGF : IMessage<DJFICEOMFGF>, IMessage, IEquatable<DJFICEOMFGF>, IDeepCloneable<DJFICEOMFGF>, IBufferMessage
		{
			public enum BCFAMAOIBGO
			{
				None = 0,
				All = 1,
				Player = 2,
				Monster = 4,
				MUpdate = 8,
				Pick = 3,
				Retreat = 5,
				Loot = 6,
				SlgInfo = 7,
				AirDrops = 9,
				Interaction = 10,
				ItUpdate = 11,
				Trigger = 12,
				TrUpdate = 13,
				GlobalEnemyWarn = 16,
				EventResult = 17,
				AttrPack = 34,
				RemoveElemId = 35,
				UpdateType = 36,
				Car = 37,
				CarUpdate = 38,
				LeaveAoi = 39,
				MapInfo = 40,
				RoomState = 41,
				Revive = 42,
				Point = 43,
				SlgDamageInfo = 44
			}

			private static readonly MessageParser<DJFICEOMFGF> MMNJJHHIGGP = new MessageParser<DJFICEOMFGF>(() => new DJFICEOMFGF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KKJHBHBHHGC = 14;

			private uint EJANLFAKBLK;

			public const int LANOGKAMNIM = 1;

			public const int NOFOOCMELHL = 2;

			public const int GIMGECPADHB = 4;

			public const int GCPBAIFGNCL = 8;

			public const int HGGFIBDKJFC = 3;

			public const int CBENFHPEAPM = 5;

			public const int CICIIECENEC = 6;

			public const int FIHPDABJPAK = 7;

			public const int HFCHJMMOHCA = 9;

			public const int HDFPHLMDPAM = 10;

			public const int CHMLFLABGOI = 11;

			public const int JJLMDDNPIKG = 12;

			public const int KLAAGIFEECB = 13;

			public const int GANOHBEGAFF = 16;

			public const int EKACFOGIHII = 17;

			public const int HFKJPGDDDAA = 34;

			public const int LDNOCDIOIHC = 35;

			public const int GGFLONMNMFC = 36;

			public const int CEKOOKIEEED = 37;

			public const int HCAHGOGIJOK = 38;

			public const int JDMCKOMNFPA = 39;

			public const int NNLKKPGCPPO = 40;

			public const int BCOCHPFLFLD = 41;

			public const int HMNGNGDOLBL = 42;

			public const int JCPFIHABGJF = 43;

			public const int DGCNODDKNON = 44;

			private object ADCPJPLDBEE;

			private BCFAMAOIBGO FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DJFICEOMFGF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => PGIDJFMDDPH.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OBMPCABEPHF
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GBDDENNDLIH LIHJJMOOKNP
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.All)
					{
						return null;
					}
					return (GBDDENNDLIH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.All : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF NEPGIDBICHN
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.Player)
					{
						return null;
					}
					return (GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.Player : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IMHMOIGOLNC NENHHLCOHPF
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.Monster)
					{
						return null;
					}
					return (IMHMOIGOLNC)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.Monster : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IMHMOIGOLNC.JHGLPNECNIF.FAFANLDCEPD GADIOANEMGL
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.MUpdate)
					{
						return null;
					}
					return (IMHMOIGOLNC.JHGLPNECNIF.FAFANLDCEPD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.MUpdate : BCFAMAOIBGO.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KDHAIMHHNNF ODDMLHJIHPJ
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.Pick)
					{
						return null;
					}
					return (KDHAIMHHNNF)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.Pick : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CFIIBDBKGMM MHPGFAOHMBG
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.Retreat)
					{
						return null;
					}
					return (CFIIBDBKGMM)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.Retreat : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			[Obsolete]
			public NFEOJIAIMEF CODCJHIPCNN
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.Loot)
					{
						return null;
					}
					return (NFEOJIAIMEF)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.Loot : BCFAMAOIBGO.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public SLGInfo IMBBDCEDKKC
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.SlgInfo)
					{
						return null;
					}
					return (SLGInfo)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.SlgInfo : BCFAMAOIBGO.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			[Obsolete]
			public JHHBHHCKMDN PLPCPFBMOJH
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.AirDrops)
					{
						return null;
					}
					return (JHHBHHCKMDN)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.AirDrops : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DGJLFHADLFC DAMCOCEBPJB
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.Interaction)
					{
						return null;
					}
					return (DGJLFHADLFC)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.Interaction : BCFAMAOIBGO.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD AJAGALHNOBL
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.ItUpdate)
					{
						return null;
					}
					return (DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.ItUpdate : BCFAMAOIBGO.None);
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OHDDODKMLMF BHJJHABHLIL
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.Trigger)
					{
						return null;
					}
					return (OHDDODKMLMF)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.Trigger : BCFAMAOIBGO.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			[Obsolete]
			public OHDDODKMLMF.HAICCPHCJMB.BNKNONKAMGH OCDDHINCLBM
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.TrUpdate)
					{
						return null;
					}
					return (OHDDODKMLMF.HAICCPHCJMB.BNKNONKAMGH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.TrUpdate : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JPCDLOEHGIN.CIFOJPDJAKG.NBLMKKDFIPB IGMBBKOKCBA
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.GlobalEnemyWarn)
					{
						return null;
					}
					return (JPCDLOEHGIN.CIFOJPDJAKG.NBLMKKDFIPB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.GlobalEnemyWarn : BCFAMAOIBGO.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CAACJJFPMAO PHNLJJOKODG
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.EventResult)
					{
						return null;
					}
					return (CAACJJFPMAO)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.EventResult : BCFAMAOIBGO.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE KMAJHNNEGKF
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.AttrPack)
					{
						return null;
					}
					return (HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.AttrPack : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint MNHAHEHAOPG
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.RemoveElemId)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = BCFAMAOIBGO.RemoveElemId;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEFDFKFLPFO ILHJJCKDBCP
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.UpdateType)
					{
						return NEFDFKFLPFO.Normal;
					}
					return (NEFDFKFLPFO)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = BCFAMAOIBGO.UpdateType;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PGNDIBICFMI DHNLPEJJABB
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.Car)
					{
						return null;
					}
					return (PGNDIBICFMI)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.Car : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PGNDIBICFMI.BCKOALPEENJ.GHLCLOMLDEA MPJIJMGIHAL
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.CarUpdate)
					{
						return null;
					}
					return (PGNDIBICFMI.BCKOALPEENJ.GHLCLOMLDEA)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.CarUpdate : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KEMEEEMKFOD JKEGONCDAGD
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.LeaveAoi)
					{
						return null;
					}
					return (KEMEEEMKFOD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.LeaveAoi : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AKKCPHNDGIK HKDFPCHFHEB
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.MapInfo)
					{
						return null;
					}
					return (AKKCPHNDGIK)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.MapInfo : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KCBFBENBHFM KFLNOBLBMKA
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.RoomState)
					{
						return null;
					}
					return (KCBFBENBHFM)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.RoomState : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DDHFNLJIIKK CFJCDKOALEN
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.Revive)
					{
						return null;
					}
					return (DDHFNLJIIKK)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.Revive : BCFAMAOIBGO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FMGBEOFMIDM
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.Point)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = BCFAMAOIBGO.Point;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PDAPDIDGNIE AIOKFMEHHLI
			{
				get
				{
					if (FMJKOJJGBMA != BCFAMAOIBGO.SlgDamageInfo)
					{
						return null;
					}
					return (PDAPDIDGNIE)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BCFAMAOIBGO.SlgDamageInfo : BCFAMAOIBGO.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BCFAMAOIBGO OCBKOKIHDOB => FMJKOJJGBMA;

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
					case 10u:
					{
						GBDDENNDLIH gBDDENNDLIH = new GBDDENNDLIH();
						if (FMJKOJJGBMA == BCFAMAOIBGO.All)
						{
							gBDDENNDLIH.MergeFrom(LIHJJMOOKNP);
						}
						NJLELAOLJLP.ReadMessage(gBDDENNDLIH);
						LIHJJMOOKNP = gBDDENNDLIH;
						break;
					}
					case 18u:
					{
						GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF iBFKLKEPDHF = new GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF();
						if (FMJKOJJGBMA == BCFAMAOIBGO.Player)
						{
							iBFKLKEPDHF.MergeFrom(NEPGIDBICHN);
						}
						NJLELAOLJLP.ReadMessage(iBFKLKEPDHF);
						NEPGIDBICHN = iBFKLKEPDHF;
						break;
					}
					case 26u:
					{
						KDHAIMHHNNF kDHAIMHHNNF = new KDHAIMHHNNF();
						if (FMJKOJJGBMA == BCFAMAOIBGO.Pick)
						{
							kDHAIMHHNNF.MergeFrom(ODDMLHJIHPJ);
						}
						NJLELAOLJLP.ReadMessage(kDHAIMHHNNF);
						ODDMLHJIHPJ = kDHAIMHHNNF;
						break;
					}
					case 34u:
					{
						IMHMOIGOLNC iMHMOIGOLNC = new IMHMOIGOLNC();
						if (FMJKOJJGBMA == BCFAMAOIBGO.Monster)
						{
							iMHMOIGOLNC.MergeFrom(NENHHLCOHPF);
						}
						NJLELAOLJLP.ReadMessage(iMHMOIGOLNC);
						NENHHLCOHPF = iMHMOIGOLNC;
						break;
					}
					case 42u:
					{
						CFIIBDBKGMM cFIIBDBKGMM = new CFIIBDBKGMM();
						if (FMJKOJJGBMA == BCFAMAOIBGO.Retreat)
						{
							cFIIBDBKGMM.MergeFrom(MHPGFAOHMBG);
						}
						NJLELAOLJLP.ReadMessage(cFIIBDBKGMM);
						MHPGFAOHMBG = cFIIBDBKGMM;
						break;
					}
					case 50u:
					{
						NFEOJIAIMEF nFEOJIAIMEF = new NFEOJIAIMEF();
						if (FMJKOJJGBMA == BCFAMAOIBGO.Loot)
						{
							nFEOJIAIMEF.MergeFrom(CODCJHIPCNN);
						}
						NJLELAOLJLP.ReadMessage(nFEOJIAIMEF);
						CODCJHIPCNN = nFEOJIAIMEF;
						break;
					}
					case 58u:
					{
						SLGInfo sLGInfo = new SLGInfo();
						if (FMJKOJJGBMA == BCFAMAOIBGO.SlgInfo)
						{
							sLGInfo.MergeFrom(IMBBDCEDKKC);
						}
						NJLELAOLJLP.ReadMessage(sLGInfo);
						IMBBDCEDKKC = sLGInfo;
						break;
					}
					case 66u:
					{
						IMHMOIGOLNC.JHGLPNECNIF.FAFANLDCEPD fAFANLDCEPD = new IMHMOIGOLNC.JHGLPNECNIF.FAFANLDCEPD();
						if (FMJKOJJGBMA == BCFAMAOIBGO.MUpdate)
						{
							fAFANLDCEPD.MergeFrom(GADIOANEMGL);
						}
						NJLELAOLJLP.ReadMessage(fAFANLDCEPD);
						GADIOANEMGL = fAFANLDCEPD;
						break;
					}
					case 74u:
					{
						JHHBHHCKMDN jHHBHHCKMDN = new JHHBHHCKMDN();
						if (FMJKOJJGBMA == BCFAMAOIBGO.AirDrops)
						{
							jHHBHHCKMDN.MergeFrom(PLPCPFBMOJH);
						}
						NJLELAOLJLP.ReadMessage(jHHBHHCKMDN);
						PLPCPFBMOJH = jHHBHHCKMDN;
						break;
					}
					case 82u:
					{
						DGJLFHADLFC dGJLFHADLFC = new DGJLFHADLFC();
						if (FMJKOJJGBMA == BCFAMAOIBGO.Interaction)
						{
							dGJLFHADLFC.MergeFrom(DAMCOCEBPJB);
						}
						NJLELAOLJLP.ReadMessage(dGJLFHADLFC);
						DAMCOCEBPJB = dGJLFHADLFC;
						break;
					}
					case 90u:
					{
						DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD fAADKBIGABD = new DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD();
						if (FMJKOJJGBMA == BCFAMAOIBGO.ItUpdate)
						{
							fAADKBIGABD.MergeFrom(AJAGALHNOBL);
						}
						NJLELAOLJLP.ReadMessage(fAADKBIGABD);
						AJAGALHNOBL = fAADKBIGABD;
						break;
					}
					case 98u:
					{
						OHDDODKMLMF oHDDODKMLMF = new OHDDODKMLMF();
						if (FMJKOJJGBMA == BCFAMAOIBGO.Trigger)
						{
							oHDDODKMLMF.MergeFrom(BHJJHABHLIL);
						}
						NJLELAOLJLP.ReadMessage(oHDDODKMLMF);
						BHJJHABHLIL = oHDDODKMLMF;
						break;
					}
					case 106u:
					{
						OHDDODKMLMF.HAICCPHCJMB.BNKNONKAMGH bNKNONKAMGH = new OHDDODKMLMF.HAICCPHCJMB.BNKNONKAMGH();
						if (FMJKOJJGBMA == BCFAMAOIBGO.TrUpdate)
						{
							bNKNONKAMGH.MergeFrom(OCDDHINCLBM);
						}
						NJLELAOLJLP.ReadMessage(bNKNONKAMGH);
						OCDDHINCLBM = bNKNONKAMGH;
						break;
					}
					case 112u:
						OBMPCABEPHF = NJLELAOLJLP.ReadUInt32();
						break;
					case 130u:
					{
						JPCDLOEHGIN.CIFOJPDJAKG.NBLMKKDFIPB nBLMKKDFIPB = new JPCDLOEHGIN.CIFOJPDJAKG.NBLMKKDFIPB();
						if (FMJKOJJGBMA == BCFAMAOIBGO.GlobalEnemyWarn)
						{
							nBLMKKDFIPB.MergeFrom(IGMBBKOKCBA);
						}
						NJLELAOLJLP.ReadMessage(nBLMKKDFIPB);
						IGMBBKOKCBA = nBLMKKDFIPB;
						break;
					}
					case 138u:
					{
						CAACJJFPMAO cAACJJFPMAO = new CAACJJFPMAO();
						if (FMJKOJJGBMA == BCFAMAOIBGO.EventResult)
						{
							cAACJJFPMAO.MergeFrom(PHNLJJOKODG);
						}
						NJLELAOLJLP.ReadMessage(cAACJJFPMAO);
						PHNLJJOKODG = cAACJJFPMAO;
						break;
					}
					case 274u:
					{
						HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE nPGCAFNECLE = new HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE();
						if (FMJKOJJGBMA == BCFAMAOIBGO.AttrPack)
						{
							nPGCAFNECLE.MergeFrom(KMAJHNNEGKF);
						}
						NJLELAOLJLP.ReadMessage(nPGCAFNECLE);
						KMAJHNNEGKF = nPGCAFNECLE;
						break;
					}
					case 280u:
						MNHAHEHAOPG = NJLELAOLJLP.ReadUInt32();
						break;
					case 288u:
						ADCPJPLDBEE = NJLELAOLJLP.ReadEnum();
						FMJKOJJGBMA = BCFAMAOIBGO.UpdateType;
						break;
					case 298u:
					{
						PGNDIBICFMI pGNDIBICFMI = new PGNDIBICFMI();
						if (FMJKOJJGBMA == BCFAMAOIBGO.Car)
						{
							pGNDIBICFMI.MergeFrom(DHNLPEJJABB);
						}
						NJLELAOLJLP.ReadMessage(pGNDIBICFMI);
						DHNLPEJJABB = pGNDIBICFMI;
						break;
					}
					case 306u:
					{
						PGNDIBICFMI.BCKOALPEENJ.GHLCLOMLDEA gHLCLOMLDEA = new PGNDIBICFMI.BCKOALPEENJ.GHLCLOMLDEA();
						if (FMJKOJJGBMA == BCFAMAOIBGO.CarUpdate)
						{
							gHLCLOMLDEA.MergeFrom(MPJIJMGIHAL);
						}
						NJLELAOLJLP.ReadMessage(gHLCLOMLDEA);
						MPJIJMGIHAL = gHLCLOMLDEA;
						break;
					}
					case 314u:
					{
						KEMEEEMKFOD kEMEEEMKFOD = new KEMEEEMKFOD();
						if (FMJKOJJGBMA == BCFAMAOIBGO.LeaveAoi)
						{
							kEMEEEMKFOD.MergeFrom(JKEGONCDAGD);
						}
						NJLELAOLJLP.ReadMessage(kEMEEEMKFOD);
						JKEGONCDAGD = kEMEEEMKFOD;
						break;
					}
					case 322u:
					{
						AKKCPHNDGIK aKKCPHNDGIK = new AKKCPHNDGIK();
						if (FMJKOJJGBMA == BCFAMAOIBGO.MapInfo)
						{
							aKKCPHNDGIK.MergeFrom(HKDFPCHFHEB);
						}
						NJLELAOLJLP.ReadMessage(aKKCPHNDGIK);
						HKDFPCHFHEB = aKKCPHNDGIK;
						break;
					}
					case 330u:
					{
						KCBFBENBHFM kCBFBENBHFM = new KCBFBENBHFM();
						if (FMJKOJJGBMA == BCFAMAOIBGO.RoomState)
						{
							kCBFBENBHFM.MergeFrom(KFLNOBLBMKA);
						}
						NJLELAOLJLP.ReadMessage(kCBFBENBHFM);
						KFLNOBLBMKA = kCBFBENBHFM;
						break;
					}
					case 338u:
					{
						DDHFNLJIIKK dDHFNLJIIKK = new DDHFNLJIIKK();
						if (FMJKOJJGBMA == BCFAMAOIBGO.Revive)
						{
							dDHFNLJIIKK.MergeFrom(CFJCDKOALEN);
						}
						NJLELAOLJLP.ReadMessage(dDHFNLJIIKK);
						CFJCDKOALEN = dDHFNLJIIKK;
						break;
					}
					case 344u:
						FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
						break;
					case 354u:
					{
						PDAPDIDGNIE pDAPDIDGNIE = new PDAPDIDGNIE();
						if (FMJKOJJGBMA == BCFAMAOIBGO.SlgDamageInfo)
						{
							pDAPDIDGNIE.MergeFrom(AIOKFMEHHLI);
						}
						NJLELAOLJLP.ReadMessage(pDAPDIDGNIE);
						AIOKFMEHHLI = pDAPDIDGNIE;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DJFICEOMFGF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.OBMPCABEPHF != 0)
				{
					OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case BCFAMAOIBGO.All:
					if (LIHJJMOOKNP == null)
					{
						LIHJJMOOKNP = new GBDDENNDLIH();
					}
					LIHJJMOOKNP.MergeFrom(FAGMGGJEEDO.LIHJJMOOKNP);
					break;
				case BCFAMAOIBGO.Player:
					if (NEPGIDBICHN == null)
					{
						NEPGIDBICHN = new GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF();
					}
					NEPGIDBICHN.MergeFrom(FAGMGGJEEDO.NEPGIDBICHN);
					break;
				case BCFAMAOIBGO.Monster:
					if (NENHHLCOHPF == null)
					{
						NENHHLCOHPF = new IMHMOIGOLNC();
					}
					NENHHLCOHPF.MergeFrom(FAGMGGJEEDO.NENHHLCOHPF);
					break;
				case BCFAMAOIBGO.MUpdate:
					if (GADIOANEMGL == null)
					{
						GADIOANEMGL = new IMHMOIGOLNC.JHGLPNECNIF.FAFANLDCEPD();
					}
					GADIOANEMGL.MergeFrom(FAGMGGJEEDO.GADIOANEMGL);
					break;
				case BCFAMAOIBGO.Pick:
					if (ODDMLHJIHPJ == null)
					{
						ODDMLHJIHPJ = new KDHAIMHHNNF();
					}
					ODDMLHJIHPJ.MergeFrom(FAGMGGJEEDO.ODDMLHJIHPJ);
					break;
				case BCFAMAOIBGO.Retreat:
					if (MHPGFAOHMBG == null)
					{
						MHPGFAOHMBG = new CFIIBDBKGMM();
					}
					MHPGFAOHMBG.MergeFrom(FAGMGGJEEDO.MHPGFAOHMBG);
					break;
				case BCFAMAOIBGO.Loot:
					if (CODCJHIPCNN == null)
					{
						CODCJHIPCNN = new NFEOJIAIMEF();
					}
					CODCJHIPCNN.MergeFrom(FAGMGGJEEDO.CODCJHIPCNN);
					break;
				case BCFAMAOIBGO.SlgInfo:
					if (IMBBDCEDKKC == null)
					{
						IMBBDCEDKKC = new SLGInfo();
					}
					IMBBDCEDKKC.MergeFrom(FAGMGGJEEDO.IMBBDCEDKKC);
					break;
				case BCFAMAOIBGO.AirDrops:
					if (PLPCPFBMOJH == null)
					{
						PLPCPFBMOJH = new JHHBHHCKMDN();
					}
					PLPCPFBMOJH.MergeFrom(FAGMGGJEEDO.PLPCPFBMOJH);
					break;
				case BCFAMAOIBGO.Interaction:
					if (DAMCOCEBPJB == null)
					{
						DAMCOCEBPJB = new DGJLFHADLFC();
					}
					DAMCOCEBPJB.MergeFrom(FAGMGGJEEDO.DAMCOCEBPJB);
					break;
				case BCFAMAOIBGO.ItUpdate:
					if (AJAGALHNOBL == null)
					{
						AJAGALHNOBL = new DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD();
					}
					AJAGALHNOBL.MergeFrom(FAGMGGJEEDO.AJAGALHNOBL);
					break;
				case BCFAMAOIBGO.Trigger:
					if (BHJJHABHLIL == null)
					{
						BHJJHABHLIL = new OHDDODKMLMF();
					}
					BHJJHABHLIL.MergeFrom(FAGMGGJEEDO.BHJJHABHLIL);
					break;
				case BCFAMAOIBGO.TrUpdate:
					if (OCDDHINCLBM == null)
					{
						OCDDHINCLBM = new OHDDODKMLMF.HAICCPHCJMB.BNKNONKAMGH();
					}
					OCDDHINCLBM.MergeFrom(FAGMGGJEEDO.OCDDHINCLBM);
					break;
				case BCFAMAOIBGO.GlobalEnemyWarn:
					if (IGMBBKOKCBA == null)
					{
						IGMBBKOKCBA = new JPCDLOEHGIN.CIFOJPDJAKG.NBLMKKDFIPB();
					}
					IGMBBKOKCBA.MergeFrom(FAGMGGJEEDO.IGMBBKOKCBA);
					break;
				case BCFAMAOIBGO.EventResult:
					if (PHNLJJOKODG == null)
					{
						PHNLJJOKODG = new CAACJJFPMAO();
					}
					PHNLJJOKODG.MergeFrom(FAGMGGJEEDO.PHNLJJOKODG);
					break;
				case BCFAMAOIBGO.AttrPack:
					if (KMAJHNNEGKF == null)
					{
						KMAJHNNEGKF = new HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE();
					}
					KMAJHNNEGKF.MergeFrom(FAGMGGJEEDO.KMAJHNNEGKF);
					break;
				case BCFAMAOIBGO.RemoveElemId:
					MNHAHEHAOPG = FAGMGGJEEDO.MNHAHEHAOPG;
					break;
				case BCFAMAOIBGO.UpdateType:
					ILHJJCKDBCP = FAGMGGJEEDO.ILHJJCKDBCP;
					break;
				case BCFAMAOIBGO.Car:
					if (DHNLPEJJABB == null)
					{
						DHNLPEJJABB = new PGNDIBICFMI();
					}
					DHNLPEJJABB.MergeFrom(FAGMGGJEEDO.DHNLPEJJABB);
					break;
				case BCFAMAOIBGO.CarUpdate:
					if (MPJIJMGIHAL == null)
					{
						MPJIJMGIHAL = new PGNDIBICFMI.BCKOALPEENJ.GHLCLOMLDEA();
					}
					MPJIJMGIHAL.MergeFrom(FAGMGGJEEDO.MPJIJMGIHAL);
					break;
				case BCFAMAOIBGO.LeaveAoi:
					if (JKEGONCDAGD == null)
					{
						JKEGONCDAGD = new KEMEEEMKFOD();
					}
					JKEGONCDAGD.MergeFrom(FAGMGGJEEDO.JKEGONCDAGD);
					break;
				case BCFAMAOIBGO.MapInfo:
					if (HKDFPCHFHEB == null)
					{
						HKDFPCHFHEB = new AKKCPHNDGIK();
					}
					HKDFPCHFHEB.MergeFrom(FAGMGGJEEDO.HKDFPCHFHEB);
					break;
				case BCFAMAOIBGO.RoomState:
					if (KFLNOBLBMKA == null)
					{
						KFLNOBLBMKA = new KCBFBENBHFM();
					}
					KFLNOBLBMKA.MergeFrom(FAGMGGJEEDO.KFLNOBLBMKA);
					break;
				case BCFAMAOIBGO.Revive:
					if (CFJCDKOALEN == null)
					{
						CFJCDKOALEN = new DDHFNLJIIKK();
					}
					CFJCDKOALEN.MergeFrom(FAGMGGJEEDO.CFJCDKOALEN);
					break;
				case BCFAMAOIBGO.Point:
					FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
					break;
				case BCFAMAOIBGO.SlgDamageInfo:
					if (AIOKFMEHHLI == null)
					{
						AIOKFMEHHLI = new PDAPDIDGNIE();
					}
					AIOKFMEHHLI.MergeFrom(FAGMGGJEEDO.AIOKFMEHHLI);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DJFICEOMFGF()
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
			public DJFICEOMFGF(DJFICEOMFGF FAGMGGJEEDO)
				: this()
			{
				EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case BCFAMAOIBGO.All:
					LIHJJMOOKNP = FAGMGGJEEDO.LIHJJMOOKNP.Clone();
					break;
				case BCFAMAOIBGO.Player:
					NEPGIDBICHN = FAGMGGJEEDO.NEPGIDBICHN.Clone();
					break;
				case BCFAMAOIBGO.Monster:
					NENHHLCOHPF = FAGMGGJEEDO.NENHHLCOHPF.Clone();
					break;
				case BCFAMAOIBGO.MUpdate:
					GADIOANEMGL = FAGMGGJEEDO.GADIOANEMGL.Clone();
					break;
				case BCFAMAOIBGO.Pick:
					ODDMLHJIHPJ = FAGMGGJEEDO.ODDMLHJIHPJ.Clone();
					break;
				case BCFAMAOIBGO.Retreat:
					MHPGFAOHMBG = FAGMGGJEEDO.MHPGFAOHMBG.Clone();
					break;
				case BCFAMAOIBGO.Loot:
					CODCJHIPCNN = FAGMGGJEEDO.CODCJHIPCNN.Clone();
					break;
				case BCFAMAOIBGO.SlgInfo:
					IMBBDCEDKKC = FAGMGGJEEDO.IMBBDCEDKKC.Clone();
					break;
				case BCFAMAOIBGO.AirDrops:
					PLPCPFBMOJH = FAGMGGJEEDO.PLPCPFBMOJH.Clone();
					break;
				case BCFAMAOIBGO.Interaction:
					DAMCOCEBPJB = FAGMGGJEEDO.DAMCOCEBPJB.Clone();
					break;
				case BCFAMAOIBGO.ItUpdate:
					AJAGALHNOBL = FAGMGGJEEDO.AJAGALHNOBL.Clone();
					break;
				case BCFAMAOIBGO.Trigger:
					BHJJHABHLIL = FAGMGGJEEDO.BHJJHABHLIL.Clone();
					break;
				case BCFAMAOIBGO.TrUpdate:
					OCDDHINCLBM = FAGMGGJEEDO.OCDDHINCLBM.Clone();
					break;
				case BCFAMAOIBGO.GlobalEnemyWarn:
					IGMBBKOKCBA = FAGMGGJEEDO.IGMBBKOKCBA.Clone();
					break;
				case BCFAMAOIBGO.EventResult:
					PHNLJJOKODG = FAGMGGJEEDO.PHNLJJOKODG.Clone();
					break;
				case BCFAMAOIBGO.AttrPack:
					KMAJHNNEGKF = FAGMGGJEEDO.KMAJHNNEGKF.Clone();
					break;
				case BCFAMAOIBGO.RemoveElemId:
					MNHAHEHAOPG = FAGMGGJEEDO.MNHAHEHAOPG;
					break;
				case BCFAMAOIBGO.UpdateType:
					ILHJJCKDBCP = FAGMGGJEEDO.ILHJJCKDBCP;
					break;
				case BCFAMAOIBGO.Car:
					DHNLPEJJABB = FAGMGGJEEDO.DHNLPEJJABB.Clone();
					break;
				case BCFAMAOIBGO.CarUpdate:
					MPJIJMGIHAL = FAGMGGJEEDO.MPJIJMGIHAL.Clone();
					break;
				case BCFAMAOIBGO.LeaveAoi:
					JKEGONCDAGD = FAGMGGJEEDO.JKEGONCDAGD.Clone();
					break;
				case BCFAMAOIBGO.MapInfo:
					HKDFPCHFHEB = FAGMGGJEEDO.HKDFPCHFHEB.Clone();
					break;
				case BCFAMAOIBGO.RoomState:
					KFLNOBLBMKA = FAGMGGJEEDO.KFLNOBLBMKA.Clone();
					break;
				case BCFAMAOIBGO.Revive:
					CFJCDKOALEN = FAGMGGJEEDO.CFJCDKOALEN.Clone();
					break;
				case BCFAMAOIBGO.Point:
					FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
					break;
				case BCFAMAOIBGO.SlgDamageInfo:
					AIOKFMEHHLI = FAGMGGJEEDO.AIOKFMEHHLI.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (OBMPCABEPHF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OBMPCABEPHF);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.All)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LIHJJMOOKNP);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Player)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NEPGIDBICHN);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Monster)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NENHHLCOHPF);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.MUpdate)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GADIOANEMGL);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Pick)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(ODDMLHJIHPJ);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Retreat)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MHPGFAOHMBG);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Loot)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CODCJHIPCNN);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.SlgInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(IMBBDCEDKKC);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.AirDrops)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(PLPCPFBMOJH);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Interaction)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(DAMCOCEBPJB);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.ItUpdate)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(AJAGALHNOBL);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Trigger)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BHJJHABHLIL);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.TrUpdate)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OCDDHINCLBM);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.GlobalEnemyWarn)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(IGMBBKOKCBA);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.EventResult)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(PHNLJJOKODG);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.AttrPack)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(KMAJHNNEGKF);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.RemoveElemId)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(MNHAHEHAOPG);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.UpdateType)
				{
					num += 2 + CodedOutputStream.ComputeEnumSize((int)ILHJJCKDBCP);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Car)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(DHNLPEJJABB);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.CarUpdate)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(MPJIJMGIHAL);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.LeaveAoi)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(JKEGONCDAGD);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.MapInfo)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(HKDFPCHFHEB);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.RoomState)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(KFLNOBLBMKA);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Revive)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(CFJCDKOALEN);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Point)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.SlgDamageInfo)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(AIOKFMEHHLI);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DJFICEOMFGF FAGMGGJEEDO)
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
				if (!object.Equals(LIHJJMOOKNP, FAGMGGJEEDO.LIHJJMOOKNP))
				{
					return false;
				}
				if (!object.Equals(NEPGIDBICHN, FAGMGGJEEDO.NEPGIDBICHN))
				{
					return false;
				}
				if (!object.Equals(NENHHLCOHPF, FAGMGGJEEDO.NENHHLCOHPF))
				{
					return false;
				}
				if (!object.Equals(GADIOANEMGL, FAGMGGJEEDO.GADIOANEMGL))
				{
					return false;
				}
				if (!object.Equals(ODDMLHJIHPJ, FAGMGGJEEDO.ODDMLHJIHPJ))
				{
					return false;
				}
				if (!object.Equals(MHPGFAOHMBG, FAGMGGJEEDO.MHPGFAOHMBG))
				{
					return false;
				}
				if (!object.Equals(CODCJHIPCNN, FAGMGGJEEDO.CODCJHIPCNN))
				{
					return false;
				}
				if (!object.Equals(IMBBDCEDKKC, FAGMGGJEEDO.IMBBDCEDKKC))
				{
					return false;
				}
				if (!object.Equals(PLPCPFBMOJH, FAGMGGJEEDO.PLPCPFBMOJH))
				{
					return false;
				}
				if (!object.Equals(DAMCOCEBPJB, FAGMGGJEEDO.DAMCOCEBPJB))
				{
					return false;
				}
				if (!object.Equals(AJAGALHNOBL, FAGMGGJEEDO.AJAGALHNOBL))
				{
					return false;
				}
				if (!object.Equals(BHJJHABHLIL, FAGMGGJEEDO.BHJJHABHLIL))
				{
					return false;
				}
				if (!object.Equals(OCDDHINCLBM, FAGMGGJEEDO.OCDDHINCLBM))
				{
					return false;
				}
				if (!object.Equals(IGMBBKOKCBA, FAGMGGJEEDO.IGMBBKOKCBA))
				{
					return false;
				}
				if (!object.Equals(PHNLJJOKODG, FAGMGGJEEDO.PHNLJJOKODG))
				{
					return false;
				}
				if (!object.Equals(KMAJHNNEGKF, FAGMGGJEEDO.KMAJHNNEGKF))
				{
					return false;
				}
				if (MNHAHEHAOPG != FAGMGGJEEDO.MNHAHEHAOPG)
				{
					return false;
				}
				if (ILHJJCKDBCP != FAGMGGJEEDO.ILHJJCKDBCP)
				{
					return false;
				}
				if (!object.Equals(DHNLPEJJABB, FAGMGGJEEDO.DHNLPEJJABB))
				{
					return false;
				}
				if (!object.Equals(MPJIJMGIHAL, FAGMGGJEEDO.MPJIJMGIHAL))
				{
					return false;
				}
				if (!object.Equals(JKEGONCDAGD, FAGMGGJEEDO.JKEGONCDAGD))
				{
					return false;
				}
				if (!object.Equals(HKDFPCHFHEB, FAGMGGJEEDO.HKDFPCHFHEB))
				{
					return false;
				}
				if (!object.Equals(KFLNOBLBMKA, FAGMGGJEEDO.KFLNOBLBMKA))
				{
					return false;
				}
				if (!object.Equals(CFJCDKOALEN, FAGMGGJEEDO.CFJCDKOALEN))
				{
					return false;
				}
				if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
				{
					return false;
				}
				if (!object.Equals(AIOKFMEHHLI, FAGMGGJEEDO.AIOKFMEHHLI))
				{
					return false;
				}
				if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DJFICEOMFGF);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = BCFAMAOIBGO.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FMJKOJJGBMA == BCFAMAOIBGO.All)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(LIHJJMOOKNP);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Player)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(NEPGIDBICHN);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Pick)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(ODDMLHJIHPJ);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Monster)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(NENHHLCOHPF);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Retreat)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(MHPGFAOHMBG);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Loot)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(CODCJHIPCNN);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.SlgInfo)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(IMBBDCEDKKC);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.MUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(66);
					PIDKCNDGKEF.WriteMessage(GADIOANEMGL);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.AirDrops)
				{
					PIDKCNDGKEF.WriteRawTag(74);
					PIDKCNDGKEF.WriteMessage(PLPCPFBMOJH);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Interaction)
				{
					PIDKCNDGKEF.WriteRawTag(82);
					PIDKCNDGKEF.WriteMessage(DAMCOCEBPJB);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.ItUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(AJAGALHNOBL);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Trigger)
				{
					PIDKCNDGKEF.WriteRawTag(98);
					PIDKCNDGKEF.WriteMessage(BHJJHABHLIL);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.TrUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(106);
					PIDKCNDGKEF.WriteMessage(OCDDHINCLBM);
				}
				if (OBMPCABEPHF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(112);
					PIDKCNDGKEF.WriteUInt32(OBMPCABEPHF);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.GlobalEnemyWarn)
				{
					PIDKCNDGKEF.WriteRawTag(130, 1);
					PIDKCNDGKEF.WriteMessage(IGMBBKOKCBA);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.EventResult)
				{
					PIDKCNDGKEF.WriteRawTag(138, 1);
					PIDKCNDGKEF.WriteMessage(PHNLJJOKODG);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.AttrPack)
				{
					PIDKCNDGKEF.WriteRawTag(146, 2);
					PIDKCNDGKEF.WriteMessage(KMAJHNNEGKF);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.RemoveElemId)
				{
					PIDKCNDGKEF.WriteRawTag(152, 2);
					PIDKCNDGKEF.WriteUInt32(MNHAHEHAOPG);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.UpdateType)
				{
					PIDKCNDGKEF.WriteRawTag(160, 2);
					PIDKCNDGKEF.WriteEnum((int)ILHJJCKDBCP);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Car)
				{
					PIDKCNDGKEF.WriteRawTag(170, 2);
					PIDKCNDGKEF.WriteMessage(DHNLPEJJABB);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.CarUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(178, 2);
					PIDKCNDGKEF.WriteMessage(MPJIJMGIHAL);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.LeaveAoi)
				{
					PIDKCNDGKEF.WriteRawTag(186, 2);
					PIDKCNDGKEF.WriteMessage(JKEGONCDAGD);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.MapInfo)
				{
					PIDKCNDGKEF.WriteRawTag(194, 2);
					PIDKCNDGKEF.WriteMessage(HKDFPCHFHEB);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.RoomState)
				{
					PIDKCNDGKEF.WriteRawTag(202, 2);
					PIDKCNDGKEF.WriteMessage(KFLNOBLBMKA);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Revive)
				{
					PIDKCNDGKEF.WriteRawTag(210, 2);
					PIDKCNDGKEF.WriteMessage(CFJCDKOALEN);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Point)
				{
					PIDKCNDGKEF.WriteRawTag(216, 2);
					PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.SlgDamageInfo)
				{
					PIDKCNDGKEF.WriteRawTag(226, 2);
					PIDKCNDGKEF.WriteMessage(AIOKFMEHHLI);
				}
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
				if (OBMPCABEPHF != 0)
				{
					num ^= OBMPCABEPHF.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.All)
				{
					num ^= LIHJJMOOKNP.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Player)
				{
					num ^= NEPGIDBICHN.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Monster)
				{
					num ^= NENHHLCOHPF.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.MUpdate)
				{
					num ^= GADIOANEMGL.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Pick)
				{
					num ^= ODDMLHJIHPJ.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Retreat)
				{
					num ^= MHPGFAOHMBG.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Loot)
				{
					num ^= CODCJHIPCNN.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.SlgInfo)
				{
					num ^= IMBBDCEDKKC.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.AirDrops)
				{
					num ^= PLPCPFBMOJH.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Interaction)
				{
					num ^= DAMCOCEBPJB.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.ItUpdate)
				{
					num ^= AJAGALHNOBL.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Trigger)
				{
					num ^= BHJJHABHLIL.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.TrUpdate)
				{
					num ^= OCDDHINCLBM.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.GlobalEnemyWarn)
				{
					num ^= IGMBBKOKCBA.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.EventResult)
				{
					num ^= PHNLJJOKODG.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.AttrPack)
				{
					num ^= KMAJHNNEGKF.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.RemoveElemId)
				{
					num ^= MNHAHEHAOPG.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.UpdateType)
				{
					num ^= ILHJJCKDBCP.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Car)
				{
					num ^= DHNLPEJJABB.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.CarUpdate)
				{
					num ^= MPJIJMGIHAL.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.LeaveAoi)
				{
					num ^= JKEGONCDAGD.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.MapInfo)
				{
					num ^= HKDFPCHFHEB.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.RoomState)
				{
					num ^= KFLNOBLBMKA.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Revive)
				{
					num ^= CFJCDKOALEN.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.Point)
				{
					num ^= FMGBEOFMIDM.GetHashCode();
				}
				if (FMJKOJJGBMA == BCFAMAOIBGO.SlgDamageInfo)
				{
					num ^= AIOKFMEHHLI.GetHashCode();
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
			public DJFICEOMFGF Clone()
			{
				return new DJFICEOMFGF(this);
			}
		}

		public sealed class AKKCPHNDGIK : IMessage<AKKCPHNDGIK>, IMessage, IEquatable<AKKCPHNDGIK>, IDeepCloneable<AKKCPHNDGIK>, IBufferMessage
		{
			private static readonly MessageParser<AKKCPHNDGIK> MMNJJHHIGGP = new MessageParser<AKKCPHNDGIK>(() => new AKKCPHNDGIK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int FCOKNEMFFLP = 1;

			private static readonly MapField<uint, int>.Codec FFGGHDENIJN = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 10u);

			private readonly MapField<uint, int> PPIKBLOMFAC = new MapField<uint, int>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<AKKCPHNDGIK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => PGIDJFMDDPH.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, int> HAAPBONNPNI => PPIKBLOMFAC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AKKCPHNDGIK()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AKKCPHNDGIK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!HAAPBONNPNI.Equals(FAGMGGJEEDO.HAAPBONNPNI))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AKKCPHNDGIK Clone()
			{
				return new AKKCPHNDGIK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(AKKCPHNDGIK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					PPIKBLOMFAC.Add(FAGMGGJEEDO.PPIKBLOMFAC);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AKKCPHNDGIK(AKKCPHNDGIK FAGMGGJEEDO)
				: this()
			{
				PPIKBLOMFAC = FAGMGGJEEDO.PPIKBLOMFAC.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				PPIKBLOMFAC.WriteTo(ref PIDKCNDGKEF, FFGGHDENIJN);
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						PPIKBLOMFAC.AddEntriesFrom(ref NJLELAOLJLP, FFGGHDENIJN);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AKKCPHNDGIK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += PPIKBLOMFAC.CalculateSize(FFGGHDENIJN);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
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
				num ^= HAAPBONNPNI.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class KDHAIMHHNNF : IMessage<KDHAIMHHNNF>, IMessage, IEquatable<KDHAIMHHNNF>, IDeepCloneable<KDHAIMHHNNF>, IBufferMessage
		{
			private static readonly MessageParser<KDHAIMHHNNF> MMNJJHHIGGP = new MessageParser<KDHAIMHHNNF>(() => new KDHAIMHHNNF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int CKDBEPGPGPG = 2;

			private uint DMIAACJIJEI;

			public const int FGLBPGIOFDM = 3;

			private uint KAAHDHPBBDI;

			public const int GFFKMDNFIBN = 4;

			private static readonly FieldCodec<ulong> AFAHOKMMKID = FieldCodec.ForUInt64(34u);

			private readonly RepeatedField<ulong> AILMACHBHLC = new RepeatedField<ulong>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KDHAIMHHNNF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => PGIDJFMDDPH.AJBGJDMNCDO.NestedTypes.get_Item(2);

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
			public uint OMABFIDECGE
			{
				get
				{
					return DMIAACJIJEI;
				}
				set
				{
					DMIAACJIJEI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DDJBFOIOGCC
			{
				get
				{
					return KAAHDHPBBDI;
				}
				set
				{
					KAAHDHPBBDI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<ulong> FDADICAIGDD => AILMACHBHLC;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KDHAIMHHNNF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.OMABFIDECGE != 0)
					{
						OMABFIDECGE = FAGMGGJEEDO.OMABFIDECGE;
					}
					if (FAGMGGJEEDO.DDJBFOIOGCC != 0)
					{
						DDJBFOIOGCC = FAGMGGJEEDO.DDJBFOIOGCC;
					}
					AILMACHBHLC.Add(FAGMGGJEEDO.AILMACHBHLC);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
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
				if (OMABFIDECGE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMABFIDECGE);
				}
				if (DDJBFOIOGCC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DDJBFOIOGCC);
				}
				num += AILMACHBHLC.CalculateSize(AFAHOKMMKID);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KDHAIMHHNNF Clone()
			{
				return new KDHAIMHHNNF(this);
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
						OMABFIDECGE = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						DDJBFOIOGCC = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
					case 34u:
						AILMACHBHLC.AddEntriesFrom(ref NJLELAOLJLP, AFAHOKMMKID);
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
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
				if (OMABFIDECGE != 0)
				{
					num ^= OMABFIDECGE.GetHashCode();
				}
				if (DDJBFOIOGCC != 0)
				{
					num ^= DDJBFOIOGCC.GetHashCode();
				}
				num ^= AILMACHBHLC.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KDHAIMHHNNF FAGMGGJEEDO)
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
				if (OMABFIDECGE != FAGMGGJEEDO.OMABFIDECGE)
				{
					return false;
				}
				if (DDJBFOIOGCC != FAGMGGJEEDO.DDJBFOIOGCC)
				{
					return false;
				}
				if (!AILMACHBHLC.Equals(FAGMGGJEEDO.AILMACHBHLC))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (OMABFIDECGE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OMABFIDECGE);
				}
				if (DDJBFOIOGCC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(DDJBFOIOGCC);
				}
				AILMACHBHLC.WriteTo(ref PIDKCNDGKEF, AFAHOKMMKID);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KDHAIMHHNNF);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KDHAIMHHNNF(KDHAIMHHNNF FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				DMIAACJIJEI = FAGMGGJEEDO.DMIAACJIJEI;
				KAAHDHPBBDI = FAGMGGJEEDO.KAAHDHPBBDI;
				AILMACHBHLC = FAGMGGJEEDO.AILMACHBHLC.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KDHAIMHHNNF()
			{
			}
		}

		public sealed class NGBCHKKAIEI : IMessage<NGBCHKKAIEI>, IMessage, IEquatable<NGBCHKKAIEI>, IDeepCloneable<NGBCHKKAIEI>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class NKKDPEJJCNC
			{
				public sealed class GAKMCCEGOFE : IMessage<GAKMCCEGOFE>, IMessage, IEquatable<GAKMCCEGOFE>, IDeepCloneable<GAKMCCEGOFE>, IBufferMessage
				{
					private static readonly MessageParser<GAKMCCEGOFE> MMNJJHHIGGP = new MessageParser<GAKMCCEGOFE>(() => new GAKMCCEGOFE());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int MIEOHHEGMIH = 1;

					private ulong NAJBBPEDLOM;

					public const int GAONLKEMEMH = 2;

					private Timestamp AJDCDDPNLNL;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<GAKMCCEGOFE> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => NGBCHKKAIEI.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public ulong BJHIGAPDGBP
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
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GAKMCCEGOFE(GAKMCCEGOFE FAGMGGJEEDO)
						: this()
					{
						NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
						AJDCDDPNLNL = ((FAGMGGJEEDO.AJDCDDPNLNL != null) ? FAGMGGJEEDO.AJDCDDPNLNL.Clone() : null);
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GAKMCCEGOFE()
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
								BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
								break;
							case 18u:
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
					public bool Equals(GAKMCCEGOFE FAGMGGJEEDO)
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
						if (!object.Equals(GDFGOLLMMHI, FAGMGGJEEDO.GDFGOLLMMHI))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as GAKMCCEGOFE);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (BJHIGAPDGBP != 0L)
						{
							num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
						}
						if (AJDCDDPNLNL != null)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(GDFGOLLMMHI);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(GAKMCCEGOFE FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
						{
							BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
						}
						if (FAGMGGJEEDO.AJDCDDPNLNL != null)
						{
							if (AJDCDDPNLNL == null)
							{
								GDFGOLLMMHI = new Timestamp();
							}
							GDFGOLLMMHI.MergeFrom(FAGMGGJEEDO.GDFGOLLMMHI);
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
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (BJHIGAPDGBP != 0L)
						{
							num ^= BJHIGAPDGBP.GetHashCode();
						}
						if (AJDCDDPNLNL != null)
						{
							num ^= GDFGOLLMMHI.GetHashCode();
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
						if (BJHIGAPDGBP != 0L)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
						}
						if (AJDCDDPNLNL != null)
						{
							PIDKCNDGKEF.WriteRawTag(18);
							PIDKCNDGKEF.WriteMessage(GDFGOLLMMHI);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GAKMCCEGOFE Clone()
					{
						return new GAKMCCEGOFE(this);
					}
				}

				public sealed class ODAKNOAEGID : IMessage<ODAKNOAEGID>, IMessage, IEquatable<ODAKNOAEGID>, IDeepCloneable<ODAKNOAEGID>, IBufferMessage
				{
					private static readonly MessageParser<ODAKNOAEGID> MMNJJHHIGGP = new MessageParser<ODAKNOAEGID>(() => new ODAKNOAEGID());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int AHPCCAMPION = 1;

					private static readonly FieldCodec<DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI> JCJEFEPJDDF = FieldCodec.ForMessage(10u, DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI.IDHIIDONIOL);

					private readonly RepeatedField<DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI> FGKHLDKKLJL = new RepeatedField<DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI>();

					public const int KEELDPCGKHD = 2;

					private Timestamp OFCOCGDFILK;

					public const int LDEDPMCNDGJ = 3;

					private static readonly FieldCodec<FCBAIIPIBMH> MGOIIKNLKBE = FieldCodec.ForMessage(26u, FCBAIIPIBMH.IDHIIDONIOL);

					private readonly RepeatedField<FCBAIIPIBMH> CKOGDKBLCGM = new RepeatedField<FCBAIIPIBMH>();

					public const int NJINIGBOGHE = 4;

					private bool BDPKIEDHHOK;

					public const int IBDANEAIKPI = 5;

					private int JFCMEMECAFO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<ODAKNOAEGID> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => NGBCHKKAIEI.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI> IJKEAFKNBND => FGKHLDKKLJL;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public Timestamp JFFNKHLBPFC
					{
						get
						{
							return OFCOCGDFILK;
						}
						set
						{
							OFCOCGDFILK = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<FCBAIIPIBMH> BEGGJMADLDC => CKOGDKBLCGM;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool OJOMHNJJACP
					{
						get
						{
							return BDPKIEDHHOK;
						}
						set
						{
							BDPKIEDHHOK = value;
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
					public bool Equals(ODAKNOAEGID FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
						{
							return false;
						}
						if (!object.Equals(JFFNKHLBPFC, FAGMGGJEEDO.JFFNKHLBPFC))
						{
							return false;
						}
						if (!CKOGDKBLCGM.Equals(FAGMGGJEEDO.CKOGDKBLCGM))
						{
							return false;
						}
						if (OJOMHNJJACP != FAGMGGJEEDO.OJOMHNJJACP)
						{
							return false;
						}
						if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(ODAKNOAEGID FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
						if (FAGMGGJEEDO.OFCOCGDFILK != null)
						{
							if (OFCOCGDFILK == null)
							{
								JFFNKHLBPFC = new Timestamp();
							}
							JFFNKHLBPFC.MergeFrom(FAGMGGJEEDO.JFFNKHLBPFC);
						}
						CKOGDKBLCGM.Add(FAGMGGJEEDO.CKOGDKBLCGM);
						if (FAGMGGJEEDO.OJOMHNJJACP)
						{
							OJOMHNJJACP = FAGMGGJEEDO.OJOMHNJJACP;
						}
						if (FAGMGGJEEDO.JENMMJFKBCO != 0)
						{
							JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
						}
						KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public ODAKNOAEGID Clone()
					{
						return new ODAKNOAEGID(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
						if (OFCOCGDFILK != null)
						{
							PIDKCNDGKEF.WriteRawTag(18);
							PIDKCNDGKEF.WriteMessage(JFFNKHLBPFC);
						}
						CKOGDKBLCGM.WriteTo(ref PIDKCNDGKEF, MGOIIKNLKBE);
						if (OJOMHNJJACP)
						{
							PIDKCNDGKEF.WriteRawTag(32);
							PIDKCNDGKEF.WriteBool(OJOMHNJJACP);
						}
						if (JENMMJFKBCO != 0)
						{
							PIDKCNDGKEF.WriteRawTag(40);
							PIDKCNDGKEF.WriteInt32(JENMMJFKBCO);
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
						return Equals(FAGMGGJEEDO as ODAKNOAEGID);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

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
							case 10u:
								FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
								break;
							case 18u:
								if (OFCOCGDFILK == null)
								{
									JFFNKHLBPFC = new Timestamp();
								}
								NJLELAOLJLP.ReadMessage(JFFNKHLBPFC);
								break;
							case 26u:
								CKOGDKBLCGM.AddEntriesFrom(ref NJLELAOLJLP, MGOIIKNLKBE);
								break;
							case 32u:
								OJOMHNJJACP = NJLELAOLJLP.ReadBool();
								break;
							case 40u:
								JENMMJFKBCO = NJLELAOLJLP.ReadInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public ODAKNOAEGID(ODAKNOAEGID FAGMGGJEEDO)
						: this()
					{
						FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
						OFCOCGDFILK = ((FAGMGGJEEDO.OFCOCGDFILK != null) ? FAGMGGJEEDO.OFCOCGDFILK.Clone() : null);
						CKOGDKBLCGM = FAGMGGJEEDO.CKOGDKBLCGM.Clone();
						BDPKIEDHHOK = FAGMGGJEEDO.BDPKIEDHHOK;
						JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public ODAKNOAEGID()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= FGKHLDKKLJL.GetHashCode();
						if (OFCOCGDFILK != null)
						{
							num ^= JFFNKHLBPFC.GetHashCode();
						}
						num ^= CKOGDKBLCGM.GetHashCode();
						if (OJOMHNJJACP)
						{
							num ^= OJOMHNJJACP.GetHashCode();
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
					public int CalculateSize()
					{
						int num = 0;
						num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
						if (OFCOCGDFILK != null)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(JFFNKHLBPFC);
						}
						num += CKOGDKBLCGM.CalculateSize(MGOIIKNLKBE);
						if (OJOMHNJJACP)
						{
							num += 2;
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
				}

				public sealed class MHMHDANMDMM : IMessage<MHMHDANMDMM>, IMessage, IEquatable<MHMHDANMDMM>, IDeepCloneable<MHMHDANMDMM>, IBufferMessage
				{
					public enum KHGEOOBDIEF
					{
						None,
						FollowEnemy,
						StareEnemy,
						Path,
						AiType,
						AiId
					}

					private static readonly MessageParser<MHMHDANMDMM> MMNJJHHIGGP = new MessageParser<MHMHDANMDMM>(() => new MHMHDANMDMM());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int JBIMFAHFLFI = 1;

					public const int KGODBPIIHKP = 2;

					public const int PBHEIAHKNJD = 3;

					public const int MEEOMIFPMJP = 4;

					public const int OBHJHIBHDPD = 5;

					private object ADCPJPLDBEE;

					private KHGEOOBDIEF FMJKOJJGBMA;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<MHMHDANMDMM> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => NGBCHKKAIEI.AJBGJDMNCDO.NestedTypes.get_Item(2);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public ulong EPNNPEMHNIE
					{
						get
						{
							if (FMJKOJJGBMA != KHGEOOBDIEF.FollowEnemy)
							{
								return 0uL;
							}
							return (ulong)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = KHGEOOBDIEF.FollowEnemy;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GAKMCCEGOFE FCOKPBOFGHO
					{
						get
						{
							if (FMJKOJJGBMA != KHGEOOBDIEF.StareEnemy)
							{
								return null;
							}
							return (GAKMCCEGOFE)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? KHGEOOBDIEF.StareEnemy : KHGEOOBDIEF.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public ODAKNOAEGID LPKNPCOLKDJ
					{
						get
						{
							if (FMJKOJJGBMA != KHGEOOBDIEF.Path)
							{
								return null;
							}
							return (ODAKNOAEGID)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? KHGEOOBDIEF.Path : KHGEOOBDIEF.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint FJAPHOMJOIN
					{
						get
						{
							if (FMJKOJJGBMA != KHGEOOBDIEF.AiType)
							{
								return 0u;
							}
							return (uint)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = KHGEOOBDIEF.AiType;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint DFBLLFKCJKJ
					{
						get
						{
							if (FMJKOJJGBMA != KHGEOOBDIEF.AiId)
							{
								return 0u;
							}
							return (uint)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = KHGEOOBDIEF.AiId;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KHGEOOBDIEF OCBKOKIHDOB => FMJKOJJGBMA;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MHMHDANMDMM()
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
								EPNNPEMHNIE = NJLELAOLJLP.ReadUInt64();
								break;
							case 18u:
							{
								GAKMCCEGOFE gAKMCCEGOFE = new GAKMCCEGOFE();
								if (FMJKOJJGBMA == KHGEOOBDIEF.StareEnemy)
								{
									gAKMCCEGOFE.MergeFrom(FCOKPBOFGHO);
								}
								NJLELAOLJLP.ReadMessage(gAKMCCEGOFE);
								FCOKPBOFGHO = gAKMCCEGOFE;
								break;
							}
							case 26u:
							{
								ODAKNOAEGID oDAKNOAEGID = new ODAKNOAEGID();
								if (FMJKOJJGBMA == KHGEOOBDIEF.Path)
								{
									oDAKNOAEGID.MergeFrom(LPKNPCOLKDJ);
								}
								NJLELAOLJLP.ReadMessage(oDAKNOAEGID);
								LPKNPCOLKDJ = oDAKNOAEGID;
								break;
							}
							case 32u:
								FJAPHOMJOIN = NJLELAOLJLP.ReadUInt32();
								break;
							case 40u:
								DFBLLFKCJKJ = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (FMJKOJJGBMA == KHGEOOBDIEF.FollowEnemy)
						{
							num ^= EPNNPEMHNIE.GetHashCode();
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.StareEnemy)
						{
							num ^= FCOKPBOFGHO.GetHashCode();
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.Path)
						{
							num ^= LPKNPCOLKDJ.GetHashCode();
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.AiType)
						{
							num ^= FJAPHOMJOIN.GetHashCode();
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.AiId)
						{
							num ^= DFBLLFKCJKJ.GetHashCode();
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
					public void IDIJPEEMDAB()
					{
						FMJKOJJGBMA = KHGEOOBDIEF.None;
						ADCPJPLDBEE = null;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (FMJKOJJGBMA == KHGEOOBDIEF.FollowEnemy)
						{
							num += 1 + CodedOutputStream.ComputeUInt64Size(EPNNPEMHNIE);
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.StareEnemy)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(FCOKPBOFGHO);
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.Path)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(LPKNPCOLKDJ);
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.AiType)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(FJAPHOMJOIN);
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.AiId)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(DFBLLFKCJKJ);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MHMHDANMDMM(MHMHDANMDMM FAGMGGJEEDO)
						: this()
					{
						switch (FAGMGGJEEDO.OCBKOKIHDOB)
						{
						case KHGEOOBDIEF.FollowEnemy:
							EPNNPEMHNIE = FAGMGGJEEDO.EPNNPEMHNIE;
							break;
						case KHGEOOBDIEF.StareEnemy:
							FCOKPBOFGHO = FAGMGGJEEDO.FCOKPBOFGHO.Clone();
							break;
						case KHGEOOBDIEF.Path:
							LPKNPCOLKDJ = FAGMGGJEEDO.LPKNPCOLKDJ.Clone();
							break;
						case KHGEOOBDIEF.AiType:
							FJAPHOMJOIN = FAGMGGJEEDO.FJAPHOMJOIN;
							break;
						case KHGEOOBDIEF.AiId:
							DFBLLFKCJKJ = FAGMGGJEEDO.DFBLLFKCJKJ;
							break;
						}
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(MHMHDANMDMM FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (EPNNPEMHNIE != FAGMGGJEEDO.EPNNPEMHNIE)
						{
							return false;
						}
						if (!object.Equals(FCOKPBOFGHO, FAGMGGJEEDO.FCOKPBOFGHO))
						{
							return false;
						}
						if (!object.Equals(LPKNPCOLKDJ, FAGMGGJEEDO.LPKNPCOLKDJ))
						{
							return false;
						}
						if (FJAPHOMJOIN != FAGMGGJEEDO.FJAPHOMJOIN)
						{
							return false;
						}
						if (DFBLLFKCJKJ != FAGMGGJEEDO.DFBLLFKCJKJ)
						{
							return false;
						}
						if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (FMJKOJJGBMA == KHGEOOBDIEF.FollowEnemy)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt64(EPNNPEMHNIE);
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.StareEnemy)
						{
							PIDKCNDGKEF.WriteRawTag(18);
							PIDKCNDGKEF.WriteMessage(FCOKPBOFGHO);
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.Path)
						{
							PIDKCNDGKEF.WriteRawTag(26);
							PIDKCNDGKEF.WriteMessage(LPKNPCOLKDJ);
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.AiType)
						{
							PIDKCNDGKEF.WriteRawTag(32);
							PIDKCNDGKEF.WriteUInt32(FJAPHOMJOIN);
						}
						if (FMJKOJJGBMA == KHGEOOBDIEF.AiId)
						{
							PIDKCNDGKEF.WriteRawTag(40);
							PIDKCNDGKEF.WriteUInt32(DFBLLFKCJKJ);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(MHMHDANMDMM FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						switch (FAGMGGJEEDO.OCBKOKIHDOB)
						{
						case KHGEOOBDIEF.FollowEnemy:
							EPNNPEMHNIE = FAGMGGJEEDO.EPNNPEMHNIE;
							break;
						case KHGEOOBDIEF.StareEnemy:
							if (FCOKPBOFGHO == null)
							{
								FCOKPBOFGHO = new GAKMCCEGOFE();
							}
							FCOKPBOFGHO.MergeFrom(FAGMGGJEEDO.FCOKPBOFGHO);
							break;
						case KHGEOOBDIEF.Path:
							if (LPKNPCOLKDJ == null)
							{
								LPKNPCOLKDJ = new ODAKNOAEGID();
							}
							LPKNPCOLKDJ.MergeFrom(FAGMGGJEEDO.LPKNPCOLKDJ);
							break;
						case KHGEOOBDIEF.AiType:
							FJAPHOMJOIN = FAGMGGJEEDO.FJAPHOMJOIN;
							break;
						case KHGEOOBDIEF.AiId:
							DFBLLFKCJKJ = FAGMGGJEEDO.DFBLLFKCJKJ;
							break;
						}
						KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as MHMHDANMDMM);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MHMHDANMDMM Clone()
					{
						return new MHMHDANMDMM(this);
					}
				}
			}

			private static readonly MessageParser<NGBCHKKAIEI> MMNJJHHIGGP = new MessageParser<NGBCHKKAIEI>(() => new NGBCHKKAIEI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JBIMFAHFLFI = 1;

			private ulong CIFCDAAKPEH;

			public const int KGODBPIIHKP = 2;

			private NKKDPEJJCNC.GAKMCCEGOFE BLGEGKLNDAP;

			public const int MEEOMIFPMJP = 3;

			private uint NHCPDCGECDC;

			public const int PBHEIAHKNJD = 4;

			private NKKDPEJJCNC.ODAKNOAEGID GNLIAMDGJOG;

			public const int OBHJHIBHDPD = 5;

			private uint ODPBANIPLNM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NGBCHKKAIEI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PGIDJFMDDPH.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ulong EPNNPEMHNIE
			{
				get
				{
					return CIFCDAAKPEH;
				}
				set
				{
					CIFCDAAKPEH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NKKDPEJJCNC.GAKMCCEGOFE FCOKPBOFGHO
			{
				get
				{
					return BLGEGKLNDAP;
				}
				set
				{
					BLGEGKLNDAP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FJAPHOMJOIN
			{
				get
				{
					return NHCPDCGECDC;
				}
				set
				{
					NHCPDCGECDC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NKKDPEJJCNC.ODAKNOAEGID LPKNPCOLKDJ
			{
				get
				{
					return GNLIAMDGJOG;
				}
				set
				{
					GNLIAMDGJOG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DFBLLFKCJKJ
			{
				get
				{
					return ODPBANIPLNM;
				}
				set
				{
					ODPBANIPLNM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NGBCHKKAIEI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.EPNNPEMHNIE != 0L)
				{
					EPNNPEMHNIE = FAGMGGJEEDO.EPNNPEMHNIE;
				}
				if (FAGMGGJEEDO.BLGEGKLNDAP != null)
				{
					if (BLGEGKLNDAP == null)
					{
						FCOKPBOFGHO = new NKKDPEJJCNC.GAKMCCEGOFE();
					}
					FCOKPBOFGHO.MergeFrom(FAGMGGJEEDO.FCOKPBOFGHO);
				}
				if (FAGMGGJEEDO.FJAPHOMJOIN != 0)
				{
					FJAPHOMJOIN = FAGMGGJEEDO.FJAPHOMJOIN;
				}
				if (FAGMGGJEEDO.GNLIAMDGJOG != null)
				{
					if (GNLIAMDGJOG == null)
					{
						LPKNPCOLKDJ = new NKKDPEJJCNC.ODAKNOAEGID();
					}
					LPKNPCOLKDJ.MergeFrom(FAGMGGJEEDO.LPKNPCOLKDJ);
				}
				if (FAGMGGJEEDO.DFBLLFKCJKJ != 0)
				{
					DFBLLFKCJKJ = FAGMGGJEEDO.DFBLLFKCJKJ;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (EPNNPEMHNIE != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(EPNNPEMHNIE);
				}
				if (BLGEGKLNDAP != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(FCOKPBOFGHO);
				}
				if (FJAPHOMJOIN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(FJAPHOMJOIN);
				}
				if (GNLIAMDGJOG != null)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(LPKNPCOLKDJ);
				}
				if (DFBLLFKCJKJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(DFBLLFKCJKJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				if (EPNNPEMHNIE != 0L)
				{
					num ^= EPNNPEMHNIE.GetHashCode();
				}
				if (BLGEGKLNDAP != null)
				{
					num ^= FCOKPBOFGHO.GetHashCode();
				}
				if (FJAPHOMJOIN != 0)
				{
					num ^= FJAPHOMJOIN.GetHashCode();
				}
				if (GNLIAMDGJOG != null)
				{
					num ^= LPKNPCOLKDJ.GetHashCode();
				}
				if (DFBLLFKCJKJ != 0)
				{
					num ^= DFBLLFKCJKJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NGBCHKKAIEI Clone()
			{
				return new NGBCHKKAIEI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NGBCHKKAIEI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (EPNNPEMHNIE != FAGMGGJEEDO.EPNNPEMHNIE)
				{
					return false;
				}
				if (!object.Equals(FCOKPBOFGHO, FAGMGGJEEDO.FCOKPBOFGHO))
				{
					return false;
				}
				if (FJAPHOMJOIN != FAGMGGJEEDO.FJAPHOMJOIN)
				{
					return false;
				}
				if (!object.Equals(LPKNPCOLKDJ, FAGMGGJEEDO.LPKNPCOLKDJ))
				{
					return false;
				}
				if (DFBLLFKCJKJ != FAGMGGJEEDO.DFBLLFKCJKJ)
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
			public NGBCHKKAIEI(NGBCHKKAIEI FAGMGGJEEDO)
				: this()
			{
				CIFCDAAKPEH = FAGMGGJEEDO.CIFCDAAKPEH;
				BLGEGKLNDAP = ((FAGMGGJEEDO.BLGEGKLNDAP != null) ? FAGMGGJEEDO.BLGEGKLNDAP.Clone() : null);
				NHCPDCGECDC = FAGMGGJEEDO.NHCPDCGECDC;
				GNLIAMDGJOG = ((FAGMGGJEEDO.GNLIAMDGJOG != null) ? FAGMGGJEEDO.GNLIAMDGJOG.Clone() : null);
				ODPBANIPLNM = FAGMGGJEEDO.ODPBANIPLNM;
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
						EPNNPEMHNIE = NJLELAOLJLP.ReadUInt64();
						break;
					case 18u:
						if (BLGEGKLNDAP == null)
						{
							FCOKPBOFGHO = new NKKDPEJJCNC.GAKMCCEGOFE();
						}
						NJLELAOLJLP.ReadMessage(FCOKPBOFGHO);
						break;
					case 24u:
						FJAPHOMJOIN = NJLELAOLJLP.ReadUInt32();
						break;
					case 34u:
						if (GNLIAMDGJOG == null)
						{
							LPKNPCOLKDJ = new NKKDPEJJCNC.ODAKNOAEGID();
						}
						NJLELAOLJLP.ReadMessage(LPKNPCOLKDJ);
						break;
					case 40u:
						DFBLLFKCJKJ = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NGBCHKKAIEI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (EPNNPEMHNIE != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(EPNNPEMHNIE);
				}
				if (BLGEGKLNDAP != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FCOKPBOFGHO);
				}
				if (FJAPHOMJOIN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FJAPHOMJOIN);
				}
				if (GNLIAMDGJOG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LPKNPCOLKDJ);
				}
				if (DFBLLFKCJKJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DFBLLFKCJKJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NGBCHKKAIEI()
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

		public sealed class IMHMOIGOLNC : IMessage<IMHMOIGOLNC>, IMessage, IEquatable<IMHMOIGOLNC>, IDeepCloneable<IMHMOIGOLNC>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class JHGLPNECNIF
			{
				public enum KIAIPEFNFKI
				{
					[OriginalName("InvalidPveVisionType")]
					InvalidPveVisionType,
					[OriginalName("PlayerEnterMyVision")]
					PlayerEnterMyVision,
					[OriginalName("PlayerLeaveMyVision")]
					PlayerLeaveMyVision
				}

				public enum AOHCEGJIIKL
				{
					[OriginalName("Invalid")]
					Invalid,
					[OriginalName("Normal")]
					Normal,
					[OriginalName("Die")]
					Die,
					[OriginalName("Battling")]
					Battling
				}

				public sealed class OAGJKOKMBNE : IMessage<OAGJKOKMBNE>, IMessage, IEquatable<OAGJKOKMBNE>, IDeepCloneable<OAGJKOKMBNE>, IBufferMessage
				{
					private static readonly MessageParser<OAGJKOKMBNE> MMNJJHHIGGP = new MessageParser<OAGJKOKMBNE>(() => new OAGJKOKMBNE());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int OCKGNFDNJHP = 2;

					private int KMEPBMOJCCM;

					public const int JLMJIKIGANJ = 3;

					private AKBDGCIIOLM DAGBGHEHBAJ;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<OAGJKOKMBNE> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => IMHMOIGOLNC.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int JGHOMMNALCB
					{
						get
						{
							return KMEPBMOJCCM;
						}
						set
						{
							KMEPBMOJCCM = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public AKBDGCIIOLM COLDJCAAFOG
					{
						get
						{
							return DAGBGHEHBAJ;
						}
						set
						{
							DAGBGHEHBAJ = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (JGHOMMNALCB != 0)
						{
							num ^= JGHOMMNALCB.GetHashCode();
						}
						if (DAGBGHEHBAJ != null)
						{
							num ^= COLDJCAAFOG.GetHashCode();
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
						if (JGHOMMNALCB != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(JGHOMMNALCB);
						}
						if (DAGBGHEHBAJ != null)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(COLDJCAAFOG);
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
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (JGHOMMNALCB != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(JGHOMMNALCB);
						}
						if (DAGBGHEHBAJ != null)
						{
							PIDKCNDGKEF.WriteRawTag(26);
							PIDKCNDGKEF.WriteMessage(COLDJCAAFOG);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(OAGJKOKMBNE FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
						{
							return false;
						}
						if (!object.Equals(COLDJCAAFOG, FAGMGGJEEDO.COLDJCAAFOG))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OAGJKOKMBNE()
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(OAGJKOKMBNE FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						if (FAGMGGJEEDO.JGHOMMNALCB != 0)
						{
							JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
						}
						if (FAGMGGJEEDO.DAGBGHEHBAJ != null)
						{
							if (DAGBGHEHBAJ == null)
							{
								COLDJCAAFOG = new AKBDGCIIOLM();
							}
							COLDJCAAFOG.MergeFrom(FAGMGGJEEDO.COLDJCAAFOG);
						}
						KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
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
							case 16u:
								JGHOMMNALCB = NJLELAOLJLP.ReadInt32();
								break;
							case 26u:
								if (DAGBGHEHBAJ == null)
								{
									COLDJCAAFOG = new AKBDGCIIOLM();
								}
								NJLELAOLJLP.ReadMessage(COLDJCAAFOG);
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OAGJKOKMBNE Clone()
					{
						return new OAGJKOKMBNE(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as OAGJKOKMBNE);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OAGJKOKMBNE(OAGJKOKMBNE FAGMGGJEEDO)
						: this()
					{
						KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
						DAGBGHEHBAJ = ((FAGMGGJEEDO.DAGBGHEHBAJ != null) ? FAGMGGJEEDO.DAGBGHEHBAJ.Clone() : null);
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}

				public sealed class ICHJFKPNNIG : IMessage<ICHJFKPNNIG>, IMessage, IEquatable<ICHJFKPNNIG>, IDeepCloneable<ICHJFKPNNIG>, IBufferMessage
				{
					private static readonly MessageParser<ICHJFKPNNIG> MMNJJHHIGGP = new MessageParser<ICHJFKPNNIG>(() => new ICHJFKPNNIG());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int MIEOHHEGMIH = 1;

					private uint NAJBBPEDLOM;

					public const int OCGHPKAEPFL = 2;

					private int AADOIBGMNHK;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<ICHJFKPNNIG> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => IMHMOIGOLNC.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public ICHJFKPNNIG Clone()
					{
						return new ICHJFKPNNIG(this);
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
					public ICHJFKPNNIG()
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public ICHJFKPNNIG(ICHJFKPNNIG FAGMGGJEEDO)
						: this()
					{
						NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
						AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(ICHJFKPNNIG FAGMGGJEEDO)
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
								DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(ICHJFKPNNIG FAGMGGJEEDO)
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as ICHJFKPNNIG);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}
				}

				public sealed class FAFANLDCEPD : IMessage<FAFANLDCEPD>, IMessage, IEquatable<FAFANLDCEPD>, IDeepCloneable<FAFANLDCEPD>, IBufferMessage
				{
					public enum LKPIBHNLOFP
					{
						None = 0,
						Level = 3,
						State = 12,
						Move = 11,
						Status = 10,
						Ai = 13,
						ActionState = 14,
						AttackCountDown = 15,
						PveVision = 16,
						AttackMiss = 17,
						Buff = 18,
						RmBuff = 19,
						TickBuff = 20,
						RefreshBuff = 22,
						Damage = 23,
						Side = 24
					}

					private static readonly MessageParser<FAFANLDCEPD> MMNJJHHIGGP = new MessageParser<FAFANLDCEPD>(() => new FAFANLDCEPD());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int MIEOHHEGMIH = 1;

					private uint NAJBBPEDLOM;

					public const int GGKFBHKANLA = 3;

					public const int LHJBCCHLLHB = 12;

					public const int BHPKEFCGCLK = 11;

					public const int PNOFBLHLOIM = 10;

					public const int DECEFNABAME = 13;

					public const int ABELAFHBPPM = 14;

					public const int DNOJDLEMOLJ = 15;

					public const int LLAAJGFPMFF = 16;

					public const int CDCIBDOGOPJ = 17;

					public const int AFDLJKJACPF = 18;

					public const int GCEOEKPKGHA = 19;

					public const int ECOKBEHHMDJ = 20;

					public const int HMHDGNMBNBI = 22;

					public const int MLECFIKKAPI = 23;

					public const int CGFJNLJOGLE = 24;

					private object ADCPJPLDBEE;

					private LKPIBHNLOFP FMJKOJJGBMA;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<FAFANLDCEPD> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => IMHMOIGOLNC.AJBGJDMNCDO.NestedTypes.get_Item(2);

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
					public uint CBLHHMLLKCE
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.Level)
							{
								return 0u;
							}
							return (uint)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = LKPIBHNLOFP.Level;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int BFNMHCFDELN
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.State)
							{
								return 0;
							}
							return (int)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = LKPIBHNLOFP.State;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public OAGJKOKMBNE FEEJPOONKEC
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.Move)
							{
								return null;
							}
							return (OAGJKOKMBNE)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? LKPIBHNLOFP.Move : LKPIBHNLOFP.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public AOHCEGJIIKL OFCHBADIANN
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.Status)
							{
								return AOHCEGJIIKL.Invalid;
							}
							return (AOHCEGJIIKL)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = LKPIBHNLOFP.Status;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public NGBCHKKAIEI.NKKDPEJJCNC.MHMHDANMDMM BLMKHCDIEKN
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.Ai)
							{
								return null;
							}
							return (NGBCHKKAIEI.NKKDPEJJCNC.MHMHDANMDMM)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? LKPIBHNLOFP.Ai : LKPIBHNLOFP.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int EACNPMBLDPG
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.ActionState)
							{
								return 0;
							}
							return (int)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = LKPIBHNLOFP.ActionState;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CKBDFFPINJD
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.AttackCountDown)
							{
								return 0;
							}
							return (int)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = LKPIBHNLOFP.AttackCountDown;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public KIAIPEFNFKI KADCEFGAAPF
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.PveVision)
							{
								return KIAIPEFNFKI.InvalidPveVisionType;
							}
							return (KIAIPEFNFKI)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = LKPIBHNLOFP.PveVision;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CLKLMJNBAAH
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.AttackMiss)
							{
								return 0;
							}
							return (int)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = LKPIBHNLOFP.AttackMiss;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BCPLHJFCHMC JECALPKCGAH
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.Buff)
							{
								return null;
							}
							return (BCPLHJFCHMC)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? LKPIBHNLOFP.Buff : LKPIBHNLOFP.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public GBDDENNDLIH.AHMHENJLGLJ.FNLHEOGEFKA LCLKLBLINLP
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.RmBuff)
							{
								return null;
							}
							return (GBDDENNDLIH.AHMHENJLGLJ.FNLHEOGEFKA)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? LKPIBHNLOFP.RmBuff : LKPIBHNLOFP.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint FEHPCGMNBKH
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.TickBuff)
							{
								return 0u;
							}
							return (uint)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = LKPIBHNLOFP.TickBuff;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GBDDENNDLIH.AHMHENJLGLJ.IJANNLDNHMP CCDHPLPGNNC
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.RefreshBuff)
							{
								return null;
							}
							return (GBDDENNDLIH.AHMHENJLGLJ.IJANNLDNHMP)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? LKPIBHNLOFP.RefreshBuff : LKPIBHNLOFP.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public ICHJFKPNNIG DOIKNOJGGDL
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.Damage)
							{
								return null;
							}
							return (ICHJFKPNNIG)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? LKPIBHNLOFP.Damage : LKPIBHNLOFP.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public DFPALOMGKIL ABJMHMEFHOE
					{
						get
						{
							if (FMJKOJJGBMA != LKPIBHNLOFP.Side)
							{
								return DFPALOMGKIL.Player0;
							}
							return (DFPALOMGKIL)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = LKPIBHNLOFP.Side;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LKPIBHNLOFP OCBKOKIHDOB => FMJKOJJGBMA;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (BJHIGAPDGBP != 0)
						{
							num ^= BJHIGAPDGBP.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Level)
						{
							num ^= CBLHHMLLKCE.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.State)
						{
							num ^= BFNMHCFDELN.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Move)
						{
							num ^= FEEJPOONKEC.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Status)
						{
							num ^= OFCHBADIANN.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Ai)
						{
							num ^= BLMKHCDIEKN.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.ActionState)
						{
							num ^= EACNPMBLDPG.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.AttackCountDown)
						{
							num ^= CKBDFFPINJD.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.PveVision)
						{
							num ^= KADCEFGAAPF.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.AttackMiss)
						{
							num ^= CLKLMJNBAAH.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Buff)
						{
							num ^= JECALPKCGAH.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.RmBuff)
						{
							num ^= LCLKLBLINLP.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.TickBuff)
						{
							num ^= FEHPCGMNBKH.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.RefreshBuff)
						{
							num ^= CCDHPLPGNNC.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Damage)
						{
							num ^= DOIKNOJGGDL.GetHashCode();
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Side)
						{
							num ^= ABJMHMEFHOE.GetHashCode();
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
					public FAFANLDCEPD()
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
					public bool Equals(FAFANLDCEPD FAGMGGJEEDO)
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
						if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
						{
							return false;
						}
						if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
						{
							return false;
						}
						if (!object.Equals(FEEJPOONKEC, FAGMGGJEEDO.FEEJPOONKEC))
						{
							return false;
						}
						if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
						{
							return false;
						}
						if (!object.Equals(BLMKHCDIEKN, FAGMGGJEEDO.BLMKHCDIEKN))
						{
							return false;
						}
						if (EACNPMBLDPG != FAGMGGJEEDO.EACNPMBLDPG)
						{
							return false;
						}
						if (CKBDFFPINJD != FAGMGGJEEDO.CKBDFFPINJD)
						{
							return false;
						}
						if (KADCEFGAAPF != FAGMGGJEEDO.KADCEFGAAPF)
						{
							return false;
						}
						if (CLKLMJNBAAH != FAGMGGJEEDO.CLKLMJNBAAH)
						{
							return false;
						}
						if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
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
						if (!object.Equals(CCDHPLPGNNC, FAGMGGJEEDO.CCDHPLPGNNC))
						{
							return false;
						}
						if (!object.Equals(DOIKNOJGGDL, FAGMGGJEEDO.DOIKNOJGGDL))
						{
							return false;
						}
						if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
						{
							return false;
						}
						if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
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
							case 24u:
								CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
								break;
							case 80u:
								ADCPJPLDBEE = NJLELAOLJLP.ReadEnum();
								FMJKOJJGBMA = LKPIBHNLOFP.Status;
								break;
							case 90u:
							{
								OAGJKOKMBNE oAGJKOKMBNE = new OAGJKOKMBNE();
								if (FMJKOJJGBMA == LKPIBHNLOFP.Move)
								{
									oAGJKOKMBNE.MergeFrom(FEEJPOONKEC);
								}
								NJLELAOLJLP.ReadMessage(oAGJKOKMBNE);
								FEEJPOONKEC = oAGJKOKMBNE;
								break;
							}
							case 96u:
								BFNMHCFDELN = NJLELAOLJLP.ReadInt32();
								break;
							case 106u:
							{
								NGBCHKKAIEI.NKKDPEJJCNC.MHMHDANMDMM mHMHDANMDMM = new NGBCHKKAIEI.NKKDPEJJCNC.MHMHDANMDMM();
								if (FMJKOJJGBMA == LKPIBHNLOFP.Ai)
								{
									mHMHDANMDMM.MergeFrom(BLMKHCDIEKN);
								}
								NJLELAOLJLP.ReadMessage(mHMHDANMDMM);
								BLMKHCDIEKN = mHMHDANMDMM;
								break;
							}
							case 112u:
								EACNPMBLDPG = NJLELAOLJLP.ReadInt32();
								break;
							case 120u:
								CKBDFFPINJD = NJLELAOLJLP.ReadInt32();
								break;
							case 128u:
								ADCPJPLDBEE = NJLELAOLJLP.ReadEnum();
								FMJKOJJGBMA = LKPIBHNLOFP.PveVision;
								break;
							case 136u:
								CLKLMJNBAAH = NJLELAOLJLP.ReadInt32();
								break;
							case 146u:
							{
								BCPLHJFCHMC bCPLHJFCHMC = new BCPLHJFCHMC();
								if (FMJKOJJGBMA == LKPIBHNLOFP.Buff)
								{
									bCPLHJFCHMC.MergeFrom(JECALPKCGAH);
								}
								NJLELAOLJLP.ReadMessage(bCPLHJFCHMC);
								JECALPKCGAH = bCPLHJFCHMC;
								break;
							}
							case 154u:
							{
								GBDDENNDLIH.AHMHENJLGLJ.FNLHEOGEFKA fNLHEOGEFKA = new GBDDENNDLIH.AHMHENJLGLJ.FNLHEOGEFKA();
								if (FMJKOJJGBMA == LKPIBHNLOFP.RmBuff)
								{
									fNLHEOGEFKA.MergeFrom(LCLKLBLINLP);
								}
								NJLELAOLJLP.ReadMessage(fNLHEOGEFKA);
								LCLKLBLINLP = fNLHEOGEFKA;
								break;
							}
							case 160u:
								FEHPCGMNBKH = NJLELAOLJLP.ReadUInt32();
								break;
							case 178u:
							{
								GBDDENNDLIH.AHMHENJLGLJ.IJANNLDNHMP iJANNLDNHMP = new GBDDENNDLIH.AHMHENJLGLJ.IJANNLDNHMP();
								if (FMJKOJJGBMA == LKPIBHNLOFP.RefreshBuff)
								{
									iJANNLDNHMP.MergeFrom(CCDHPLPGNNC);
								}
								NJLELAOLJLP.ReadMessage(iJANNLDNHMP);
								CCDHPLPGNNC = iJANNLDNHMP;
								break;
							}
							case 186u:
							{
								ICHJFKPNNIG iCHJFKPNNIG = new ICHJFKPNNIG();
								if (FMJKOJJGBMA == LKPIBHNLOFP.Damage)
								{
									iCHJFKPNNIG.MergeFrom(DOIKNOJGGDL);
								}
								NJLELAOLJLP.ReadMessage(iCHJFKPNNIG);
								DOIKNOJGGDL = iCHJFKPNNIG;
								break;
							}
							case 192u:
								ADCPJPLDBEE = NJLELAOLJLP.ReadEnum();
								FMJKOJJGBMA = LKPIBHNLOFP.Side;
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (BJHIGAPDGBP != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Level)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Status)
						{
							PIDKCNDGKEF.WriteRawTag(80);
							PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Move)
						{
							PIDKCNDGKEF.WriteRawTag(90);
							PIDKCNDGKEF.WriteMessage(FEEJPOONKEC);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.State)
						{
							PIDKCNDGKEF.WriteRawTag(96);
							PIDKCNDGKEF.WriteInt32(BFNMHCFDELN);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Ai)
						{
							PIDKCNDGKEF.WriteRawTag(106);
							PIDKCNDGKEF.WriteMessage(BLMKHCDIEKN);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.ActionState)
						{
							PIDKCNDGKEF.WriteRawTag(112);
							PIDKCNDGKEF.WriteInt32(EACNPMBLDPG);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.AttackCountDown)
						{
							PIDKCNDGKEF.WriteRawTag(120);
							PIDKCNDGKEF.WriteInt32(CKBDFFPINJD);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.PveVision)
						{
							PIDKCNDGKEF.WriteRawTag(128, 1);
							PIDKCNDGKEF.WriteEnum((int)KADCEFGAAPF);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.AttackMiss)
						{
							PIDKCNDGKEF.WriteRawTag(136, 1);
							PIDKCNDGKEF.WriteInt32(CLKLMJNBAAH);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Buff)
						{
							PIDKCNDGKEF.WriteRawTag(146, 1);
							PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.RmBuff)
						{
							PIDKCNDGKEF.WriteRawTag(154, 1);
							PIDKCNDGKEF.WriteMessage(LCLKLBLINLP);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.TickBuff)
						{
							PIDKCNDGKEF.WriteRawTag(160, 1);
							PIDKCNDGKEF.WriteUInt32(FEHPCGMNBKH);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.RefreshBuff)
						{
							PIDKCNDGKEF.WriteRawTag(178, 1);
							PIDKCNDGKEF.WriteMessage(CCDHPLPGNNC);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Damage)
						{
							PIDKCNDGKEF.WriteRawTag(186, 1);
							PIDKCNDGKEF.WriteMessage(DOIKNOJGGDL);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Side)
						{
							PIDKCNDGKEF.WriteRawTag(192, 1);
							PIDKCNDGKEF.WriteEnum((int)ABJMHMEFHOE);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(FAFANLDCEPD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
						{
							BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
						}
						switch (FAGMGGJEEDO.OCBKOKIHDOB)
						{
						case LKPIBHNLOFP.Level:
							CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
							break;
						case LKPIBHNLOFP.State:
							BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
							break;
						case LKPIBHNLOFP.Move:
							if (FEEJPOONKEC == null)
							{
								FEEJPOONKEC = new OAGJKOKMBNE();
							}
							FEEJPOONKEC.MergeFrom(FAGMGGJEEDO.FEEJPOONKEC);
							break;
						case LKPIBHNLOFP.Status:
							OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
							break;
						case LKPIBHNLOFP.Ai:
							if (BLMKHCDIEKN == null)
							{
								BLMKHCDIEKN = new NGBCHKKAIEI.NKKDPEJJCNC.MHMHDANMDMM();
							}
							BLMKHCDIEKN.MergeFrom(FAGMGGJEEDO.BLMKHCDIEKN);
							break;
						case LKPIBHNLOFP.ActionState:
							EACNPMBLDPG = FAGMGGJEEDO.EACNPMBLDPG;
							break;
						case LKPIBHNLOFP.AttackCountDown:
							CKBDFFPINJD = FAGMGGJEEDO.CKBDFFPINJD;
							break;
						case LKPIBHNLOFP.PveVision:
							KADCEFGAAPF = FAGMGGJEEDO.KADCEFGAAPF;
							break;
						case LKPIBHNLOFP.AttackMiss:
							CLKLMJNBAAH = FAGMGGJEEDO.CLKLMJNBAAH;
							break;
						case LKPIBHNLOFP.Buff:
							if (JECALPKCGAH == null)
							{
								JECALPKCGAH = new BCPLHJFCHMC();
							}
							JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
							break;
						case LKPIBHNLOFP.RmBuff:
							if (LCLKLBLINLP == null)
							{
								LCLKLBLINLP = new GBDDENNDLIH.AHMHENJLGLJ.FNLHEOGEFKA();
							}
							LCLKLBLINLP.MergeFrom(FAGMGGJEEDO.LCLKLBLINLP);
							break;
						case LKPIBHNLOFP.TickBuff:
							FEHPCGMNBKH = FAGMGGJEEDO.FEHPCGMNBKH;
							break;
						case LKPIBHNLOFP.RefreshBuff:
							if (CCDHPLPGNNC == null)
							{
								CCDHPLPGNNC = new GBDDENNDLIH.AHMHENJLGLJ.IJANNLDNHMP();
							}
							CCDHPLPGNNC.MergeFrom(FAGMGGJEEDO.CCDHPLPGNNC);
							break;
						case LKPIBHNLOFP.Damage:
							if (DOIKNOJGGDL == null)
							{
								DOIKNOJGGDL = new ICHJFKPNNIG();
							}
							DOIKNOJGGDL.MergeFrom(FAGMGGJEEDO.DOIKNOJGGDL);
							break;
						case LKPIBHNLOFP.Side:
							ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
							break;
						}
						KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as FAFANLDCEPD);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public FAFANLDCEPD Clone()
					{
						return new FAFANLDCEPD(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void IDIJPEEMDAB()
					{
						FMJKOJJGBMA = LKPIBHNLOFP.None;
						ADCPJPLDBEE = null;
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
						if (FMJKOJJGBMA == LKPIBHNLOFP.Level)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.State)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(BFNMHCFDELN);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Move)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(FEEJPOONKEC);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Status)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Ai)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(BLMKHCDIEKN);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.ActionState)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(EACNPMBLDPG);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.AttackCountDown)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(CKBDFFPINJD);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.PveVision)
						{
							num += 2 + CodedOutputStream.ComputeEnumSize((int)KADCEFGAAPF);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.AttackMiss)
						{
							num += 2 + CodedOutputStream.ComputeInt32Size(CLKLMJNBAAH);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Buff)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.RmBuff)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(LCLKLBLINLP);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.TickBuff)
						{
							num += 2 + CodedOutputStream.ComputeUInt32Size(FEHPCGMNBKH);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.RefreshBuff)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(CCDHPLPGNNC);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Damage)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(DOIKNOJGGDL);
						}
						if (FMJKOJJGBMA == LKPIBHNLOFP.Side)
						{
							num += 2 + CodedOutputStream.ComputeEnumSize((int)ABJMHMEFHOE);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public FAFANLDCEPD(FAFANLDCEPD FAGMGGJEEDO)
						: this()
					{
						NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
						switch (FAGMGGJEEDO.OCBKOKIHDOB)
						{
						case LKPIBHNLOFP.Level:
							CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
							break;
						case LKPIBHNLOFP.State:
							BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
							break;
						case LKPIBHNLOFP.Move:
							FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC.Clone();
							break;
						case LKPIBHNLOFP.Status:
							OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
							break;
						case LKPIBHNLOFP.Ai:
							BLMKHCDIEKN = FAGMGGJEEDO.BLMKHCDIEKN.Clone();
							break;
						case LKPIBHNLOFP.ActionState:
							EACNPMBLDPG = FAGMGGJEEDO.EACNPMBLDPG;
							break;
						case LKPIBHNLOFP.AttackCountDown:
							CKBDFFPINJD = FAGMGGJEEDO.CKBDFFPINJD;
							break;
						case LKPIBHNLOFP.PveVision:
							KADCEFGAAPF = FAGMGGJEEDO.KADCEFGAAPF;
							break;
						case LKPIBHNLOFP.AttackMiss:
							CLKLMJNBAAH = FAGMGGJEEDO.CLKLMJNBAAH;
							break;
						case LKPIBHNLOFP.Buff:
							JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH.Clone();
							break;
						case LKPIBHNLOFP.RmBuff:
							LCLKLBLINLP = FAGMGGJEEDO.LCLKLBLINLP.Clone();
							break;
						case LKPIBHNLOFP.TickBuff:
							FEHPCGMNBKH = FAGMGGJEEDO.FEHPCGMNBKH;
							break;
						case LKPIBHNLOFP.RefreshBuff:
							CCDHPLPGNNC = FAGMGGJEEDO.CCDHPLPGNNC.Clone();
							break;
						case LKPIBHNLOFP.Damage:
							DOIKNOJGGDL = FAGMGGJEEDO.DOIKNOJGGDL.Clone();
							break;
						case LKPIBHNLOFP.Side:
							ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
							break;
						}
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}
			}

			private static readonly MessageParser<IMHMOIGOLNC> MMNJJHHIGGP = new MessageParser<IMHMOIGOLNC>(() => new IMHMOIGOLNC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int CKDBEPGPGPG = 2;

			private uint DMIAACJIJEI;

			public const int GGKFBHKANLA = 3;

			private uint ANIGEPFCIAD;

			public const int EBNELAAOCPK = 4;

			private uint JOOEICKBAPB;

			public const int FOHMKPGFJID = 5;

			private Timestamp LFAADGCANAB;

			public const int JCFHPJIGFEG = 6;

			private Timestamp IBKCHGEGBII;

			public const int MNBFHODNGAK = 7;

			private bool GOMGOGLKDFO;

			public const int LHJBCCHLLHB = 12;

			private int OABFILPBLDD;

			public const int NCINFPFKICI = 11;

			private FCBAIIPIBMH JIOBJNKOKNA;

			public const int PNOFBLHLOIM = 10;

			private JHGLPNECNIF.AOHCEGJIIKL ENGLNJNNAOJ;

			public const int DECEFNABAME = 13;

			private NGBCHKKAIEI DKGLFLCEAGP;

			public const int ABELAFHBPPM = 14;

			private int CFECNLDGAHC;

			public const int BIEOJOFPEEH = 15;

			private static readonly FieldCodec<BCPLHJFCHMC> MHMDCOCEGBC = FieldCodec.ForMessage(122u, BCPLHJFCHMC.IDHIIDONIOL);

			private readonly RepeatedField<BCPLHJFCHMC> MJOHDLJGANJ = new RepeatedField<BCPLHJFCHMC>();

			public const int ODIEHIADGMA = 18;

			private uint EAKBONDPAIC;

			public const int CGFJNLJOGLE = 19;

			private DFPALOMGKIL AFHEJLGIDKB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IMHMOIGOLNC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PGIDJFMDDPH.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public uint OMABFIDECGE
			{
				get
				{
					return DMIAACJIJEI;
				}
				set
				{
					DMIAACJIJEI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CBLHHMLLKCE
			{
				get
				{
					return ANIGEPFCIAD;
				}
				set
				{
					ANIGEPFCIAD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BNDCMKCGGKC
			{
				get
				{
					return JOOEICKBAPB;
				}
				set
				{
					JOOEICKBAPB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Timestamp IBKJHEGEEMO
			{
				get
				{
					return LFAADGCANAB;
				}
				set
				{
					LFAADGCANAB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Timestamp POBEMHEDOHA
			{
				get
				{
					return IBKCHGEGBII;
				}
				set
				{
					IBKCHGEGBII = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool IKNMNJOFKEN
			{
				get
				{
					return GOMGOGLKDFO;
				}
				set
				{
					GOMGOGLKDFO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JHGLPNECNIF.AOHCEGJIIKL OFCHBADIANN
			{
				get
				{
					return ENGLNJNNAOJ;
				}
				set
				{
					ENGLNJNNAOJ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NGBCHKKAIEI BLMKHCDIEKN
			{
				get
				{
					return DKGLFLCEAGP;
				}
				set
				{
					DKGLFLCEAGP = value;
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<BCPLHJFCHMC> DIKIAIPKKEG => MJOHDLJGANJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CAPFJNDIMAF
			{
				get
				{
					return EAKBONDPAIC;
				}
				set
				{
					EAKBONDPAIC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DFPALOMGKIL ABJMHMEFHOE
			{
				get
				{
					return AFHEJLGIDKB;
				}
				set
				{
					AFHEJLGIDKB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IMHMOIGOLNC(IMHMOIGOLNC FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				DMIAACJIJEI = FAGMGGJEEDO.DMIAACJIJEI;
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
				JOOEICKBAPB = FAGMGGJEEDO.JOOEICKBAPB;
				LFAADGCANAB = ((FAGMGGJEEDO.LFAADGCANAB != null) ? FAGMGGJEEDO.LFAADGCANAB.Clone() : null);
				IBKCHGEGBII = ((FAGMGGJEEDO.IBKCHGEGBII != null) ? FAGMGGJEEDO.IBKCHGEGBII.Clone() : null);
				GOMGOGLKDFO = FAGMGGJEEDO.GOMGOGLKDFO;
				OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
				JIOBJNKOKNA = ((FAGMGGJEEDO.JIOBJNKOKNA != null) ? FAGMGGJEEDO.JIOBJNKOKNA.Clone() : null);
				ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
				DKGLFLCEAGP = ((FAGMGGJEEDO.DKGLFLCEAGP != null) ? FAGMGGJEEDO.DKGLFLCEAGP.Clone() : null);
				CFECNLDGAHC = FAGMGGJEEDO.CFECNLDGAHC;
				MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
				EAKBONDPAIC = FAGMGGJEEDO.EAKBONDPAIC;
				AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IMHMOIGOLNC FAGMGGJEEDO)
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
				if (OMABFIDECGE != FAGMGGJEEDO.OMABFIDECGE)
				{
					return false;
				}
				if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
				{
					return false;
				}
				if (BNDCMKCGGKC != FAGMGGJEEDO.BNDCMKCGGKC)
				{
					return false;
				}
				if (!object.Equals(IBKJHEGEEMO, FAGMGGJEEDO.IBKJHEGEEMO))
				{
					return false;
				}
				if (!object.Equals(POBEMHEDOHA, FAGMGGJEEDO.POBEMHEDOHA))
				{
					return false;
				}
				if (IKNMNJOFKEN != FAGMGGJEEDO.IKNMNJOFKEN)
				{
					return false;
				}
				if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
				{
					return false;
				}
				if (!object.Equals(BMPKMJAHGJB, FAGMGGJEEDO.BMPKMJAHGJB))
				{
					return false;
				}
				if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
				{
					return false;
				}
				if (!object.Equals(BLMKHCDIEKN, FAGMGGJEEDO.BLMKHCDIEKN))
				{
					return false;
				}
				if (EACNPMBLDPG != FAGMGGJEEDO.EACNPMBLDPG)
				{
					return false;
				}
				if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
				{
					return false;
				}
				if (CAPFJNDIMAF != FAGMGGJEEDO.CAPFJNDIMAF)
				{
					return false;
				}
				if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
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
						OMABFIDECGE = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						BNDCMKCGGKC = NJLELAOLJLP.ReadUInt32();
						break;
					case 42u:
						if (LFAADGCANAB == null)
						{
							IBKJHEGEEMO = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(IBKJHEGEEMO);
						break;
					case 50u:
						if (IBKCHGEGBII == null)
						{
							POBEMHEDOHA = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(POBEMHEDOHA);
						break;
					case 56u:
						IKNMNJOFKEN = NJLELAOLJLP.ReadBool();
						break;
					case 80u:
						OFCHBADIANN = (JHGLPNECNIF.AOHCEGJIIKL)NJLELAOLJLP.ReadEnum();
						break;
					case 90u:
						if (JIOBJNKOKNA == null)
						{
							BMPKMJAHGJB = new FCBAIIPIBMH();
						}
						NJLELAOLJLP.ReadMessage(BMPKMJAHGJB);
						break;
					case 96u:
						BFNMHCFDELN = NJLELAOLJLP.ReadInt32();
						break;
					case 106u:
						if (DKGLFLCEAGP == null)
						{
							BLMKHCDIEKN = new NGBCHKKAIEI();
						}
						NJLELAOLJLP.ReadMessage(BLMKHCDIEKN);
						break;
					case 112u:
						EACNPMBLDPG = NJLELAOLJLP.ReadInt32();
						break;
					case 122u:
						MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
						break;
					case 144u:
						CAPFJNDIMAF = NJLELAOLJLP.ReadUInt32();
						break;
					case 152u:
						ABJMHMEFHOE = (DFPALOMGKIL)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IMHMOIGOLNC Clone()
			{
				return new IMHMOIGOLNC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IMHMOIGOLNC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.OMABFIDECGE != 0)
				{
					OMABFIDECGE = FAGMGGJEEDO.OMABFIDECGE;
				}
				if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
				{
					CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
				}
				if (FAGMGGJEEDO.BNDCMKCGGKC != 0)
				{
					BNDCMKCGGKC = FAGMGGJEEDO.BNDCMKCGGKC;
				}
				if (FAGMGGJEEDO.LFAADGCANAB != null)
				{
					if (LFAADGCANAB == null)
					{
						IBKJHEGEEMO = new Timestamp();
					}
					IBKJHEGEEMO.MergeFrom(FAGMGGJEEDO.IBKJHEGEEMO);
				}
				if (FAGMGGJEEDO.IBKCHGEGBII != null)
				{
					if (IBKCHGEGBII == null)
					{
						POBEMHEDOHA = new Timestamp();
					}
					POBEMHEDOHA.MergeFrom(FAGMGGJEEDO.POBEMHEDOHA);
				}
				if (FAGMGGJEEDO.IKNMNJOFKEN)
				{
					IKNMNJOFKEN = FAGMGGJEEDO.IKNMNJOFKEN;
				}
				if (FAGMGGJEEDO.BFNMHCFDELN != 0)
				{
					BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
				}
				if (FAGMGGJEEDO.JIOBJNKOKNA != null)
				{
					if (JIOBJNKOKNA == null)
					{
						BMPKMJAHGJB = new FCBAIIPIBMH();
					}
					BMPKMJAHGJB.MergeFrom(FAGMGGJEEDO.BMPKMJAHGJB);
				}
				if (FAGMGGJEEDO.OFCHBADIANN != JHGLPNECNIF.AOHCEGJIIKL.Invalid)
				{
					OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
				}
				if (FAGMGGJEEDO.DKGLFLCEAGP != null)
				{
					if (DKGLFLCEAGP == null)
					{
						BLMKHCDIEKN = new NGBCHKKAIEI();
					}
					BLMKHCDIEKN.MergeFrom(FAGMGGJEEDO.BLMKHCDIEKN);
				}
				if (FAGMGGJEEDO.EACNPMBLDPG != 0)
				{
					EACNPMBLDPG = FAGMGGJEEDO.EACNPMBLDPG;
				}
				MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
				if (FAGMGGJEEDO.CAPFJNDIMAF != 0)
				{
					CAPFJNDIMAF = FAGMGGJEEDO.CAPFJNDIMAF;
				}
				if (FAGMGGJEEDO.ABJMHMEFHOE != DFPALOMGKIL.Player0)
				{
					ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (OMABFIDECGE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OMABFIDECGE);
				}
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
				}
				if (BNDCMKCGGKC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BNDCMKCGGKC);
				}
				if (LFAADGCANAB != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(IBKJHEGEEMO);
				}
				if (IBKCHGEGBII != null)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(POBEMHEDOHA);
				}
				if (IKNMNJOFKEN)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteBool(IKNMNJOFKEN);
				}
				if (OFCHBADIANN != JHGLPNECNIF.AOHCEGJIIKL.Invalid)
				{
					PIDKCNDGKEF.WriteRawTag(80);
					PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
				}
				if (JIOBJNKOKNA != null)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(BMPKMJAHGJB);
				}
				if (BFNMHCFDELN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(96);
					PIDKCNDGKEF.WriteInt32(BFNMHCFDELN);
				}
				if (DKGLFLCEAGP != null)
				{
					PIDKCNDGKEF.WriteRawTag(106);
					PIDKCNDGKEF.WriteMessage(BLMKHCDIEKN);
				}
				if (EACNPMBLDPG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(112);
					PIDKCNDGKEF.WriteInt32(EACNPMBLDPG);
				}
				MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
				if (CAPFJNDIMAF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(144, 1);
					PIDKCNDGKEF.WriteUInt32(CAPFJNDIMAF);
				}
				if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
				{
					PIDKCNDGKEF.WriteRawTag(152, 1);
					PIDKCNDGKEF.WriteEnum((int)ABJMHMEFHOE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			public IMHMOIGOLNC()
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
				if (OMABFIDECGE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMABFIDECGE);
				}
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
				}
				if (BNDCMKCGGKC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BNDCMKCGGKC);
				}
				if (LFAADGCANAB != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(IBKJHEGEEMO);
				}
				if (IBKCHGEGBII != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(POBEMHEDOHA);
				}
				if (IKNMNJOFKEN)
				{
					num += 2;
				}
				if (BFNMHCFDELN != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BFNMHCFDELN);
				}
				if (JIOBJNKOKNA != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BMPKMJAHGJB);
				}
				if (OFCHBADIANN != JHGLPNECNIF.AOHCEGJIIKL.Invalid)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
				}
				if (DKGLFLCEAGP != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BLMKHCDIEKN);
				}
				if (EACNPMBLDPG != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(EACNPMBLDPG);
				}
				num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
				if (CAPFJNDIMAF != 0)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(CAPFJNDIMAF);
				}
				if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
				{
					num += 2 + CodedOutputStream.ComputeEnumSize((int)ABJMHMEFHOE);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (OMABFIDECGE != 0)
				{
					num ^= OMABFIDECGE.GetHashCode();
				}
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				if (BNDCMKCGGKC != 0)
				{
					num ^= BNDCMKCGGKC.GetHashCode();
				}
				if (LFAADGCANAB != null)
				{
					num ^= IBKJHEGEEMO.GetHashCode();
				}
				if (IBKCHGEGBII != null)
				{
					num ^= POBEMHEDOHA.GetHashCode();
				}
				if (IKNMNJOFKEN)
				{
					num ^= IKNMNJOFKEN.GetHashCode();
				}
				if (BFNMHCFDELN != 0)
				{
					num ^= BFNMHCFDELN.GetHashCode();
				}
				if (JIOBJNKOKNA != null)
				{
					num ^= BMPKMJAHGJB.GetHashCode();
				}
				if (OFCHBADIANN != JHGLPNECNIF.AOHCEGJIIKL.Invalid)
				{
					num ^= OFCHBADIANN.GetHashCode();
				}
				if (DKGLFLCEAGP != null)
				{
					num ^= BLMKHCDIEKN.GetHashCode();
				}
				if (EACNPMBLDPG != 0)
				{
					num ^= EACNPMBLDPG.GetHashCode();
				}
				num ^= MJOHDLJGANJ.GetHashCode();
				if (CAPFJNDIMAF != 0)
				{
					num ^= CAPFJNDIMAF.GetHashCode();
				}
				if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
				{
					num ^= ABJMHMEFHOE.GetHashCode();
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
				return Equals(FAGMGGJEEDO as IMHMOIGOLNC);
			}
		}

		public sealed class PGNDIBICFMI : IMessage<PGNDIBICFMI>, IMessage, IEquatable<PGNDIBICFMI>, IDeepCloneable<PGNDIBICFMI>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class BCKOALPEENJ
			{
				public enum OKJFBFBEIFM
				{
					[OriginalName("InActive")]
					InActive,
					[OriginalName("Move")]
					Move,
					[OriginalName("OverLoad")]
					OverLoad,
					[OriginalName("Stop")]
					Stop,
					[OriginalName("Start")]
					Start
				}

				public sealed class NIEGOBBKMBO : IMessage<NIEGOBBKMBO>, IMessage, IEquatable<NIEGOBBKMBO>, IDeepCloneable<NIEGOBBKMBO>, IBufferMessage
				{
					private static readonly MessageParser<NIEGOBBKMBO> MMNJJHHIGGP = new MessageParser<NIEGOBBKMBO>(() => new NIEGOBBKMBO());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int MBBEKFFFLFD = 1;

					private static readonly FieldCodec<uint> EOEAMACANCC = FieldCodec.ForUInt32(10u);

					private readonly RepeatedField<uint> MLOAABAPAAL = new RepeatedField<uint>();

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<NIEGOBBKMBO> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => PGNDIBICFMI.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<uint> JLOMEDKJBAL => MLOAABAPAAL;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(NIEGOBBKMBO FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!MLOAABAPAAL.Equals(FAGMGGJEEDO.MLOAABAPAAL))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as NIEGOBBKMBO);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public NIEGOBBKMBO(NIEGOBBKMBO FAGMGGJEEDO)
						: this()
					{
						MLOAABAPAAL = FAGMGGJEEDO.MLOAABAPAAL.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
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
								MLOAABAPAAL.AddEntriesFrom(ref NJLELAOLJLP, EOEAMACANCC);
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						num += MLOAABAPAAL.CalculateSize(EOEAMACANCC);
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
						num ^= MLOAABAPAAL.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public NIEGOBBKMBO()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(NIEGOBBKMBO FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							MLOAABAPAAL.Add(FAGMGGJEEDO.MLOAABAPAAL);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public NIEGOBBKMBO Clone()
					{
						return new NIEGOBBKMBO(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						MLOAABAPAAL.WriteTo(ref PIDKCNDGKEF, EOEAMACANCC);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}
				}

				public sealed class GHLCLOMLDEA : IMessage<GHLCLOMLDEA>, IMessage, IEquatable<GHLCLOMLDEA>, IDeepCloneable<GHLCLOMLDEA>, IBufferMessage
				{
					public enum NFLIFGGCOFK
					{
						None = 0,
						Bags = 3,
						Path = 4,
						Move = 5,
						Points = 6,
						CurState = 7,
						ArrivePoint = 8,
						EventState = 10,
						Buff = 11,
						RmBuff = 12,
						RefreshBuff = 13,
						ActionState = 14
					}

					private static readonly MessageParser<GHLCLOMLDEA> MMNJJHHIGGP = new MessageParser<GHLCLOMLDEA>(() => new GHLCLOMLDEA());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int MIEOHHEGMIH = 1;

					private uint NAJBBPEDLOM;

					public const int FBIBFPJCEAE = 3;

					public const int PBHEIAHKNJD = 4;

					public const int BHPKEFCGCLK = 5;

					public const int AHPCCAMPION = 6;

					public const int EIPJGGOKFMA = 7;

					public const int DNPLPGLNOEP = 8;

					public const int GHFPFPBBBJE = 10;

					public const int AFDLJKJACPF = 11;

					public const int GCEOEKPKGHA = 12;

					public const int HMHDGNMBNBI = 13;

					public const int ABELAFHBPPM = 14;

					public const int IHILEHLCADF = 9;

					private AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD AALNFNGBMLP;

					private object ADCPJPLDBEE;

					private NFLIFGGCOFK FMJKOJJGBMA;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<GHLCLOMLDEA> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => PGNDIBICFMI.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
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
					public AAOGAKBJMDP.BHHMOKJPJHJ.HGHLOGIMDBJ JMHCNFGHNCJ
					{
						get
						{
							if (FMJKOJJGBMA != NFLIFGGCOFK.Bags)
							{
								return null;
							}
							return (AAOGAKBJMDP.BHHMOKJPJHJ.HGHLOGIMDBJ)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? NFLIFGGCOFK.Bags : NFLIFGGCOFK.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID LPKNPCOLKDJ
					{
						get
						{
							if (FMJKOJJGBMA != NFLIFGGCOFK.Path)
							{
								return null;
							}
							return (NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? NFLIFGGCOFK.Path : NFLIFGGCOFK.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public IMHMOIGOLNC.JHGLPNECNIF.OAGJKOKMBNE FEEJPOONKEC
					{
						get
						{
							if (FMJKOJJGBMA != NFLIFGGCOFK.Move)
							{
								return null;
							}
							return (IMHMOIGOLNC.JHGLPNECNIF.OAGJKOKMBNE)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? NFLIFGGCOFK.Move : NFLIFGGCOFK.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public NIEGOBBKMBO IJKEAFKNBND
					{
						get
						{
							if (FMJKOJJGBMA != NFLIFGGCOFK.Points)
							{
								return null;
							}
							return (NIEGOBBKMBO)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? NFLIFGGCOFK.Points : NFLIFGGCOFK.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KFGGBNMINDH HBFAEFCEEGG
					{
						get
						{
							if (FMJKOJJGBMA != NFLIFGGCOFK.CurState)
							{
								return null;
							}
							return (KFGGBNMINDH)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? NFLIFGGCOFK.CurState : NFLIFGGCOFK.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint FKAGECCFLGM
					{
						get
						{
							if (FMJKOJJGBMA != NFLIFGGCOFK.ArrivePoint)
							{
								return 0u;
							}
							return (uint)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = NFLIFGGCOFK.ArrivePoint;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int IACDBJHPKJD
					{
						get
						{
							if (FMJKOJJGBMA != NFLIFGGCOFK.EventState)
							{
								return 0;
							}
							return (int)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = NFLIFGGCOFK.EventState;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BCPLHJFCHMC JECALPKCGAH
					{
						get
						{
							if (FMJKOJJGBMA != NFLIFGGCOFK.Buff)
							{
								return null;
							}
							return (BCPLHJFCHMC)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? NFLIFGGCOFK.Buff : NFLIFGGCOFK.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GBDDENNDLIH.AHMHENJLGLJ.FNLHEOGEFKA LCLKLBLINLP
					{
						get
						{
							if (FMJKOJJGBMA != NFLIFGGCOFK.RmBuff)
							{
								return null;
							}
							return (GBDDENNDLIH.AHMHENJLGLJ.FNLHEOGEFKA)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? NFLIFGGCOFK.RmBuff : NFLIFGGCOFK.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GBDDENNDLIH.AHMHENJLGLJ.IJANNLDNHMP CCDHPLPGNNC
					{
						get
						{
							if (FMJKOJJGBMA != NFLIFGGCOFK.RefreshBuff)
							{
								return null;
							}
							return (GBDDENNDLIH.AHMHENJLGLJ.IJANNLDNHMP)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? NFLIFGGCOFK.RefreshBuff : NFLIFGGCOFK.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int EACNPMBLDPG
					{
						get
						{
							if (FMJKOJJGBMA != NFLIFGGCOFK.ActionState)
							{
								return 0;
							}
							return (int)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = NFLIFGGCOFK.ActionState;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD FKDGELDHGHP
					{
						get
						{
							return AALNFNGBMLP;
						}
						set
						{
							AALNFNGBMLP = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public NFLIFGGCOFK OCBKOKIHDOB => FMJKOJJGBMA;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GHLCLOMLDEA(GHLCLOMLDEA FAGMGGJEEDO)
						: this()
					{
						NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
						AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
						switch (FAGMGGJEEDO.OCBKOKIHDOB)
						{
						case NFLIFGGCOFK.Bags:
							JMHCNFGHNCJ = FAGMGGJEEDO.JMHCNFGHNCJ.Clone();
							break;
						case NFLIFGGCOFK.Path:
							LPKNPCOLKDJ = FAGMGGJEEDO.LPKNPCOLKDJ.Clone();
							break;
						case NFLIFGGCOFK.Move:
							FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC.Clone();
							break;
						case NFLIFGGCOFK.Points:
							IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND.Clone();
							break;
						case NFLIFGGCOFK.CurState:
							HBFAEFCEEGG = FAGMGGJEEDO.HBFAEFCEEGG.Clone();
							break;
						case NFLIFGGCOFK.ArrivePoint:
							FKAGECCFLGM = FAGMGGJEEDO.FKAGECCFLGM;
							break;
						case NFLIFGGCOFK.EventState:
							IACDBJHPKJD = FAGMGGJEEDO.IACDBJHPKJD;
							break;
						case NFLIFGGCOFK.Buff:
							JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH.Clone();
							break;
						case NFLIFGGCOFK.RmBuff:
							LCLKLBLINLP = FAGMGGJEEDO.LCLKLBLINLP.Clone();
							break;
						case NFLIFGGCOFK.RefreshBuff:
							CCDHPLPGNNC = FAGMGGJEEDO.CCDHPLPGNNC.Clone();
							break;
						case NFLIFGGCOFK.ActionState:
							EACNPMBLDPG = FAGMGGJEEDO.EACNPMBLDPG;
							break;
						}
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
							case 26u:
							{
								AAOGAKBJMDP.BHHMOKJPJHJ.HGHLOGIMDBJ hGHLOGIMDBJ = new AAOGAKBJMDP.BHHMOKJPJHJ.HGHLOGIMDBJ();
								if (FMJKOJJGBMA == NFLIFGGCOFK.Bags)
								{
									hGHLOGIMDBJ.MergeFrom(JMHCNFGHNCJ);
								}
								NJLELAOLJLP.ReadMessage(hGHLOGIMDBJ);
								JMHCNFGHNCJ = hGHLOGIMDBJ;
								break;
							}
							case 34u:
							{
								NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID oDAKNOAEGID = new NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID();
								if (FMJKOJJGBMA == NFLIFGGCOFK.Path)
								{
									oDAKNOAEGID.MergeFrom(LPKNPCOLKDJ);
								}
								NJLELAOLJLP.ReadMessage(oDAKNOAEGID);
								LPKNPCOLKDJ = oDAKNOAEGID;
								break;
							}
							case 42u:
							{
								IMHMOIGOLNC.JHGLPNECNIF.OAGJKOKMBNE oAGJKOKMBNE = new IMHMOIGOLNC.JHGLPNECNIF.OAGJKOKMBNE();
								if (FMJKOJJGBMA == NFLIFGGCOFK.Move)
								{
									oAGJKOKMBNE.MergeFrom(FEEJPOONKEC);
								}
								NJLELAOLJLP.ReadMessage(oAGJKOKMBNE);
								FEEJPOONKEC = oAGJKOKMBNE;
								break;
							}
							case 50u:
							{
								NIEGOBBKMBO nIEGOBBKMBO = new NIEGOBBKMBO();
								if (FMJKOJJGBMA == NFLIFGGCOFK.Points)
								{
									nIEGOBBKMBO.MergeFrom(IJKEAFKNBND);
								}
								NJLELAOLJLP.ReadMessage(nIEGOBBKMBO);
								IJKEAFKNBND = nIEGOBBKMBO;
								break;
							}
							case 58u:
							{
								KFGGBNMINDH kFGGBNMINDH = new KFGGBNMINDH();
								if (FMJKOJJGBMA == NFLIFGGCOFK.CurState)
								{
									kFGGBNMINDH.MergeFrom(HBFAEFCEEGG);
								}
								NJLELAOLJLP.ReadMessage(kFGGBNMINDH);
								HBFAEFCEEGG = kFGGBNMINDH;
								break;
							}
							case 64u:
								FKAGECCFLGM = NJLELAOLJLP.ReadUInt32();
								break;
							case 72u:
								FKDGELDHGHP = (AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD)NJLELAOLJLP.ReadEnum();
								break;
							case 80u:
								IACDBJHPKJD = NJLELAOLJLP.ReadInt32();
								break;
							case 90u:
							{
								BCPLHJFCHMC bCPLHJFCHMC = new BCPLHJFCHMC();
								if (FMJKOJJGBMA == NFLIFGGCOFK.Buff)
								{
									bCPLHJFCHMC.MergeFrom(JECALPKCGAH);
								}
								NJLELAOLJLP.ReadMessage(bCPLHJFCHMC);
								JECALPKCGAH = bCPLHJFCHMC;
								break;
							}
							case 98u:
							{
								GBDDENNDLIH.AHMHENJLGLJ.FNLHEOGEFKA fNLHEOGEFKA = new GBDDENNDLIH.AHMHENJLGLJ.FNLHEOGEFKA();
								if (FMJKOJJGBMA == NFLIFGGCOFK.RmBuff)
								{
									fNLHEOGEFKA.MergeFrom(LCLKLBLINLP);
								}
								NJLELAOLJLP.ReadMessage(fNLHEOGEFKA);
								LCLKLBLINLP = fNLHEOGEFKA;
								break;
							}
							case 106u:
							{
								GBDDENNDLIH.AHMHENJLGLJ.IJANNLDNHMP iJANNLDNHMP = new GBDDENNDLIH.AHMHENJLGLJ.IJANNLDNHMP();
								if (FMJKOJJGBMA == NFLIFGGCOFK.RefreshBuff)
								{
									iJANNLDNHMP.MergeFrom(CCDHPLPGNNC);
								}
								NJLELAOLJLP.ReadMessage(iJANNLDNHMP);
								CCDHPLPGNNC = iJANNLDNHMP;
								break;
							}
							case 112u:
								EACNPMBLDPG = NJLELAOLJLP.ReadInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(GHLCLOMLDEA FAGMGGJEEDO)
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
						if (!object.Equals(JMHCNFGHNCJ, FAGMGGJEEDO.JMHCNFGHNCJ))
						{
							return false;
						}
						if (!object.Equals(LPKNPCOLKDJ, FAGMGGJEEDO.LPKNPCOLKDJ))
						{
							return false;
						}
						if (!object.Equals(FEEJPOONKEC, FAGMGGJEEDO.FEEJPOONKEC))
						{
							return false;
						}
						if (!object.Equals(IJKEAFKNBND, FAGMGGJEEDO.IJKEAFKNBND))
						{
							return false;
						}
						if (!object.Equals(HBFAEFCEEGG, FAGMGGJEEDO.HBFAEFCEEGG))
						{
							return false;
						}
						if (FKAGECCFLGM != FAGMGGJEEDO.FKAGECCFLGM)
						{
							return false;
						}
						if (IACDBJHPKJD != FAGMGGJEEDO.IACDBJHPKJD)
						{
							return false;
						}
						if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
						{
							return false;
						}
						if (!object.Equals(LCLKLBLINLP, FAGMGGJEEDO.LCLKLBLINLP))
						{
							return false;
						}
						if (!object.Equals(CCDHPLPGNNC, FAGMGGJEEDO.CCDHPLPGNNC))
						{
							return false;
						}
						if (EACNPMBLDPG != FAGMGGJEEDO.EACNPMBLDPG)
						{
							return false;
						}
						if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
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
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (BJHIGAPDGBP != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Bags)
						{
							PIDKCNDGKEF.WriteRawTag(26);
							PIDKCNDGKEF.WriteMessage(JMHCNFGHNCJ);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Path)
						{
							PIDKCNDGKEF.WriteRawTag(34);
							PIDKCNDGKEF.WriteMessage(LPKNPCOLKDJ);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Move)
						{
							PIDKCNDGKEF.WriteRawTag(42);
							PIDKCNDGKEF.WriteMessage(FEEJPOONKEC);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Points)
						{
							PIDKCNDGKEF.WriteRawTag(50);
							PIDKCNDGKEF.WriteMessage(IJKEAFKNBND);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.CurState)
						{
							PIDKCNDGKEF.WriteRawTag(58);
							PIDKCNDGKEF.WriteMessage(HBFAEFCEEGG);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.ArrivePoint)
						{
							PIDKCNDGKEF.WriteRawTag(64);
							PIDKCNDGKEF.WriteUInt32(FKAGECCFLGM);
						}
						if (FKDGELDHGHP != AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD.Normal)
						{
							PIDKCNDGKEF.WriteRawTag(72);
							PIDKCNDGKEF.WriteEnum((int)FKDGELDHGHP);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.EventState)
						{
							PIDKCNDGKEF.WriteRawTag(80);
							PIDKCNDGKEF.WriteInt32(IACDBJHPKJD);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Buff)
						{
							PIDKCNDGKEF.WriteRawTag(90);
							PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.RmBuff)
						{
							PIDKCNDGKEF.WriteRawTag(98);
							PIDKCNDGKEF.WriteMessage(LCLKLBLINLP);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.RefreshBuff)
						{
							PIDKCNDGKEF.WriteRawTag(106);
							PIDKCNDGKEF.WriteMessage(CCDHPLPGNNC);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.ActionState)
						{
							PIDKCNDGKEF.WriteRawTag(112);
							PIDKCNDGKEF.WriteInt32(EACNPMBLDPG);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
					public GHLCLOMLDEA Clone()
					{
						return new GHLCLOMLDEA(this);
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
					public int CalculateSize()
					{
						int num = 0;
						if (BJHIGAPDGBP != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Bags)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(JMHCNFGHNCJ);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Path)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(LPKNPCOLKDJ);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Move)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(FEEJPOONKEC);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Points)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(IJKEAFKNBND);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.CurState)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(HBFAEFCEEGG);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.ArrivePoint)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(FKAGECCFLGM);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.EventState)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(IACDBJHPKJD);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Buff)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.RmBuff)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(LCLKLBLINLP);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.RefreshBuff)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(CCDHPLPGNNC);
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.ActionState)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(EACNPMBLDPG);
						}
						if (FKDGELDHGHP != AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD.Normal)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)FKDGELDHGHP);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GHLCLOMLDEA()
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
					public void MergeFrom(GHLCLOMLDEA FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
						{
							BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
						}
						if (FAGMGGJEEDO.FKDGELDHGHP != AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD.Normal)
						{
							FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
						}
						switch (FAGMGGJEEDO.OCBKOKIHDOB)
						{
						case NFLIFGGCOFK.Bags:
							if (JMHCNFGHNCJ == null)
							{
								JMHCNFGHNCJ = new AAOGAKBJMDP.BHHMOKJPJHJ.HGHLOGIMDBJ();
							}
							JMHCNFGHNCJ.MergeFrom(FAGMGGJEEDO.JMHCNFGHNCJ);
							break;
						case NFLIFGGCOFK.Path:
							if (LPKNPCOLKDJ == null)
							{
								LPKNPCOLKDJ = new NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID();
							}
							LPKNPCOLKDJ.MergeFrom(FAGMGGJEEDO.LPKNPCOLKDJ);
							break;
						case NFLIFGGCOFK.Move:
							if (FEEJPOONKEC == null)
							{
								FEEJPOONKEC = new IMHMOIGOLNC.JHGLPNECNIF.OAGJKOKMBNE();
							}
							FEEJPOONKEC.MergeFrom(FAGMGGJEEDO.FEEJPOONKEC);
							break;
						case NFLIFGGCOFK.Points:
							if (IJKEAFKNBND == null)
							{
								IJKEAFKNBND = new NIEGOBBKMBO();
							}
							IJKEAFKNBND.MergeFrom(FAGMGGJEEDO.IJKEAFKNBND);
							break;
						case NFLIFGGCOFK.CurState:
							if (HBFAEFCEEGG == null)
							{
								HBFAEFCEEGG = new KFGGBNMINDH();
							}
							HBFAEFCEEGG.MergeFrom(FAGMGGJEEDO.HBFAEFCEEGG);
							break;
						case NFLIFGGCOFK.ArrivePoint:
							FKAGECCFLGM = FAGMGGJEEDO.FKAGECCFLGM;
							break;
						case NFLIFGGCOFK.EventState:
							IACDBJHPKJD = FAGMGGJEEDO.IACDBJHPKJD;
							break;
						case NFLIFGGCOFK.Buff:
							if (JECALPKCGAH == null)
							{
								JECALPKCGAH = new BCPLHJFCHMC();
							}
							JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
							break;
						case NFLIFGGCOFK.RmBuff:
							if (LCLKLBLINLP == null)
							{
								LCLKLBLINLP = new GBDDENNDLIH.AHMHENJLGLJ.FNLHEOGEFKA();
							}
							LCLKLBLINLP.MergeFrom(FAGMGGJEEDO.LCLKLBLINLP);
							break;
						case NFLIFGGCOFK.RefreshBuff:
							if (CCDHPLPGNNC == null)
							{
								CCDHPLPGNNC = new GBDDENNDLIH.AHMHENJLGLJ.IJANNLDNHMP();
							}
							CCDHPLPGNNC.MergeFrom(FAGMGGJEEDO.CCDHPLPGNNC);
							break;
						case NFLIFGGCOFK.ActionState:
							EACNPMBLDPG = FAGMGGJEEDO.EACNPMBLDPG;
							break;
						}
						KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as GHLCLOMLDEA);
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
						if (FMJKOJJGBMA == NFLIFGGCOFK.Bags)
						{
							num ^= JMHCNFGHNCJ.GetHashCode();
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Path)
						{
							num ^= LPKNPCOLKDJ.GetHashCode();
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Move)
						{
							num ^= FEEJPOONKEC.GetHashCode();
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Points)
						{
							num ^= IJKEAFKNBND.GetHashCode();
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.CurState)
						{
							num ^= HBFAEFCEEGG.GetHashCode();
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.ArrivePoint)
						{
							num ^= FKAGECCFLGM.GetHashCode();
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.EventState)
						{
							num ^= IACDBJHPKJD.GetHashCode();
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.Buff)
						{
							num ^= JECALPKCGAH.GetHashCode();
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.RmBuff)
						{
							num ^= LCLKLBLINLP.GetHashCode();
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.RefreshBuff)
						{
							num ^= CCDHPLPGNNC.GetHashCode();
						}
						if (FMJKOJJGBMA == NFLIFGGCOFK.ActionState)
						{
							num ^= EACNPMBLDPG.GetHashCode();
						}
						if (FKDGELDHGHP != AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD.Normal)
						{
							num ^= FKDGELDHGHP.GetHashCode();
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
					public void IDIJPEEMDAB()
					{
						FMJKOJJGBMA = NFLIFGGCOFK.None;
						ADCPJPLDBEE = null;
					}
				}
			}

			private static readonly MessageParser<PGNDIBICFMI> MMNJJHHIGGP = new MessageParser<PGNDIBICFMI>(() => new PGNDIBICFMI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int DCPNIIOJOCH = 2;

			private uint APNMEOPBCKI;

			public const int LHJBCCHLLHB = 3;

			private int OABFILPBLDD;

			public const int NCINFPFKICI = 4;

			private FCBAIIPIBMH JIOBJNKOKNA;

			public const int JMCJEGIBDFJ = 8;

			private AAOGAKBJMDP ENNAGGKPKNC;

			public const int PBHEIAHKNJD = 6;

			private NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID GNLIAMDGJOG;

			public const int GGKFBHKANLA = 7;

			private int ANIGEPFCIAD;

			public const int DJBJIJFFIOJ = 9;

			private uint COBKAHIGHGJ;

			public const int GHFPFPBBBJE = 10;

			private int KMIGBFKPGFP;

			public const int BIEOJOFPEEH = 11;

			private static readonly FieldCodec<BCPLHJFCHMC> MHMDCOCEGBC = FieldCodec.ForMessage(90u, BCPLHJFCHMC.IDHIIDONIOL);

			private readonly RepeatedField<BCPLHJFCHMC> MJOHDLJGANJ = new RepeatedField<BCPLHJFCHMC>();

			public const int JFOJKLFOELC = 12;

			private static readonly FieldCodec<uint> MPHNFNCIKPE = FieldCodec.ForUInt32(98u);

			private readonly RepeatedField<uint> DCEABFHMHHD = new RepeatedField<uint>();

			public const int ABELAFHBPPM = 13;

			private int CFECNLDGAHC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<PGNDIBICFMI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PGIDJFMDDPH.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public uint MCGAGLHLLPG
			{
				get
				{
					return APNMEOPBCKI;
				}
				set
				{
					APNMEOPBCKI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID LPKNPCOLKDJ
			{
				get
				{
					return GNLIAMDGJOG;
				}
				set
				{
					GNLIAMDGJOG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CBLHHMLLKCE
			{
				get
				{
					return ANIGEPFCIAD;
				}
				set
				{
					ANIGEPFCIAD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JMHHFJIDLAO
			{
				get
				{
					return COBKAHIGHGJ;
				}
				set
				{
					COBKAHIGHGJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int IACDBJHPKJD
			{
				get
				{
					return KMIGBFKPGFP;
				}
				set
				{
					KMIGBFKPGFP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<BCPLHJFCHMC> DIKIAIPKKEG => MJOHDLJGANJ;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> MKJHCCMEJFA => DCEABFHMHHD;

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PGNDIBICFMI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
				{
					MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
				}
				if (FAGMGGJEEDO.BFNMHCFDELN != 0)
				{
					BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
				}
				if (FAGMGGJEEDO.JIOBJNKOKNA != null)
				{
					if (JIOBJNKOKNA == null)
					{
						BMPKMJAHGJB = new FCBAIIPIBMH();
					}
					BMPKMJAHGJB.MergeFrom(FAGMGGJEEDO.BMPKMJAHGJB);
				}
				if (FAGMGGJEEDO.ENNAGGKPKNC != null)
				{
					if (ENNAGGKPKNC == null)
					{
						HOHEIBLEKPC = new AAOGAKBJMDP();
					}
					HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
				}
				if (FAGMGGJEEDO.GNLIAMDGJOG != null)
				{
					if (GNLIAMDGJOG == null)
					{
						LPKNPCOLKDJ = new NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID();
					}
					LPKNPCOLKDJ.MergeFrom(FAGMGGJEEDO.LPKNPCOLKDJ);
				}
				if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
				{
					CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
				}
				if (FAGMGGJEEDO.JMHHFJIDLAO != 0)
				{
					JMHHFJIDLAO = FAGMGGJEEDO.JMHHFJIDLAO;
				}
				if (FAGMGGJEEDO.IACDBJHPKJD != 0)
				{
					IACDBJHPKJD = FAGMGGJEEDO.IACDBJHPKJD;
				}
				MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
				DCEABFHMHHD.Add(FAGMGGJEEDO.DCEABFHMHHD);
				if (FAGMGGJEEDO.EACNPMBLDPG != 0)
				{
					EACNPMBLDPG = FAGMGGJEEDO.EACNPMBLDPG;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PGNDIBICFMI);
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
						MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						BFNMHCFDELN = NJLELAOLJLP.ReadInt32();
						break;
					case 34u:
						if (JIOBJNKOKNA == null)
						{
							BMPKMJAHGJB = new FCBAIIPIBMH();
						}
						NJLELAOLJLP.ReadMessage(BMPKMJAHGJB);
						break;
					case 50u:
						if (GNLIAMDGJOG == null)
						{
							LPKNPCOLKDJ = new NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID();
						}
						NJLELAOLJLP.ReadMessage(LPKNPCOLKDJ);
						break;
					case 56u:
						CBLHHMLLKCE = NJLELAOLJLP.ReadInt32();
						break;
					case 66u:
						if (ENNAGGKPKNC == null)
						{
							HOHEIBLEKPC = new AAOGAKBJMDP();
						}
						NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
						break;
					case 72u:
						JMHHFJIDLAO = NJLELAOLJLP.ReadUInt32();
						break;
					case 80u:
						IACDBJHPKJD = NJLELAOLJLP.ReadInt32();
						break;
					case 90u:
						MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
						break;
					case 96u:
					case 98u:
						DCEABFHMHHD.AddEntriesFrom(ref NJLELAOLJLP, MPHNFNCIKPE);
						break;
					case 104u:
						EACNPMBLDPG = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PGNDIBICFMI Clone()
			{
				return new PGNDIBICFMI(this);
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
				if (MCGAGLHLLPG != 0)
				{
					num ^= MCGAGLHLLPG.GetHashCode();
				}
				if (BFNMHCFDELN != 0)
				{
					num ^= BFNMHCFDELN.GetHashCode();
				}
				if (JIOBJNKOKNA != null)
				{
					num ^= BMPKMJAHGJB.GetHashCode();
				}
				if (ENNAGGKPKNC != null)
				{
					num ^= HOHEIBLEKPC.GetHashCode();
				}
				if (GNLIAMDGJOG != null)
				{
					num ^= LPKNPCOLKDJ.GetHashCode();
				}
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				if (JMHHFJIDLAO != 0)
				{
					num ^= JMHHFJIDLAO.GetHashCode();
				}
				if (IACDBJHPKJD != 0)
				{
					num ^= IACDBJHPKJD.GetHashCode();
				}
				num ^= MJOHDLJGANJ.GetHashCode();
				num ^= DCEABFHMHHD.GetHashCode();
				if (EACNPMBLDPG != 0)
				{
					num ^= EACNPMBLDPG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PGNDIBICFMI()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(PGNDIBICFMI FAGMGGJEEDO)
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
				if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
				{
					return false;
				}
				if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
				{
					return false;
				}
				if (!object.Equals(BMPKMJAHGJB, FAGMGGJEEDO.BMPKMJAHGJB))
				{
					return false;
				}
				if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
				{
					return false;
				}
				if (!object.Equals(LPKNPCOLKDJ, FAGMGGJEEDO.LPKNPCOLKDJ))
				{
					return false;
				}
				if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
				{
					return false;
				}
				if (JMHHFJIDLAO != FAGMGGJEEDO.JMHHFJIDLAO)
				{
					return false;
				}
				if (IACDBJHPKJD != FAGMGGJEEDO.IACDBJHPKJD)
				{
					return false;
				}
				if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
				{
					return false;
				}
				if (!DCEABFHMHHD.Equals(FAGMGGJEEDO.DCEABFHMHHD))
				{
					return false;
				}
				if (EACNPMBLDPG != FAGMGGJEEDO.EACNPMBLDPG)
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
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (MCGAGLHLLPG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
				}
				if (BFNMHCFDELN != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BFNMHCFDELN);
				}
				if (JIOBJNKOKNA != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BMPKMJAHGJB);
				}
				if (ENNAGGKPKNC != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
				}
				if (GNLIAMDGJOG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LPKNPCOLKDJ);
				}
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(CBLHHMLLKCE);
				}
				if (JMHHFJIDLAO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JMHHFJIDLAO);
				}
				if (IACDBJHPKJD != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IACDBJHPKJD);
				}
				num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
				num += DCEABFHMHHD.CalculateSize(MPHNFNCIKPE);
				if (EACNPMBLDPG != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(EACNPMBLDPG);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (MCGAGLHLLPG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
				}
				if (BFNMHCFDELN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(BFNMHCFDELN);
				}
				if (JIOBJNKOKNA != null)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(BMPKMJAHGJB);
				}
				if (GNLIAMDGJOG != null)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(LPKNPCOLKDJ);
				}
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteInt32(CBLHHMLLKCE);
				}
				if (ENNAGGKPKNC != null)
				{
					PIDKCNDGKEF.WriteRawTag(66);
					PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
				}
				if (JMHHFJIDLAO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(72);
					PIDKCNDGKEF.WriteUInt32(JMHHFJIDLAO);
				}
				if (IACDBJHPKJD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(80);
					PIDKCNDGKEF.WriteInt32(IACDBJHPKJD);
				}
				MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
				DCEABFHMHHD.WriteTo(ref PIDKCNDGKEF, MPHNFNCIKPE);
				if (EACNPMBLDPG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(104);
					PIDKCNDGKEF.WriteInt32(EACNPMBLDPG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PGNDIBICFMI(PGNDIBICFMI FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
				OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
				JIOBJNKOKNA = ((FAGMGGJEEDO.JIOBJNKOKNA != null) ? FAGMGGJEEDO.JIOBJNKOKNA.Clone() : null);
				ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
				GNLIAMDGJOG = ((FAGMGGJEEDO.GNLIAMDGJOG != null) ? FAGMGGJEEDO.GNLIAMDGJOG.Clone() : null);
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
				COBKAHIGHGJ = FAGMGGJEEDO.COBKAHIGHGJ;
				KMIGBFKPGFP = FAGMGGJEEDO.KMIGBFKPGFP;
				MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
				DCEABFHMHHD = FAGMGGJEEDO.DCEABFHMHHD.Clone();
				CFECNLDGAHC = FAGMGGJEEDO.CFECNLDGAHC;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class CFIIBDBKGMM : IMessage<CFIIBDBKGMM>, IMessage, IEquatable<CFIIBDBKGMM>, IDeepCloneable<CFIIBDBKGMM>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class JGGFPLNNGBM
			{
				public enum AJHHPFMHOOE
				{
					[OriginalName("None")]
					None,
					[OriginalName("Opened")]
					Opened,
					[OriginalName("Closed")]
					Closed
				}
			}

			private static readonly MessageParser<CFIIBDBKGMM> MMNJJHHIGGP = new MessageParser<CFIIBDBKGMM>(() => new CFIIBDBKGMM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int CKDBEPGPGPG = 2;

			private uint DMIAACJIJEI;

			public const int CALLOGMEJAD = 5;

			private Timestamp CJEEPMBNOJK;

			public const int PNOFBLHLOIM = 4;

			private JGGFPLNNGBM.AJHHPFMHOOE ENGLNJNNAOJ;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<CFIIBDBKGMM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PGIDJFMDDPH.AJBGJDMNCDO.NestedTypes.get_Item(6);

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
			public uint OMABFIDECGE
			{
				get
				{
					return DMIAACJIJEI;
				}
				set
				{
					DMIAACJIJEI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Timestamp FJCKNDEFDKB
			{
				get
				{
					return CJEEPMBNOJK;
				}
				set
				{
					CJEEPMBNOJK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JGGFPLNNGBM.AJHHPFMHOOE OFCHBADIANN
			{
				get
				{
					return ENGLNJNNAOJ;
				}
				set
				{
					ENGLNJNNAOJ = value;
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						OMABFIDECGE = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						OFCHBADIANN = (JGGFPLNNGBM.AJHHPFMHOOE)NJLELAOLJLP.ReadEnum();
						break;
					case 42u:
						if (CJEEPMBNOJK == null)
						{
							FJCKNDEFDKB = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(FJCKNDEFDKB);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CFIIBDBKGMM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.OMABFIDECGE != 0)
				{
					OMABFIDECGE = FAGMGGJEEDO.OMABFIDECGE;
				}
				if (FAGMGGJEEDO.CJEEPMBNOJK != null)
				{
					if (CJEEPMBNOJK == null)
					{
						FJCKNDEFDKB = new Timestamp();
					}
					FJCKNDEFDKB.MergeFrom(FAGMGGJEEDO.FJCKNDEFDKB);
				}
				if (FAGMGGJEEDO.OFCHBADIANN != JGGFPLNNGBM.AJHHPFMHOOE.None)
				{
					OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (OMABFIDECGE != 0)
				{
					num ^= OMABFIDECGE.GetHashCode();
				}
				if (CJEEPMBNOJK != null)
				{
					num ^= FJCKNDEFDKB.GetHashCode();
				}
				if (OFCHBADIANN != JGGFPLNNGBM.AJHHPFMHOOE.None)
				{
					num ^= OFCHBADIANN.GetHashCode();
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (OMABFIDECGE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OMABFIDECGE);
				}
				if (OFCHBADIANN != JGGFPLNNGBM.AJHHPFMHOOE.None)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
				}
				if (CJEEPMBNOJK != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(FJCKNDEFDKB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CFIIBDBKGMM);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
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
				if (OMABFIDECGE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMABFIDECGE);
				}
				if (CJEEPMBNOJK != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FJCKNDEFDKB);
				}
				if (OFCHBADIANN != JGGFPLNNGBM.AJHHPFMHOOE.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CFIIBDBKGMM Clone()
			{
				return new CFIIBDBKGMM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CFIIBDBKGMM()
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
			public bool Equals(CFIIBDBKGMM FAGMGGJEEDO)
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
				if (OMABFIDECGE != FAGMGGJEEDO.OMABFIDECGE)
				{
					return false;
				}
				if (!object.Equals(FJCKNDEFDKB, FAGMGGJEEDO.FJCKNDEFDKB))
				{
					return false;
				}
				if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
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
			public CFIIBDBKGMM(CFIIBDBKGMM FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				DMIAACJIJEI = FAGMGGJEEDO.DMIAACJIJEI;
				CJEEPMBNOJK = ((FAGMGGJEEDO.CJEEPMBNOJK != null) ? FAGMGGJEEDO.CJEEPMBNOJK.Clone() : null);
				ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class NFEOJIAIMEF : IMessage<NFEOJIAIMEF>, IMessage, IEquatable<NFEOJIAIMEF>, IDeepCloneable<NFEOJIAIMEF>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class AKCKIPPIHKD
			{
				public enum OODAMMPAFHB
				{
					[OriginalName("PickDowned")]
					PickDowned,
					[OriginalName("Rewards")]
					Rewards,
					[OriginalName("PickPoint")]
					PickPoint,
					[OriginalName("AirDrop")]
					AirDrop,
					[OriginalName("PlayerPackage")]
					PlayerPackage
				}
			}

			private static readonly MessageParser<NFEOJIAIMEF> MMNJJHHIGGP = new MessageParser<NFEOJIAIMEF>(() => new NFEOJIAIMEF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int JMCJEGIBDFJ = 2;

			private AAOGAKBJMDP ENNAGGKPKNC;

			public const int JCPFIHABGJF = 3;

			private DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI EBCFFIJJPBG;

			public const int OLNCDPDIAMK = 4;

			private static readonly FieldCodec<ulong> EOBFPALJGKB = FieldCodec.ForUInt64(34u);

			private readonly RepeatedField<ulong> MJHLIPAFCGL = new RepeatedField<ulong>();

			public const int HOENNFJDMDL = 5;

			private long INICPLEBHDL;

			public const int JJEDNACPMJF = 6;

			private AKCKIPPIHKD.OODAMMPAFHB NLHLHGJJMAE;

			public const int GLHPFCMPMIK = 7;

			private uint CGJIIIAPINC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NFEOJIAIMEF> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PGIDJFMDDPH.AJBGJDMNCDO.NestedTypes.get_Item(7);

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI FMGBEOFMIDM
			{
				get
				{
					return EBCFFIJJPBG;
				}
				set
				{
					EBCFFIJJPBG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<ulong> DOFLINOHCMO => MJHLIPAFCGL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long CALFCBJABLA
			{
				get
				{
					return INICPLEBHDL;
				}
				set
				{
					INICPLEBHDL = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AKCKIPPIHKD.OODAMMPAFHB FGHOGOPGPKH
			{
				get
				{
					return NLHLHGJJMAE;
				}
				set
				{
					NLHLHGJJMAE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ABKBJNOANEB
			{
				get
				{
					return CGJIIIAPINC;
				}
				set
				{
					CGJIIIAPINC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NFEOJIAIMEF()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NFEOJIAIMEF FAGMGGJEEDO)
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
				if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
				{
					return false;
				}
				if (!object.Equals(FMGBEOFMIDM, FAGMGGJEEDO.FMGBEOFMIDM))
				{
					return false;
				}
				if (!MJHLIPAFCGL.Equals(FAGMGGJEEDO.MJHLIPAFCGL))
				{
					return false;
				}
				if (CALFCBJABLA != FAGMGGJEEDO.CALFCBJABLA)
				{
					return false;
				}
				if (FGHOGOPGPKH != FAGMGGJEEDO.FGHOGOPGPKH)
				{
					return false;
				}
				if (ABKBJNOANEB != FAGMGGJEEDO.ABKBJNOANEB)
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
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (ENNAGGKPKNC != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
				}
				if (EBCFFIJJPBG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FMGBEOFMIDM);
				}
				num += MJHLIPAFCGL.CalculateSize(EOBFPALJGKB);
				if (CALFCBJABLA != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(CALFCBJABLA);
				}
				if (FGHOGOPGPKH != AKCKIPPIHKD.OODAMMPAFHB.PickDowned)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)FGHOGOPGPKH);
				}
				if (ABKBJNOANEB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ABKBJNOANEB);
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (ENNAGGKPKNC != null)
				{
					num ^= HOHEIBLEKPC.GetHashCode();
				}
				if (EBCFFIJJPBG != null)
				{
					num ^= FMGBEOFMIDM.GetHashCode();
				}
				num ^= MJHLIPAFCGL.GetHashCode();
				if (CALFCBJABLA != 0L)
				{
					num ^= CALFCBJABLA.GetHashCode();
				}
				if (FGHOGOPGPKH != AKCKIPPIHKD.OODAMMPAFHB.PickDowned)
				{
					num ^= FGHOGOPGPKH.GetHashCode();
				}
				if (ABKBJNOANEB != 0)
				{
					num ^= ABKBJNOANEB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NFEOJIAIMEF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.ENNAGGKPKNC != null)
				{
					if (ENNAGGKPKNC == null)
					{
						HOHEIBLEKPC = new AAOGAKBJMDP();
					}
					HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
				}
				if (FAGMGGJEEDO.EBCFFIJJPBG != null)
				{
					if (EBCFFIJJPBG == null)
					{
						FMGBEOFMIDM = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
					}
					FMGBEOFMIDM.MergeFrom(FAGMGGJEEDO.FMGBEOFMIDM);
				}
				MJHLIPAFCGL.Add(FAGMGGJEEDO.MJHLIPAFCGL);
				if (FAGMGGJEEDO.CALFCBJABLA != 0L)
				{
					CALFCBJABLA = FAGMGGJEEDO.CALFCBJABLA;
				}
				if (FAGMGGJEEDO.FGHOGOPGPKH != AKCKIPPIHKD.OODAMMPAFHB.PickDowned)
				{
					FGHOGOPGPKH = FAGMGGJEEDO.FGHOGOPGPKH;
				}
				if (FAGMGGJEEDO.ABKBJNOANEB != 0)
				{
					ABKBJNOANEB = FAGMGGJEEDO.ABKBJNOANEB;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (ENNAGGKPKNC != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
				}
				if (EBCFFIJJPBG != null)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(FMGBEOFMIDM);
				}
				MJHLIPAFCGL.WriteTo(ref PIDKCNDGKEF, EOBFPALJGKB);
				if (CALFCBJABLA != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteInt64(CALFCBJABLA);
				}
				if (FGHOGOPGPKH != AKCKIPPIHKD.OODAMMPAFHB.PickDowned)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteEnum((int)FGHOGOPGPKH);
				}
				if (ABKBJNOANEB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(ABKBJNOANEB);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NFEOJIAIMEF(NFEOJIAIMEF FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
				EBCFFIJJPBG = ((FAGMGGJEEDO.EBCFFIJJPBG != null) ? FAGMGGJEEDO.EBCFFIJJPBG.Clone() : null);
				MJHLIPAFCGL = FAGMGGJEEDO.MJHLIPAFCGL.Clone();
				INICPLEBHDL = FAGMGGJEEDO.INICPLEBHDL;
				NLHLHGJJMAE = FAGMGGJEEDO.NLHLHGJJMAE;
				CGJIIIAPINC = FAGMGGJEEDO.CGJIIIAPINC;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NFEOJIAIMEF Clone()
			{
				return new NFEOJIAIMEF(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NFEOJIAIMEF);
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
						if (ENNAGGKPKNC == null)
						{
							HOHEIBLEKPC = new AAOGAKBJMDP();
						}
						NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
						break;
					case 26u:
						if (EBCFFIJJPBG == null)
						{
							FMGBEOFMIDM = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
						}
						NJLELAOLJLP.ReadMessage(FMGBEOFMIDM);
						break;
					case 32u:
					case 34u:
						MJHLIPAFCGL.AddEntriesFrom(ref NJLELAOLJLP, EOBFPALJGKB);
						break;
					case 40u:
						CALFCBJABLA = NJLELAOLJLP.ReadInt64();
						break;
					case 48u:
						FGHOGOPGPKH = (AKCKIPPIHKD.OODAMMPAFHB)NJLELAOLJLP.ReadEnum();
						break;
					case 56u:
						ABKBJNOANEB = NJLELAOLJLP.ReadUInt32();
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
		}

		public sealed class JHHBHHCKMDN : IMessage<JHHBHHCKMDN>, IMessage, IEquatable<JHHBHHCKMDN>, IDeepCloneable<JHHBHHCKMDN>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class LIFLFMBNHPO
			{
				public sealed class IPFHLKOKADK : IMessage<IPFHLKOKADK>, IMessage, IEquatable<IPFHLKOKADK>, IDeepCloneable<IPFHLKOKADK>, IBufferMessage
				{
					private static readonly MessageParser<IPFHLKOKADK> MMNJJHHIGGP = new MessageParser<IPFHLKOKADK>(() => new IPFHLKOKADK());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int MIEOHHEGMIH = 1;

					private uint NAJBBPEDLOM;

					public const int JCPFIHABGJF = 2;

					private DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI EBCFFIJJPBG;

					public const int GCLCCOENAOD = 3;

					private uint BEDDHCDMIPC;

					public const int FGLBPGIOFDM = 4;

					private uint KAAHDHPBBDI;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<IPFHLKOKADK> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => JHHBHHCKMDN.AJBGJDMNCDO.NestedTypes.get_Item(0);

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
					public DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI FMGBEOFMIDM
					{
						get
						{
							return EBCFFIJJPBG;
						}
						set
						{
							EBCFFIJJPBG = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint MMLHFJHBGHG
					{
						get
						{
							return BEDDHCDMIPC;
						}
						set
						{
							BEDDHCDMIPC = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint DDJBFOIOGCC
					{
						get
						{
							return KAAHDHPBBDI;
						}
						set
						{
							KAAHDHPBBDI = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as IPFHLKOKADK);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IPFHLKOKADK(IPFHLKOKADK FAGMGGJEEDO)
						: this()
					{
						NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
						EBCFFIJJPBG = ((FAGMGGJEEDO.EBCFFIJJPBG != null) ? FAGMGGJEEDO.EBCFFIJJPBG.Clone() : null);
						BEDDHCDMIPC = FAGMGGJEEDO.BEDDHCDMIPC;
						KAAHDHPBBDI = FAGMGGJEEDO.KAAHDHPBBDI;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (BJHIGAPDGBP != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
						}
						if (EBCFFIJJPBG != null)
						{
							PIDKCNDGKEF.WriteRawTag(18);
							PIDKCNDGKEF.WriteMessage(FMGBEOFMIDM);
						}
						if (MMLHFJHBGHG != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(MMLHFJHBGHG);
						}
						if (DDJBFOIOGCC != 0)
						{
							PIDKCNDGKEF.WriteRawTag(32);
							PIDKCNDGKEF.WriteUInt32(DDJBFOIOGCC);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
						if (BJHIGAPDGBP != 0)
						{
							num ^= BJHIGAPDGBP.GetHashCode();
						}
						if (EBCFFIJJPBG != null)
						{
							num ^= FMGBEOFMIDM.GetHashCode();
						}
						if (MMLHFJHBGHG != 0)
						{
							num ^= MMLHFJHBGHG.GetHashCode();
						}
						if (DDJBFOIOGCC != 0)
						{
							num ^= DDJBFOIOGCC.GetHashCode();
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
					public bool Equals(IPFHLKOKADK FAGMGGJEEDO)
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
						if (!object.Equals(FMGBEOFMIDM, FAGMGGJEEDO.FMGBEOFMIDM))
						{
							return false;
						}
						if (MMLHFJHBGHG != FAGMGGJEEDO.MMLHFJHBGHG)
						{
							return false;
						}
						if (DDJBFOIOGCC != FAGMGGJEEDO.DDJBFOIOGCC)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IPFHLKOKADK()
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
						if (BJHIGAPDGBP != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
						}
						if (EBCFFIJJPBG != null)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(FMGBEOFMIDM);
						}
						if (MMLHFJHBGHG != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(MMLHFJHBGHG);
						}
						if (DDJBFOIOGCC != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(DDJBFOIOGCC);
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
								if (EBCFFIJJPBG == null)
								{
									FMGBEOFMIDM = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
								}
								NJLELAOLJLP.ReadMessage(FMGBEOFMIDM);
								break;
							case 24u:
								MMLHFJHBGHG = NJLELAOLJLP.ReadUInt32();
								break;
							case 32u:
								DDJBFOIOGCC = NJLELAOLJLP.ReadUInt32();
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
					public void MergeFrom(IPFHLKOKADK FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
						{
							BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
						}
						if (FAGMGGJEEDO.EBCFFIJJPBG != null)
						{
							if (EBCFFIJJPBG == null)
							{
								FMGBEOFMIDM = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
							}
							FMGBEOFMIDM.MergeFrom(FAGMGGJEEDO.FMGBEOFMIDM);
						}
						if (FAGMGGJEEDO.MMLHFJHBGHG != 0)
						{
							MMLHFJHBGHG = FAGMGGJEEDO.MMLHFJHBGHG;
						}
						if (FAGMGGJEEDO.DDJBFOIOGCC != 0)
						{
							DDJBFOIOGCC = FAGMGGJEEDO.DDJBFOIOGCC;
						}
						KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IPFHLKOKADK Clone()
					{
						return new IPFHLKOKADK(this);
					}
				}
			}

			private static readonly MessageParser<JHHBHHCKMDN> MMNJJHHIGGP = new MessageParser<JHHBHHCKMDN>(() => new JHHBHHCKMDN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int EKKDKBDEMCM = 2;

			private Timestamp GFILHINHPKD;

			public const int GJEINLEGGCH = 3;

			private static readonly FieldCodec<LIFLFMBNHPO.IPFHLKOKADK> PBFIEJOEFPK = FieldCodec.ForMessage(26u, LIFLFMBNHPO.IPFHLKOKADK.IDHIIDONIOL);

			private readonly RepeatedField<LIFLFMBNHPO.IPFHLKOKADK> LCMECKLNNCK = new RepeatedField<LIFLFMBNHPO.IPFHLKOKADK>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JHHBHHCKMDN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PGIDJFMDDPH.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public Timestamp KAAJGHLDADN
			{
				get
				{
					return GFILHINHPKD;
				}
				set
				{
					GFILHINHPKD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<LIFLFMBNHPO.IPFHLKOKADK> BGOBEEDFHOL => LCMECKLNNCK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JHHBHHCKMDN()
			{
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
						if (GFILHINHPKD == null)
						{
							KAAJGHLDADN = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(KAAJGHLDADN);
						break;
					case 26u:
						LCMECKLNNCK.AddEntriesFrom(ref NJLELAOLJLP, PBFIEJOEFPK);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JHHBHHCKMDN Clone()
			{
				return new JHHBHHCKMDN(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JHHBHHCKMDN FAGMGGJEEDO)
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
				if (!object.Equals(KAAJGHLDADN, FAGMGGJEEDO.KAAJGHLDADN))
				{
					return false;
				}
				if (!LCMECKLNNCK.Equals(FAGMGGJEEDO.LCMECKLNNCK))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JHHBHHCKMDN(JHHBHHCKMDN FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				GFILHINHPKD = ((FAGMGGJEEDO.GFILHINHPKD != null) ? FAGMGGJEEDO.GFILHINHPKD.Clone() : null);
				LCMECKLNNCK = FAGMGGJEEDO.LCMECKLNNCK.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JHHBHHCKMDN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.GFILHINHPKD != null)
				{
					if (GFILHINHPKD == null)
					{
						KAAJGHLDADN = new Timestamp();
					}
					KAAJGHLDADN.MergeFrom(FAGMGGJEEDO.KAAJGHLDADN);
				}
				LCMECKLNNCK.Add(FAGMGGJEEDO.LCMECKLNNCK);
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				return Equals(FAGMGGJEEDO as JHHBHHCKMDN);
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
				if (GFILHINHPKD != null)
				{
					num ^= KAAJGHLDADN.GetHashCode();
				}
				num ^= LCMECKLNNCK.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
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
				if (GFILHINHPKD != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(KAAJGHLDADN);
				}
				num += LCMECKLNNCK.CalculateSize(PBFIEJOEFPK);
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (GFILHINHPKD != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(KAAJGHLDADN);
				}
				LCMECKLNNCK.WriteTo(ref PIDKCNDGKEF, PBFIEJOEFPK);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class KEMEEEMKFOD : IMessage<KEMEEEMKFOD>, IMessage, IEquatable<KEMEEEMKFOD>, IDeepCloneable<KEMEEEMKFOD>, IBufferMessage
		{
			private static readonly MessageParser<KEMEEEMKFOD> MMNJJHHIGGP = new MessageParser<KEMEEEMKFOD>(() => new KEMEEEMKFOD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KEMEEEMKFOD> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => PGIDJFMDDPH.AJBGJDMNCDO.NestedTypes.get_Item(9);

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
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KEMEEEMKFOD Clone()
			{
				return new KEMEEEMKFOD(this);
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
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KEMEEEMKFOD FAGMGGJEEDO)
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
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KEMEEEMKFOD(KEMEEEMKFOD FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KEMEEEMKFOD()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KEMEEEMKFOD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KEMEEEMKFOD);
			}
		}
	}

	private static readonly MessageParser<PGIDJFMDDPH> MMNJJHHIGGP = new MessageParser<PGIDJFMDDPH>(() => new PGIDJFMDDPH());

	private UnknownFieldSet KJKHBLOGOJI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PGIDJFMDDPH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PGIDJFMDDPH FAGMGGJEEDO)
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
	public PGIDJFMDDPH()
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
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGIDJFMDDPH(PGIDJFMDDPH FAGMGGJEEDO)
		: this()
	{
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGIDJFMDDPH Clone()
	{
		return new PGIDJFMDDPH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PGIDJFMDDPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGIDJFMDDPH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
}
