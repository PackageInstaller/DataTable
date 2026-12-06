using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JOPHGEFNGLN : IMessage<JOPHGEFNGLN>, IMessage, IEquatable<JOPHGEFNGLN>, IDeepCloneable<JOPHGEFNGLN>, IBufferMessage
{
	private static readonly MessageParser<JOPHGEFNGLN> MMNJJHHIGGP = new MessageParser<JOPHGEFNGLN>(() => new JOPHGEFNGLN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CFLEHIOMHBP = 1;

	private static readonly FieldCodec<uint> BEBKJPADDMB = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> LCHJDJJBNME = new RepeatedField<uint>();

	public const int OBOCKIONCIM = 2;

	private uint BDHKELKODBM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JOPHGEFNGLN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MBKDIPHKEFF => LCHJDJJBNME;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KLEOLNBFPKC
	{
		get
		{
			return BDHKELKODBM;
		}
		set
		{
			BDHKELKODBM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				LCHJDJJBNME.AddEntriesFrom(ref NJLELAOLJLP, BEBKJPADDMB);
				break;
			case 16u:
				KLEOLNBFPKC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LCHJDJJBNME.GetHashCode();
		if (KLEOLNBFPKC != 0)
		{
			num ^= KLEOLNBFPKC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOPHGEFNGLN(JOPHGEFNGLN FAGMGGJEEDO)
		: this()
	{
		LCHJDJJBNME = FAGMGGJEEDO.LCHJDJJBNME.Clone();
		BDHKELKODBM = FAGMGGJEEDO.BDHKELKODBM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOPHGEFNGLN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOPHGEFNGLN Clone()
	{
		return new JOPHGEFNGLN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LCHJDJJBNME.CalculateSize(BEBKJPADDMB);
		if (KLEOLNBFPKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLEOLNBFPKC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JOPHGEFNGLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCHJDJJBNME.Add(FAGMGGJEEDO.LCHJDJJBNME);
			if (FAGMGGJEEDO.KLEOLNBFPKC != 0)
			{
				KLEOLNBFPKC = FAGMGGJEEDO.KLEOLNBFPKC;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOPHGEFNGLN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCHJDJJBNME.WriteTo(ref PIDKCNDGKEF, BEBKJPADDMB);
		if (KLEOLNBFPKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KLEOLNBFPKC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JOPHGEFNGLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LCHJDJJBNME.Equals(FAGMGGJEEDO.LCHJDJJBNME))
		{
			return false;
		}
		if (KLEOLNBFPKC != FAGMGGJEEDO.KLEOLNBFPKC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
