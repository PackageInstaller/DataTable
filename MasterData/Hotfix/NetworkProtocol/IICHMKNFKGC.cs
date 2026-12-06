using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IICHMKNFKGC : IMessage<IICHMKNFKGC>, IMessage, IEquatable<IICHMKNFKGC>, IDeepCloneable<IICHMKNFKGC>, IBufferMessage
{
	private static readonly MessageParser<IICHMKNFKGC> MMNJJHHIGGP = new MessageParser<IICHMKNFKGC>(() => new IICHMKNFKGC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FJNJKDADEAE = 1;

	private uint KKAKCLEMALF;

	public const int BIPLNLMPMMC = 2;

	private static readonly MapField<uint, KBKDCPKCMCA>.Codec NHBHANAENFB = new MapField<uint, KBKDCPKCMCA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KBKDCPKCMCA.IDHIIDONIOL), 18u);

	private readonly MapField<uint, KBKDCPKCMCA> POMIHHOEPEB = new MapField<uint, KBKDCPKCMCA>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IICHMKNFKGC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(28);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NLMMHHLJCED
	{
		get
		{
			return KKAKCLEMALF;
		}
		set
		{
			KKAKCLEMALF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, KBKDCPKCMCA> EOGOGNBFFAG => POMIHHOEPEB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLMMHHLJCED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLMMHHLJCED);
		}
		POMIHHOEPEB.WriteTo(ref PIDKCNDGKEF, NHBHANAENFB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IICHMKNFKGC(IICHMKNFKGC FAGMGGJEEDO)
		: this()
	{
		KKAKCLEMALF = FAGMGGJEEDO.KKAKCLEMALF;
		POMIHHOEPEB = FAGMGGJEEDO.POMIHHOEPEB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IICHMKNFKGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLMMHHLJCED != 0)
			{
				NLMMHHLJCED = FAGMGGJEEDO.NLMMHHLJCED;
			}
			POMIHHOEPEB.Add(FAGMGGJEEDO.POMIHHOEPEB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IICHMKNFKGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLMMHHLJCED != FAGMGGJEEDO.NLMMHHLJCED)
		{
			return false;
		}
		if (!EOGOGNBFFAG.Equals(FAGMGGJEEDO.EOGOGNBFFAG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLMMHHLJCED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLMMHHLJCED);
		}
		num += POMIHHOEPEB.CalculateSize(NHBHANAENFB);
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
				NLMMHHLJCED = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				POMIHHOEPEB.AddEntriesFrom(ref NJLELAOLJLP, NHBHANAENFB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IICHMKNFKGC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLMMHHLJCED != 0)
		{
			num ^= NLMMHHLJCED.GetHashCode();
		}
		num ^= EOGOGNBFFAG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IICHMKNFKGC Clone()
	{
		return new IICHMKNFKGC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IICHMKNFKGC()
	{
	}
}
