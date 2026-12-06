using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HEHAKFLNIJG : IMessage<HEHAKFLNIJG>, IMessage, IEquatable<HEHAKFLNIJG>, IDeepCloneable<HEHAKFLNIJG>, IBufferMessage
{
	private static readonly MessageParser<HEHAKFLNIJG> MMNJJHHIGGP = new MessageParser<HEHAKFLNIJG>(() => new HEHAKFLNIJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DOOBCMMNEGD = 1;

	private long GECJFGCMPJG;

	public const int KECNKCNDCIC = 2;

	private int BIPODOEAOFD;

	public const int BLPLAKFCNCO = 3;

	private static readonly FieldCodec<OMJOLDLEBEG> IIAFMFDCJKH = FieldCodec.ForMessage(26u, OMJOLDLEBEG.IDHIIDONIOL);

	private readonly RepeatedField<OMJOLDLEBEG> KLAGOBCNFDL = new RepeatedField<OMJOLDLEBEG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HEHAKFLNIJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IAOOMKHPKAL
	{
		get
		{
			return GECJFGCMPJG;
		}
		set
		{
			GECJFGCMPJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DLPFEINKOFO
	{
		get
		{
			return BIPODOEAOFD;
		}
		set
		{
			BIPODOEAOFD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OMJOLDLEBEG> EGBEIKFJMBO => KLAGOBCNFDL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IAOOMKHPKAL != 0L)
		{
			num ^= IAOOMKHPKAL.GetHashCode();
		}
		if (DLPFEINKOFO != 0)
		{
			num ^= DLPFEINKOFO.GetHashCode();
		}
		num ^= KLAGOBCNFDL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEHAKFLNIJG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HEHAKFLNIJG Clone()
	{
		return new HEHAKFLNIJG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IAOOMKHPKAL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(IAOOMKHPKAL);
		}
		if (DLPFEINKOFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(DLPFEINKOFO);
		}
		KLAGOBCNFDL.WriteTo(ref PIDKCNDGKEF, IIAFMFDCJKH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HEHAKFLNIJG(HEHAKFLNIJG FAGMGGJEEDO)
		: this()
	{
		GECJFGCMPJG = FAGMGGJEEDO.GECJFGCMPJG;
		BIPODOEAOFD = FAGMGGJEEDO.BIPODOEAOFD;
		KLAGOBCNFDL = FAGMGGJEEDO.KLAGOBCNFDL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HEHAKFLNIJG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public int CalculateSize()
	{
		int num = 0;
		if (IAOOMKHPKAL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IAOOMKHPKAL);
		}
		if (DLPFEINKOFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DLPFEINKOFO);
		}
		num += KLAGOBCNFDL.CalculateSize(IIAFMFDCJKH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HEHAKFLNIJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IAOOMKHPKAL != 0L)
			{
				IAOOMKHPKAL = FAGMGGJEEDO.IAOOMKHPKAL;
			}
			if (FAGMGGJEEDO.DLPFEINKOFO != 0)
			{
				DLPFEINKOFO = FAGMGGJEEDO.DLPFEINKOFO;
			}
			KLAGOBCNFDL.Add(FAGMGGJEEDO.KLAGOBCNFDL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				IAOOMKHPKAL = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				DLPFEINKOFO = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				KLAGOBCNFDL.AddEntriesFrom(ref NJLELAOLJLP, IIAFMFDCJKH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HEHAKFLNIJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IAOOMKHPKAL != FAGMGGJEEDO.IAOOMKHPKAL)
		{
			return false;
		}
		if (DLPFEINKOFO != FAGMGGJEEDO.DLPFEINKOFO)
		{
			return false;
		}
		if (!KLAGOBCNFDL.Equals(FAGMGGJEEDO.KLAGOBCNFDL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
