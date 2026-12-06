using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CGFNMPNMLHI : IMessage<CGFNMPNMLHI>, IMessage, IEquatable<CGFNMPNMLHI>, IDeepCloneable<CGFNMPNMLHI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CGFNMPNMLHI> MMNJJHHIGGP = new MessageParser<CGFNMPNMLHI>(() => new CGFNMPNMLHI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DEFDLEIEMFO = 1;

	private static readonly MapField<ulong, long>.Codec MHCBGHHEIOG = new MapField<ulong, long>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForInt64(16u, 0L), 10u);

	private readonly MapField<ulong, long> GLJLDDDNDMJ = new MapField<ulong, long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CGFNMPNMLHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => FriendReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, long> MFOOFDCCHFI => GLJLDDDNDMJ;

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
				GLJLDDDNDMJ.AddEntriesFrom(ref NJLELAOLJLP, MHCBGHHEIOG);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CGFNMPNMLHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GLJLDDDNDMJ.Add(FAGMGGJEEDO.GLJLDDDNDMJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GLJLDDDNDMJ.CalculateSize(MHCBGHHEIOG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10637u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GLJLDDDNDMJ.WriteTo(ref PIDKCNDGKEF, MHCBGHHEIOG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGFNMPNMLHI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGFNMPNMLHI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CGFNMPNMLHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MFOOFDCCHFI.Equals(FAGMGGJEEDO.MFOOFDCCHFI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CGFNMPNMLHI Clone()
	{
		return new CGFNMPNMLHI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MFOOFDCCHFI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGFNMPNMLHI(CGFNMPNMLHI FAGMGGJEEDO)
		: this()
	{
		GLJLDDDNDMJ = FAGMGGJEEDO.GLJLDDDNDMJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
