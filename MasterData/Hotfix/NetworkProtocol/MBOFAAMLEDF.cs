using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MBOFAAMLEDF : IMessage<MBOFAAMLEDF>, IMessage, IEquatable<MBOFAAMLEDF>, IDeepCloneable<MBOFAAMLEDF>, IBufferMessage
{
	private static readonly MessageParser<MBOFAAMLEDF> MMNJJHHIGGP = new MessageParser<MBOFAAMLEDF>(() => new MBOFAAMLEDF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PLCEEJOMEIE = 1;

	private int LKKGOHOCMNJ;

	public const int LABCDAFKDOI = 2;

	private int BBIDLKAOJLP;

	public const int GDEJMKNDLBJ = 3;

	private static readonly FieldCodec<uint> KEIKPIEEIFD = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FKMAPHJNBFE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MBOFAAMLEDF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovItemReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int FGJNLDPGLHB
	{
		get
		{
			return LKKGOHOCMNJ;
		}
		set
		{
			LKKGOHOCMNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ODKBLGEPPDD
	{
		get
		{
			return BBIDLKAOJLP;
		}
		set
		{
			BBIDLKAOJLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PNJDHEGNJDL => FKMAPHJNBFE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBOFAAMLEDF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FGJNLDPGLHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(FGJNLDPGLHB);
		}
		if (ODKBLGEPPDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(ODKBLGEPPDD);
		}
		FKMAPHJNBFE.WriteTo(ref PIDKCNDGKEF, KEIKPIEEIFD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MBOFAAMLEDF(MBOFAAMLEDF FAGMGGJEEDO)
		: this()
	{
		LKKGOHOCMNJ = FAGMGGJEEDO.LKKGOHOCMNJ;
		BBIDLKAOJLP = FAGMGGJEEDO.BBIDLKAOJLP;
		FKMAPHJNBFE = FAGMGGJEEDO.FKMAPHJNBFE.Clone();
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
	public MBOFAAMLEDF Clone()
	{
		return new MBOFAAMLEDF(this);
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
		if (FGJNLDPGLHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FGJNLDPGLHB);
		}
		if (ODKBLGEPPDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ODKBLGEPPDD);
		}
		num += FKMAPHJNBFE.CalculateSize(KEIKPIEEIFD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MBOFAAMLEDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FGJNLDPGLHB != FAGMGGJEEDO.FGJNLDPGLHB)
		{
			return false;
		}
		if (ODKBLGEPPDD != FAGMGGJEEDO.ODKBLGEPPDD)
		{
			return false;
		}
		if (!FKMAPHJNBFE.Equals(FAGMGGJEEDO.FKMAPHJNBFE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MBOFAAMLEDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FGJNLDPGLHB != 0)
			{
				FGJNLDPGLHB = FAGMGGJEEDO.FGJNLDPGLHB;
			}
			if (FAGMGGJEEDO.ODKBLGEPPDD != 0)
			{
				ODKBLGEPPDD = FAGMGGJEEDO.ODKBLGEPPDD;
			}
			FKMAPHJNBFE.Add(FAGMGGJEEDO.FKMAPHJNBFE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				FGJNLDPGLHB = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				ODKBLGEPPDD = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
			case 26u:
				FKMAPHJNBFE.AddEntriesFrom(ref NJLELAOLJLP, KEIKPIEEIFD);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MBOFAAMLEDF()
	{
	}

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
		if (FGJNLDPGLHB != 0)
		{
			num ^= FGJNLDPGLHB.GetHashCode();
		}
		if (ODKBLGEPPDD != 0)
		{
			num ^= ODKBLGEPPDD.GetHashCode();
		}
		num ^= FKMAPHJNBFE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
