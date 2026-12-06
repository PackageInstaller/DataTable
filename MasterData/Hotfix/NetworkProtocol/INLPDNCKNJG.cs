using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class INLPDNCKNJG : IMessage<INLPDNCKNJG>, IMessage, IEquatable<INLPDNCKNJG>, IDeepCloneable<INLPDNCKNJG>, IBufferMessage
{
	private static readonly MessageParser<INLPDNCKNJG> MMNJJHHIGGP = new MessageParser<INLPDNCKNJG>(() => new INLPDNCKNJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JPKIIKCJGGM = 1;

	private uint KCLLJLLJJHD;

	public const int NFICPOANFLC = 2;

	private string OELJCGKFBPI = "";

	public const int OLFJFEPIEDJ = 3;

	private static readonly FieldCodec<uint> KMHKJILKGAG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ACJEFEGGNED = new RepeatedField<uint>();

	public const int NGDJDPBNHGF = 4;

	private static readonly FieldCodec<uint> HLBIGMABPGH = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> EEEEIMCDPMM = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<INLPDNCKNJG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(102);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBCEBEABDII
	{
		get
		{
			return KCLLJLLJJHD;
		}
		set
		{
			KCLLJLLJJHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string BKAPDJGGEMB
	{
		get
		{
			return OELJCGKFBPI;
		}
		set
		{
			OELJCGKFBPI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AIHNOHMJAKL => ACJEFEGGNED;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> HJOGLANPGLD => EEEEIMCDPMM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public INLPDNCKNJG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBCEBEABDII != 0)
		{
			num ^= OBCEBEABDII.GetHashCode();
		}
		if (BKAPDJGGEMB.Length != 0)
		{
			num ^= BKAPDJGGEMB.GetHashCode();
		}
		num ^= ACJEFEGGNED.GetHashCode();
		num ^= EEEEIMCDPMM.GetHashCode();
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
		if (OBCEBEABDII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBCEBEABDII);
		}
		if (BKAPDJGGEMB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BKAPDJGGEMB);
		}
		ACJEFEGGNED.WriteTo(ref PIDKCNDGKEF, KMHKJILKGAG);
		EEEEIMCDPMM.WriteTo(ref PIDKCNDGKEF, HLBIGMABPGH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INLPDNCKNJG);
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
		if (OBCEBEABDII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCEBEABDII);
		}
		if (BKAPDJGGEMB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BKAPDJGGEMB);
		}
		num += ACJEFEGGNED.CalculateSize(KMHKJILKGAG);
		num += EEEEIMCDPMM.CalculateSize(HLBIGMABPGH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public bool Equals(INLPDNCKNJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBCEBEABDII != FAGMGGJEEDO.OBCEBEABDII)
		{
			return false;
		}
		if (BKAPDJGGEMB != FAGMGGJEEDO.BKAPDJGGEMB)
		{
			return false;
		}
		if (!ACJEFEGGNED.Equals(FAGMGGJEEDO.ACJEFEGGNED))
		{
			return false;
		}
		if (!EEEEIMCDPMM.Equals(FAGMGGJEEDO.EEEEIMCDPMM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public INLPDNCKNJG(INLPDNCKNJG FAGMGGJEEDO)
		: this()
	{
		KCLLJLLJJHD = FAGMGGJEEDO.KCLLJLLJJHD;
		OELJCGKFBPI = FAGMGGJEEDO.OELJCGKFBPI;
		ACJEFEGGNED = FAGMGGJEEDO.ACJEFEGGNED.Clone();
		EEEEIMCDPMM = FAGMGGJEEDO.EEEEIMCDPMM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public INLPDNCKNJG Clone()
	{
		return new INLPDNCKNJG(this);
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
				OBCEBEABDII = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BKAPDJGGEMB = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				ACJEFEGGNED.AddEntriesFrom(ref NJLELAOLJLP, KMHKJILKGAG);
				break;
			case 32u:
			case 34u:
				EEEEIMCDPMM.AddEntriesFrom(ref NJLELAOLJLP, HLBIGMABPGH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(INLPDNCKNJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBCEBEABDII != 0)
			{
				OBCEBEABDII = FAGMGGJEEDO.OBCEBEABDII;
			}
			if (FAGMGGJEEDO.BKAPDJGGEMB.Length != 0)
			{
				BKAPDJGGEMB = FAGMGGJEEDO.BKAPDJGGEMB;
			}
			ACJEFEGGNED.Add(FAGMGGJEEDO.ACJEFEGGNED);
			EEEEIMCDPMM.Add(FAGMGGJEEDO.EEEEIMCDPMM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
