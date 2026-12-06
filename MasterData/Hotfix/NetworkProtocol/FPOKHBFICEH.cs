using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FPOKHBFICEH : IMessage<FPOKHBFICEH>, IMessage, IEquatable<FPOKHBFICEH>, IDeepCloneable<FPOKHBFICEH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FPOKHBFICEH> MMNJJHHIGGP = new MessageParser<FPOKHBFICEH>(() => new FPOKHBFICEH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int INANFGCDKMP = 1;

	private static readonly FieldCodec<GCLMMHDHCAK> CBEODEDJLIA = FieldCodec.ForMessage(10u, GCLMMHDHCAK.IDHIIDONIOL);

	private readonly RepeatedField<GCLMMHDHCAK> HOPJPFCAPPA = new RepeatedField<GCLMMHDHCAK>();

	public const int BMECNJODHDL = 2;

	private static readonly FieldCodec<uint> JJOAAOOOMOE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> AECKBIGEALN = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FPOKHBFICEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(33);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GCLMMHDHCAK> NNJELAHPNIH => HOPJPFCAPPA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BLBICEMLHNO => AECKBIGEALN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FPOKHBFICEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HOPJPFCAPPA.Add(FAGMGGJEEDO.HOPJPFCAPPA);
			AECKBIGEALN.Add(FAGMGGJEEDO.AECKBIGEALN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HOPJPFCAPPA.WriteTo(ref PIDKCNDGKEF, CBEODEDJLIA);
		AECKBIGEALN.WriteTo(ref PIDKCNDGKEF, JJOAAOOOMOE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPOKHBFICEH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HOPJPFCAPPA.GetHashCode();
		num ^= AECKBIGEALN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10474u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HOPJPFCAPPA.CalculateSize(CBEODEDJLIA);
		num += AECKBIGEALN.CalculateSize(JJOAAOOOMOE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FPOKHBFICEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HOPJPFCAPPA.Equals(FAGMGGJEEDO.HOPJPFCAPPA))
		{
			return false;
		}
		if (!AECKBIGEALN.Equals(FAGMGGJEEDO.AECKBIGEALN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPOKHBFICEH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 10u:
				HOPJPFCAPPA.AddEntriesFrom(ref NJLELAOLJLP, CBEODEDJLIA);
				break;
			case 16u:
			case 18u:
				AECKBIGEALN.AddEntriesFrom(ref NJLELAOLJLP, JJOAAOOOMOE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPOKHBFICEH Clone()
	{
		return new FPOKHBFICEH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPOKHBFICEH(FPOKHBFICEH FAGMGGJEEDO)
		: this()
	{
		HOPJPFCAPPA = FAGMGGJEEDO.HOPJPFCAPPA.Clone();
		AECKBIGEALN = FAGMGGJEEDO.AECKBIGEALN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
