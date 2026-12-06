using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PAKAMKNBBDJ : IMessage<PAKAMKNBBDJ>, IMessage, IEquatable<PAKAMKNBBDJ>, IDeepCloneable<PAKAMKNBBDJ>, IBufferMessage
{
	private static readonly MessageParser<PAKAMKNBBDJ> MMNJJHHIGGP = new MessageParser<PAKAMKNBBDJ>(() => new PAKAMKNBBDJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JMBEALIOAIG = 1;

	private ulong MDOLPDOPANM;

	public const int JGAEPCPEOMI = 2;

	private ulong FAPINEIHAKO;

	public const int DFJIPOOBFOH = 3;

	private long CNNJNEHIKHI;

	public const int FANPBECDBDL = 4;

	private ulong KNHJMKJHICO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PAKAMKNBBDJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PCPNNMONMEJ
	{
		get
		{
			return MDOLPDOPANM;
		}
		set
		{
			MDOLPDOPANM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EHBABIKIFBK
	{
		get
		{
			return FAPINEIHAKO;
		}
		set
		{
			FAPINEIHAKO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IGMOEDAMAGL
	{
		get
		{
			return CNNJNEHIKHI;
		}
		set
		{
			CNNJNEHIKHI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong ODPNBDFDMFM
	{
		get
		{
			return KNHJMKJHICO;
		}
		set
		{
			KNHJMKJHICO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PAKAMKNBBDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PCPNNMONMEJ != FAGMGGJEEDO.PCPNNMONMEJ)
		{
			return false;
		}
		if (EHBABIKIFBK != FAGMGGJEEDO.EHBABIKIFBK)
		{
			return false;
		}
		if (IGMOEDAMAGL != FAGMGGJEEDO.IGMOEDAMAGL)
		{
			return false;
		}
		if (ODPNBDFDMFM != FAGMGGJEEDO.ODPNBDFDMFM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PCPNNMONMEJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(PCPNNMONMEJ);
		}
		if (EHBABIKIFBK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(EHBABIKIFBK);
		}
		if (IGMOEDAMAGL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(IGMOEDAMAGL);
		}
		if (ODPNBDFDMFM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(ODPNBDFDMFM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				PCPNNMONMEJ = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				EHBABIKIFBK = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				IGMOEDAMAGL = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				ODPNBDFDMFM = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PAKAMKNBBDJ(PAKAMKNBBDJ FAGMGGJEEDO)
		: this()
	{
		MDOLPDOPANM = FAGMGGJEEDO.MDOLPDOPANM;
		FAPINEIHAKO = FAGMGGJEEDO.FAPINEIHAKO;
		CNNJNEHIKHI = FAGMGGJEEDO.CNNJNEHIKHI;
		KNHJMKJHICO = FAGMGGJEEDO.KNHJMKJHICO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PAKAMKNBBDJ Clone()
	{
		return new PAKAMKNBBDJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PAKAMKNBBDJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PCPNNMONMEJ != 0L)
		{
			num ^= PCPNNMONMEJ.GetHashCode();
		}
		if (EHBABIKIFBK != 0L)
		{
			num ^= EHBABIKIFBK.GetHashCode();
		}
		if (IGMOEDAMAGL != 0L)
		{
			num ^= IGMOEDAMAGL.GetHashCode();
		}
		if (ODPNBDFDMFM != 0L)
		{
			num ^= ODPNBDFDMFM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PCPNNMONMEJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PCPNNMONMEJ);
		}
		if (EHBABIKIFBK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EHBABIKIFBK);
		}
		if (IGMOEDAMAGL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IGMOEDAMAGL);
		}
		if (ODPNBDFDMFM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ODPNBDFDMFM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PAKAMKNBBDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PCPNNMONMEJ != 0L)
			{
				PCPNNMONMEJ = FAGMGGJEEDO.PCPNNMONMEJ;
			}
			if (FAGMGGJEEDO.EHBABIKIFBK != 0L)
			{
				EHBABIKIFBK = FAGMGGJEEDO.EHBABIKIFBK;
			}
			if (FAGMGGJEEDO.IGMOEDAMAGL != 0L)
			{
				IGMOEDAMAGL = FAGMGGJEEDO.IGMOEDAMAGL;
			}
			if (FAGMGGJEEDO.ODPNBDFDMFM != 0L)
			{
				ODPNBDFDMFM = FAGMGGJEEDO.ODPNBDFDMFM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PAKAMKNBBDJ);
	}
}
