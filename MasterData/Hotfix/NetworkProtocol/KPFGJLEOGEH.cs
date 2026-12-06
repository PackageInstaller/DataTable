using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KPFGJLEOGEH : IMessage<KPFGJLEOGEH>, IMessage, IEquatable<KPFGJLEOGEH>, IDeepCloneable<KPFGJLEOGEH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KPFGJLEOGEH> MMNJJHHIGGP = new MessageParser<KPFGJLEOGEH>(() => new KPFGJLEOGEH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LJLEIFHOOJE = 1;

	private static readonly FieldCodec<uint> MFPIELIHNFE = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> ICAEBIGDDCP = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KPFGJLEOGEH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(151);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MBFMPGDLIKN => ICAEBIGDDCP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPFGJLEOGEH Clone()
	{
		return new KPFGJLEOGEH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPFGJLEOGEH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPFGJLEOGEH(KPFGJLEOGEH FAGMGGJEEDO)
		: this()
	{
		ICAEBIGDDCP = FAGMGGJEEDO.ICAEBIGDDCP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29183u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KPFGJLEOGEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ICAEBIGDDCP.Add(FAGMGGJEEDO.ICAEBIGDDCP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KPFGJLEOGEH FAGMGGJEEDO)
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
	public KPFGJLEOGEH()
	{
	}
}
