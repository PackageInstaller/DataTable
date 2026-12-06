using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JAHFLAFPBBB : IMessage<JAHFLAFPBBB>, IMessage, IEquatable<JAHFLAFPBBB>, IDeepCloneable<JAHFLAFPBBB>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class CDGBIGLCLLK
	{
		public sealed class GEHHDKAIBLK : IMessage<GEHHDKAIBLK>, IMessage, IEquatable<GEHHDKAIBLK>, IDeepCloneable<GEHHDKAIBLK>, IBufferMessage
		{
			private static readonly MessageParser<GEHHDKAIBLK> MMNJJHHIGGP = new MessageParser<GEHHDKAIBLK>(() => new GEHHDKAIBLK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int FKJGFMHJPCA = 1;

			private uint IPMHNLPNMLO;

			public const int FGHBIEJGPAL = 2;

			private string PNAEENDMOFE = "";

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<GEHHDKAIBLK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JAHFLAFPBBB.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LNEHJDCIOMK
			{
				get
				{
					return IPMHNLPNMLO;
				}
				set
				{
					IPMHNLPNMLO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string NGKDJOAJPGD
			{
				get
				{
					return PNAEENDMOFE;
				}
				set
				{
					PNAEENDMOFE = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(GEHHDKAIBLK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (LNEHJDCIOMK != FAGMGGJEEDO.LNEHJDCIOMK)
				{
					return false;
				}
				if (NGKDJOAJPGD != FAGMGGJEEDO.NGKDJOAJPGD)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (LNEHJDCIOMK != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LNEHJDCIOMK);
				}
				if (NGKDJOAJPGD.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(NGKDJOAJPGD);
				}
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GEHHDKAIBLK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (LNEHJDCIOMK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(LNEHJDCIOMK);
				}
				if (NGKDJOAJPGD.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteString(NGKDJOAJPGD);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GEHHDKAIBLK()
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
						LNEHJDCIOMK = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						NGKDJOAJPGD = NJLELAOLJLP.ReadString();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GEHHDKAIBLK(GEHHDKAIBLK FAGMGGJEEDO)
				: this()
			{
				IPMHNLPNMLO = FAGMGGJEEDO.IPMHNLPNMLO;
				PNAEENDMOFE = FAGMGGJEEDO.PNAEENDMOFE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GEHHDKAIBLK Clone()
			{
				return new GEHHDKAIBLK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(GEHHDKAIBLK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.LNEHJDCIOMK != 0)
					{
						LNEHJDCIOMK = FAGMGGJEEDO.LNEHJDCIOMK;
					}
					if (FAGMGGJEEDO.NGKDJOAJPGD.Length != 0)
					{
						NGKDJOAJPGD = FAGMGGJEEDO.NGKDJOAJPGD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (LNEHJDCIOMK != 0)
				{
					num ^= LNEHJDCIOMK.GetHashCode();
				}
				if (NGKDJOAJPGD.Length != 0)
				{
					num ^= NGKDJOAJPGD.GetHashCode();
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class CJPFJLONGJN : IMessage<CJPFJLONGJN>, IMessage, IEquatable<CJPFJLONGJN>, IDeepCloneable<CJPFJLONGJN>, IBufferMessage
		{
			public enum DEKGMENLIGE
			{
				None = 0,
				DamageInfo = 6,
				LotteryShareInfo = 7,
				FormationInfo = 5,
				FormationInfoBrief = 8,
				BattleAiPreset = 9,
				BattleAiPresetBrief = 10,
				LobbyShareCodeInfo = 11,
				LobbyShareCodeInfoBrief = 12
			}

			private static readonly MessageParser<CJPFJLONGJN> MMNJJHHIGGP = new MessageParser<CJPFJLONGJN>(() => new CJPFJLONGJN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OKJOPEEACHD = 6;

			public const int IPOPOJJAGLP = 7;

			public const int GMIIGIJDAAH = 5;

			public const int IECJHDKCDGC = 8;

			public const int AHKFCPIALFF = 9;

			public const int GACFEBHNAIO = 10;

			public const int NPLPKCGPJGP = 11;

			public const int CAIMFFADELN = 12;

			private object OKMFAJBFKCJ;

			private DEKGMENLIGE OHIBCDBJPJL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CJPFJLONGJN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JAHFLAFPBBB.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HOFJEPPDMMK JNLPOGCOFOC
			{
				get
				{
					if (OHIBCDBJPJL != DEKGMENLIGE.DamageInfo)
					{
						return null;
					}
					return (HOFJEPPDMMK)OKMFAJBFKCJ;
				}
				set
				{
					OKMFAJBFKCJ = value;
					OHIBCDBJPJL = ((value != null) ? DEKGMENLIGE.DamageInfo : DEKGMENLIGE.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HOMELNGHNCD CJIGNNNFAGM
			{
				get
				{
					if (OHIBCDBJPJL != DEKGMENLIGE.LotteryShareInfo)
					{
						return null;
					}
					return (HOMELNGHNCD)OKMFAJBFKCJ;
				}
				set
				{
					OKMFAJBFKCJ = value;
					OHIBCDBJPJL = ((value != null) ? DEKGMENLIGE.LotteryShareInfo : DEKGMENLIGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HIHDKBLPFKM JICKNHBFFIB
			{
				get
				{
					if (OHIBCDBJPJL != DEKGMENLIGE.FormationInfo)
					{
						return null;
					}
					return (HIHDKBLPFKM)OKMFAJBFKCJ;
				}
				set
				{
					OKMFAJBFKCJ = value;
					OHIBCDBJPJL = ((value != null) ? DEKGMENLIGE.FormationInfo : DEKGMENLIGE.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DCOODKMHHDC NEDMDBLCNPM
			{
				get
				{
					if (OHIBCDBJPJL != DEKGMENLIGE.FormationInfoBrief)
					{
						return null;
					}
					return (DCOODKMHHDC)OKMFAJBFKCJ;
				}
				set
				{
					OKMFAJBFKCJ = value;
					OHIBCDBJPJL = ((value != null) ? DEKGMENLIGE.FormationInfoBrief : DEKGMENLIGE.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FNLNHAEKLPB GCIOIBPMONH
			{
				get
				{
					if (OHIBCDBJPJL != DEKGMENLIGE.BattleAiPreset)
					{
						return null;
					}
					return (FNLNHAEKLPB)OKMFAJBFKCJ;
				}
				set
				{
					OKMFAJBFKCJ = value;
					OHIBCDBJPJL = ((value != null) ? DEKGMENLIGE.BattleAiPreset : DEKGMENLIGE.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OFPMJJNJFFE CPKLCOGNLAD
			{
				get
				{
					if (OHIBCDBJPJL != DEKGMENLIGE.BattleAiPresetBrief)
					{
						return null;
					}
					return (OFPMJJNJFFE)OKMFAJBFKCJ;
				}
				set
				{
					OKMFAJBFKCJ = value;
					OHIBCDBJPJL = ((value != null) ? DEKGMENLIGE.BattleAiPresetBrief : DEKGMENLIGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ODBPMPGOKGL ELBMMBGAEAN
			{
				get
				{
					if (OHIBCDBJPJL != DEKGMENLIGE.LobbyShareCodeInfo)
					{
						return null;
					}
					return (ODBPMPGOKGL)OKMFAJBFKCJ;
				}
				set
				{
					OKMFAJBFKCJ = value;
					OHIBCDBJPJL = ((value != null) ? DEKGMENLIGE.LobbyShareCodeInfo : DEKGMENLIGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KHNJOANKOKK BOKHANNLLNA
			{
				get
				{
					if (OHIBCDBJPJL != DEKGMENLIGE.LobbyShareCodeInfoBrief)
					{
						return null;
					}
					return (KHNJOANKOKK)OKMFAJBFKCJ;
				}
				set
				{
					OKMFAJBFKCJ = value;
					OHIBCDBJPJL = ((value != null) ? DEKGMENLIGE.LobbyShareCodeInfoBrief : DEKGMENLIGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DEKGMENLIGE AEAHKBOPOOL => OHIBCDBJPJL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OHIBCDBJPJL == DEKGMENLIGE.FormationInfo)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(JICKNHBFFIB);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.DamageInfo)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(JNLPOGCOFOC);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.LotteryShareInfo)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(CJIGNNNFAGM);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.FormationInfoBrief)
				{
					PIDKCNDGKEF.WriteRawTag(66);
					PIDKCNDGKEF.WriteMessage(NEDMDBLCNPM);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.BattleAiPreset)
				{
					PIDKCNDGKEF.WriteRawTag(74);
					PIDKCNDGKEF.WriteMessage(GCIOIBPMONH);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.BattleAiPresetBrief)
				{
					PIDKCNDGKEF.WriteRawTag(82);
					PIDKCNDGKEF.WriteMessage(CPKLCOGNLAD);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.LobbyShareCodeInfo)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(ELBMMBGAEAN);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.LobbyShareCodeInfoBrief)
				{
					PIDKCNDGKEF.WriteRawTag(98);
					PIDKCNDGKEF.WriteMessage(BOKHANNLLNA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CJPFJLONGJN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.AEAHKBOPOOL)
				{
				case DEKGMENLIGE.DamageInfo:
					if (JNLPOGCOFOC == null)
					{
						JNLPOGCOFOC = new HOFJEPPDMMK();
					}
					JNLPOGCOFOC.MergeFrom(FAGMGGJEEDO.JNLPOGCOFOC);
					break;
				case DEKGMENLIGE.LotteryShareInfo:
					if (CJIGNNNFAGM == null)
					{
						CJIGNNNFAGM = new HOMELNGHNCD();
					}
					CJIGNNNFAGM.MergeFrom(FAGMGGJEEDO.CJIGNNNFAGM);
					break;
				case DEKGMENLIGE.FormationInfo:
					if (JICKNHBFFIB == null)
					{
						JICKNHBFFIB = new HIHDKBLPFKM();
					}
					JICKNHBFFIB.MergeFrom(FAGMGGJEEDO.JICKNHBFFIB);
					break;
				case DEKGMENLIGE.FormationInfoBrief:
					if (NEDMDBLCNPM == null)
					{
						NEDMDBLCNPM = new DCOODKMHHDC();
					}
					NEDMDBLCNPM.MergeFrom(FAGMGGJEEDO.NEDMDBLCNPM);
					break;
				case DEKGMENLIGE.BattleAiPreset:
					if (GCIOIBPMONH == null)
					{
						GCIOIBPMONH = new FNLNHAEKLPB();
					}
					GCIOIBPMONH.MergeFrom(FAGMGGJEEDO.GCIOIBPMONH);
					break;
				case DEKGMENLIGE.BattleAiPresetBrief:
					if (CPKLCOGNLAD == null)
					{
						CPKLCOGNLAD = new OFPMJJNJFFE();
					}
					CPKLCOGNLAD.MergeFrom(FAGMGGJEEDO.CPKLCOGNLAD);
					break;
				case DEKGMENLIGE.LobbyShareCodeInfo:
					if (ELBMMBGAEAN == null)
					{
						ELBMMBGAEAN = new ODBPMPGOKGL();
					}
					ELBMMBGAEAN.MergeFrom(FAGMGGJEEDO.ELBMMBGAEAN);
					break;
				case DEKGMENLIGE.LobbyShareCodeInfoBrief:
					if (BOKHANNLLNA == null)
					{
						BOKHANNLLNA = new KHNJOANKOKK();
					}
					BOKHANNLLNA.MergeFrom(FAGMGGJEEDO.BOKHANNLLNA);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CJPFJLONGJN);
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
					case 42u:
					{
						HIHDKBLPFKM hIHDKBLPFKM = new HIHDKBLPFKM();
						if (OHIBCDBJPJL == DEKGMENLIGE.FormationInfo)
						{
							hIHDKBLPFKM.MergeFrom(JICKNHBFFIB);
						}
						NJLELAOLJLP.ReadMessage(hIHDKBLPFKM);
						JICKNHBFFIB = hIHDKBLPFKM;
						break;
					}
					case 50u:
					{
						HOFJEPPDMMK hOFJEPPDMMK = new HOFJEPPDMMK();
						if (OHIBCDBJPJL == DEKGMENLIGE.DamageInfo)
						{
							hOFJEPPDMMK.MergeFrom(JNLPOGCOFOC);
						}
						NJLELAOLJLP.ReadMessage(hOFJEPPDMMK);
						JNLPOGCOFOC = hOFJEPPDMMK;
						break;
					}
					case 58u:
					{
						HOMELNGHNCD hOMELNGHNCD = new HOMELNGHNCD();
						if (OHIBCDBJPJL == DEKGMENLIGE.LotteryShareInfo)
						{
							hOMELNGHNCD.MergeFrom(CJIGNNNFAGM);
						}
						NJLELAOLJLP.ReadMessage(hOMELNGHNCD);
						CJIGNNNFAGM = hOMELNGHNCD;
						break;
					}
					case 66u:
					{
						DCOODKMHHDC dCOODKMHHDC = new DCOODKMHHDC();
						if (OHIBCDBJPJL == DEKGMENLIGE.FormationInfoBrief)
						{
							dCOODKMHHDC.MergeFrom(NEDMDBLCNPM);
						}
						NJLELAOLJLP.ReadMessage(dCOODKMHHDC);
						NEDMDBLCNPM = dCOODKMHHDC;
						break;
					}
					case 74u:
					{
						FNLNHAEKLPB fNLNHAEKLPB = new FNLNHAEKLPB();
						if (OHIBCDBJPJL == DEKGMENLIGE.BattleAiPreset)
						{
							fNLNHAEKLPB.MergeFrom(GCIOIBPMONH);
						}
						NJLELAOLJLP.ReadMessage(fNLNHAEKLPB);
						GCIOIBPMONH = fNLNHAEKLPB;
						break;
					}
					case 82u:
					{
						OFPMJJNJFFE oFPMJJNJFFE = new OFPMJJNJFFE();
						if (OHIBCDBJPJL == DEKGMENLIGE.BattleAiPresetBrief)
						{
							oFPMJJNJFFE.MergeFrom(CPKLCOGNLAD);
						}
						NJLELAOLJLP.ReadMessage(oFPMJJNJFFE);
						CPKLCOGNLAD = oFPMJJNJFFE;
						break;
					}
					case 90u:
					{
						ODBPMPGOKGL oDBPMPGOKGL = new ODBPMPGOKGL();
						if (OHIBCDBJPJL == DEKGMENLIGE.LobbyShareCodeInfo)
						{
							oDBPMPGOKGL.MergeFrom(ELBMMBGAEAN);
						}
						NJLELAOLJLP.ReadMessage(oDBPMPGOKGL);
						ELBMMBGAEAN = oDBPMPGOKGL;
						break;
					}
					case 98u:
					{
						KHNJOANKOKK kHNJOANKOKK = new KHNJOANKOKK();
						if (OHIBCDBJPJL == DEKGMENLIGE.LobbyShareCodeInfoBrief)
						{
							kHNJOANKOKK.MergeFrom(BOKHANNLLNA);
						}
						NJLELAOLJLP.ReadMessage(kHNJOANKOKK);
						BOKHANNLLNA = kHNJOANKOKK;
						break;
					}
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(CJPFJLONGJN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(JNLPOGCOFOC, FAGMGGJEEDO.JNLPOGCOFOC))
				{
					return false;
				}
				if (!object.Equals(CJIGNNNFAGM, FAGMGGJEEDO.CJIGNNNFAGM))
				{
					return false;
				}
				if (!object.Equals(JICKNHBFFIB, FAGMGGJEEDO.JICKNHBFFIB))
				{
					return false;
				}
				if (!object.Equals(NEDMDBLCNPM, FAGMGGJEEDO.NEDMDBLCNPM))
				{
					return false;
				}
				if (!object.Equals(GCIOIBPMONH, FAGMGGJEEDO.GCIOIBPMONH))
				{
					return false;
				}
				if (!object.Equals(CPKLCOGNLAD, FAGMGGJEEDO.CPKLCOGNLAD))
				{
					return false;
				}
				if (!object.Equals(ELBMMBGAEAN, FAGMGGJEEDO.ELBMMBGAEAN))
				{
					return false;
				}
				if (!object.Equals(BOKHANNLLNA, FAGMGGJEEDO.BOKHANNLLNA))
				{
					return false;
				}
				if (AEAHKBOPOOL != FAGMGGJEEDO.AEAHKBOPOOL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CJPFJLONGJN(CJPFJLONGJN FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.AEAHKBOPOOL)
				{
				case DEKGMENLIGE.DamageInfo:
					JNLPOGCOFOC = FAGMGGJEEDO.JNLPOGCOFOC.Clone();
					break;
				case DEKGMENLIGE.LotteryShareInfo:
					CJIGNNNFAGM = FAGMGGJEEDO.CJIGNNNFAGM.Clone();
					break;
				case DEKGMENLIGE.FormationInfo:
					JICKNHBFFIB = FAGMGGJEEDO.JICKNHBFFIB.Clone();
					break;
				case DEKGMENLIGE.FormationInfoBrief:
					NEDMDBLCNPM = FAGMGGJEEDO.NEDMDBLCNPM.Clone();
					break;
				case DEKGMENLIGE.BattleAiPreset:
					GCIOIBPMONH = FAGMGGJEEDO.GCIOIBPMONH.Clone();
					break;
				case DEKGMENLIGE.BattleAiPresetBrief:
					CPKLCOGNLAD = FAGMGGJEEDO.CPKLCOGNLAD.Clone();
					break;
				case DEKGMENLIGE.LobbyShareCodeInfo:
					ELBMMBGAEAN = FAGMGGJEEDO.ELBMMBGAEAN.Clone();
					break;
				case DEKGMENLIGE.LobbyShareCodeInfoBrief:
					BOKHANNLLNA = FAGMGGJEEDO.BOKHANNLLNA.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CJPFJLONGJN Clone()
			{
				return new CJPFJLONGJN(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (OHIBCDBJPJL == DEKGMENLIGE.DamageInfo)
				{
					num ^= JNLPOGCOFOC.GetHashCode();
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.LotteryShareInfo)
				{
					num ^= CJIGNNNFAGM.GetHashCode();
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.FormationInfo)
				{
					num ^= JICKNHBFFIB.GetHashCode();
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.FormationInfoBrief)
				{
					num ^= NEDMDBLCNPM.GetHashCode();
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.BattleAiPreset)
				{
					num ^= GCIOIBPMONH.GetHashCode();
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.BattleAiPresetBrief)
				{
					num ^= CPKLCOGNLAD.GetHashCode();
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.LobbyShareCodeInfo)
				{
					num ^= ELBMMBGAEAN.GetHashCode();
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.LobbyShareCodeInfoBrief)
				{
					num ^= BOKHANNLLNA.GetHashCode();
				}
				num ^= (int)OHIBCDBJPJL;
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void FMLKKDALHLH()
			{
				OHIBCDBJPJL = DEKGMENLIGE.None;
				OKMFAJBFKCJ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (OHIBCDBJPJL == DEKGMENLIGE.DamageInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JNLPOGCOFOC);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.LotteryShareInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CJIGNNNFAGM);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.FormationInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JICKNHBFFIB);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.FormationInfoBrief)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NEDMDBLCNPM);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.BattleAiPreset)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GCIOIBPMONH);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.BattleAiPresetBrief)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CPKLCOGNLAD);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.LobbyShareCodeInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(ELBMMBGAEAN);
				}
				if (OHIBCDBJPJL == DEKGMENLIGE.LobbyShareCodeInfoBrief)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BOKHANNLLNA);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CJPFJLONGJN()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class HIHDKBLPFKM : IMessage<HIHDKBLPFKM>, IMessage, IEquatable<HIHDKBLPFKM>, IDeepCloneable<HIHDKBLPFKM>, IBufferMessage
		{
			private static readonly MessageParser<HIHDKBLPFKM> MMNJJHHIGGP = new MessageParser<HIHDKBLPFKM>(() => new HIHDKBLPFKM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGOECJMOCLC = 1;

			private string BIEBIKNGKIC = "";

			public const int IJCMNFHNIKP = 2;

			private static readonly FieldCodec<CEAEFDODDFO> NIJMLJELMAK = FieldCodec.ForMessage(18u, CEAEFDODDFO.IDHIIDONIOL);

			private readonly RepeatedField<CEAEFDODDFO> MAAOHANENIJ = new RepeatedField<CEAEFDODDFO>();

			public const int AGKACFFOMEG = 4;

			private uint INNCKILGHPN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HIHDKBLPFKM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JAHFLAFPBBB.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<CEAEFDODDFO> AFALBEJNOGK => MAAOHANENIJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BOFNDDFNGMD
			{
				get
				{
					return INNCKILGHPN;
				}
				set
				{
					INNCKILGHPN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HIHDKBLPFKM()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
				}
				num += MAAOHANENIJ.CalculateSize(NIJMLJELMAK);
				if (BOFNDDFNGMD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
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
					case 10u:
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
						break;
					case 18u:
						MAAOHANENIJ.AddEntriesFrom(ref NJLELAOLJLP, NIJMLJELMAK);
						break;
					case 32u:
						BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HIHDKBLPFKM);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HIHDKBLPFKM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				if (!MAAOHANENIJ.Equals(FAGMGGJEEDO.MAAOHANENIJ))
				{
					return false;
				}
				if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HIHDKBLPFKM Clone()
			{
				return new HIHDKBLPFKM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				num ^= MAAOHANENIJ.GetHashCode();
				if (BOFNDDFNGMD != 0)
				{
					num ^= BOFNDDFNGMD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HIHDKBLPFKM(HIHDKBLPFKM FAGMGGJEEDO)
				: this()
			{
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				MAAOHANENIJ = FAGMGGJEEDO.MAAOHANENIJ.Clone();
				INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				MAAOHANENIJ.WriteTo(ref PIDKCNDGKEF, NIJMLJELMAK);
				if (BOFNDDFNGMD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HIHDKBLPFKM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					MAAOHANENIJ.Add(FAGMGGJEEDO.MAAOHANENIJ);
					if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
					{
						BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}

		public sealed class DCOODKMHHDC : IMessage<DCOODKMHHDC>, IMessage, IEquatable<DCOODKMHHDC>, IDeepCloneable<DCOODKMHHDC>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class OGADDKPKNGB
			{
				public sealed class BIFCONLPBKH : IMessage<BIFCONLPBKH>, IMessage, IEquatable<BIFCONLPBKH>, IDeepCloneable<BIFCONLPBKH>, IBufferMessage
				{
					private static readonly MessageParser<BIFCONLPBKH> MMNJJHHIGGP = new MessageParser<BIFCONLPBKH>(() => new BIFCONLPBKH());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int LPDMKABEHLJ = 1;

					private uint PPEKMLDDNND;

					public const int MMJIGHEBBJM = 2;

					private uint GHLPFFMGECG;

					public const int GGKFBHKANLA = 3;

					private uint ANIGEPFCIAD;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<BIFCONLPBKH> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => DCOODKMHHDC.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint OMPKIALFHKL
					{
						get
						{
							return PPEKMLDDNND;
						}
						set
						{
							PPEKMLDDNND = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint LMDNLBCMGBO
					{
						get
						{
							return GHLPFFMGECG;
						}
						set
						{
							GHLPFFMGECG = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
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
					public BIFCONLPBKH Clone()
					{
						return new BIFCONLPBKH(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (OMPKIALFHKL != 0)
						{
							num ^= OMPKIALFHKL.GetHashCode();
						}
						if (LMDNLBCMGBO != 0)
						{
							num ^= LMDNLBCMGBO.GetHashCode();
						}
						if (CBLHHMLLKCE != 0)
						{
							num ^= CBLHHMLLKCE.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BIFCONLPBKH(BIFCONLPBKH FAGMGGJEEDO)
						: this()
					{
						PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
						GHLPFFMGECG = FAGMGGJEEDO.GHLPFFMGECG;
						ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(BIFCONLPBKH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.OMPKIALFHKL != 0)
							{
								OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
							}
							if (FAGMGGJEEDO.LMDNLBCMGBO != 0)
							{
								LMDNLBCMGBO = FAGMGGJEEDO.LMDNLBCMGBO;
							}
							if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
							{
								CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BIFCONLPBKH);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(BIFCONLPBKH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
						{
							return false;
						}
						if (LMDNLBCMGBO != FAGMGGJEEDO.LMDNLBCMGBO)
						{
							return false;
						}
						if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BIFCONLPBKH()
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
								OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								LMDNLBCMGBO = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (OMPKIALFHKL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
						}
						if (LMDNLBCMGBO != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(LMDNLBCMGBO);
						}
						if (CBLHHMLLKCE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (OMPKIALFHKL != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
						}
						if (LMDNLBCMGBO != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(LMDNLBCMGBO);
						}
						if (CBLHHMLLKCE != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}
				}
			}

			private static readonly MessageParser<DCOODKMHHDC> MMNJJHHIGGP = new MessageParser<DCOODKMHHDC>(() => new DCOODKMHHDC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGOECJMOCLC = 1;

			private string BIEBIKNGKIC = "";

			public const int LGLPELLNDGJ = 3;

			private static readonly FieldCodec<OGADDKPKNGB.BIFCONLPBKH> GDKKBJLECHB = FieldCodec.ForMessage(26u, OGADDKPKNGB.BIFCONLPBKH.IDHIIDONIOL);

			private readonly RepeatedField<OGADDKPKNGB.BIFCONLPBKH> OEGHKDGCJMO = new RepeatedField<OGADDKPKNGB.BIFCONLPBKH>();

			public const int AGKACFFOMEG = 4;

			private uint INNCKILGHPN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DCOODKMHHDC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JAHFLAFPBBB.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<OGADDKPKNGB.BIFCONLPBKH> MJIDBHHPOLN => OEGHKDGCJMO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BOFNDDFNGMD
			{
				get
				{
					return INNCKILGHPN;
				}
				set
				{
					INNCKILGHPN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DCOODKMHHDC(DCOODKMHHDC FAGMGGJEEDO)
				: this()
			{
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				OEGHKDGCJMO = FAGMGGJEEDO.OEGHKDGCJMO.Clone();
				INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				num ^= OEGHKDGCJMO.GetHashCode();
				if (BOFNDDFNGMD != 0)
				{
					num ^= BOFNDDFNGMD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DCOODKMHHDC);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DCOODKMHHDC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					OEGHKDGCJMO.Add(FAGMGGJEEDO.OEGHKDGCJMO);
					if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
					{
						BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				OEGHKDGCJMO.WriteTo(ref PIDKCNDGKEF, GDKKBJLECHB);
				if (BOFNDDFNGMD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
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
			public DCOODKMHHDC()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DCOODKMHHDC Clone()
			{
				return new DCOODKMHHDC(this);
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
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
						break;
					case 26u:
						OEGHKDGCJMO.AddEntriesFrom(ref NJLELAOLJLP, GDKKBJLECHB);
						break;
					case 32u:
						BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
				}
				num += OEGHKDGCJMO.CalculateSize(GDKKBJLECHB);
				if (BOFNDDFNGMD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DCOODKMHHDC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				if (!OEGHKDGCJMO.Equals(FAGMGGJEEDO.OEGHKDGCJMO))
				{
					return false;
				}
				if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class HOFJEPPDMMK : IMessage<HOFJEPPDMMK>, IMessage, IEquatable<HOFJEPPDMMK>, IDeepCloneable<HOFJEPPDMMK>, IBufferMessage
		{
			private static readonly MessageParser<HOFJEPPDMMK> MMNJJHHIGGP = new MessageParser<HOFJEPPDMMK>(() => new HOFJEPPDMMK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DGCNODDKNON = 1;

			private LOONMDDEMOG MGCHHMGFAOC;

			public const int FPHOAPANIHC = 2;

			private uint POPDACDONAC;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HOFJEPPDMMK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JAHFLAFPBBB.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LOONMDDEMOG AIOKFMEHHLI
			{
				get
				{
					return MGCHHMGFAOC;
				}
				set
				{
					MGCHHMGFAOC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EIJHCFIFEOE
			{
				get
				{
					return POPDACDONAC;
				}
				set
				{
					POPDACDONAC = value;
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
			public HOFJEPPDMMK()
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
			public HOFJEPPDMMK(HOFJEPPDMMK FAGMGGJEEDO)
				: this()
			{
				MGCHHMGFAOC = ((FAGMGGJEEDO.MGCHHMGFAOC != null) ? FAGMGGJEEDO.MGCHHMGFAOC.Clone() : null);
				POPDACDONAC = FAGMGGJEEDO.POPDACDONAC;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (MGCHHMGFAOC != null)
				{
					num ^= AIOKFMEHHLI.GetHashCode();
				}
				if (EIJHCFIFEOE != 0)
				{
					num ^= EIJHCFIFEOE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HOFJEPPDMMK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.MGCHHMGFAOC != null)
				{
					if (MGCHHMGFAOC == null)
					{
						AIOKFMEHHLI = new LOONMDDEMOG();
					}
					AIOKFMEHHLI.MergeFrom(FAGMGGJEEDO.AIOKFMEHHLI);
				}
				if (FAGMGGJEEDO.EIJHCFIFEOE != 0)
				{
					EIJHCFIFEOE = FAGMGGJEEDO.EIJHCFIFEOE;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (MGCHHMGFAOC != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(AIOKFMEHHLI);
				}
				if (EIJHCFIFEOE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EIJHCFIFEOE);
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
						if (MGCHHMGFAOC == null)
						{
							AIOKFMEHHLI = new LOONMDDEMOG();
						}
						NJLELAOLJLP.ReadMessage(AIOKFMEHHLI);
						break;
					case 16u:
						EIJHCFIFEOE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HOFJEPPDMMK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(AIOKFMEHHLI, FAGMGGJEEDO.AIOKFMEHHLI))
				{
					return false;
				}
				if (EIJHCFIFEOE != FAGMGGJEEDO.EIJHCFIFEOE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HOFJEPPDMMK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HOFJEPPDMMK Clone()
			{
				return new HOFJEPPDMMK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MGCHHMGFAOC != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(AIOKFMEHHLI);
				}
				if (EIJHCFIFEOE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EIJHCFIFEOE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class HOMELNGHNCD : IMessage<HOMELNGHNCD>, IMessage, IEquatable<HOMELNGHNCD>, IDeepCloneable<HOMELNGHNCD>, IBufferMessage
		{
			private static readonly MessageParser<HOMELNGHNCD> MMNJJHHIGGP = new MessageParser<HOMELNGHNCD>(() => new HOMELNGHNCD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AGNPGPHKLIE = 1;

			private static readonly FieldCodec<uint> KOHFONKEJBK = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> IMBJECEMFPI = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HOMELNGHNCD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JAHFLAFPBBB.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> OLDCFFCHHMK => IMBJECEMFPI;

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
						IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, KOHFONKEJBK);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(HOMELNGHNCD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!IMBJECEMFPI.Equals(FAGMGGJEEDO.IMBJECEMFPI))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HOMELNGHNCD Clone()
			{
				return new HOMELNGHNCD(this);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HOMELNGHNCD);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += IMBJECEMFPI.CalculateSize(KOHFONKEJBK);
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
				num ^= IMBJECEMFPI.GetHashCode();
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
				IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, KOHFONKEJBK);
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
			public void MergeFrom(HOMELNGHNCD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HOMELNGHNCD()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HOMELNGHNCD(HOMELNGHNCD FAGMGGJEEDO)
				: this()
			{
				IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class OFPMJJNJFFE : IMessage<OFPMJJNJFFE>, IMessage, IEquatable<OFPMJJNJFFE>, IDeepCloneable<OFPMJJNJFFE>, IBufferMessage
		{
			private static readonly MessageParser<OFPMJJNJFFE> MMNJJHHIGGP = new MessageParser<OFPMJJNJFFE>(() => new OFPMJJNJFFE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPDMKABEHLJ = 1;

			private uint PPEKMLDDNND;

			public const int COOKKKPMHJI = 2;

			private uint CNMAALPKHEF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<OFPMJJNJFFE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JAHFLAFPBBB.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OMPKIALFHKL
			{
				get
				{
					return PPEKMLDDNND;
				}
				set
				{
					PPEKMLDDNND = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint EEFPHMEGNJB
			{
				get
				{
					return CNMAALPKHEF;
				}
				set
				{
					CNMAALPKHEF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OMPKIALFHKL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
				}
				if (EEFPHMEGNJB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EEFPHMEGNJB);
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
						OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EEFPHMEGNJB = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OFPMJJNJFFE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(OFPMJJNJFFE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
				{
					return false;
				}
				if (EEFPHMEGNJB != FAGMGGJEEDO.EEFPHMEGNJB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (OMPKIALFHKL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
				}
				if (EEFPHMEGNJB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EEFPHMEGNJB);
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
				if (OMPKIALFHKL != 0)
				{
					num ^= OMPKIALFHKL.GetHashCode();
				}
				if (EEFPHMEGNJB != 0)
				{
					num ^= EEFPHMEGNJB.GetHashCode();
				}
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
			public void MergeFrom(OFPMJJNJFFE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OMPKIALFHKL != 0)
					{
						OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
					}
					if (FAGMGGJEEDO.EEFPHMEGNJB != 0)
					{
						EEFPHMEGNJB = FAGMGGJEEDO.EEFPHMEGNJB;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OFPMJJNJFFE()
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
			public OFPMJJNJFFE(OFPMJJNJFFE FAGMGGJEEDO)
				: this()
			{
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
				CNMAALPKHEF = FAGMGGJEEDO.CNMAALPKHEF;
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
			public OFPMJJNJFFE Clone()
			{
				return new OFPMJJNJFFE(this);
			}
		}

		public sealed class FNLNHAEKLPB : IMessage<FNLNHAEKLPB>, IMessage, IEquatable<FNLNHAEKLPB>, IDeepCloneable<FNLNHAEKLPB>, IBufferMessage
		{
			private static readonly MessageParser<FNLNHAEKLPB> MMNJJHHIGGP = new MessageParser<FNLNHAEKLPB>(() => new FNLNHAEKLPB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPDMKABEHLJ = 1;

			private uint PPEKMLDDNND;

			public const int COOKKKPMHJI = 2;

			private uint CNMAALPKHEF;

			public const int GDIACEGALLF = 3;

			private static readonly FieldCodec<uint> CCKCLDDCCHG = FieldCodec.ForUInt32(26u);

			private readonly RepeatedField<uint> GLDIBILNKCF = new RepeatedField<uint>();

			public const int BONHJDPNIKA = 4;

			private static readonly FieldCodec<uint> NGCEDCMHJPG = FieldCodec.ForUInt32(34u);

			private readonly RepeatedField<uint> MGABIHMJNCP = new RepeatedField<uint>();

			public const int HFCGNIMOIFC = 5;

			private IICHMKNFKGC CDCGHPMLMNA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FNLNHAEKLPB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JAHFLAFPBBB.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OMPKIALFHKL
			{
				get
				{
					return PPEKMLDDNND;
				}
				set
				{
					PPEKMLDDNND = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EEFPHMEGNJB
			{
				get
				{
					return CNMAALPKHEF;
				}
				set
				{
					CNMAALPKHEF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> LHLENCIEOID => GLDIBILNKCF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> BLJGKJMFDLC => MGABIHMJNCP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IICHMKNFKGC CPBDPOOOANG
			{
				get
				{
					return CDCGHPMLMNA;
				}
				set
				{
					CDCGHPMLMNA = value;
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
				if (OMPKIALFHKL != 0)
				{
					num ^= OMPKIALFHKL.GetHashCode();
				}
				if (EEFPHMEGNJB != 0)
				{
					num ^= EEFPHMEGNJB.GetHashCode();
				}
				num ^= GLDIBILNKCF.GetHashCode();
				num ^= MGABIHMJNCP.GetHashCode();
				if (CDCGHPMLMNA != null)
				{
					num ^= CPBDPOOOANG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
			public FNLNHAEKLPB()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OMPKIALFHKL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
				}
				if (EEFPHMEGNJB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EEFPHMEGNJB);
				}
				GLDIBILNKCF.WriteTo(ref PIDKCNDGKEF, CCKCLDDCCHG);
				MGABIHMJNCP.WriteTo(ref PIDKCNDGKEF, NGCEDCMHJPG);
				if (CDCGHPMLMNA != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(CPBDPOOOANG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FNLNHAEKLPB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
				{
					return false;
				}
				if (EEFPHMEGNJB != FAGMGGJEEDO.EEFPHMEGNJB)
				{
					return false;
				}
				if (!GLDIBILNKCF.Equals(FAGMGGJEEDO.GLDIBILNKCF))
				{
					return false;
				}
				if (!MGABIHMJNCP.Equals(FAGMGGJEEDO.MGABIHMJNCP))
				{
					return false;
				}
				if (!object.Equals(CPBDPOOOANG, FAGMGGJEEDO.CPBDPOOOANG))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (OMPKIALFHKL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
				}
				if (EEFPHMEGNJB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EEFPHMEGNJB);
				}
				num += GLDIBILNKCF.CalculateSize(CCKCLDDCCHG);
				num += MGABIHMJNCP.CalculateSize(NGCEDCMHJPG);
				if (CDCGHPMLMNA != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CPBDPOOOANG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FNLNHAEKLPB(FNLNHAEKLPB FAGMGGJEEDO)
				: this()
			{
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
				CNMAALPKHEF = FAGMGGJEEDO.CNMAALPKHEF;
				GLDIBILNKCF = FAGMGGJEEDO.GLDIBILNKCF.Clone();
				MGABIHMJNCP = FAGMGGJEEDO.MGABIHMJNCP.Clone();
				CDCGHPMLMNA = ((FAGMGGJEEDO.CDCGHPMLMNA != null) ? FAGMGGJEEDO.CDCGHPMLMNA.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FNLNHAEKLPB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.OMPKIALFHKL != 0)
				{
					OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
				}
				if (FAGMGGJEEDO.EEFPHMEGNJB != 0)
				{
					EEFPHMEGNJB = FAGMGGJEEDO.EEFPHMEGNJB;
				}
				GLDIBILNKCF.Add(FAGMGGJEEDO.GLDIBILNKCF);
				MGABIHMJNCP.Add(FAGMGGJEEDO.MGABIHMJNCP);
				if (FAGMGGJEEDO.CDCGHPMLMNA != null)
				{
					if (CDCGHPMLMNA == null)
					{
						CPBDPOOOANG = new IICHMKNFKGC();
					}
					CPBDPOOOANG.MergeFrom(FAGMGGJEEDO.CPBDPOOOANG);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
						OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EEFPHMEGNJB = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
					case 26u:
						GLDIBILNKCF.AddEntriesFrom(ref NJLELAOLJLP, CCKCLDDCCHG);
						break;
					case 32u:
					case 34u:
						MGABIHMJNCP.AddEntriesFrom(ref NJLELAOLJLP, NGCEDCMHJPG);
						break;
					case 42u:
						if (CDCGHPMLMNA == null)
						{
							CPBDPOOOANG = new IICHMKNFKGC();
						}
						NJLELAOLJLP.ReadMessage(CPBDPOOOANG);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FNLNHAEKLPB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FNLNHAEKLPB Clone()
			{
				return new FNLNHAEKLPB(this);
			}
		}

		public sealed class ODBPMPGOKGL : IMessage<ODBPMPGOKGL>, IMessage, IEquatable<ODBPMPGOKGL>, IDeepCloneable<ODBPMPGOKGL>, IBufferMessage
		{
			private static readonly MessageParser<ODBPMPGOKGL> MMNJJHHIGGP = new MessageParser<ODBPMPGOKGL>(() => new ODBPMPGOKGL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGOECJMOCLC = 1;

			private string BIEBIKNGKIC = "";

			public const int FEAPLEEHGGN = 2;

			private ByteString EMEMEMEEJEO = ByteString.Empty;

			public const int KNPLGCJIAMO = 3;

			private uint FNBDIEJNGMI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<ODBPMPGOKGL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JAHFLAFPBBB.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ByteString ICGDDBANGMJ
			{
				get
				{
					return EMEMEMEEJEO;
				}
				set
				{
					EMEMEMEEJEO = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint IDCDOBMGOKG
			{
				get
				{
					return FNBDIEJNGMI;
				}
				set
				{
					FNBDIEJNGMI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ODBPMPGOKGL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				if (ICGDDBANGMJ != FAGMGGJEEDO.ICGDDBANGMJ)
				{
					return false;
				}
				if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				if (ICGDDBANGMJ.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteBytes(ICGDDBANGMJ);
				}
				if (IDCDOBMGOKG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(ODBPMPGOKGL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					if (FAGMGGJEEDO.ICGDDBANGMJ.Length != 0)
					{
						ICGDDBANGMJ = FAGMGGJEEDO.ICGDDBANGMJ;
					}
					if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
					{
						IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ODBPMPGOKGL Clone()
			{
				return new ODBPMPGOKGL(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				if (ICGDDBANGMJ.Length != 0)
				{
					num ^= ICGDDBANGMJ.GetHashCode();
				}
				if (IDCDOBMGOKG != 0)
				{
					num ^= IDCDOBMGOKG.GetHashCode();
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
					case 10u:
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
						break;
					case 18u:
						ICGDDBANGMJ = NJLELAOLJLP.ReadBytes();
						break;
					case 24u:
						IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ODBPMPGOKGL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ODBPMPGOKGL()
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
				}
				if (ICGDDBANGMJ.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeBytesSize(ICGDDBANGMJ);
				}
				if (IDCDOBMGOKG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ODBPMPGOKGL(ODBPMPGOKGL FAGMGGJEEDO)
				: this()
			{
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				EMEMEMEEJEO = FAGMGGJEEDO.EMEMEMEEJEO;
				FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class KHNJOANKOKK : IMessage<KHNJOANKOKK>, IMessage, IEquatable<KHNJOANKOKK>, IDeepCloneable<KHNJOANKOKK>, IBufferMessage
		{
			private static readonly MessageParser<KHNJOANKOKK> MMNJJHHIGGP = new MessageParser<KHNJOANKOKK>(() => new KHNJOANKOKK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGOECJMOCLC = 1;

			private string BIEBIKNGKIC = "";

			public const int KNPLGCJIAMO = 2;

			private uint FNBDIEJNGMI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KHNJOANKOKK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JAHFLAFPBBB.AJBGJDMNCDO.NestedTypes.get_Item(9);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint IDCDOBMGOKG
			{
				get
				{
					return FNBDIEJNGMI;
				}
				set
				{
					FNBDIEJNGMI = value;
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
			public KHNJOANKOKK()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				if (IDCDOBMGOKG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KHNJOANKOKK(KHNJOANKOKK FAGMGGJEEDO)
				: this()
			{
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KHNJOANKOKK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
				}
				if (IDCDOBMGOKG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KHNJOANKOKK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
					{
						IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KHNJOANKOKK);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KHNJOANKOKK Clone()
			{
				return new KHNJOANKOKK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				if (IDCDOBMGOKG != 0)
				{
					num ^= IDCDOBMGOKG.GetHashCode();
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
					case 10u:
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
						break;
					case 16u:
						IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<JAHFLAFPBBB> MMNJJHHIGGP = new MessageParser<JAHFLAFPBBB>(() => new JAHFLAFPBBB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private long NAJBBPEDLOM;

	public const int DBDPBLCIFFM = 2;

	private bool DKCNHBKEMEC;

	public const int MONDHPCNJKI = 4;

	private CAEGLBFAMDG CEKLNLFLDNM;

	public const int POBINJGNKPC = 5;

	private string EFLEIHGJPCA = "";

	public const int LOIKNKPJAOG = 6;

	private uint ABHPEBNHPBM;

	public const int GIGLBJFFIFL = 7;

	private JKAOKOBIJJN PDBDKIBFINM;

	public const int FIALDIGDJJO = 8;

	private long FDCFHNFBHNE;

	public const int NOBJGGHELFA = 9;

	private PIMOMFDLNMO JGNGIEGBOBL;

	public const int CKBADOABJIL = 10;

	private CDGBIGLCLLK.GEHHDKAIBLK KNHPGAKDLDB;

	public const int DFICGJIBNHH = 11;

	private CDGBIGLCLLK.CJPFJLONGJN PMNHNGBNCDB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JAHFLAFPBBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BJHIGAPDGBP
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
	public bool CLMHKIKNFKA
	{
		get
		{
			return DKCNHBKEMEC;
		}
		set
		{
			DKCNHBKEMEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAEGLBFAMDG ELNACDAMPEL
	{
		get
		{
			return CEKLNLFLDNM;
		}
		set
		{
			CEKLNLFLDNM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FDGEILFLDCM
	{
		get
		{
			return EFLEIHGJPCA;
		}
		set
		{
			EFLEIHGJPCA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DLAFENEMMBH
	{
		get
		{
			return ABHPEBNHPBM;
		}
		set
		{
			ABHPEBNHPBM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JKAOKOBIJJN KBLEFAKPPFE
	{
		get
		{
			return PDBDKIBFINM;
		}
		set
		{
			PDBDKIBFINM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long LCBBKGPGDGG
	{
		get
		{
			return FDCFHNFBHNE;
		}
		set
		{
			FDCFHNFBHNE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIMOMFDLNMO OIILDDECAEB
	{
		get
		{
			return JGNGIEGBOBL;
		}
		set
		{
			JGNGIEGBOBL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDGBIGLCLLK.GEHHDKAIBLK EOLEGOCMLOJ
	{
		get
		{
			return KNHPGAKDLDB;
		}
		set
		{
			KNHPGAKDLDB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDGBIGLCLLK.CJPFJLONGJN KEGONINPKLL
	{
		get
		{
			return PMNHNGBNCDB;
		}
		set
		{
			PMNHNGBNCDB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JAHFLAFPBBB(JAHFLAFPBBB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DKCNHBKEMEC = FAGMGGJEEDO.DKCNHBKEMEC;
		CEKLNLFLDNM = ((FAGMGGJEEDO.CEKLNLFLDNM != null) ? FAGMGGJEEDO.CEKLNLFLDNM.Clone() : null);
		EFLEIHGJPCA = FAGMGGJEEDO.EFLEIHGJPCA;
		ABHPEBNHPBM = FAGMGGJEEDO.ABHPEBNHPBM;
		PDBDKIBFINM = ((FAGMGGJEEDO.PDBDKIBFINM != null) ? FAGMGGJEEDO.PDBDKIBFINM.Clone() : null);
		FDCFHNFBHNE = FAGMGGJEEDO.FDCFHNFBHNE;
		JGNGIEGBOBL = ((FAGMGGJEEDO.JGNGIEGBOBL != null) ? FAGMGGJEEDO.JGNGIEGBOBL.Clone() : null);
		KNHPGAKDLDB = ((FAGMGGJEEDO.KNHPGAKDLDB != null) ? FAGMGGJEEDO.KNHPGAKDLDB.Clone() : null);
		PMNHNGBNCDB = ((FAGMGGJEEDO.PMNHNGBNCDB != null) ? FAGMGGJEEDO.PMNHNGBNCDB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JAHFLAFPBBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CLMHKIKNFKA)
		{
			CLMHKIKNFKA = FAGMGGJEEDO.CLMHKIKNFKA;
		}
		if (FAGMGGJEEDO.CEKLNLFLDNM != null)
		{
			if (CEKLNLFLDNM == null)
			{
				ELNACDAMPEL = new CAEGLBFAMDG();
			}
			ELNACDAMPEL.MergeFrom(FAGMGGJEEDO.ELNACDAMPEL);
		}
		if (FAGMGGJEEDO.FDGEILFLDCM.Length != 0)
		{
			FDGEILFLDCM = FAGMGGJEEDO.FDGEILFLDCM;
		}
		if (FAGMGGJEEDO.DLAFENEMMBH != 0)
		{
			DLAFENEMMBH = FAGMGGJEEDO.DLAFENEMMBH;
		}
		if (FAGMGGJEEDO.PDBDKIBFINM != null)
		{
			if (PDBDKIBFINM == null)
			{
				KBLEFAKPPFE = new JKAOKOBIJJN();
			}
			KBLEFAKPPFE.MergeFrom(FAGMGGJEEDO.KBLEFAKPPFE);
		}
		if (FAGMGGJEEDO.LCBBKGPGDGG != 0L)
		{
			LCBBKGPGDGG = FAGMGGJEEDO.LCBBKGPGDGG;
		}
		if (FAGMGGJEEDO.JGNGIEGBOBL != null)
		{
			if (JGNGIEGBOBL == null)
			{
				OIILDDECAEB = new PIMOMFDLNMO();
			}
			OIILDDECAEB.MergeFrom(FAGMGGJEEDO.OIILDDECAEB);
		}
		if (FAGMGGJEEDO.KNHPGAKDLDB != null)
		{
			if (KNHPGAKDLDB == null)
			{
				EOLEGOCMLOJ = new CDGBIGLCLLK.GEHHDKAIBLK();
			}
			EOLEGOCMLOJ.MergeFrom(FAGMGGJEEDO.EOLEGOCMLOJ);
		}
		if (FAGMGGJEEDO.PMNHNGBNCDB != null)
		{
			if (PMNHNGBNCDB == null)
			{
				KEGONINPKLL = new CDGBIGLCLLK.CJPFJLONGJN();
			}
			KEGONINPKLL.MergeFrom(FAGMGGJEEDO.KEGONINPKLL);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JAHFLAFPBBB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JAHFLAFPBBB FAGMGGJEEDO)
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
		if (CLMHKIKNFKA != FAGMGGJEEDO.CLMHKIKNFKA)
		{
			return false;
		}
		if (!object.Equals(ELNACDAMPEL, FAGMGGJEEDO.ELNACDAMPEL))
		{
			return false;
		}
		if (FDGEILFLDCM != FAGMGGJEEDO.FDGEILFLDCM)
		{
			return false;
		}
		if (DLAFENEMMBH != FAGMGGJEEDO.DLAFENEMMBH)
		{
			return false;
		}
		if (!object.Equals(KBLEFAKPPFE, FAGMGGJEEDO.KBLEFAKPPFE))
		{
			return false;
		}
		if (LCBBKGPGDGG != FAGMGGJEEDO.LCBBKGPGDGG)
		{
			return false;
		}
		if (!object.Equals(OIILDDECAEB, FAGMGGJEEDO.OIILDDECAEB))
		{
			return false;
		}
		if (!object.Equals(EOLEGOCMLOJ, FAGMGGJEEDO.EOLEGOCMLOJ))
		{
			return false;
		}
		if (!object.Equals(KEGONINPKLL, FAGMGGJEEDO.KEGONINPKLL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JAHFLAFPBBB Clone()
	{
		return new JAHFLAFPBBB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				CLMHKIKNFKA = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				if (CEKLNLFLDNM == null)
				{
					ELNACDAMPEL = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(ELNACDAMPEL);
				break;
			case 42u:
				FDGEILFLDCM = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				DLAFENEMMBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (PDBDKIBFINM == null)
				{
					KBLEFAKPPFE = new JKAOKOBIJJN();
				}
				NJLELAOLJLP.ReadMessage(KBLEFAKPPFE);
				break;
			case 64u:
				LCBBKGPGDGG = NJLELAOLJLP.ReadInt64();
				break;
			case 74u:
				if (JGNGIEGBOBL == null)
				{
					OIILDDECAEB = new PIMOMFDLNMO();
				}
				NJLELAOLJLP.ReadMessage(OIILDDECAEB);
				break;
			case 82u:
				if (KNHPGAKDLDB == null)
				{
					EOLEGOCMLOJ = new CDGBIGLCLLK.GEHHDKAIBLK();
				}
				NJLELAOLJLP.ReadMessage(EOLEGOCMLOJ);
				break;
			case 90u:
				if (PMNHNGBNCDB == null)
				{
					KEGONINPKLL = new CDGBIGLCLLK.CJPFJLONGJN();
				}
				NJLELAOLJLP.ReadMessage(KEGONINPKLL);
				break;
			}
		}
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
		if (CLMHKIKNFKA)
		{
			num ^= CLMHKIKNFKA.GetHashCode();
		}
		if (CEKLNLFLDNM != null)
		{
			num ^= ELNACDAMPEL.GetHashCode();
		}
		if (FDGEILFLDCM.Length != 0)
		{
			num ^= FDGEILFLDCM.GetHashCode();
		}
		if (DLAFENEMMBH != 0)
		{
			num ^= DLAFENEMMBH.GetHashCode();
		}
		if (PDBDKIBFINM != null)
		{
			num ^= KBLEFAKPPFE.GetHashCode();
		}
		if (LCBBKGPGDGG != 0L)
		{
			num ^= LCBBKGPGDGG.GetHashCode();
		}
		if (JGNGIEGBOBL != null)
		{
			num ^= OIILDDECAEB.GetHashCode();
		}
		if (KNHPGAKDLDB != null)
		{
			num ^= EOLEGOCMLOJ.GetHashCode();
		}
		if (PMNHNGBNCDB != null)
		{
			num ^= KEGONINPKLL.GetHashCode();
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(BJHIGAPDGBP);
		}
		if (CLMHKIKNFKA)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(CLMHKIKNFKA);
		}
		if (CEKLNLFLDNM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(ELNACDAMPEL);
		}
		if (FDGEILFLDCM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FDGEILFLDCM);
		}
		if (DLAFENEMMBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DLAFENEMMBH);
		}
		if (PDBDKIBFINM != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(KBLEFAKPPFE);
		}
		if (LCBBKGPGDGG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(LCBBKGPGDGG);
		}
		if (JGNGIEGBOBL != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(OIILDDECAEB);
		}
		if (KNHPGAKDLDB != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(EOLEGOCMLOJ);
		}
		if (PMNHNGBNCDB != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(KEGONINPKLL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BJHIGAPDGBP);
		}
		if (CLMHKIKNFKA)
		{
			num += 2;
		}
		if (CEKLNLFLDNM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELNACDAMPEL);
		}
		if (FDGEILFLDCM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDGEILFLDCM);
		}
		if (DLAFENEMMBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLAFENEMMBH);
		}
		if (PDBDKIBFINM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KBLEFAKPPFE);
		}
		if (LCBBKGPGDGG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LCBBKGPGDGG);
		}
		if (JGNGIEGBOBL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OIILDDECAEB);
		}
		if (KNHPGAKDLDB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EOLEGOCMLOJ);
		}
		if (PMNHNGBNCDB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KEGONINPKLL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JAHFLAFPBBB);
	}
}
