using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KFMLCHGPEBD : IMessage<KFMLCHGPEBD>, IMessage, IEquatable<KFMLCHGPEBD>, IDeepCloneable<KFMLCHGPEBD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KFMLCHGPEBD> MMNJJHHIGGP = new MessageParser<KFMLCHGPEBD>(() => new KFMLCHGPEBD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LJLEIFHOOJE = 1;

	private static readonly FieldCodec<uint> MFPIELIHNFE = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> ICAEBIGDDCP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KFMLCHGPEBD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(150);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MBFMPGDLIKN => ICAEBIGDDCP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KFMLCHGPEBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ICAEBIGDDCP.Equals(FAGMGGJEEDO.ICAEBIGDDCP))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFMLCHGPEBD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ICAEBIGDDCP.CalculateSize(MFPIELIHNFE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMLCHGPEBD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ICAEBIGDDCP.WriteTo(ref PIDKCNDGKEF, MFPIELIHNFE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29182u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMLCHGPEBD Clone()
	{
		return new KFMLCHGPEBD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KFMLCHGPEBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ICAEBIGDDCP.Add(FAGMGGJEEDO.ICAEBIGDDCP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				ICAEBIGDDCP.AddEntriesFrom(ref NJLELAOLJLP, MFPIELIHNFE);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ICAEBIGDDCP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFMLCHGPEBD(KFMLCHGPEBD FAGMGGJEEDO)
		: this()
	{
		ICAEBIGDDCP = FAGMGGJEEDO.ICAEBIGDDCP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
