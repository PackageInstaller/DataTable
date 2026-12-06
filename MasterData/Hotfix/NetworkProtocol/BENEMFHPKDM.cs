using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BENEMFHPKDM : IMessage<BENEMFHPKDM>, IMessage, IEquatable<BENEMFHPKDM>, IDeepCloneable<BENEMFHPKDM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BENEMFHPKDM> MMNJJHHIGGP = new MessageParser<BENEMFHPKDM>(() => new BENEMFHPKDM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AKKEFFMBFKG = 1;

	private uint PPGIDNMIKCH;

	public const int JPJGMKPMCFB = 2;

	private bool DBGIFFDLGML;

	public const int AOFJAJIIAPO = 3;

	private bool KBLJCFIMKPJ;

	public const int CEEOFHFENAA = 4;

	private StageOther POMJDLOGLLM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BENEMFHPKDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BLLGIOPEADJ
	{
		get
		{
			return PPGIDNMIKCH;
		}
		set
		{
			PPGIDNMIKCH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LJHKDMHGAMB
	{
		get
		{
			return DBGIFFDLGML;
		}
		set
		{
			DBGIFFDLGML = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KOPEFMIMJMK
	{
		get
		{
			return KBLJCFIMKPJ;
		}
		set
		{
			KBLJCFIMKPJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageOther BPGBGHNBPBI
	{
		get
		{
			return POMJDLOGLLM;
		}
		set
		{
			POMJDLOGLLM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BLLGIOPEADJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BLLGIOPEADJ);
		}
		if (LJHKDMHGAMB)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(LJHKDMHGAMB);
		}
		if (KOPEFMIMJMK)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(KOPEFMIMJMK);
		}
		if (POMJDLOGLLM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BPGBGHNBPBI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BENEMFHPKDM Clone()
	{
		return new BENEMFHPKDM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BENEMFHPKDM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BENEMFHPKDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BLLGIOPEADJ != 0)
		{
			BLLGIOPEADJ = FAGMGGJEEDO.BLLGIOPEADJ;
		}
		if (FAGMGGJEEDO.LJHKDMHGAMB)
		{
			LJHKDMHGAMB = FAGMGGJEEDO.LJHKDMHGAMB;
		}
		if (FAGMGGJEEDO.KOPEFMIMJMK)
		{
			KOPEFMIMJMK = FAGMGGJEEDO.KOPEFMIMJMK;
		}
		if (FAGMGGJEEDO.POMJDLOGLLM != null)
		{
			if (POMJDLOGLLM == null)
			{
				BPGBGHNBPBI = new StageOther();
			}
			BPGBGHNBPBI.MergeFrom(FAGMGGJEEDO.BPGBGHNBPBI);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BLLGIOPEADJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LJHKDMHGAMB = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				KOPEFMIMJMK = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				if (POMJDLOGLLM == null)
				{
					BPGBGHNBPBI = new StageOther();
				}
				NJLELAOLJLP.ReadMessage(BPGBGHNBPBI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BENEMFHPKDM()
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
	public BENEMFHPKDM(BENEMFHPKDM FAGMGGJEEDO)
		: this()
	{
		PPGIDNMIKCH = FAGMGGJEEDO.PPGIDNMIKCH;
		DBGIFFDLGML = FAGMGGJEEDO.DBGIFFDLGML;
		KBLJCFIMKPJ = FAGMGGJEEDO.KBLJCFIMKPJ;
		POMJDLOGLLM = ((FAGMGGJEEDO.POMJDLOGLLM != null) ? FAGMGGJEEDO.POMJDLOGLLM.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BENEMFHPKDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BLLGIOPEADJ != FAGMGGJEEDO.BLLGIOPEADJ)
		{
			return false;
		}
		if (LJHKDMHGAMB != FAGMGGJEEDO.LJHKDMHGAMB)
		{
			return false;
		}
		if (KOPEFMIMJMK != FAGMGGJEEDO.KOPEFMIMJMK)
		{
			return false;
		}
		if (!object.Equals(BPGBGHNBPBI, FAGMGGJEEDO.BPGBGHNBPBI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BLLGIOPEADJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLLGIOPEADJ);
		}
		if (LJHKDMHGAMB)
		{
			num += 2;
		}
		if (KOPEFMIMJMK)
		{
			num += 2;
		}
		if (POMJDLOGLLM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BPGBGHNBPBI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10304u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BLLGIOPEADJ != 0)
		{
			num ^= BLLGIOPEADJ.GetHashCode();
		}
		if (LJHKDMHGAMB)
		{
			num ^= LJHKDMHGAMB.GetHashCode();
		}
		if (KOPEFMIMJMK)
		{
			num ^= KOPEFMIMJMK.GetHashCode();
		}
		if (POMJDLOGLLM != null)
		{
			num ^= BPGBGHNBPBI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
