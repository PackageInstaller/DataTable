using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PHNHMKBMBGB : IMessage<PHNHMKBMBGB>, IMessage, IEquatable<PHNHMKBMBGB>, IDeepCloneable<PHNHMKBMBGB>, IBufferMessage
{
	private static readonly MessageParser<PHNHMKBMBGB> MMNJJHHIGGP = new MessageParser<PHNHMKBMBGB>(() => new PHNHMKBMBGB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DJEEJHJNJFO = 1;

	private uint MBEMHAAIKPG;

	public const int DEADNDBFLDP = 2;

	private static readonly FieldCodec<uint> JHJNAHAJIIP = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LDGCIDNHAAJ = new RepeatedField<uint>();

	public const int FKGJLHFMFBJ = 3;

	private static readonly FieldCodec<uint> IENHBFDKBKO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HCJDBECFKFH = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PHNHMKBMBGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PCEEDOAOMNP
	{
		get
		{
			return MBEMHAAIKPG;
		}
		set
		{
			MBEMHAAIKPG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GBLGPAJPDBB => LDGCIDNHAAJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ELPPIMDKJFL => HCJDBECFKFH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PCEEDOAOMNP != 0)
		{
			num ^= PCEEDOAOMNP.GetHashCode();
		}
		num ^= LDGCIDNHAAJ.GetHashCode();
		num ^= HCJDBECFKFH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PHNHMKBMBGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PCEEDOAOMNP != FAGMGGJEEDO.PCEEDOAOMNP)
		{
			return false;
		}
		if (!LDGCIDNHAAJ.Equals(FAGMGGJEEDO.LDGCIDNHAAJ))
		{
			return false;
		}
		if (!HCJDBECFKFH.Equals(FAGMGGJEEDO.HCJDBECFKFH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHNHMKBMBGB);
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
				PCEEDOAOMNP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LDGCIDNHAAJ.AddEntriesFrom(ref NJLELAOLJLP, JHJNAHAJIIP);
				break;
			case 24u:
			case 26u:
				HCJDBECFKFH.AddEntriesFrom(ref NJLELAOLJLP, IENHBFDKBKO);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHNHMKBMBGB Clone()
	{
		return new PHNHMKBMBGB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHNHMKBMBGB(PHNHMKBMBGB FAGMGGJEEDO)
		: this()
	{
		MBEMHAAIKPG = FAGMGGJEEDO.MBEMHAAIKPG;
		LDGCIDNHAAJ = FAGMGGJEEDO.LDGCIDNHAAJ.Clone();
		HCJDBECFKFH = FAGMGGJEEDO.HCJDBECFKFH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHNHMKBMBGB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PCEEDOAOMNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCEEDOAOMNP);
		}
		num += LDGCIDNHAAJ.CalculateSize(JHJNAHAJIIP);
		num += HCJDBECFKFH.CalculateSize(IENHBFDKBKO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PHNHMKBMBGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PCEEDOAOMNP != 0)
			{
				PCEEDOAOMNP = FAGMGGJEEDO.PCEEDOAOMNP;
			}
			LDGCIDNHAAJ.Add(FAGMGGJEEDO.LDGCIDNHAAJ);
			HCJDBECFKFH.Add(FAGMGGJEEDO.HCJDBECFKFH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PCEEDOAOMNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PCEEDOAOMNP);
		}
		LDGCIDNHAAJ.WriteTo(ref PIDKCNDGKEF, JHJNAHAJIIP);
		HCJDBECFKFH.WriteTo(ref PIDKCNDGKEF, IENHBFDKBKO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
