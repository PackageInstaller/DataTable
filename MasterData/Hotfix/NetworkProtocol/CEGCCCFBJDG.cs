using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CEGCCCFBJDG : IMessage<CEGCCCFBJDG>, IMessage, IEquatable<CEGCCCFBJDG>, IDeepCloneable<CEGCCCFBJDG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CEGCCCFBJDG> MMNJJHHIGGP = new MessageParser<CEGCCCFBJDG>(() => new CEGCCCFBJDG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MPEHCKCOKNB = 1;

	private static readonly MapField<uint, LAONMGCHOKP>.Codec PELFFNKOGMP = new MapField<uint, LAONMGCHOKP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LAONMGCHOKP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, LAONMGCHOKP> JACONJNDPCL = new MapField<uint, LAONMGCHOKP>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CEGCCCFBJDG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, LAONMGCHOKP> NKOAIOIFDGG => JACONJNDPCL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEGCCCFBJDG(CEGCCCFBJDG FAGMGGJEEDO)
		: this()
	{
		JACONJNDPCL = FAGMGGJEEDO.JACONJNDPCL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CEGCCCFBJDG Clone()
	{
		return new CEGCCCFBJDG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 12509u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += JACONJNDPCL.CalculateSize(PELFFNKOGMP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				JACONJNDPCL.AddEntriesFrom(ref NJLELAOLJLP, PELFFNKOGMP);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEGCCCFBJDG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NKOAIOIFDGG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CEGCCCFBJDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JACONJNDPCL.Add(FAGMGGJEEDO.JACONJNDPCL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JACONJNDPCL.WriteTo(ref PIDKCNDGKEF, PELFFNKOGMP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CEGCCCFBJDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NKOAIOIFDGG.Equals(FAGMGGJEEDO.NKOAIOIFDGG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEGCCCFBJDG);
	}
}
