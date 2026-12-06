using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EPPJCPJENOB : IMessage<EPPJCPJENOB>, IMessage, IEquatable<EPPJCPJENOB>, IDeepCloneable<EPPJCPJENOB>, IBufferMessage
{
	private static readonly MessageParser<EPPJCPJENOB> MMNJJHHIGGP = new MessageParser<EPPJCPJENOB>(() => new EPPJCPJENOB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private DKFHFMBKCEP GCMIOPOCHGH;

	public const int PEEPAHGLOLK = 2;

	private ulong DFNEJMEAGOC;

	public const int PCFFJMFIDFB = 3;

	private string LHCOACAAKDM = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EPPJCPJENOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKFHFMBKCEP NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong HPGKIPLJHND
	{
		get
		{
			return DFNEJMEAGOC;
		}
		set
		{
			DFNEJMEAGOC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LNABEHADELG
	{
		get
		{
			return LHCOACAAKDM;
		}
		set
		{
			LHCOACAAKDM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EPPJCPJENOB Clone()
	{
		return new EPPJCPJENOB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPPJCPJENOB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != DKFHFMBKCEP.ParamNumber)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (HPGKIPLJHND != 0L)
		{
			num ^= HPGKIPLJHND.GetHashCode();
		}
		if (LNABEHADELG.Length != 0)
		{
			num ^= LNABEHADELG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPPJCPJENOB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != DKFHFMBKCEP.ParamNumber)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (HPGKIPLJHND != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(HPGKIPLJHND);
		}
		if (LNABEHADELG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LNABEHADELG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EPPJCPJENOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (HPGKIPLJHND != FAGMGGJEEDO.HPGKIPLJHND)
		{
			return false;
		}
		if (LNABEHADELG != FAGMGGJEEDO.LNABEHADELG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPPJCPJENOB(EPPJCPJENOB FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		DFNEJMEAGOC = FAGMGGJEEDO.DFNEJMEAGOC;
		LHCOACAAKDM = FAGMGGJEEDO.LHCOACAAKDM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				NLCEOGLCJCH = (DKFHFMBKCEP)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				HPGKIPLJHND = NJLELAOLJLP.ReadUInt64();
				break;
			case 26u:
				LNABEHADELG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EPPJCPJENOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLCEOGLCJCH != DKFHFMBKCEP.ParamNumber)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.HPGKIPLJHND != 0L)
			{
				HPGKIPLJHND = FAGMGGJEEDO.HPGKIPLJHND;
			}
			if (FAGMGGJEEDO.LNABEHADELG.Length != 0)
			{
				LNABEHADELG = FAGMGGJEEDO.LNABEHADELG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != DKFHFMBKCEP.ParamNumber)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (HPGKIPLJHND != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HPGKIPLJHND);
		}
		if (LNABEHADELG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LNABEHADELG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
