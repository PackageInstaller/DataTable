using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LMINNHHJCFP : IMessage<LMINNHHJCFP>, IMessage, IEquatable<LMINNHHJCFP>, IDeepCloneable<LMINNHHJCFP>, IBufferMessage
{
	private static readonly MessageParser<LMINNHHJCFP> MMNJJHHIGGP = new MessageParser<LMINNHHJCFP>(() => new LMINNHHJCFP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JFLDBILHIJC = 1;

	private static readonly FieldCodec<uint> BJFCGCBLEPM = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> HOGKLDIBEMB = new RepeatedField<uint>();

	public const int MJLCDAEADMD = 2;

	private uint OKKGMDFAENL;

	public const int DOFLAIIDNPH = 3;

	private uint EMHDJOAKACI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LMINNHHJCFP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NDHDOOMPOGJ => HOGKLDIBEMB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OPLJIBBDCDE
	{
		get
		{
			return OKKGMDFAENL;
		}
		set
		{
			OKKGMDFAENL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MFBBLNDDNGC
	{
		get
		{
			return EMHDJOAKACI;
		}
		set
		{
			EMHDJOAKACI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LMINNHHJCFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HOGKLDIBEMB.Equals(FAGMGGJEEDO.HOGKLDIBEMB))
		{
			return false;
		}
		if (OPLJIBBDCDE != FAGMGGJEEDO.OPLJIBBDCDE)
		{
			return false;
		}
		if (MFBBLNDDNGC != FAGMGGJEEDO.MFBBLNDDNGC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMINNHHJCFP(LMINNHHJCFP FAGMGGJEEDO)
		: this()
	{
		HOGKLDIBEMB = FAGMGGJEEDO.HOGKLDIBEMB.Clone();
		OKKGMDFAENL = FAGMGGJEEDO.OKKGMDFAENL;
		EMHDJOAKACI = FAGMGGJEEDO.EMHDJOAKACI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMINNHHJCFP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LMINNHHJCFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HOGKLDIBEMB.Add(FAGMGGJEEDO.HOGKLDIBEMB);
			if (FAGMGGJEEDO.OPLJIBBDCDE != 0)
			{
				OPLJIBBDCDE = FAGMGGJEEDO.OPLJIBBDCDE;
			}
			if (FAGMGGJEEDO.MFBBLNDDNGC != 0)
			{
				MFBBLNDDNGC = FAGMGGJEEDO.MFBBLNDDNGC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMINNHHJCFP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HOGKLDIBEMB.GetHashCode();
		if (OPLJIBBDCDE != 0)
		{
			num ^= OPLJIBBDCDE.GetHashCode();
		}
		if (MFBBLNDDNGC != 0)
		{
			num ^= MFBBLNDDNGC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMINNHHJCFP Clone()
	{
		return new LMINNHHJCFP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HOGKLDIBEMB.CalculateSize(BJFCGCBLEPM);
		if (OPLJIBBDCDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPLJIBBDCDE);
		}
		if (MFBBLNDDNGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBBLNDDNGC);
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
			case 10u:
				HOGKLDIBEMB.AddEntriesFrom(ref NJLELAOLJLP, BJFCGCBLEPM);
				break;
			case 16u:
				OPLJIBBDCDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MFBBLNDDNGC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HOGKLDIBEMB.WriteTo(ref PIDKCNDGKEF, BJFCGCBLEPM);
		if (OPLJIBBDCDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OPLJIBBDCDE);
		}
		if (MFBBLNDDNGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MFBBLNDDNGC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
