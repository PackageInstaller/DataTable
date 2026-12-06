using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PBBHFOOBACP : IMessage<PBBHFOOBACP>, IMessage, IEquatable<PBBHFOOBACP>, IDeepCloneable<PBBHFOOBACP>, IBufferMessage
{
	private static readonly MessageParser<PBBHFOOBACP> MMNJJHHIGGP = new MessageParser<PBBHFOOBACP>(() => new PBBHFOOBACP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int PMAAPNJJNGE = 3;

	private long OBDNOOOCDFE;

	public const int FEFNOIHIMIH = 4;

	private long ILEPBFECLBB;

	public const int NPLDFFLMEFO = 5;

	private static readonly FieldCodec<LMKEDNLDINO> OOKFEIHPHHG = FieldCodec.ForMessage(42u, LMKEDNLDINO.IDHIIDONIOL);

	private readonly RepeatedField<LMKEDNLDINO> FLFFCKCJLNN = new RepeatedField<LMKEDNLDINO>();

	public const int HADMFKBMKDE = 6;

	private static readonly MapField<uint, uint>.Codec MJMIDCMGMPP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> ENGFOOBHNAJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PBBHFOOBACP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long JOGLHHDALBE
	{
		get
		{
			return OBDNOOOCDFE;
		}
		set
		{
			OBDNOOOCDFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FHDHKCANPLA
	{
		get
		{
			return ILEPBFECLBB;
		}
		set
		{
			ILEPBFECLBB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LMKEDNLDINO> AKPBPMDOOCA => FLFFCKCJLNN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CNNNEEAJGLD => ENGFOOBHNAJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBBHFOOBACP Clone()
	{
		return new PBBHFOOBACP(this);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JOGLHHDALBE = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				FHDHKCANPLA = NJLELAOLJLP.ReadInt64();
				break;
			case 42u:
				FLFFCKCJLNN.AddEntriesFrom(ref NJLELAOLJLP, OOKFEIHPHHG);
				break;
			case 50u:
				ENGFOOBHNAJ.AddEntriesFrom(ref NJLELAOLJLP, MJMIDCMGMPP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PBBHFOOBACP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
			{
				MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
			}
			if (FAGMGGJEEDO.JOGLHHDALBE != 0L)
			{
				JOGLHHDALBE = FAGMGGJEEDO.JOGLHHDALBE;
			}
			if (FAGMGGJEEDO.FHDHKCANPLA != 0L)
			{
				FHDHKCANPLA = FAGMGGJEEDO.FHDHKCANPLA;
			}
			FLFFCKCJLNN.Add(FAGMGGJEEDO.FLFFCKCJLNN);
			ENGFOOBHNAJ.Add(FAGMGGJEEDO.ENGFOOBHNAJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PBBHFOOBACP FAGMGGJEEDO)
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
		if (JOGLHHDALBE != FAGMGGJEEDO.JOGLHHDALBE)
		{
			return false;
		}
		if (FHDHKCANPLA != FAGMGGJEEDO.FHDHKCANPLA)
		{
			return false;
		}
		if (!FLFFCKCJLNN.Equals(FAGMGGJEEDO.FLFFCKCJLNN))
		{
			return false;
		}
		if (!CNNNEEAJGLD.Equals(FAGMGGJEEDO.CNNNEEAJGLD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBBHFOOBACP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBBHFOOBACP()
	{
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
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (JOGLHHDALBE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(JOGLHHDALBE);
		}
		if (FHDHKCANPLA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(FHDHKCANPLA);
		}
		FLFFCKCJLNN.WriteTo(ref PIDKCNDGKEF, OOKFEIHPHHG);
		ENGFOOBHNAJ.WriteTo(ref PIDKCNDGKEF, MJMIDCMGMPP);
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
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (JOGLHHDALBE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JOGLHHDALBE);
		}
		if (FHDHKCANPLA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FHDHKCANPLA);
		}
		num += FLFFCKCJLNN.CalculateSize(OOKFEIHPHHG);
		num += ENGFOOBHNAJ.CalculateSize(MJMIDCMGMPP);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBBHFOOBACP(PBBHFOOBACP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		OBDNOOOCDFE = FAGMGGJEEDO.OBDNOOOCDFE;
		ILEPBFECLBB = FAGMGGJEEDO.ILEPBFECLBB;
		FLFFCKCJLNN = FAGMGGJEEDO.FLFFCKCJLNN.Clone();
		ENGFOOBHNAJ = FAGMGGJEEDO.ENGFOOBHNAJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (JOGLHHDALBE != 0L)
		{
			num ^= JOGLHHDALBE.GetHashCode();
		}
		if (FHDHKCANPLA != 0L)
		{
			num ^= FHDHKCANPLA.GetHashCode();
		}
		num ^= FLFFCKCJLNN.GetHashCode();
		num ^= CNNNEEAJGLD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
