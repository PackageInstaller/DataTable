using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IOFBKFIHLEO : IMessage<IOFBKFIHLEO>, IMessage, IEquatable<IOFBKFIHLEO>, IDeepCloneable<IOFBKFIHLEO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IOFBKFIHLEO> MMNJJHHIGGP = new MessageParser<IOFBKFIHLEO>(() => new IOFBKFIHLEO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HBLPNPGLCLE = 1;

	private static readonly FieldCodec<uint> FCFAMCAFGEE = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> MACAHEABHPI = new RepeatedField<uint>();

	public const int PIMFMAIFECG = 2;

	private bool HCINBOPEHKJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IOFBKFIHLEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BJMMCPAIJHO => MACAHEABHPI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool MOMJPJODJGC
	{
		get
		{
			return HCINBOPEHKJ;
		}
		set
		{
			HCINBOPEHKJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IOFBKFIHLEO(IOFBKFIHLEO FAGMGGJEEDO)
		: this()
	{
		MACAHEABHPI = FAGMGGJEEDO.MACAHEABHPI.Clone();
		HCINBOPEHKJ = FAGMGGJEEDO.HCINBOPEHKJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MACAHEABHPI.GetHashCode();
		if (MOMJPJODJGC)
		{
			num ^= MOMJPJODJGC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MACAHEABHPI.WriteTo(ref PIDKCNDGKEF, FCFAMCAFGEE);
		if (MOMJPJODJGC)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(MOMJPJODJGC);
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IOFBKFIHLEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MACAHEABHPI.Equals(FAGMGGJEEDO.MACAHEABHPI))
		{
			return false;
		}
		if (MOMJPJODJGC != FAGMGGJEEDO.MOMJPJODJGC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IOFBKFIHLEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MACAHEABHPI.Add(FAGMGGJEEDO.MACAHEABHPI);
			if (FAGMGGJEEDO.MOMJPJODJGC)
			{
				MOMJPJODJGC = FAGMGGJEEDO.MOMJPJODJGC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IOFBKFIHLEO Clone()
	{
		return new IOFBKFIHLEO(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10529u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IOFBKFIHLEO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += MACAHEABHPI.CalculateSize(FCFAMCAFGEE);
		if (MOMJPJODJGC)
		{
			num += 2;
		}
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
			case 10u:
				MACAHEABHPI.AddEntriesFrom(ref NJLELAOLJLP, FCFAMCAFGEE);
				break;
			case 16u:
				MOMJPJODJGC = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IOFBKFIHLEO);
	}
}
