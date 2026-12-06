using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AAOGAKBJMDP : IMessage<AAOGAKBJMDP>, IMessage, IEquatable<AAOGAKBJMDP>, IDeepCloneable<AAOGAKBJMDP>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class BHHMOKJPJHJ
	{
		public sealed class CFLJGHODOKH : IMessage<CFLJGHODOKH>, IMessage, IEquatable<CFLJGHODOKH>, IDeepCloneable<CFLJGHODOKH>, IBufferMessage
		{
			public enum PFFCIHDEPIO
			{
				None,
				Entities,
				Others,
				EntityDelete,
				ItemDelete
			}

			private static readonly MessageParser<CFLJGHODOKH> MMNJJHHIGGP = new MessageParser<CFLJGHODOKH>(() => new CFLJGHODOKH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LOOEMEHOFIF = 1;

			public const int LDELACJEAHH = 2;

			public const int ANBEGIHLHOJ = 3;

			public const int AMDFOFBDECP = 4;

			private object ADCPJPLDBEE;

			private PFFCIHDEPIO FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CFLJGHODOKH> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => AAOGAKBJMDP.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CCPFEBAFIBB ILPHFBAEMLG
			{
				get
				{
					if (FMJKOJJGBMA != PFFCIHDEPIO.Entities)
					{
						return null;
					}
					return (CCPFEBAFIBB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? PFFCIHDEPIO.Entities : PFFCIHDEPIO.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CKNBAEMJBAB AINLKIFCIBG
			{
				get
				{
					if (FMJKOJJGBMA != PFFCIHDEPIO.Others)
					{
						return null;
					}
					return (CKNBAEMJBAB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? PFFCIHDEPIO.Others : PFFCIHDEPIO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong BDELDDKBMBH
			{
				get
				{
					if (FMJKOJJGBMA != PFFCIHDEPIO.EntityDelete)
					{
						return 0uL;
					}
					return (ulong)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = PFFCIHDEPIO.EntityDelete;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NPIIMFMKJEI
			{
				get
				{
					if (FMJKOJJGBMA != PFFCIHDEPIO.ItemDelete)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = PFFCIHDEPIO.ItemDelete;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PFFCIHDEPIO OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
					{
						CCPFEBAFIBB cCPFEBAFIBB = new CCPFEBAFIBB();
						if (FMJKOJJGBMA == PFFCIHDEPIO.Entities)
						{
							cCPFEBAFIBB.MergeFrom(ILPHFBAEMLG);
						}
						NJLELAOLJLP.ReadMessage(cCPFEBAFIBB);
						ILPHFBAEMLG = cCPFEBAFIBB;
						break;
					}
					case 18u:
					{
						CKNBAEMJBAB cKNBAEMJBAB = new CKNBAEMJBAB();
						if (FMJKOJJGBMA == PFFCIHDEPIO.Others)
						{
							cKNBAEMJBAB.MergeFrom(AINLKIFCIBG);
						}
						NJLELAOLJLP.ReadMessage(cKNBAEMJBAB);
						AINLKIFCIBG = cKNBAEMJBAB;
						break;
					}
					case 24u:
						BDELDDKBMBH = NJLELAOLJLP.ReadUInt64();
						break;
					case 32u:
						NPIIMFMKJEI = NJLELAOLJLP.ReadUInt32();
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
				return Equals(FAGMGGJEEDO as CFLJGHODOKH);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FMJKOJJGBMA == PFFCIHDEPIO.Entities)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(ILPHFBAEMLG);
				}
				if (FMJKOJJGBMA == PFFCIHDEPIO.Others)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(AINLKIFCIBG);
				}
				if (FMJKOJJGBMA == PFFCIHDEPIO.EntityDelete)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt64(BDELDDKBMBH);
				}
				if (FMJKOJJGBMA == PFFCIHDEPIO.ItemDelete)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(NPIIMFMKJEI);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(CFLJGHODOKH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(ILPHFBAEMLG, FAGMGGJEEDO.ILPHFBAEMLG))
				{
					return false;
				}
				if (!object.Equals(AINLKIFCIBG, FAGMGGJEEDO.AINLKIFCIBG))
				{
					return false;
				}
				if (BDELDDKBMBH != FAGMGGJEEDO.BDELDDKBMBH)
				{
					return false;
				}
				if (NPIIMFMKJEI != FAGMGGJEEDO.NPIIMFMKJEI)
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
			public void MergeFrom(CFLJGHODOKH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case PFFCIHDEPIO.Entities:
					if (ILPHFBAEMLG == null)
					{
						ILPHFBAEMLG = new CCPFEBAFIBB();
					}
					ILPHFBAEMLG.MergeFrom(FAGMGGJEEDO.ILPHFBAEMLG);
					break;
				case PFFCIHDEPIO.Others:
					if (AINLKIFCIBG == null)
					{
						AINLKIFCIBG = new CKNBAEMJBAB();
					}
					AINLKIFCIBG.MergeFrom(FAGMGGJEEDO.AINLKIFCIBG);
					break;
				case PFFCIHDEPIO.EntityDelete:
					BDELDDKBMBH = FAGMGGJEEDO.BDELDDKBMBH;
					break;
				case PFFCIHDEPIO.ItemDelete:
					NPIIMFMKJEI = FAGMGGJEEDO.NPIIMFMKJEI;
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (FMJKOJJGBMA == PFFCIHDEPIO.Entities)
				{
					num ^= ILPHFBAEMLG.GetHashCode();
				}
				if (FMJKOJJGBMA == PFFCIHDEPIO.Others)
				{
					num ^= AINLKIFCIBG.GetHashCode();
				}
				if (FMJKOJJGBMA == PFFCIHDEPIO.EntityDelete)
				{
					num ^= BDELDDKBMBH.GetHashCode();
				}
				if (FMJKOJJGBMA == PFFCIHDEPIO.ItemDelete)
				{
					num ^= NPIIMFMKJEI.GetHashCode();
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
			public CFLJGHODOKH()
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
			public CFLJGHODOKH Clone()
			{
				return new CFLJGHODOKH(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (FMJKOJJGBMA == PFFCIHDEPIO.Entities)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(ILPHFBAEMLG);
				}
				if (FMJKOJJGBMA == PFFCIHDEPIO.Others)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(AINLKIFCIBG);
				}
				if (FMJKOJJGBMA == PFFCIHDEPIO.EntityDelete)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(BDELDDKBMBH);
				}
				if (FMJKOJJGBMA == PFFCIHDEPIO.ItemDelete)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NPIIMFMKJEI);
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
				FMJKOJJGBMA = PFFCIHDEPIO.None;
				ADCPJPLDBEE = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CFLJGHODOKH(CFLJGHODOKH FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case PFFCIHDEPIO.Entities:
					ILPHFBAEMLG = FAGMGGJEEDO.ILPHFBAEMLG.Clone();
					break;
				case PFFCIHDEPIO.Others:
					AINLKIFCIBG = FAGMGGJEEDO.AINLKIFCIBG.Clone();
					break;
				case PFFCIHDEPIO.EntityDelete:
					BDELDDKBMBH = FAGMGGJEEDO.BDELDDKBMBH;
					break;
				case PFFCIHDEPIO.ItemDelete:
					NPIIMFMKJEI = FAGMGGJEEDO.NPIIMFMKJEI;
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class HGHLOGIMDBJ : IMessage<HGHLOGIMDBJ>, IMessage, IEquatable<HGHLOGIMDBJ>, IDeepCloneable<HGHLOGIMDBJ>, IBufferMessage
		{
			private static readonly MessageParser<HGHLOGIMDBJ> MMNJJHHIGGP = new MessageParser<HGHLOGIMDBJ>(() => new HGHLOGIMDBJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LANOGKAMNIM = 5;

			private static readonly FieldCodec<CFLJGHODOKH> EALOJCEEGIE = FieldCodec.ForMessage(42u, CFLJGHODOKH.IDHIIDONIOL);

			private readonly RepeatedField<CFLJGHODOKH> BJMPDFFBAEH = new RepeatedField<CFLJGHODOKH>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HGHLOGIMDBJ> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => AAOGAKBJMDP.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<CFLJGHODOKH> LIHJJMOOKNP => BJMPDFFBAEH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HGHLOGIMDBJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					BJMPDFFBAEH.Add(FAGMGGJEEDO.BJMPDFFBAEH);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HGHLOGIMDBJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 42)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						BJMPDFFBAEH.AddEntriesFrom(ref NJLELAOLJLP, EALOJCEEGIE);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				BJMPDFFBAEH.WriteTo(ref PIDKCNDGKEF, EALOJCEEGIE);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HGHLOGIMDBJ(HGHLOGIMDBJ FAGMGGJEEDO)
				: this()
			{
				BJMPDFFBAEH = FAGMGGJEEDO.BJMPDFFBAEH.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HGHLOGIMDBJ Clone()
			{
				return new HGHLOGIMDBJ(this);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HGHLOGIMDBJ()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= BJMPDFFBAEH.GetHashCode();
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
				num += BJMPDFFBAEH.CalculateSize(EALOJCEEGIE);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(HGHLOGIMDBJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!BJMPDFFBAEH.Equals(FAGMGGJEEDO.BJMPDFFBAEH))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<AAOGAKBJMDP> MMNJJHHIGGP = new MessageParser<AAOGAKBJMDP>(() => new AAOGAKBJMDP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOOEMEHOFIF = 1;

	private static readonly MapField<ulong, CCPFEBAFIBB>.Codec PIIAOFEMHDA = new MapField<ulong, CCPFEBAFIBB>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, CCPFEBAFIBB.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, CCPFEBAFIBB> IDLOOGLINAH = new MapField<ulong, CCPFEBAFIBB>();

	public const int LDELACJEAHH = 2;

	private static readonly MapField<uint, uint>.Codec EMAHDMHJJMO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> HCHMGIIPJAG = new MapField<uint, uint>();

	public const int DGPCDNFBNGJ = 10;

	private bool LJOILLHNKBP;

	public const int GOMKDOADGLI = 11;

	private static readonly MapField<ulong, LPOBJHFFNGC>.Codec ECGMHDLGECG = new MapField<ulong, LPOBJHFFNGC>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, LPOBJHFFNGC.IDHIIDONIOL), 90u);

	private readonly MapField<ulong, LPOBJHFFNGC> KMBHFNOKILM = new MapField<ulong, LPOBJHFFNGC>();

	public const int KABCJDMEANE = 12;

	private static readonly MapField<ulong, DKKCFKMMLAF>.Codec NNLDHBEMKOE = new MapField<ulong, DKKCFKMMLAF>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, DKKCFKMMLAF.IDHIIDONIOL), 98u);

	private readonly MapField<ulong, DKKCFKMMLAF> MNKFNLNMKAD = new MapField<ulong, DKKCFKMMLAF>();

	public const int KHNKGAIBBEF = 13;

	private static readonly MapField<ulong, HKGFMLAFBLD>.Codec PBGCKNHPGBF = new MapField<ulong, HKGFMLAFBLD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, HKGFMLAFBLD.IDHIIDONIOL), 106u);

	private readonly MapField<ulong, HKGFMLAFBLD> FPAFEEAPIID = new MapField<ulong, HKGFMLAFBLD>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AAOGAKBJMDP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(24);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, CCPFEBAFIBB> ILPHFBAEMLG => IDLOOGLINAH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> AINLKIFCIBG => HCHMGIIPJAG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GCKLNAEHDGD
	{
		get
		{
			return LJOILLHNKBP;
		}
		set
		{
			LJOILLHNKBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public MapField<ulong, LPOBJHFFNGC> BOGGAAAKMCA => KMBHFNOKILM;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, DKKCFKMMLAF> ACIDBBLGGGK => MNKFNLNMKAD;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, HKGFMLAFBLD> PPBLDKLONID => FPAFEEAPIID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += IDLOOGLINAH.CalculateSize(PIIAOFEMHDA);
		num += HCHMGIIPJAG.CalculateSize(EMAHDMHJJMO);
		if (GCKLNAEHDGD)
		{
			num += 2;
		}
		num += KMBHFNOKILM.CalculateSize(ECGMHDLGECG);
		num += MNKFNLNMKAD.CalculateSize(NNLDHBEMKOE);
		num += FPAFEEAPIID.CalculateSize(PBGCKNHPGBF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IDLOOGLINAH.WriteTo(ref PIDKCNDGKEF, PIIAOFEMHDA);
		HCHMGIIPJAG.WriteTo(ref PIDKCNDGKEF, EMAHDMHJJMO);
		if (GCKLNAEHDGD)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(GCKLNAEHDGD);
		}
		KMBHFNOKILM.WriteTo(ref PIDKCNDGKEF, ECGMHDLGECG);
		MNKFNLNMKAD.WriteTo(ref PIDKCNDGKEF, NNLDHBEMKOE);
		FPAFEEAPIID.WriteTo(ref PIDKCNDGKEF, PBGCKNHPGBF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				IDLOOGLINAH.AddEntriesFrom(ref NJLELAOLJLP, PIIAOFEMHDA);
				break;
			case 18u:
				HCHMGIIPJAG.AddEntriesFrom(ref NJLELAOLJLP, EMAHDMHJJMO);
				break;
			case 80u:
				GCKLNAEHDGD = NJLELAOLJLP.ReadBool();
				break;
			case 90u:
				KMBHFNOKILM.AddEntriesFrom(ref NJLELAOLJLP, ECGMHDLGECG);
				break;
			case 98u:
				MNKFNLNMKAD.AddEntriesFrom(ref NJLELAOLJLP, NNLDHBEMKOE);
				break;
			case 106u:
				FPAFEEAPIID.AddEntriesFrom(ref NJLELAOLJLP, PBGCKNHPGBF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ILPHFBAEMLG.GetHashCode();
		num ^= AINLKIFCIBG.GetHashCode();
		if (GCKLNAEHDGD)
		{
			num ^= GCKLNAEHDGD.GetHashCode();
		}
		num ^= BOGGAAAKMCA.GetHashCode();
		num ^= ACIDBBLGGGK.GetHashCode();
		num ^= PPBLDKLONID.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAOGAKBJMDP Clone()
	{
		return new AAOGAKBJMDP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAOGAKBJMDP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AAOGAKBJMDP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AAOGAKBJMDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ILPHFBAEMLG.Equals(FAGMGGJEEDO.ILPHFBAEMLG))
		{
			return false;
		}
		if (!AINLKIFCIBG.Equals(FAGMGGJEEDO.AINLKIFCIBG))
		{
			return false;
		}
		if (GCKLNAEHDGD != FAGMGGJEEDO.GCKLNAEHDGD)
		{
			return false;
		}
		if (!BOGGAAAKMCA.Equals(FAGMGGJEEDO.BOGGAAAKMCA))
		{
			return false;
		}
		if (!ACIDBBLGGGK.Equals(FAGMGGJEEDO.ACIDBBLGGGK))
		{
			return false;
		}
		if (!PPBLDKLONID.Equals(FAGMGGJEEDO.PPBLDKLONID))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AAOGAKBJMDP(AAOGAKBJMDP FAGMGGJEEDO)
		: this()
	{
		IDLOOGLINAH = FAGMGGJEEDO.IDLOOGLINAH.Clone();
		HCHMGIIPJAG = FAGMGGJEEDO.HCHMGIIPJAG.Clone();
		LJOILLHNKBP = FAGMGGJEEDO.LJOILLHNKBP;
		KMBHFNOKILM = FAGMGGJEEDO.KMBHFNOKILM.Clone();
		MNKFNLNMKAD = FAGMGGJEEDO.MNKFNLNMKAD.Clone();
		FPAFEEAPIID = FAGMGGJEEDO.FPAFEEAPIID.Clone();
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
	public void MergeFrom(AAOGAKBJMDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IDLOOGLINAH.Add(FAGMGGJEEDO.IDLOOGLINAH);
			HCHMGIIPJAG.Add(FAGMGGJEEDO.HCHMGIIPJAG);
			if (FAGMGGJEEDO.GCKLNAEHDGD)
			{
				GCKLNAEHDGD = FAGMGGJEEDO.GCKLNAEHDGD;
			}
			KMBHFNOKILM.Add(FAGMGGJEEDO.KMBHFNOKILM);
			MNKFNLNMKAD.Add(FAGMGGJEEDO.MNKFNLNMKAD);
			FPAFEEAPIID.Add(FAGMGGJEEDO.FPAFEEAPIID);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
