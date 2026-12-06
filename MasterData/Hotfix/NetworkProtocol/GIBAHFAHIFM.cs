using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class GIBAHFAHIFM : IMessage<GIBAHFAHIFM>, IMessage, IEquatable<GIBAHFAHIFM>, IDeepCloneable<GIBAHFAHIFM>, IBufferMessage
{
	private static readonly MessageParser<GIBAHFAHIFM> MMNJJHHIGGP = new MessageParser<GIBAHFAHIFM>(() => new GIBAHFAHIFM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NJCHINMEFFM = 1;

	private static readonly FieldCodec<OLNLJCAOCGA> DDDFJLDGEFM = FieldCodec.ForMessage(10u, OLNLJCAOCGA.IDHIIDONIOL);

	private readonly RepeatedField<OLNLJCAOCGA> FIINBLGGCED = new RepeatedField<OLNLJCAOCGA>();

	public const int FFPHKHGLGBH = 2;

	private uint KKDEPCBEDEP;

	public const int ECBJCJOPLDE = 3;

	private uint ONEHOIFKCIG;

	public const int BBPFBJKJOKO = 4;

	private int KJMFHMAFOMM;

	public const int DPGEBFMIHEN = 5;

	private static readonly FieldCodec<uint> IJMJBINBKND = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> ENFIIANFJOF = new RepeatedField<uint>();

	public const int OAGMJJIGLHF = 6;

	private uint EMPOALIKOMG;

	public const int HJDNKEPKHHH = 7;

	private static readonly MapField<uint, JCGKOBHMKAI>.Codec PJMEINGCINK = new MapField<uint, JCGKOBHMKAI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JCGKOBHMKAI.IDHIIDONIOL), 58u);

	private readonly MapField<uint, JCGKOBHMKAI> PPJFKPJODJB = new MapField<uint, JCGKOBHMKAI>();

	public const int OJECHPMHACE = 8;

	private MFOCBPNGPFI FAMPOOOOBCJ;

	public const int FMCJDAENCCH = 9;

	private bool JIAJJJEHJKN;

	public const int MJDBGIECAKG = 10;

	private static readonly FieldCodec<NIFDFHLHMFE> MBIIBAKNDOM = FieldCodec.ForMessage(82u, NIFDFHLHMFE.IDHIIDONIOL);

	private readonly RepeatedField<NIFDFHLHMFE> CGEIKAJPBFE = new RepeatedField<NIFDFHLHMFE>();

	public const int JHBOMEDALLC = 11;

	private uint JOKPFPFAKPL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GIBAHFAHIFM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OLNLJCAOCGA> LIEOKAJOFMA => FIINBLGGCED;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KJDBNLHLKAJ
	{
		get
		{
			return KKDEPCBEDEP;
		}
		set
		{
			KKDEPCBEDEP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EDLDMMMNDDL
	{
		get
		{
			return ONEHOIFKCIG;
		}
		set
		{
			ONEHOIFKCIG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ICJGGDOGGGG
	{
		get
		{
			return KJMFHMAFOMM;
		}
		set
		{
			KJMFHMAFOMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OIDMFJNKAHE => ENFIIANFJOF;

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
	public MapField<uint, JCGKOBHMKAI> NNOABMEPPBB => PPJFKPJODJB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFOCBPNGPFI NDMLNFIJCLI
	{
		get
		{
			return FAMPOOOOBCJ;
		}
		set
		{
			FAMPOOOOBCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FBAAOHLFFIE
	{
		get
		{
			return JIAJJJEHJKN;
		}
		set
		{
			JIAJJJEHJKN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NIFDFHLHMFE> CCJPKCKKBJI => CGEIKAJPBFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LNMOPBOJDAA
	{
		get
		{
			return JOKPFPFAKPL;
		}
		set
		{
			JOKPFPFAKPL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GIBAHFAHIFM Clone()
	{
		return new GIBAHFAHIFM(this);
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
			case 10u:
				FIINBLGGCED.AddEntriesFrom(ref NJLELAOLJLP, DDDFJLDGEFM);
				break;
			case 16u:
				KJDBNLHLKAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EDLDMMMNDDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ICJGGDOGGGG = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
			case 42u:
				ENFIIANFJOF.AddEntriesFrom(ref NJLELAOLJLP, IJMJBINBKND);
				break;
			case 48u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				PPJFKPJODJB.AddEntriesFrom(ref NJLELAOLJLP, PJMEINGCINK);
				break;
			case 66u:
				if (FAMPOOOOBCJ == null)
				{
					NDMLNFIJCLI = new MFOCBPNGPFI();
				}
				NJLELAOLJLP.ReadMessage(NDMLNFIJCLI);
				break;
			case 72u:
				FBAAOHLFFIE = NJLELAOLJLP.ReadBool();
				break;
			case 82u:
				CGEIKAJPBFE.AddEntriesFrom(ref NJLELAOLJLP, MBIIBAKNDOM);
				break;
			case 88u:
				LNMOPBOJDAA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GIBAHFAHIFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FIINBLGGCED.Equals(FAGMGGJEEDO.FIINBLGGCED))
		{
			return false;
		}
		if (KJDBNLHLKAJ != FAGMGGJEEDO.KJDBNLHLKAJ)
		{
			return false;
		}
		if (EDLDMMMNDDL != FAGMGGJEEDO.EDLDMMMNDDL)
		{
			return false;
		}
		if (ICJGGDOGGGG != FAGMGGJEEDO.ICJGGDOGGGG)
		{
			return false;
		}
		if (!ENFIIANFJOF.Equals(FAGMGGJEEDO.ENFIIANFJOF))
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (!NNOABMEPPBB.Equals(FAGMGGJEEDO.NNOABMEPPBB))
		{
			return false;
		}
		if (!object.Equals(NDMLNFIJCLI, FAGMGGJEEDO.NDMLNFIJCLI))
		{
			return false;
		}
		if (FBAAOHLFFIE != FAGMGGJEEDO.FBAAOHLFFIE)
		{
			return false;
		}
		if (!CGEIKAJPBFE.Equals(FAGMGGJEEDO.CGEIKAJPBFE))
		{
			return false;
		}
		if (LNMOPBOJDAA != FAGMGGJEEDO.LNMOPBOJDAA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GIBAHFAHIFM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FIINBLGGCED.GetHashCode();
		if (KJDBNLHLKAJ != 0)
		{
			num ^= KJDBNLHLKAJ.GetHashCode();
		}
		if (EDLDMMMNDDL != 0)
		{
			num ^= EDLDMMMNDDL.GetHashCode();
		}
		if (ICJGGDOGGGG != 0)
		{
			num ^= ICJGGDOGGGG.GetHashCode();
		}
		num ^= ENFIIANFJOF.GetHashCode();
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		num ^= NNOABMEPPBB.GetHashCode();
		if (FAMPOOOOBCJ != null)
		{
			num ^= NDMLNFIJCLI.GetHashCode();
		}
		if (FBAAOHLFFIE)
		{
			num ^= FBAAOHLFFIE.GetHashCode();
		}
		num ^= CGEIKAJPBFE.GetHashCode();
		if (LNMOPBOJDAA != 0)
		{
			num ^= LNMOPBOJDAA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		return Equals(FAGMGGJEEDO as GIBAHFAHIFM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FIINBLGGCED.WriteTo(ref PIDKCNDGKEF, DDDFJLDGEFM);
		if (KJDBNLHLKAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KJDBNLHLKAJ);
		}
		if (EDLDMMMNDDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EDLDMMMNDDL);
		}
		if (ICJGGDOGGGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(ICJGGDOGGGG);
		}
		ENFIIANFJOF.WriteTo(ref PIDKCNDGKEF, IJMJBINBKND);
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		PPJFKPJODJB.WriteTo(ref PIDKCNDGKEF, PJMEINGCINK);
		if (FAMPOOOOBCJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(NDMLNFIJCLI);
		}
		if (FBAAOHLFFIE)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(FBAAOHLFFIE);
		}
		CGEIKAJPBFE.WriteTo(ref PIDKCNDGKEF, MBIIBAKNDOM);
		if (LNMOPBOJDAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(LNMOPBOJDAA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GIBAHFAHIFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		FIINBLGGCED.Add(FAGMGGJEEDO.FIINBLGGCED);
		if (FAGMGGJEEDO.KJDBNLHLKAJ != 0)
		{
			KJDBNLHLKAJ = FAGMGGJEEDO.KJDBNLHLKAJ;
		}
		if (FAGMGGJEEDO.EDLDMMMNDDL != 0)
		{
			EDLDMMMNDDL = FAGMGGJEEDO.EDLDMMMNDDL;
		}
		if (FAGMGGJEEDO.ICJGGDOGGGG != 0)
		{
			ICJGGDOGGGG = FAGMGGJEEDO.ICJGGDOGGGG;
		}
		ENFIIANFJOF.Add(FAGMGGJEEDO.ENFIIANFJOF);
		if (FAGMGGJEEDO.MCECGOJNAPA != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		PPJFKPJODJB.Add(FAGMGGJEEDO.PPJFKPJODJB);
		if (FAGMGGJEEDO.FAMPOOOOBCJ != null)
		{
			if (FAMPOOOOBCJ == null)
			{
				NDMLNFIJCLI = new MFOCBPNGPFI();
			}
			NDMLNFIJCLI.MergeFrom(FAGMGGJEEDO.NDMLNFIJCLI);
		}
		if (FAGMGGJEEDO.FBAAOHLFFIE)
		{
			FBAAOHLFFIE = FAGMGGJEEDO.FBAAOHLFFIE;
		}
		CGEIKAJPBFE.Add(FAGMGGJEEDO.CGEIKAJPBFE);
		if (FAGMGGJEEDO.LNMOPBOJDAA != 0)
		{
			LNMOPBOJDAA = FAGMGGJEEDO.LNMOPBOJDAA;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GIBAHFAHIFM(GIBAHFAHIFM FAGMGGJEEDO)
		: this()
	{
		FIINBLGGCED = FAGMGGJEEDO.FIINBLGGCED.Clone();
		KKDEPCBEDEP = FAGMGGJEEDO.KKDEPCBEDEP;
		ONEHOIFKCIG = FAGMGGJEEDO.ONEHOIFKCIG;
		KJMFHMAFOMM = FAGMGGJEEDO.KJMFHMAFOMM;
		ENFIIANFJOF = FAGMGGJEEDO.ENFIIANFJOF.Clone();
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		PPJFKPJODJB = FAGMGGJEEDO.PPJFKPJODJB.Clone();
		FAMPOOOOBCJ = ((FAGMGGJEEDO.FAMPOOOOBCJ != null) ? FAGMGGJEEDO.FAMPOOOOBCJ.Clone() : null);
		JIAJJJEHJKN = FAGMGGJEEDO.JIAJJJEHJKN;
		CGEIKAJPBFE = FAGMGGJEEDO.CGEIKAJPBFE.Clone();
		JOKPFPFAKPL = FAGMGGJEEDO.JOKPFPFAKPL;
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
	public int CalculateSize()
	{
		int num = 0;
		num += FIINBLGGCED.CalculateSize(DDDFJLDGEFM);
		if (KJDBNLHLKAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJDBNLHLKAJ);
		}
		if (EDLDMMMNDDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDLDMMMNDDL);
		}
		if (ICJGGDOGGGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ICJGGDOGGGG);
		}
		num += ENFIIANFJOF.CalculateSize(IJMJBINBKND);
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		num += PPJFKPJODJB.CalculateSize(PJMEINGCINK);
		if (FAMPOOOOBCJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NDMLNFIJCLI);
		}
		if (FBAAOHLFFIE)
		{
			num += 2;
		}
		num += CGEIKAJPBFE.CalculateSize(MBIIBAKNDOM);
		if (LNMOPBOJDAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LNMOPBOJDAA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
