using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DFGKALDILPN : IMessage<DFGKALDILPN>, IMessage, IEquatable<DFGKALDILPN>, IDeepCloneable<DFGKALDILPN>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class ENMMAKONDND
	{
		public enum OHFLKMMPCGB
		{
			[OriginalName("None")]
			None,
			[OriginalName("Win")]
			Win,
			[OriginalName("Lose")]
			Lose,
			[OriginalName("Restart")]
			Restart,
			[OriginalName("Quit")]
			Quit
		}

		public enum NNNFIDFIHMN
		{
			[OriginalName("Prepared")]
			Prepared,
			[OriginalName("Running")]
			Running,
			[OriginalName("Exit")]
			Exit
		}

		public sealed class MBHALBNHENM : IMessage<MBHALBNHENM>, IMessage, IEquatable<MBHALBNHENM>, IDeepCloneable<MBHALBNHENM>, IBufferMessage
		{
			public enum BIKBODKBNBJ
			{
				None = 0,
				All = 2,
				Round = 3,
				MapInfo = 4,
				Queue = 7,
				Settle = 8,
				MonsterList = 9
			}

			private static readonly MessageParser<MBHALBNHENM> MMNJJHHIGGP = new MessageParser<MBHALBNHENM>(() => new MBHALBNHENM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EECALDCNPOO = 1;

			private ulong ACFJLLKHCEF;

			public const int LANOGKAMNIM = 2;

			public const int PONOKGEPKOG = 3;

			public const int NNLKKPGCPPO = 4;

			public const int HHCEJBMCGII = 7;

			public const int OAAFKDNHGLJ = 8;

			public const int DAENBIIELKJ = 9;

			private object ADCPJPLDBEE;

			private BIKBODKBNBJ FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MBHALBNHENM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DFGKALDILPN.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ulong DJJPLEGGDNA
			{
				get
				{
					return ACFJLLKHCEF;
				}
				set
				{
					ACFJLLKHCEF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DFGKALDILPN LIHJJMOOKNP
			{
				get
				{
					if (FMJKOJJGBMA != BIKBODKBNBJ.All)
					{
						return null;
					}
					return (DFGKALDILPN)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BIKBODKBNBJ.All : BIKBODKBNBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KKKCENBMFKI
			{
				get
				{
					if (FMJKOJJGBMA != BIKBODKBNBJ.Round)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = BIKBODKBNBJ.Round;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PBBBMHBJDKK HKDFPCHFHEB
			{
				get
				{
					if (FMJKOJJGBMA != BIKBODKBNBJ.MapInfo)
					{
						return null;
					}
					return (PBBBMHBJDKK)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BIKBODKBNBJ.MapInfo : BIKBODKBNBJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CMECKBIJHOG FCHJBJPJHMK
			{
				get
				{
					if (FMJKOJJGBMA != BIKBODKBNBJ.Queue)
					{
						return null;
					}
					return (CMECKBIJHOG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BIKBODKBNBJ.Queue : BIKBODKBNBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OHFLKMMPCGB GHBMOGLGNPK
			{
				get
				{
					if (FMJKOJJGBMA != BIKBODKBNBJ.Settle)
					{
						return OHFLKMMPCGB.None;
					}
					return (OHFLKMMPCGB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = BIKBODKBNBJ.Settle;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EHICLMGCKJB LLHCIOANCLP
			{
				get
				{
					if (FMJKOJJGBMA != BIKBODKBNBJ.MonsterList)
					{
						return null;
					}
					return (EHICLMGCKJB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BIKBODKBNBJ.MonsterList : BIKBODKBNBJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BIKBODKBNBJ OCBKOKIHDOB => FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(MBHALBNHENM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DJJPLEGGDNA != FAGMGGJEEDO.DJJPLEGGDNA)
				{
					return false;
				}
				if (!object.Equals(LIHJJMOOKNP, FAGMGGJEEDO.LIHJJMOOKNP))
				{
					return false;
				}
				if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
				{
					return false;
				}
				if (!object.Equals(HKDFPCHFHEB, FAGMGGJEEDO.HKDFPCHFHEB))
				{
					return false;
				}
				if (!object.Equals(FCHJBJPJHMK, FAGMGGJEEDO.FCHJBJPJHMK))
				{
					return false;
				}
				if (GHBMOGLGNPK != FAGMGGJEEDO.GHBMOGLGNPK)
				{
					return false;
				}
				if (!object.Equals(LLHCIOANCLP, FAGMGGJEEDO.LLHCIOANCLP))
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
						DJJPLEGGDNA = NJLELAOLJLP.ReadUInt64();
						break;
					case 18u:
					{
						DFGKALDILPN dFGKALDILPN = new DFGKALDILPN();
						if (FMJKOJJGBMA == BIKBODKBNBJ.All)
						{
							dFGKALDILPN.MergeFrom(LIHJJMOOKNP);
						}
						NJLELAOLJLP.ReadMessage(dFGKALDILPN);
						LIHJJMOOKNP = dFGKALDILPN;
						break;
					}
					case 24u:
						KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
						break;
					case 34u:
					{
						PBBBMHBJDKK pBBBMHBJDKK = new PBBBMHBJDKK();
						if (FMJKOJJGBMA == BIKBODKBNBJ.MapInfo)
						{
							pBBBMHBJDKK.MergeFrom(HKDFPCHFHEB);
						}
						NJLELAOLJLP.ReadMessage(pBBBMHBJDKK);
						HKDFPCHFHEB = pBBBMHBJDKK;
						break;
					}
					case 58u:
					{
						CMECKBIJHOG cMECKBIJHOG = new CMECKBIJHOG();
						if (FMJKOJJGBMA == BIKBODKBNBJ.Queue)
						{
							cMECKBIJHOG.MergeFrom(FCHJBJPJHMK);
						}
						NJLELAOLJLP.ReadMessage(cMECKBIJHOG);
						FCHJBJPJHMK = cMECKBIJHOG;
						break;
					}
					case 64u:
						ADCPJPLDBEE = NJLELAOLJLP.ReadEnum();
						FMJKOJJGBMA = BIKBODKBNBJ.Settle;
						break;
					case 74u:
					{
						EHICLMGCKJB eHICLMGCKJB = new EHICLMGCKJB();
						if (FMJKOJJGBMA == BIKBODKBNBJ.MonsterList)
						{
							eHICLMGCKJB.MergeFrom(LLHCIOANCLP);
						}
						NJLELAOLJLP.ReadMessage(eHICLMGCKJB);
						LLHCIOANCLP = eHICLMGCKJB;
						break;
					}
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
			public MBHALBNHENM()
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
				if (DJJPLEGGDNA != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(DJJPLEGGDNA);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.All)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LIHJJMOOKNP);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.Round)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.MapInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HKDFPCHFHEB);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.Queue)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FCHJBJPJHMK);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.Settle)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GHBMOGLGNPK);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.MonsterList)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LLHCIOANCLP);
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
			public void MergeFrom(MBHALBNHENM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.DJJPLEGGDNA != 0L)
				{
					DJJPLEGGDNA = FAGMGGJEEDO.DJJPLEGGDNA;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case BIKBODKBNBJ.All:
					if (LIHJJMOOKNP == null)
					{
						LIHJJMOOKNP = new DFGKALDILPN();
					}
					LIHJJMOOKNP.MergeFrom(FAGMGGJEEDO.LIHJJMOOKNP);
					break;
				case BIKBODKBNBJ.Round:
					KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
					break;
				case BIKBODKBNBJ.MapInfo:
					if (HKDFPCHFHEB == null)
					{
						HKDFPCHFHEB = new PBBBMHBJDKK();
					}
					HKDFPCHFHEB.MergeFrom(FAGMGGJEEDO.HKDFPCHFHEB);
					break;
				case BIKBODKBNBJ.Queue:
					if (FCHJBJPJHMK == null)
					{
						FCHJBJPJHMK = new CMECKBIJHOG();
					}
					FCHJBJPJHMK.MergeFrom(FAGMGGJEEDO.FCHJBJPJHMK);
					break;
				case BIKBODKBNBJ.Settle:
					GHBMOGLGNPK = FAGMGGJEEDO.GHBMOGLGNPK;
					break;
				case BIKBODKBNBJ.MonsterList:
					if (LLHCIOANCLP == null)
					{
						LLHCIOANCLP = new EHICLMGCKJB();
					}
					LLHCIOANCLP.MergeFrom(FAGMGGJEEDO.LLHCIOANCLP);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MBHALBNHENM Clone()
			{
				return new MBHALBNHENM(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = BIKBODKBNBJ.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MBHALBNHENM(MBHALBNHENM FAGMGGJEEDO)
				: this()
			{
				ACFJLLKHCEF = FAGMGGJEEDO.ACFJLLKHCEF;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case BIKBODKBNBJ.All:
					LIHJJMOOKNP = FAGMGGJEEDO.LIHJJMOOKNP.Clone();
					break;
				case BIKBODKBNBJ.Round:
					KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
					break;
				case BIKBODKBNBJ.MapInfo:
					HKDFPCHFHEB = FAGMGGJEEDO.HKDFPCHFHEB.Clone();
					break;
				case BIKBODKBNBJ.Queue:
					FCHJBJPJHMK = FAGMGGJEEDO.FCHJBJPJHMK.Clone();
					break;
				case BIKBODKBNBJ.Settle:
					GHBMOGLGNPK = FAGMGGJEEDO.GHBMOGLGNPK;
					break;
				case BIKBODKBNBJ.MonsterList:
					LLHCIOANCLP = FAGMGGJEEDO.LLHCIOANCLP.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (DJJPLEGGDNA != 0L)
				{
					num ^= DJJPLEGGDNA.GetHashCode();
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.All)
				{
					num ^= LIHJJMOOKNP.GetHashCode();
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.Round)
				{
					num ^= KKKCENBMFKI.GetHashCode();
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.MapInfo)
				{
					num ^= HKDFPCHFHEB.GetHashCode();
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.Queue)
				{
					num ^= FCHJBJPJHMK.GetHashCode();
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.Settle)
				{
					num ^= GHBMOGLGNPK.GetHashCode();
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.MonsterList)
				{
					num ^= LLHCIOANCLP.GetHashCode();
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DJJPLEGGDNA != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(DJJPLEGGDNA);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.All)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(LIHJJMOOKNP);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.Round)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.MapInfo)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(HKDFPCHFHEB);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.Queue)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(FCHJBJPJHMK);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.Settle)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteEnum((int)GHBMOGLGNPK);
				}
				if (FMJKOJJGBMA == BIKBODKBNBJ.MonsterList)
				{
					PIDKCNDGKEF.WriteRawTag(74);
					PIDKCNDGKEF.WriteMessage(LLHCIOANCLP);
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
				return Equals(FAGMGGJEEDO as MBHALBNHENM);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}
	}

	private static readonly MessageParser<DFGKALDILPN> MMNJJHHIGGP = new MessageParser<DFGKALDILPN>(() => new DFGKALDILPN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int GHIFMDKICNB = 4;

	private uint NEBEOEIEGAI;

	public const int PNOFBLHLOIM = 5;

	private ENMMAKONDND.NNNFIDFIHMN ENGLNJNNAOJ;

	public const int HHCEJBMCGII = 6;

	private static readonly FieldCodec<ulong> LNPJBIHDLMB = FieldCodec.ForUInt64(50u);

	private readonly RepeatedField<ulong> CNENAJGKAFI = new RepeatedField<ulong>();

	public const int NNLKKPGCPPO = 7;

	private PBBBMHBJDKK BGEFLONFCHP;

	public const int PONOKGEPKOG = 8;

	private uint ANKENFMPIKA;

	public const int DAGDDECEMOE = 9;

	private uint FAEGFFOBJDG;

	public const int NOFOOCMELHL = 10;

	private AMJELKLFJNE GBGPLEHNEID;

	public const int DAENBIIELKJ = 11;

	private static readonly FieldCodec<HJLOMHGHACH> DLGPKJOGMKK = FieldCodec.ForMessage(90u, HJLOMHGHACH.IDHIIDONIOL);

	private readonly RepeatedField<HJLOMHGHACH> FDEKJCJOMEN = new RepeatedField<HJLOMHGHACH>();

	public const int NHLLOCAPIIP = 12;

	private ENMMAKONDND.OHFLKMMPCGB LNMEPEFLKMN;

	public const int AGEOBGDKLPA = 13;

	private static readonly FieldCodec<CKNBAEMJBAB> KKELLODPENC = FieldCodec.ForMessage(106u, CKNBAEMJBAB.IDHIIDONIOL);

	private readonly RepeatedField<CKNBAEMJBAB> POONGLEDIDD = new RepeatedField<CKNBAEMJBAB>();

	public const int MCGLGCAMPNC = 14;

	private static readonly MapField<uint, uint>.Codec APGJFBIPNEE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 114u);

	private readonly MapField<uint, uint> CLCNMHGEEKE = new MapField<uint, uint>();

	public const int JEHGIDNNBBJ = 15;

	private uint ALHHPHACBFB;

	public const int KJFICHANCMH = 16;

	private uint DODGOPBEKPL;

	public const int AOBOFMKEHFH = 17;

	private bool PBOPOAHJHPA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DFGKALDILPN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENMMAKONDND.NNNFIDFIHMN OFCHBADIANN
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
	public RepeatedField<ulong> FCHJBJPJHMK => CNENAJGKAFI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBBBMHBJDKK HKDFPCHFHEB
	{
		get
		{
			return BGEFLONFCHP;
		}
		set
		{
			BGEFLONFCHP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OIFAHLMAILA
	{
		get
		{
			return FAEGFFOBJDG;
		}
		set
		{
			FAEGFFOBJDG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AMJELKLFJNE NEPGIDBICHN
	{
		get
		{
			return GBGPLEHNEID;
		}
		set
		{
			GBGPLEHNEID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HJLOMHGHACH> LLHCIOANCLP => FDEKJCJOMEN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENMMAKONDND.OHFLKMMPCGB EEFFPDOIKIN
	{
		get
		{
			return LNMEPEFLKMN;
		}
		set
		{
			LNMEPEFLKMN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CKNBAEMJBAB> PEBPKMBEJLF => POONGLEDIDD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> IFGMEKPCMJC => CLCNMHGEEKE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CDABLBKOJBC
	{
		get
		{
			return ALHHPHACBFB;
		}
		set
		{
			ALHHPHACBFB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FFLDLHLGKPA
	{
		get
		{
			return DODGOPBEKPL;
		}
		set
		{
			DODGOPBEKPL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JAEGHCFPBLB
	{
		get
		{
			return PBOPOAHJHPA;
		}
		set
		{
			PBOPOAHJHPA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFGKALDILPN(DFGKALDILPN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		CNENAJGKAFI = FAGMGGJEEDO.CNENAJGKAFI.Clone();
		BGEFLONFCHP = ((FAGMGGJEEDO.BGEFLONFCHP != null) ? FAGMGGJEEDO.BGEFLONFCHP.Clone() : null);
		ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
		FAEGFFOBJDG = FAGMGGJEEDO.FAEGFFOBJDG;
		GBGPLEHNEID = ((FAGMGGJEEDO.GBGPLEHNEID != null) ? FAGMGGJEEDO.GBGPLEHNEID.Clone() : null);
		FDEKJCJOMEN = FAGMGGJEEDO.FDEKJCJOMEN.Clone();
		LNMEPEFLKMN = FAGMGGJEEDO.LNMEPEFLKMN;
		POONGLEDIDD = FAGMGGJEEDO.POONGLEDIDD.Clone();
		CLCNMHGEEKE = FAGMGGJEEDO.CLCNMHGEEKE.Clone();
		ALHHPHACBFB = FAGMGGJEEDO.ALHHPHACBFB;
		DODGOPBEKPL = FAGMGGJEEDO.DODGOPBEKPL;
		PBOPOAHJHPA = FAGMGGJEEDO.PBOPOAHJHPA;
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
	public DFGKALDILPN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DFGKALDILPN FAGMGGJEEDO)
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
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (!CNENAJGKAFI.Equals(FAGMGGJEEDO.CNENAJGKAFI))
		{
			return false;
		}
		if (!object.Equals(HKDFPCHFHEB, FAGMGGJEEDO.HKDFPCHFHEB))
		{
			return false;
		}
		if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
		{
			return false;
		}
		if (OIFAHLMAILA != FAGMGGJEEDO.OIFAHLMAILA)
		{
			return false;
		}
		if (!object.Equals(NEPGIDBICHN, FAGMGGJEEDO.NEPGIDBICHN))
		{
			return false;
		}
		if (!FDEKJCJOMEN.Equals(FAGMGGJEEDO.FDEKJCJOMEN))
		{
			return false;
		}
		if (EEFFPDOIKIN != FAGMGGJEEDO.EEFFPDOIKIN)
		{
			return false;
		}
		if (!POONGLEDIDD.Equals(FAGMGGJEEDO.POONGLEDIDD))
		{
			return false;
		}
		if (!IFGMEKPCMJC.Equals(FAGMGGJEEDO.IFGMEKPCMJC))
		{
			return false;
		}
		if (CDABLBKOJBC != FAGMGGJEEDO.CDABLBKOJBC)
		{
			return false;
		}
		if (FFLDLHLGKPA != FAGMGGJEEDO.FFLDLHLGKPA)
		{
			return false;
		}
		if (JAEGHCFPBLB != FAGMGGJEEDO.JAEGHCFPBLB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (OFCHBADIANN != ENMMAKONDND.NNNFIDFIHMN.Prepared)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		num ^= CNENAJGKAFI.GetHashCode();
		if (BGEFLONFCHP != null)
		{
			num ^= HKDFPCHFHEB.GetHashCode();
		}
		if (KKKCENBMFKI != 0)
		{
			num ^= KKKCENBMFKI.GetHashCode();
		}
		if (OIFAHLMAILA != 0)
		{
			num ^= OIFAHLMAILA.GetHashCode();
		}
		if (GBGPLEHNEID != null)
		{
			num ^= NEPGIDBICHN.GetHashCode();
		}
		num ^= FDEKJCJOMEN.GetHashCode();
		if (EEFFPDOIKIN != ENMMAKONDND.OHFLKMMPCGB.None)
		{
			num ^= EEFFPDOIKIN.GetHashCode();
		}
		num ^= POONGLEDIDD.GetHashCode();
		num ^= IFGMEKPCMJC.GetHashCode();
		if (CDABLBKOJBC != 0)
		{
			num ^= CDABLBKOJBC.GetHashCode();
		}
		if (FFLDLHLGKPA != 0)
		{
			num ^= FFLDLHLGKPA.GetHashCode();
		}
		if (JAEGHCFPBLB)
		{
			num ^= JAEGHCFPBLB.GetHashCode();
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
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (OFCHBADIANN != ENMMAKONDND.NNNFIDFIHMN.Prepared)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		CNENAJGKAFI.WriteTo(ref PIDKCNDGKEF, LNPJBIHDLMB);
		if (BGEFLONFCHP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(HKDFPCHFHEB);
		}
		if (KKKCENBMFKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
		}
		if (OIFAHLMAILA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OIFAHLMAILA);
		}
		if (GBGPLEHNEID != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(NEPGIDBICHN);
		}
		FDEKJCJOMEN.WriteTo(ref PIDKCNDGKEF, DLGPKJOGMKK);
		if (EEFFPDOIKIN != ENMMAKONDND.OHFLKMMPCGB.None)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteEnum((int)EEFFPDOIKIN);
		}
		POONGLEDIDD.WriteTo(ref PIDKCNDGKEF, KKELLODPENC);
		CLCNMHGEEKE.WriteTo(ref PIDKCNDGKEF, APGJFBIPNEE);
		if (CDABLBKOJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(CDABLBKOJBC);
		}
		if (FFLDLHLGKPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(FFLDLHLGKPA);
		}
		if (JAEGHCFPBLB)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteBool(JAEGHCFPBLB);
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
		return Equals(FAGMGGJEEDO as DFGKALDILPN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (OFCHBADIANN != ENMMAKONDND.NNNFIDFIHMN.Prepared)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		num += CNENAJGKAFI.CalculateSize(LNPJBIHDLMB);
		if (BGEFLONFCHP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HKDFPCHFHEB);
		}
		if (KKKCENBMFKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
		}
		if (OIFAHLMAILA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIFAHLMAILA);
		}
		if (GBGPLEHNEID != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NEPGIDBICHN);
		}
		num += FDEKJCJOMEN.CalculateSize(DLGPKJOGMKK);
		if (EEFFPDOIKIN != ENMMAKONDND.OHFLKMMPCGB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EEFFPDOIKIN);
		}
		num += POONGLEDIDD.CalculateSize(KKELLODPENC);
		num += CLCNMHGEEKE.CalculateSize(APGJFBIPNEE);
		if (CDABLBKOJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDABLBKOJBC);
		}
		if (FFLDLHLGKPA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FFLDLHLGKPA);
		}
		if (JAEGHCFPBLB)
		{
			num += 3;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFGKALDILPN Clone()
	{
		return new DFGKALDILPN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DFGKALDILPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		if (FAGMGGJEEDO.OFCHBADIANN != ENMMAKONDND.NNNFIDFIHMN.Prepared)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		CNENAJGKAFI.Add(FAGMGGJEEDO.CNENAJGKAFI);
		if (FAGMGGJEEDO.BGEFLONFCHP != null)
		{
			if (BGEFLONFCHP == null)
			{
				HKDFPCHFHEB = new PBBBMHBJDKK();
			}
			HKDFPCHFHEB.MergeFrom(FAGMGGJEEDO.HKDFPCHFHEB);
		}
		if (FAGMGGJEEDO.KKKCENBMFKI != 0)
		{
			KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
		}
		if (FAGMGGJEEDO.OIFAHLMAILA != 0)
		{
			OIFAHLMAILA = FAGMGGJEEDO.OIFAHLMAILA;
		}
		if (FAGMGGJEEDO.GBGPLEHNEID != null)
		{
			if (GBGPLEHNEID == null)
			{
				NEPGIDBICHN = new AMJELKLFJNE();
			}
			NEPGIDBICHN.MergeFrom(FAGMGGJEEDO.NEPGIDBICHN);
		}
		FDEKJCJOMEN.Add(FAGMGGJEEDO.FDEKJCJOMEN);
		if (FAGMGGJEEDO.EEFFPDOIKIN != ENMMAKONDND.OHFLKMMPCGB.None)
		{
			EEFFPDOIKIN = FAGMGGJEEDO.EEFFPDOIKIN;
		}
		POONGLEDIDD.Add(FAGMGGJEEDO.POONGLEDIDD);
		CLCNMHGEEKE.Add(FAGMGGJEEDO.CLCNMHGEEKE);
		if (FAGMGGJEEDO.CDABLBKOJBC != 0)
		{
			CDABLBKOJBC = FAGMGGJEEDO.CDABLBKOJBC;
		}
		if (FAGMGGJEEDO.FFLDLHLGKPA != 0)
		{
			FFLDLHLGKPA = FAGMGGJEEDO.FFLDLHLGKPA;
		}
		if (FAGMGGJEEDO.JAEGHCFPBLB)
		{
			JAEGHCFPBLB = FAGMGGJEEDO.JAEGHCFPBLB;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OFCHBADIANN = (ENMMAKONDND.NNNFIDFIHMN)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
			case 50u:
				CNENAJGKAFI.AddEntriesFrom(ref NJLELAOLJLP, LNPJBIHDLMB);
				break;
			case 58u:
				if (BGEFLONFCHP == null)
				{
					HKDFPCHFHEB = new PBBBMHBJDKK();
				}
				NJLELAOLJLP.ReadMessage(HKDFPCHFHEB);
				break;
			case 64u:
				KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OIFAHLMAILA = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (GBGPLEHNEID == null)
				{
					NEPGIDBICHN = new AMJELKLFJNE();
				}
				NJLELAOLJLP.ReadMessage(NEPGIDBICHN);
				break;
			case 90u:
				FDEKJCJOMEN.AddEntriesFrom(ref NJLELAOLJLP, DLGPKJOGMKK);
				break;
			case 96u:
				EEFFPDOIKIN = (ENMMAKONDND.OHFLKMMPCGB)NJLELAOLJLP.ReadEnum();
				break;
			case 106u:
				POONGLEDIDD.AddEntriesFrom(ref NJLELAOLJLP, KKELLODPENC);
				break;
			case 114u:
				CLCNMHGEEKE.AddEntriesFrom(ref NJLELAOLJLP, APGJFBIPNEE);
				break;
			case 120u:
				CDABLBKOJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				FFLDLHLGKPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				JAEGHCFPBLB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
