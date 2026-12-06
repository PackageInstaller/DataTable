using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KKGDMPALLHC : IMessage<KKGDMPALLHC>, IMessage, IEquatable<KKGDMPALLHC>, IDeepCloneable<KKGDMPALLHC>, IBufferMessage
{
	private static readonly MessageParser<KKGDMPALLHC> MMNJJHHIGGP = new MessageParser<KKGDMPALLHC>(() => new KKGDMPALLHC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OAGMJJIGLHF = 1;

	private uint EMPOALIKOMG;

	public const int GGKFBHKANLA = 2;

	private int ANIGEPFCIAD;

	public const int NHHODFNMDPI = 3;

	private static readonly FieldCodec<GAKNPFGHLGO> CBIGNJJADLD = FieldCodec.ForMessage(26u, GAKNPFGHLGO.IDHIIDONIOL);

	private readonly RepeatedField<GAKNPFGHLGO> MOGOBOFNLAN = new RepeatedField<GAKNPFGHLGO>();

	public const int IGGALKGAMOC = 4;

	private static readonly FieldCodec<uint> AKCBLNCEMFE = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GKMOOLOHGMG = new RepeatedField<uint>();

	public const int PIDJJBIPFMN = 5;

	private uint BCJMBGJJONN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KKGDMPALLHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(31);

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GAKNPFGHLGO> KNNLEEGHJAI => MOGOBOFNLAN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BALIKGGOJDH => GKMOOLOHGMG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FAPPEIDIHBH
	{
		get
		{
			return BCJMBGJJONN;
		}
		set
		{
			BCJMBGJJONN = value;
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(CBLHHMLLKCE);
		}
		MOGOBOFNLAN.WriteTo(ref PIDKCNDGKEF, CBIGNJJADLD);
		GKMOOLOHGMG.WriteTo(ref PIDKCNDGKEF, AKCBLNCEMFE);
		if (FAPPEIDIHBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FAPPEIDIHBH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKGDMPALLHC(KKGDMPALLHC FAGMGGJEEDO)
		: this()
	{
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		MOGOBOFNLAN = FAGMGGJEEDO.MOGOBOFNLAN.Clone();
		GKMOOLOHGMG = FAGMGGJEEDO.GKMOOLOHGMG.Clone();
		BCJMBGJJONN = FAGMGGJEEDO.BCJMBGJJONN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKGDMPALLHC Clone()
	{
		return new KKGDMPALLHC(this);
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
			case 8u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				MOGOBOFNLAN.AddEntriesFrom(ref NJLELAOLJLP, CBIGNJJADLD);
				break;
			case 32u:
			case 34u:
				GKMOOLOHGMG.AddEntriesFrom(ref NJLELAOLJLP, AKCBLNCEMFE);
				break;
			case 40u:
				FAPPEIDIHBH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KKGDMPALLHC FAGMGGJEEDO)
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
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!MOGOBOFNLAN.Equals(FAGMGGJEEDO.MOGOBOFNLAN))
		{
			return false;
		}
		if (!GKMOOLOHGMG.Equals(FAGMGGJEEDO.GKMOOLOHGMG))
		{
			return false;
		}
		if (FAPPEIDIHBH != FAGMGGJEEDO.FAPPEIDIHBH)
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
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= MOGOBOFNLAN.GetHashCode();
		num ^= GKMOOLOHGMG.GetHashCode();
		if (FAPPEIDIHBH != 0)
		{
			num ^= FAPPEIDIHBH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKGDMPALLHC()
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
	public void MergeFrom(KKGDMPALLHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			MOGOBOFNLAN.Add(FAGMGGJEEDO.MOGOBOFNLAN);
			GKMOOLOHGMG.Add(FAGMGGJEEDO.GKMOOLOHGMG);
			if (FAGMGGJEEDO.FAPPEIDIHBH != 0)
			{
				FAPPEIDIHBH = FAGMGGJEEDO.FAPPEIDIHBH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CBLHHMLLKCE);
		}
		num += MOGOBOFNLAN.CalculateSize(CBIGNJJADLD);
		num += GKMOOLOHGMG.CalculateSize(AKCBLNCEMFE);
		if (FAPPEIDIHBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAPPEIDIHBH);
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
		return Equals(FAGMGGJEEDO as KKGDMPALLHC);
	}
}
