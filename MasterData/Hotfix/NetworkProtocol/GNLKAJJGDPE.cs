using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GNLKAJJGDPE : IMessage<GNLKAJJGDPE>, IMessage, IEquatable<GNLKAJJGDPE>, IDeepCloneable<GNLKAJJGDPE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GNLKAJJGDPE> MMNJJHHIGGP = new MessageParser<GNLKAJJGDPE>(() => new GNLKAJJGDPE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FANPBECDBDL = 1;

	private ulong KNHJMKJHICO;

	public const int AFAHGDDEMHD = 2;

	private NBCOP OHFEHAPNGJM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GNLKAJJGDPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NBCOP JHOIKBGPPNG
	{
		get
		{
			return OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GNLKAJJGDPE()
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
	public GNLKAJJGDPE Clone()
	{
		return new GNLKAJJGDPE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNLKAJJGDPE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ODPNBDFDMFM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(ODPNBDFDMFM);
		}
		if (OHFEHAPNGJM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JHOIKBGPPNG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GNLKAJJGDPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ODPNBDFDMFM != FAGMGGJEEDO.ODPNBDFDMFM)
		{
			return false;
		}
		if (!object.Equals(JHOIKBGPPNG, FAGMGGJEEDO.JHOIKBGPPNG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				ODPNBDFDMFM = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				if (OHFEHAPNGJM == null)
				{
					JHOIKBGPPNG = new NBCOP();
				}
				NJLELAOLJLP.ReadMessage(JHOIKBGPPNG);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ODPNBDFDMFM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ODPNBDFDMFM);
		}
		if (OHFEHAPNGJM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHOIKBGPPNG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GNLKAJJGDPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ODPNBDFDMFM != 0L)
		{
			ODPNBDFDMFM = FAGMGGJEEDO.ODPNBDFDMFM;
		}
		if (FAGMGGJEEDO.OHFEHAPNGJM != null)
		{
			if (OHFEHAPNGJM == null)
			{
				JHOIKBGPPNG = new NBCOP();
			}
			JHOIKBGPPNG.MergeFrom(FAGMGGJEEDO.JHOIKBGPPNG);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 20713u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ODPNBDFDMFM != 0L)
		{
			num ^= ODPNBDFDMFM.GetHashCode();
		}
		if (OHFEHAPNGJM != null)
		{
			num ^= JHOIKBGPPNG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNLKAJJGDPE(GNLKAJJGDPE FAGMGGJEEDO)
		: this()
	{
		KNHJMKJHICO = FAGMGGJEEDO.KNHJMKJHICO;
		OHFEHAPNGJM = ((FAGMGGJEEDO.OHFEHAPNGJM != null) ? FAGMGGJEEDO.OHFEHAPNGJM.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
