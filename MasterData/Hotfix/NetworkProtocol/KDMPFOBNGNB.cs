using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KDMPFOBNGNB : IMessage<KDMPFOBNGNB>, IMessage, IEquatable<KDMPFOBNGNB>, IDeepCloneable<KDMPFOBNGNB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KDMPFOBNGNB> MMNJJHHIGGP = new MessageParser<KDMPFOBNGNB>(() => new KDMPFOBNGNB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BOKFGIOFBEK = 1;

	private static readonly MapField<uint, AHMLCADFPMC>.Codec IBMCENOFNFA = new MapField<uint, AHMLCADFPMC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AHMLCADFPMC.IDHIIDONIOL), 10u);

	private readonly MapField<uint, AHMLCADFPMC> DDMMCFAHCCD = new MapField<uint, AHMLCADFPMC>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KDMPFOBNGNB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(94);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, AHMLCADFPMC> BFFDDBIAKOO => DDMMCFAHCCD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BFFDDBIAKOO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KDMPFOBNGNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DDMMCFAHCCD.Add(FAGMGGJEEDO.DDMMCFAHCCD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12186u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DDMMCFAHCCD.CalculateSize(IBMCENOFNFA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDMPFOBNGNB(KDMPFOBNGNB FAGMGGJEEDO)
		: this()
	{
		DDMMCFAHCCD = FAGMGGJEEDO.DDMMCFAHCCD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDMPFOBNGNB Clone()
	{
		return new KDMPFOBNGNB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDMPFOBNGNB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDMPFOBNGNB);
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
				DDMMCFAHCCD.AddEntriesFrom(ref NJLELAOLJLP, IBMCENOFNFA);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KDMPFOBNGNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BFFDDBIAKOO.Equals(FAGMGGJEEDO.BFFDDBIAKOO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DDMMCFAHCCD.WriteTo(ref PIDKCNDGKEF, IBMCENOFNFA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
