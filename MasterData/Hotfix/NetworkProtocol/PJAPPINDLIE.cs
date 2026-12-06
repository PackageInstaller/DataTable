using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PJAPPINDLIE : IMessage<PJAPPINDLIE>, IMessage, IEquatable<PJAPPINDLIE>, IDeepCloneable<PJAPPINDLIE>, IBufferMessage
{
	private static readonly MessageParser<PJAPPINDLIE> MMNJJHHIGGP = new MessageParser<PJAPPINDLIE>(() => new PJAPPINDLIE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NPODHDAMNOI = 3;

	private static readonly MapField<uint, FAKFJMABKGD>.Codec FMBELPDPJDJ = new MapField<uint, FAKFJMABKGD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FAKFJMABKGD.IDHIIDONIOL), 26u);

	private readonly MapField<uint, FAKFJMABKGD> HMIBAMICFIK = new MapField<uint, FAKFJMABKGD>();

	public const int EHFHBPKCAJI = 9;

	private uint KPBNBIJJPFD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PJAPPINDLIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LoungeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, FAKFJMABKGD> KMOADEHGHGO => HMIBAMICFIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NLKNPEBCMBB
	{
		get
		{
			return KPBNBIJJPFD;
		}
		set
		{
			KPBNBIJJPFD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HMIBAMICFIK.WriteTo(ref PIDKCNDGKEF, FMBELPDPJDJ);
		if (NLKNPEBCMBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NLKNPEBCMBB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PJAPPINDLIE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PJAPPINDLIE(PJAPPINDLIE FAGMGGJEEDO)
		: this()
	{
		HMIBAMICFIK = FAGMGGJEEDO.HMIBAMICFIK.Clone();
		KPBNBIJJPFD = FAGMGGJEEDO.KPBNBIJJPFD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PJAPPINDLIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KMOADEHGHGO.Equals(FAGMGGJEEDO.KMOADEHGHGO))
		{
			return false;
		}
		if (NLKNPEBCMBB != FAGMGGJEEDO.NLKNPEBCMBB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 26u:
				HMIBAMICFIK.AddEntriesFrom(ref NJLELAOLJLP, FMBELPDPJDJ);
				break;
			case 72u:
				NLKNPEBCMBB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HMIBAMICFIK.CalculateSize(FMBELPDPJDJ);
		if (NLKNPEBCMBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLKNPEBCMBB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PJAPPINDLIE Clone()
	{
		return new PJAPPINDLIE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KMOADEHGHGO.GetHashCode();
		if (NLKNPEBCMBB != 0)
		{
			num ^= NLKNPEBCMBB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PJAPPINDLIE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PJAPPINDLIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HMIBAMICFIK.Add(FAGMGGJEEDO.HMIBAMICFIK);
			if (FAGMGGJEEDO.NLKNPEBCMBB != 0)
			{
				NLKNPEBCMBB = FAGMGGJEEDO.NLKNPEBCMBB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
