using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ILIOJLGNOKH : IMessage<ILIOJLGNOKH>, IMessage, IEquatable<ILIOJLGNOKH>, IDeepCloneable<ILIOJLGNOKH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ILIOJLGNOKH> MMNJJHHIGGP = new MessageParser<ILIOJLGNOKH>(() => new ILIOJLGNOKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HKGONCNMPOL = 1;

	private static readonly MapField<uint, bool>.Codec ECAEFIABGGA = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<uint, bool> PCFHKGJOMKK = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ILIOJLGNOKH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandRoomReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> GLHDHIHJKHJ => PCFHKGJOMKK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GLHDHIHJKHJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ILIOJLGNOKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PCFHKGJOMKK.Add(FAGMGGJEEDO.PCFHKGJOMKK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ILIOJLGNOKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GLHDHIHJKHJ.Equals(FAGMGGJEEDO.GLHDHIHJKHJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PCFHKGJOMKK.CalculateSize(ECAEFIABGGA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				PCFHKGJOMKK.AddEntriesFrom(ref NJLELAOLJLP, ECAEFIABGGA);
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10932u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILIOJLGNOKH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PCFHKGJOMKK.WriteTo(ref PIDKCNDGKEF, ECAEFIABGGA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILIOJLGNOKH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILIOJLGNOKH(ILIOJLGNOKH FAGMGGJEEDO)
		: this()
	{
		PCFHKGJOMKK = FAGMGGJEEDO.PCFHKGJOMKK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public ILIOJLGNOKH Clone()
	{
		return new ILIOJLGNOKH(this);
	}
}
