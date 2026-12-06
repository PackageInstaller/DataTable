using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NKFIILJOLHB : IMessage<NKFIILJOLHB>, IMessage, IEquatable<NKFIILJOLHB>, IDeepCloneable<NKFIILJOLHB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NKFIILJOLHB> MMNJJHHIGGP = new MessageParser<NKFIILJOLHB>(() => new NKFIILJOLHB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHLKDPGMAHI = 1;

	private static readonly FieldCodec<uint> FKOAJMDEGIL = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> DBENKPOMKOJ = new RepeatedField<uint>();

	public const int HABMFFKBJLH = 2;

	private static readonly MapField<uint, FEGLFGINAAH>.Codec JDIPGHCBMNO = new MapField<uint, FEGLFGINAAH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FEGLFGINAAH.IDHIIDONIOL), 18u);

	private readonly MapField<uint, FEGLFGINAAH> AHLNGMCKFEC = new MapField<uint, FEGLFGINAAH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NKFIILJOLHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(52);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public RepeatedField<uint> IMJICCAEKHP => DBENKPOMKOJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, FEGLFGINAAH> IELGFHKONKJ => AHLNGMCKFEC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NKFIILJOLHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DBENKPOMKOJ.Equals(FAGMGGJEEDO.DBENKPOMKOJ))
		{
			return false;
		}
		if (!IELGFHKONKJ.Equals(FAGMGGJEEDO.IELGFHKONKJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKFIILJOLHB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += DBENKPOMKOJ.CalculateSize(FKOAJMDEGIL);
		num += AHLNGMCKFEC.CalculateSize(JDIPGHCBMNO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKFIILJOLHB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	public uint KGGCAEPMFHB()
	{
		return 26040u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DBENKPOMKOJ.WriteTo(ref PIDKCNDGKEF, FKOAJMDEGIL);
		AHLNGMCKFEC.WriteTo(ref PIDKCNDGKEF, JDIPGHCBMNO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NKFIILJOLHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DBENKPOMKOJ.Add(FAGMGGJEEDO.DBENKPOMKOJ);
			AHLNGMCKFEC.Add(FAGMGGJEEDO.AHLNGMCKFEC);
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
			case 10u:
				DBENKPOMKOJ.AddEntriesFrom(ref NJLELAOLJLP, FKOAJMDEGIL);
				break;
			case 18u:
				AHLNGMCKFEC.AddEntriesFrom(ref NJLELAOLJLP, JDIPGHCBMNO);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DBENKPOMKOJ.GetHashCode();
		num ^= IELGFHKONKJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKFIILJOLHB(NKFIILJOLHB FAGMGGJEEDO)
		: this()
	{
		DBENKPOMKOJ = FAGMGGJEEDO.DBENKPOMKOJ.Clone();
		AHLNGMCKFEC = FAGMGGJEEDO.AHLNGMCKFEC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKFIILJOLHB Clone()
	{
		return new NKFIILJOLHB(this);
	}
}
