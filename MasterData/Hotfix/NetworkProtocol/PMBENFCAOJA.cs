using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PMBENFCAOJA : IMessage<PMBENFCAOJA>, IMessage, IEquatable<PMBENFCAOJA>, IDeepCloneable<PMBENFCAOJA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PMBENFCAOJA> MMNJJHHIGGP = new MessageParser<PMBENFCAOJA>(() => new PMBENFCAOJA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EDEPKCKJCJC = 1;

	private static readonly FieldCodec<ulong> HCHCJNCPIOD = FieldCodec.ForUInt64(10u);

	private readonly RepeatedField<ulong> CJHLLCFFFDP = new RepeatedField<ulong>();

	public const int IEDKFAIIGKH = 2;

	private bool LNJJPEFOBKE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PMBENFCAOJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(50);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> AILLJFKNAEJ => CJHLLCFFFDP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AEKKIFDNCHB
	{
		get
		{
			return LNJJPEFOBKE;
		}
		set
		{
			LNJJPEFOBKE = value;
		}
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
				CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
				break;
			case 16u:
				AEKKIFDNCHB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMBENFCAOJA Clone()
	{
		return new PMBENFCAOJA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PMBENFCAOJA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CJHLLCFFFDP.GetHashCode();
		if (AEKKIFDNCHB)
		{
			num ^= AEKKIFDNCHB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11189u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMBENFCAOJA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PMBENFCAOJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
			if (FAGMGGJEEDO.AEKKIFDNCHB)
			{
				AEKKIFDNCHB = FAGMGGJEEDO.AEKKIFDNCHB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMBENFCAOJA(PMBENFCAOJA FAGMGGJEEDO)
		: this()
	{
		CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
		LNJJPEFOBKE = FAGMGGJEEDO.LNJJPEFOBKE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, HCHCJNCPIOD);
		if (AEKKIFDNCHB)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(AEKKIFDNCHB);
		}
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
		num += CJHLLCFFFDP.CalculateSize(HCHCJNCPIOD);
		if (AEKKIFDNCHB)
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
	public bool Equals(PMBENFCAOJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CJHLLCFFFDP.Equals(FAGMGGJEEDO.CJHLLCFFFDP))
		{
			return false;
		}
		if (AEKKIFDNCHB != FAGMGGJEEDO.AEKKIFDNCHB)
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
