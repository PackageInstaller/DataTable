using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FFMKCHHLDGJ : IMessage<FFMKCHHLDGJ>, IMessage, IEquatable<FFMKCHHLDGJ>, IDeepCloneable<FFMKCHHLDGJ>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class BGMGLENLANC
	{
		public enum INJOLAKKPMP
		{
			[OriginalName("Buff")]
			Buff,
			[OriginalName("Route")]
			Route
		}
	}

	private static readonly MessageParser<FFMKCHHLDGJ> MMNJJHHIGGP = new MessageParser<FFMKCHHLDGJ>(() => new FFMKCHHLDGJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GGFLONMNMFC = 1;

	private BGMGLENLANC.INJOLAKKPMP CKODECENGKI;

	public const int JAKGCPPDEKM = 2;

	private static readonly FieldCodec<HJLOMHGHACH.FNJJJBEMOAE.CCMGJNFIAAL> ABBGDHOIOIM = FieldCodec.ForMessage(18u, HJLOMHGHACH.FNJJJBEMOAE.CCMGJNFIAAL.IDHIIDONIOL);

	private readonly RepeatedField<HJLOMHGHACH.FNJJJBEMOAE.CCMGJNFIAAL> JEEEEHNIMLB = new RepeatedField<HJLOMHGHACH.FNJJJBEMOAE.CCMGJNFIAAL>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FFMKCHHLDGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BGMGLENLANC.INJOLAKKPMP ILHJJCKDBCP
	{
		get
		{
			return CKODECENGKI;
		}
		set
		{
			CKODECENGKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HJLOMHGHACH.FNJJJBEMOAE.CCMGJNFIAAL> IBPMKGLKAGO => JEEEEHNIMLB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ILHJJCKDBCP != BGMGLENLANC.INJOLAKKPMP.Buff)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ILHJJCKDBCP);
		}
		num += JEEEEHNIMLB.CalculateSize(ABBGDHOIOIM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FFMKCHHLDGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ILHJJCKDBCP != FAGMGGJEEDO.ILHJJCKDBCP)
		{
			return false;
		}
		if (!JEEEEHNIMLB.Equals(FAGMGGJEEDO.JEEEEHNIMLB))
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
		if (ILHJJCKDBCP != BGMGLENLANC.INJOLAKKPMP.Buff)
		{
			num ^= ILHJJCKDBCP.GetHashCode();
		}
		num ^= JEEEEHNIMLB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFMKCHHLDGJ(FFMKCHHLDGJ FAGMGGJEEDO)
		: this()
	{
		CKODECENGKI = FAGMGGJEEDO.CKODECENGKI;
		JEEEEHNIMLB = FAGMGGJEEDO.JEEEEHNIMLB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ILHJJCKDBCP != BGMGLENLANC.INJOLAKKPMP.Buff)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)ILHJJCKDBCP);
		}
		JEEEEHNIMLB.WriteTo(ref PIDKCNDGKEF, ABBGDHOIOIM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(FFMKCHHLDGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ILHJJCKDBCP != BGMGLENLANC.INJOLAKKPMP.Buff)
			{
				ILHJJCKDBCP = FAGMGGJEEDO.ILHJJCKDBCP;
			}
			JEEEEHNIMLB.Add(FAGMGGJEEDO.JEEEEHNIMLB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFMKCHHLDGJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFMKCHHLDGJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FFMKCHHLDGJ Clone()
	{
		return new FFMKCHHLDGJ(this);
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
				ILHJJCKDBCP = (BGMGLENLANC.INJOLAKKPMP)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				JEEEEHNIMLB.AddEntriesFrom(ref NJLELAOLJLP, ABBGDHOIOIM);
				break;
			}
		}
	}
}
