using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IFKKPPAFJBL : IMessage<IFKKPPAFJBL>, IMessage, IEquatable<IFKKPPAFJBL>, IDeepCloneable<IFKKPPAFJBL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IFKKPPAFJBL> MMNJJHHIGGP = new MessageParser<IFKKPPAFJBL>(() => new IFKKPPAFJBL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FICDMFOMPHF = 1;

	private static readonly FieldCodec<BHFNFDCHJAA> GLDBOELFAOH = FieldCodec.ForMessage(10u, BHFNFDCHJAA.IDHIIDONIOL);

	private readonly RepeatedField<BHFNFDCHJAA> FJMLFEMHABN = new RepeatedField<BHFNFDCHJAA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IFKKPPAFJBL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CounterReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BHFNFDCHJAA> BMFAOGJCOKA => FJMLFEMHABN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IFKKPPAFJBL Clone()
	{
		return new IFKKPPAFJBL(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 20038u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFKKPPAFJBL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IFKKPPAFJBL(IFKKPPAFJBL FAGMGGJEEDO)
		: this()
	{
		FJMLFEMHABN = FAGMGGJEEDO.FJMLFEMHABN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IFKKPPAFJBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FJMLFEMHABN.Equals(FAGMGGJEEDO.FJMLFEMHABN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFKKPPAFJBL);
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
				FJMLFEMHABN.AddEntriesFrom(ref NJLELAOLJLP, GLDBOELFAOH);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FJMLFEMHABN.WriteTo(ref PIDKCNDGKEF, GLDBOELFAOH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FJMLFEMHABN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IFKKPPAFJBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FJMLFEMHABN.Add(FAGMGGJEEDO.FJMLFEMHABN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FJMLFEMHABN.CalculateSize(GLDBOELFAOH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
}
