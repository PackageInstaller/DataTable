using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AIFLOBFCICA : IMessage<AIFLOBFCICA>, IMessage, IEquatable<AIFLOBFCICA>, IDeepCloneable<AIFLOBFCICA>, IBufferMessage
{
	private static readonly MessageParser<AIFLOBFCICA> MMNJJHHIGGP = new MessageParser<AIFLOBFCICA>(() => new AIFLOBFCICA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int PMAAPNJJNGE = 3;

	private long OBDNOOOCDFE;

	public const int NPLDFFLMEFO = 4;

	private static readonly FieldCodec<MFGKAOKKJKG> OOKFEIHPHHG = FieldCodec.ForMessage(34u, MFGKAOKKJKG.IDHIIDONIOL);

	private readonly RepeatedField<MFGKAOKKJKG> FLFFCKCJLNN = new RepeatedField<MFGKAOKKJKG>();

	public const int MPIADACEHCM = 5;

	private static readonly FieldCodec<CAEGLBFAMDG> NEGIIFJOLAK = FieldCodec.ForMessage(42u, CAEGLBFAMDG.IDHIIDONIOL);

	private readonly RepeatedField<CAEGLBFAMDG> ODOLCDCMPEA = new RepeatedField<CAEGLBFAMDG>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AIFLOBFCICA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(14);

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MFGKAOKKJKG> AKPBPMDOOCA => FLFFCKCJLNN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CAEGLBFAMDG> IBIIFDICNLL => ODOLCDCMPEA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIFLOBFCICA Clone()
	{
		return new AIFLOBFCICA(this);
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
		num ^= FLFFCKCJLNN.GetHashCode();
		num ^= ODOLCDCMPEA.GetHashCode();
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
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JOGLHHDALBE = NJLELAOLJLP.ReadInt64();
				break;
			case 34u:
				FLFFCKCJLNN.AddEntriesFrom(ref NJLELAOLJLP, OOKFEIHPHHG);
				break;
			case 42u:
				ODOLCDCMPEA.AddEntriesFrom(ref NJLELAOLJLP, NEGIIFJOLAK);
				break;
			}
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
		num += FLFFCKCJLNN.CalculateSize(OOKFEIHPHHG);
		num += ODOLCDCMPEA.CalculateSize(NEGIIFJOLAK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AIFLOBFCICA FAGMGGJEEDO)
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
		if (!FLFFCKCJLNN.Equals(FAGMGGJEEDO.FLFFCKCJLNN))
		{
			return false;
		}
		if (!ODOLCDCMPEA.Equals(FAGMGGJEEDO.ODOLCDCMPEA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIFLOBFCICA(AIFLOBFCICA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		OBDNOOOCDFE = FAGMGGJEEDO.OBDNOOOCDFE;
		FLFFCKCJLNN = FAGMGGJEEDO.FLFFCKCJLNN.Clone();
		ODOLCDCMPEA = FAGMGGJEEDO.ODOLCDCMPEA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIFLOBFCICA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AIFLOBFCICA FAGMGGJEEDO)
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
			FLFFCKCJLNN.Add(FAGMGGJEEDO.FLFFCKCJLNN);
			ODOLCDCMPEA.Add(FAGMGGJEEDO.ODOLCDCMPEA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIFLOBFCICA);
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
		FLFFCKCJLNN.WriteTo(ref PIDKCNDGKEF, OOKFEIHPHHG);
		ODOLCDCMPEA.WriteTo(ref PIDKCNDGKEF, NEGIIFJOLAK);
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
