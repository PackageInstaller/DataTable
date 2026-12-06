using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IFOKLJIECJB : IMessage<IFOKLJIECJB>, IMessage, IEquatable<IFOKLJIECJB>, IDeepCloneable<IFOKLJIECJB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IFOKLJIECJB> MMNJJHHIGGP = new MessageParser<IFOKLJIECJB>(() => new IFOKLJIECJB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHLPGLMLKEG = 1;

	private uint AFIEKLAFENK;

	public const int FACIPGPJABM = 2;

	private static readonly MapField<uint, LCKPDPCMGEC>.Codec NNADFFAAMGI = new MapField<uint, LCKPDPCMGEC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LCKPDPCMGEC.IDHIIDONIOL), 18u);

	private readonly MapField<uint, LCKPDPCMGEC> CHEKJLJNODP = new MapField<uint, LCKPDPCMGEC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IFOKLJIECJB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(118);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint APCHGALNNDA
	{
		get
		{
			return AFIEKLAFENK;
		}
		set
		{
			AFIEKLAFENK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, LCKPDPCMGEC> KIOODIGHIOJ => CHEKJLJNODP;

	public uint KGGCAEPMFHB()
	{
		return 26086u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (APCHGALNNDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		num += CHEKJLJNODP.CalculateSize(NNADFFAAMGI);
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
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				CHEKJLJNODP.AddEntriesFrom(ref NJLELAOLJLP, NNADFFAAMGI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IFOKLJIECJB Clone()
	{
		return new IFOKLJIECJB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFOKLJIECJB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IFOKLJIECJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (!KIOODIGHIOJ.Equals(FAGMGGJEEDO.KIOODIGHIOJ))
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
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		num ^= KIOODIGHIOJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IFOKLJIECJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.APCHGALNNDA != 0)
			{
				APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
			}
			CHEKJLJNODP.Add(FAGMGGJEEDO.CHEKJLJNODP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFOKLJIECJB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		CHEKJLJNODP.WriteTo(ref PIDKCNDGKEF, NNADFFAAMGI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFOKLJIECJB(IFOKLJIECJB FAGMGGJEEDO)
		: this()
	{
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		CHEKJLJNODP = FAGMGGJEEDO.CHEKJLJNODP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
