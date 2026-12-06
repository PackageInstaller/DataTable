using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FCLLMKKDFJD : IMessage<FCLLMKKDFJD>, IMessage, IEquatable<FCLLMKKDFJD>, IDeepCloneable<FCLLMKKDFJD>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class ALMJDIMLMKA
	{
		public sealed class EKIHNDPNNNP : IMessage<EKIHNDPNNNP>, IMessage, IEquatable<EKIHNDPNNNP>, IDeepCloneable<EKIHNDPNNNP>, IBufferMessage
		{
			public enum CCMHDOKPBLK
			{
				None,
				Gun,
				Enemy,
				Robot,
				Device,
				Support
			}

			private static readonly MessageParser<EKIHNDPNNNP> MMNJJHHIGGP = new MessageParser<EKIHNDPNNNP>(() => new EKIHNDPNNNP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IJCMNFHNIKP = 1;

			public const int EGOHLHCAFLK = 2;

			public const int JBABJMCEAJJ = 3;

			public const int IDMHGACILLN = 4;

			public const int IHPAJKJELAL = 5;

			private object ADCPJPLDBEE;

			private CCMHDOKPBLK FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EKIHNDPNNNP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => FCLLMKKDFJD.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LLFAEHDEFDG AFALBEJNOGK
			{
				get
				{
					if (FMJKOJJGBMA != CCMHDOKPBLK.Gun)
					{
						return null;
					}
					return (LLFAEHDEFDG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? CCMHDOKPBLK.Gun : CCMHDOKPBLK.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HFMDMMDOOMO DMDLFEDPPDD
			{
				get
				{
					if (FMJKOJJGBMA != CCMHDOKPBLK.Enemy)
					{
						return null;
					}
					return (HFMDMMDOOMO)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? CCMHDOKPBLK.Enemy : CCMHDOKPBLK.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NKLPAJHPMMD ELHAPMELKHA
			{
				get
				{
					if (FMJKOJJGBMA != CCMHDOKPBLK.Robot)
					{
						return null;
					}
					return (NKLPAJHPMMD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? CCMHDOKPBLK.Robot : CCMHDOKPBLK.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ODKPLNMHIDK ADFFFMHNKHN
			{
				get
				{
					if (FMJKOJJGBMA != CCMHDOKPBLK.Device)
					{
						return null;
					}
					return (ODKPLNMHIDK)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? CCMHDOKPBLK.Device : CCMHDOKPBLK.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PEGMCKGFJHN NPEBCGMOLHB
			{
				get
				{
					if (FMJKOJJGBMA != CCMHDOKPBLK.Support)
					{
						return null;
					}
					return (PEGMCKGFJHN)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? CCMHDOKPBLK.Support : CCMHDOKPBLK.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CCMHDOKPBLK OCBKOKIHDOB => FMJKOJJGBMA;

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
				if (FMJKOJJGBMA == CCMHDOKPBLK.Gun)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(AFALBEJNOGK);
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Enemy)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(DMDLFEDPPDD);
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Robot)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(ELHAPMELKHA);
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Device)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(ADFFFMHNKHN);
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Support)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(NPEBCGMOLHB);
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
					case 10u:
					{
						LLFAEHDEFDG lLFAEHDEFDG = new LLFAEHDEFDG();
						if (FMJKOJJGBMA == CCMHDOKPBLK.Gun)
						{
							lLFAEHDEFDG.MergeFrom(AFALBEJNOGK);
						}
						NJLELAOLJLP.ReadMessage(lLFAEHDEFDG);
						AFALBEJNOGK = lLFAEHDEFDG;
						break;
					}
					case 18u:
					{
						HFMDMMDOOMO hFMDMMDOOMO = new HFMDMMDOOMO();
						if (FMJKOJJGBMA == CCMHDOKPBLK.Enemy)
						{
							hFMDMMDOOMO.MergeFrom(DMDLFEDPPDD);
						}
						NJLELAOLJLP.ReadMessage(hFMDMMDOOMO);
						DMDLFEDPPDD = hFMDMMDOOMO;
						break;
					}
					case 26u:
					{
						NKLPAJHPMMD nKLPAJHPMMD = new NKLPAJHPMMD();
						if (FMJKOJJGBMA == CCMHDOKPBLK.Robot)
						{
							nKLPAJHPMMD.MergeFrom(ELHAPMELKHA);
						}
						NJLELAOLJLP.ReadMessage(nKLPAJHPMMD);
						ELHAPMELKHA = nKLPAJHPMMD;
						break;
					}
					case 34u:
					{
						ODKPLNMHIDK oDKPLNMHIDK = new ODKPLNMHIDK();
						if (FMJKOJJGBMA == CCMHDOKPBLK.Device)
						{
							oDKPLNMHIDK.MergeFrom(ADFFFMHNKHN);
						}
						NJLELAOLJLP.ReadMessage(oDKPLNMHIDK);
						ADFFFMHNKHN = oDKPLNMHIDK;
						break;
					}
					case 42u:
					{
						PEGMCKGFJHN pEGMCKGFJHN = new PEGMCKGFJHN();
						if (FMJKOJJGBMA == CCMHDOKPBLK.Support)
						{
							pEGMCKGFJHN.MergeFrom(NPEBCGMOLHB);
						}
						NJLELAOLJLP.ReadMessage(pEGMCKGFJHN);
						NPEBCGMOLHB = pEGMCKGFJHN;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EKIHNDPNNNP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case CCMHDOKPBLK.Gun:
					if (AFALBEJNOGK == null)
					{
						AFALBEJNOGK = new LLFAEHDEFDG();
					}
					AFALBEJNOGK.MergeFrom(FAGMGGJEEDO.AFALBEJNOGK);
					break;
				case CCMHDOKPBLK.Enemy:
					if (DMDLFEDPPDD == null)
					{
						DMDLFEDPPDD = new HFMDMMDOOMO();
					}
					DMDLFEDPPDD.MergeFrom(FAGMGGJEEDO.DMDLFEDPPDD);
					break;
				case CCMHDOKPBLK.Robot:
					if (ELHAPMELKHA == null)
					{
						ELHAPMELKHA = new NKLPAJHPMMD();
					}
					ELHAPMELKHA.MergeFrom(FAGMGGJEEDO.ELHAPMELKHA);
					break;
				case CCMHDOKPBLK.Device:
					if (ADFFFMHNKHN == null)
					{
						ADFFFMHNKHN = new ODKPLNMHIDK();
					}
					ADFFFMHNKHN.MergeFrom(FAGMGGJEEDO.ADFFFMHNKHN);
					break;
				case CCMHDOKPBLK.Support:
					if (NPEBCGMOLHB == null)
					{
						NPEBCGMOLHB = new PEGMCKGFJHN();
					}
					NPEBCGMOLHB.MergeFrom(FAGMGGJEEDO.NPEBCGMOLHB);
					break;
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
			public override int GetHashCode()
			{
				int num = 1;
				if (FMJKOJJGBMA == CCMHDOKPBLK.Gun)
				{
					num ^= AFALBEJNOGK.GetHashCode();
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Enemy)
				{
					num ^= DMDLFEDPPDD.GetHashCode();
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Robot)
				{
					num ^= ELHAPMELKHA.GetHashCode();
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Device)
				{
					num ^= ADFFFMHNKHN.GetHashCode();
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Support)
				{
					num ^= NPEBCGMOLHB.GetHashCode();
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
			public EKIHNDPNNNP Clone()
			{
				return new EKIHNDPNNNP(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = CCMHDOKPBLK.None;
				ADCPJPLDBEE = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EKIHNDPNNNP(EKIHNDPNNNP FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case CCMHDOKPBLK.Gun:
					AFALBEJNOGK = FAGMGGJEEDO.AFALBEJNOGK.Clone();
					break;
				case CCMHDOKPBLK.Enemy:
					DMDLFEDPPDD = FAGMGGJEEDO.DMDLFEDPPDD.Clone();
					break;
				case CCMHDOKPBLK.Robot:
					ELHAPMELKHA = FAGMGGJEEDO.ELHAPMELKHA.Clone();
					break;
				case CCMHDOKPBLK.Device:
					ADFFFMHNKHN = FAGMGGJEEDO.ADFFFMHNKHN.Clone();
					break;
				case CCMHDOKPBLK.Support:
					NPEBCGMOLHB = FAGMGGJEEDO.NPEBCGMOLHB.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (FMJKOJJGBMA == CCMHDOKPBLK.Gun)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(AFALBEJNOGK);
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Enemy)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(DMDLFEDPPDD);
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Robot)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(ELHAPMELKHA);
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Device)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(ADFFFMHNKHN);
				}
				if (FMJKOJJGBMA == CCMHDOKPBLK.Support)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NPEBCGMOLHB);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EKIHNDPNNNP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(AFALBEJNOGK, FAGMGGJEEDO.AFALBEJNOGK))
				{
					return false;
				}
				if (!object.Equals(DMDLFEDPPDD, FAGMGGJEEDO.DMDLFEDPPDD))
				{
					return false;
				}
				if (!object.Equals(ELHAPMELKHA, FAGMGGJEEDO.ELHAPMELKHA))
				{
					return false;
				}
				if (!object.Equals(ADFFFMHNKHN, FAGMGGJEEDO.ADFFFMHNKHN))
				{
					return false;
				}
				if (!object.Equals(NPEBCGMOLHB, FAGMGGJEEDO.NPEBCGMOLHB))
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
			public EKIHNDPNNNP()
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EKIHNDPNNNP);
			}
		}
	}

	private static readonly MessageParser<FCLLMKKDFJD> MMNJJHHIGGP = new MessageParser<FCLLMKKDFJD>(() => new FCLLMKKDFJD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CGFJNLJOGLE = 1;

	private DFPALOMGKIL AFHEJLGIDKB;

	public const int PLFNNOKDHNF = 2;

	private static readonly FieldCodec<ALMJDIMLMKA.EKIHNDPNNNP> LOCAMIPKJKG = FieldCodec.ForMessage(18u, ALMJDIMLMKA.EKIHNDPNNNP.IDHIIDONIOL);

	private readonly RepeatedField<ALMJDIMLMKA.EKIHNDPNNNP> MCDOFEJDOOM = new RepeatedField<ALMJDIMLMKA.EKIHNDPNNNP>();

	public const int GFKLECCBDGP = 3;

	private FPOGOGFMOFP PENFAAJFOMJ;

	public const int CEKOOKIEEED = 10;

	private BCBPNHCKMGE AIMGIMELPAI;

	public const int GKCBFCBCEBH = 5;

	private static readonly FieldCodec<uint> LBBKGBKBAJH = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> HHMFKDGNEOD = new RepeatedField<uint>();

	public const int LBCDBFOANBM = 7;

	private static readonly FieldCodec<LLFAEHDEFDG> IBACBECFFDI = FieldCodec.ForMessage(58u, LLFAEHDEFDG.IDHIIDONIOL);

	private readonly RepeatedField<LLFAEHDEFDG> GKGEDFFIKFM = new RepeatedField<LLFAEHDEFDG>();

	public const int PHFEHJGMOPI = 8;

	private static readonly FieldCodec<CNAJBCCGAMH> GNJGNDPFJHC = FieldCodec.ForMessage(66u, CNAJBCCGAMH.IDHIIDONIOL);

	private readonly RepeatedField<CNAJBCCGAMH> IHFIJLAPDIK = new RepeatedField<CNAJBCCGAMH>();

	public const int CPHGJKEPAPG = 9;

	private int DLDDAHJJDIO;

	public const int DGEKKIINGNH = 11;

	private HELNAAJDCIE JPLMABCMBDG;

	public const int NMAIHOFOPBC = 12;

	private static readonly MapField<int, int>.Codec DJMIIGCDLOA = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 98u);

	private readonly MapField<int, int> AIOJKADPKKD = new MapField<int, int>();

	public const int CFCKFKEIHOK = 13;

	private static readonly FieldCodec<uint> PGGOPPFGELH = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> DBCIAABINIP = new RepeatedField<uint>();

	public const int NLLBBBKPKPJ = 14;

	private static readonly MapField<int, int>.Codec GHBMJJADOHG = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 114u);

	private readonly MapField<int, int> AEENLOOIIGB = new MapField<int, int>();

	public const int HMDDLKDOMHM = 16;

	private static readonly MapField<uint, ALMJDIMLMKA.EKIHNDPNNNP>.Codec PBIJJGHKAKN = new MapField<uint, ALMJDIMLMKA.EKIHNDPNNNP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, ALMJDIMLMKA.EKIHNDPNNNP.IDHIIDONIOL), 130u);

	private readonly MapField<uint, ALMJDIMLMKA.EKIHNDPNNNP> FGPOHNGBHBP = new MapField<uint, ALMJDIMLMKA.EKIHNDPNNNP>();

	public const int FCBCMJJDKIJ = 17;

	private static readonly MapField<uint, uint>.Codec BCPGNDKOLDE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 138u);

	private readonly MapField<uint, uint> EGJEDCAEFMF = new MapField<uint, uint>();

	public const int LJNMLEKBNCO = 18;

	private static readonly FieldCodec<uint> GEEHPPJAIHJ = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> BJBEKEONOEA = new RepeatedField<uint>();

	public const int GECMPFPJGJA = 19;

	private static readonly MapField<uint, InheritProperty>.Codec JKAFDDODHGP = new MapField<uint, InheritProperty>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, InheritProperty.Parser), 154u);

	private readonly MapField<uint, InheritProperty> AAPHMOGDCPO = new MapField<uint, InheritProperty>();

	public const int KJKABBFCANK = 20;

	private static readonly MapField<int, int>.Codec PMENNAJNANE = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 162u);

	private readonly MapField<int, int> FPNLNLPDJCM = new MapField<int, int>();

	public const int CPJPFJHGMOM = 21;

	private static readonly FieldCodec<AKDHKEJHJKH> ELJCDMAAAHK = FieldCodec.ForMessage(170u, AKDHKEJHJKH.IDHIIDONIOL);

	private readonly RepeatedField<AKDHKEJHJKH> CGIAGJIABPJ = new RepeatedField<AKDHKEJHJKH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FCLLMKKDFJD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public RepeatedField<ALMJDIMLMKA.EKIHNDPNNNP> JMBPCDFFAIA => MCDOFEJDOOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public FPOGOGFMOFP CACGPGKNONM
	{
		get
		{
			return PENFAAJFOMJ;
		}
		set
		{
			PENFAAJFOMJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BCBPNHCKMGE DHNLPEJJABB
	{
		get
		{
			return AIMGIMELPAI;
		}
		set
		{
			AIMGIMELPAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FEHJBKGJCFM => HHMFKDGNEOD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LLFAEHDEFDG> NLLLCFDIOBL => GKGEDFFIKFM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CNAJBCCGAMH> MFMJHJNPKHP => IHFIJLAPDIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NCIGKMGMEJI
	{
		get
		{
			return DLDDAHJJDIO;
		}
		set
		{
			DLDDAHJJDIO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HELNAAJDCIE CHHOKNFKBIK
	{
		get
		{
			return JPLMABCMBDG;
		}
		set
		{
			JPLMABCMBDG = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> FMCLPNMAMKI => AIOJKADPKKD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EJDJJAOGPIC => DBCIAABINIP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> BEAIBLBFMNH => AEENLOOIIGB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, ALMJDIMLMKA.EKIHNDPNNNP> EJOKHDAFMFF => FGPOHNGBHBP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> PACODHAFINM => EGJEDCAEFMF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CEGODOBGBEH => BJBEKEONOEA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, InheritProperty> KJIGDEPFNDA => AAPHMOGDCPO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<int, int> LJFCMPAFLEO => FPNLNLPDJCM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AKDHKEJHJKH> MPLAEMJPPCL => CGIAGJIABPJ;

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
		return Equals(FAGMGGJEEDO as FCLLMKKDFJD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ABJMHMEFHOE);
		}
		num += MCDOFEJDOOM.CalculateSize(LOCAMIPKJKG);
		if (PENFAAJFOMJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CACGPGKNONM);
		}
		if (AIMGIMELPAI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DHNLPEJJABB);
		}
		num += HHMFKDGNEOD.CalculateSize(LBBKGBKBAJH);
		num += GKGEDFFIKFM.CalculateSize(IBACBECFFDI);
		num += IHFIJLAPDIK.CalculateSize(GNJGNDPFJHC);
		if (NCIGKMGMEJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NCIGKMGMEJI);
		}
		if (JPLMABCMBDG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CHHOKNFKBIK);
		}
		num += AIOJKADPKKD.CalculateSize(DJMIIGCDLOA);
		num += DBCIAABINIP.CalculateSize(PGGOPPFGELH);
		num += AEENLOOIIGB.CalculateSize(GHBMJJADOHG);
		num += FGPOHNGBHBP.CalculateSize(PBIJJGHKAKN);
		num += EGJEDCAEFMF.CalculateSize(BCPGNDKOLDE);
		num += BJBEKEONOEA.CalculateSize(GEEHPPJAIHJ);
		num += AAPHMOGDCPO.CalculateSize(JKAFDDODHGP);
		num += FPNLNLPDJCM.CalculateSize(PMENNAJNANE);
		num += CGIAGJIABPJ.CalculateSize(ELJCDMAAAHK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FCLLMKKDFJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ABJMHMEFHOE != DFPALOMGKIL.Player0)
		{
			ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
		}
		MCDOFEJDOOM.Add(FAGMGGJEEDO.MCDOFEJDOOM);
		if (FAGMGGJEEDO.PENFAAJFOMJ != null)
		{
			if (PENFAAJFOMJ == null)
			{
				CACGPGKNONM = new FPOGOGFMOFP();
			}
			CACGPGKNONM.MergeFrom(FAGMGGJEEDO.CACGPGKNONM);
		}
		if (FAGMGGJEEDO.AIMGIMELPAI != null)
		{
			if (AIMGIMELPAI == null)
			{
				DHNLPEJJABB = new BCBPNHCKMGE();
			}
			DHNLPEJJABB.MergeFrom(FAGMGGJEEDO.DHNLPEJJABB);
		}
		HHMFKDGNEOD.Add(FAGMGGJEEDO.HHMFKDGNEOD);
		GKGEDFFIKFM.Add(FAGMGGJEEDO.GKGEDFFIKFM);
		IHFIJLAPDIK.Add(FAGMGGJEEDO.IHFIJLAPDIK);
		if (FAGMGGJEEDO.NCIGKMGMEJI != 0)
		{
			NCIGKMGMEJI = FAGMGGJEEDO.NCIGKMGMEJI;
		}
		if (FAGMGGJEEDO.JPLMABCMBDG != null)
		{
			if (JPLMABCMBDG == null)
			{
				CHHOKNFKBIK = new HELNAAJDCIE();
			}
			CHHOKNFKBIK.MergeFrom(FAGMGGJEEDO.CHHOKNFKBIK);
		}
		AIOJKADPKKD.Add(FAGMGGJEEDO.AIOJKADPKKD);
		DBCIAABINIP.Add(FAGMGGJEEDO.DBCIAABINIP);
		AEENLOOIIGB.Add(FAGMGGJEEDO.AEENLOOIIGB);
		FGPOHNGBHBP.Add(FAGMGGJEEDO.FGPOHNGBHBP);
		EGJEDCAEFMF.Add(FAGMGGJEEDO.EGJEDCAEFMF);
		BJBEKEONOEA.Add(FAGMGGJEEDO.BJBEKEONOEA);
		AAPHMOGDCPO.Add(FAGMGGJEEDO.AAPHMOGDCPO);
		FPNLNLPDJCM.Add(FAGMGGJEEDO.FPNLNLPDJCM);
		CGIAGJIABPJ.Add(FAGMGGJEEDO.CGIAGJIABPJ);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCLLMKKDFJD Clone()
	{
		return new FCLLMKKDFJD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)ABJMHMEFHOE);
		}
		MCDOFEJDOOM.WriteTo(ref PIDKCNDGKEF, LOCAMIPKJKG);
		if (PENFAAJFOMJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CACGPGKNONM);
		}
		HHMFKDGNEOD.WriteTo(ref PIDKCNDGKEF, LBBKGBKBAJH);
		GKGEDFFIKFM.WriteTo(ref PIDKCNDGKEF, IBACBECFFDI);
		IHFIJLAPDIK.WriteTo(ref PIDKCNDGKEF, GNJGNDPFJHC);
		if (NCIGKMGMEJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(NCIGKMGMEJI);
		}
		if (AIMGIMELPAI != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(DHNLPEJJABB);
		}
		if (JPLMABCMBDG != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(CHHOKNFKBIK);
		}
		AIOJKADPKKD.WriteTo(ref PIDKCNDGKEF, DJMIIGCDLOA);
		DBCIAABINIP.WriteTo(ref PIDKCNDGKEF, PGGOPPFGELH);
		AEENLOOIIGB.WriteTo(ref PIDKCNDGKEF, GHBMJJADOHG);
		FGPOHNGBHBP.WriteTo(ref PIDKCNDGKEF, PBIJJGHKAKN);
		EGJEDCAEFMF.WriteTo(ref PIDKCNDGKEF, BCPGNDKOLDE);
		BJBEKEONOEA.WriteTo(ref PIDKCNDGKEF, GEEHPPJAIHJ);
		AAPHMOGDCPO.WriteTo(ref PIDKCNDGKEF, JKAFDDODHGP);
		FPNLNLPDJCM.WriteTo(ref PIDKCNDGKEF, PMENNAJNANE);
		CGIAGJIABPJ.WriteTo(ref PIDKCNDGKEF, ELJCDMAAAHK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCLLMKKDFJD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FCLLMKKDFJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
		{
			return false;
		}
		if (!MCDOFEJDOOM.Equals(FAGMGGJEEDO.MCDOFEJDOOM))
		{
			return false;
		}
		if (!object.Equals(CACGPGKNONM, FAGMGGJEEDO.CACGPGKNONM))
		{
			return false;
		}
		if (!object.Equals(DHNLPEJJABB, FAGMGGJEEDO.DHNLPEJJABB))
		{
			return false;
		}
		if (!HHMFKDGNEOD.Equals(FAGMGGJEEDO.HHMFKDGNEOD))
		{
			return false;
		}
		if (!GKGEDFFIKFM.Equals(FAGMGGJEEDO.GKGEDFFIKFM))
		{
			return false;
		}
		if (!IHFIJLAPDIK.Equals(FAGMGGJEEDO.IHFIJLAPDIK))
		{
			return false;
		}
		if (NCIGKMGMEJI != FAGMGGJEEDO.NCIGKMGMEJI)
		{
			return false;
		}
		if (!object.Equals(CHHOKNFKBIK, FAGMGGJEEDO.CHHOKNFKBIK))
		{
			return false;
		}
		if (!FMCLPNMAMKI.Equals(FAGMGGJEEDO.FMCLPNMAMKI))
		{
			return false;
		}
		if (!DBCIAABINIP.Equals(FAGMGGJEEDO.DBCIAABINIP))
		{
			return false;
		}
		if (!BEAIBLBFMNH.Equals(FAGMGGJEEDO.BEAIBLBFMNH))
		{
			return false;
		}
		if (!EJOKHDAFMFF.Equals(FAGMGGJEEDO.EJOKHDAFMFF))
		{
			return false;
		}
		if (!PACODHAFINM.Equals(FAGMGGJEEDO.PACODHAFINM))
		{
			return false;
		}
		if (!BJBEKEONOEA.Equals(FAGMGGJEEDO.BJBEKEONOEA))
		{
			return false;
		}
		if (!KJIGDEPFNDA.Equals(FAGMGGJEEDO.KJIGDEPFNDA))
		{
			return false;
		}
		if (!LJFCMPAFLEO.Equals(FAGMGGJEEDO.LJFCMPAFLEO))
		{
			return false;
		}
		if (!CGIAGJIABPJ.Equals(FAGMGGJEEDO.CGIAGJIABPJ))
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
		if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
		{
			num ^= ABJMHMEFHOE.GetHashCode();
		}
		num ^= MCDOFEJDOOM.GetHashCode();
		if (PENFAAJFOMJ != null)
		{
			num ^= CACGPGKNONM.GetHashCode();
		}
		if (AIMGIMELPAI != null)
		{
			num ^= DHNLPEJJABB.GetHashCode();
		}
		num ^= HHMFKDGNEOD.GetHashCode();
		num ^= GKGEDFFIKFM.GetHashCode();
		num ^= IHFIJLAPDIK.GetHashCode();
		if (NCIGKMGMEJI != 0)
		{
			num ^= NCIGKMGMEJI.GetHashCode();
		}
		if (JPLMABCMBDG != null)
		{
			num ^= CHHOKNFKBIK.GetHashCode();
		}
		num ^= FMCLPNMAMKI.GetHashCode();
		num ^= DBCIAABINIP.GetHashCode();
		num ^= BEAIBLBFMNH.GetHashCode();
		num ^= EJOKHDAFMFF.GetHashCode();
		num ^= PACODHAFINM.GetHashCode();
		num ^= BJBEKEONOEA.GetHashCode();
		num ^= KJIGDEPFNDA.GetHashCode();
		num ^= LJFCMPAFLEO.GetHashCode();
		num ^= CGIAGJIABPJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCLLMKKDFJD(FCLLMKKDFJD FAGMGGJEEDO)
		: this()
	{
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB;
		MCDOFEJDOOM = FAGMGGJEEDO.MCDOFEJDOOM.Clone();
		PENFAAJFOMJ = ((FAGMGGJEEDO.PENFAAJFOMJ != null) ? FAGMGGJEEDO.PENFAAJFOMJ.Clone() : null);
		AIMGIMELPAI = ((FAGMGGJEEDO.AIMGIMELPAI != null) ? FAGMGGJEEDO.AIMGIMELPAI.Clone() : null);
		HHMFKDGNEOD = FAGMGGJEEDO.HHMFKDGNEOD.Clone();
		GKGEDFFIKFM = FAGMGGJEEDO.GKGEDFFIKFM.Clone();
		IHFIJLAPDIK = FAGMGGJEEDO.IHFIJLAPDIK.Clone();
		DLDDAHJJDIO = FAGMGGJEEDO.DLDDAHJJDIO;
		JPLMABCMBDG = ((FAGMGGJEEDO.JPLMABCMBDG != null) ? FAGMGGJEEDO.JPLMABCMBDG.Clone() : null);
		AIOJKADPKKD = FAGMGGJEEDO.AIOJKADPKKD.Clone();
		DBCIAABINIP = FAGMGGJEEDO.DBCIAABINIP.Clone();
		AEENLOOIIGB = FAGMGGJEEDO.AEENLOOIIGB.Clone();
		FGPOHNGBHBP = FAGMGGJEEDO.FGPOHNGBHBP.Clone();
		EGJEDCAEFMF = FAGMGGJEEDO.EGJEDCAEFMF.Clone();
		BJBEKEONOEA = FAGMGGJEEDO.BJBEKEONOEA.Clone();
		AAPHMOGDCPO = FAGMGGJEEDO.AAPHMOGDCPO.Clone();
		FPNLNLPDJCM = FAGMGGJEEDO.FPNLNLPDJCM.Clone();
		CGIAGJIABPJ = FAGMGGJEEDO.CGIAGJIABPJ.Clone();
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
				ABJMHMEFHOE = (DFPALOMGKIL)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				MCDOFEJDOOM.AddEntriesFrom(ref NJLELAOLJLP, LOCAMIPKJKG);
				break;
			case 26u:
				if (PENFAAJFOMJ == null)
				{
					CACGPGKNONM = new FPOGOGFMOFP();
				}
				NJLELAOLJLP.ReadMessage(CACGPGKNONM);
				break;
			case 40u:
			case 42u:
				HHMFKDGNEOD.AddEntriesFrom(ref NJLELAOLJLP, LBBKGBKBAJH);
				break;
			case 58u:
				GKGEDFFIKFM.AddEntriesFrom(ref NJLELAOLJLP, IBACBECFFDI);
				break;
			case 66u:
				IHFIJLAPDIK.AddEntriesFrom(ref NJLELAOLJLP, GNJGNDPFJHC);
				break;
			case 72u:
				NCIGKMGMEJI = NJLELAOLJLP.ReadInt32();
				break;
			case 82u:
				if (AIMGIMELPAI == null)
				{
					DHNLPEJJABB = new BCBPNHCKMGE();
				}
				NJLELAOLJLP.ReadMessage(DHNLPEJJABB);
				break;
			case 90u:
				if (JPLMABCMBDG == null)
				{
					CHHOKNFKBIK = new HELNAAJDCIE();
				}
				NJLELAOLJLP.ReadMessage(CHHOKNFKBIK);
				break;
			case 98u:
				AIOJKADPKKD.AddEntriesFrom(ref NJLELAOLJLP, DJMIIGCDLOA);
				break;
			case 104u:
			case 106u:
				DBCIAABINIP.AddEntriesFrom(ref NJLELAOLJLP, PGGOPPFGELH);
				break;
			case 114u:
				AEENLOOIIGB.AddEntriesFrom(ref NJLELAOLJLP, GHBMJJADOHG);
				break;
			case 130u:
				FGPOHNGBHBP.AddEntriesFrom(ref NJLELAOLJLP, PBIJJGHKAKN);
				break;
			case 138u:
				EGJEDCAEFMF.AddEntriesFrom(ref NJLELAOLJLP, BCPGNDKOLDE);
				break;
			case 144u:
			case 146u:
				BJBEKEONOEA.AddEntriesFrom(ref NJLELAOLJLP, GEEHPPJAIHJ);
				break;
			case 154u:
				AAPHMOGDCPO.AddEntriesFrom(ref NJLELAOLJLP, JKAFDDODHGP);
				break;
			case 162u:
				FPNLNLPDJCM.AddEntriesFrom(ref NJLELAOLJLP, PMENNAJNANE);
				break;
			case 170u:
				CGIAGJIABPJ.AddEntriesFrom(ref NJLELAOLJLP, ELJCDMAAAHK);
				break;
			}
		}
	}
}
