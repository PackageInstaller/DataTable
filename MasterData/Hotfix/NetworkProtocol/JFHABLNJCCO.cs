using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JFHABLNJCCO : IMessage<JFHABLNJCCO>, IMessage, IEquatable<JFHABLNJCCO>, IDeepCloneable<JFHABLNJCCO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JFHABLNJCCO> MMNJJHHIGGP = new MessageParser<JFHABLNJCCO>(() => new JFHABLNJCCO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KAJJLFKOHNF = 1;

	private static readonly FieldCodec<KJDLJBOAOMB> HKHFAJKINBM = FieldCodec.ForMessage(10u, KJDLJBOAOMB.IDHIIDONIOL);

	private readonly RepeatedField<KJDLJBOAOMB> PFJFAODELKO = new RepeatedField<KJDLJBOAOMB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JFHABLNJCCO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(147);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KJDLJBOAOMB> IBNEOLOMHOO => PFJFAODELKO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFHABLNJCCO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += PFJFAODELKO.CalculateSize(HKHFAJKINBM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFHABLNJCCO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFHABLNJCCO Clone()
	{
		return new JFHABLNJCCO(this);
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
				PFJFAODELKO.AddEntriesFrom(ref NJLELAOLJLP, HKHFAJKINBM);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFHABLNJCCO(JFHABLNJCCO FAGMGGJEEDO)
		: this()
	{
		PFJFAODELKO = FAGMGGJEEDO.PFJFAODELKO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		num ^= PFJFAODELKO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12606u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PFJFAODELKO.WriteTo(ref PIDKCNDGKEF, HKHFAJKINBM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JFHABLNJCCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PFJFAODELKO.Equals(FAGMGGJEEDO.PFJFAODELKO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JFHABLNJCCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PFJFAODELKO.Add(FAGMGGJEEDO.PFJFAODELKO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
