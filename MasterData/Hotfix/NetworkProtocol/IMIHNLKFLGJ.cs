using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class IMIHNLKFLGJ : IMessage<IMIHNLKFLGJ>, IMessage, IEquatable<IMIHNLKFLGJ>, IDeepCloneable<IMIHNLKFLGJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IMIHNLKFLGJ> MMNJJHHIGGP = new MessageParser<IMIHNLKFLGJ>(() => new IMIHNLKFLGJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NEGMFIDFIAP = 1;

	private uint DLOKCFHGOMI;

	public const int OOANKKAECCJ = 2;

	private EMNBFCMAIDN AKCEOIFPLMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IMIHNLKFLGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpHighReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OALHHACEIPK
	{
		get
		{
			return DLOKCFHGOMI;
		}
		set
		{
			DLOKCFHGOMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EMNBFCMAIDN EHLIFPPFBJN
	{
		get
		{
			return AKCEOIFPLMA;
		}
		set
		{
			AKCEOIFPLMA = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20115u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMIHNLKFLGJ Clone()
	{
		return new IMIHNLKFLGJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IMIHNLKFLGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OALHHACEIPK != 0)
		{
			OALHHACEIPK = FAGMGGJEEDO.OALHHACEIPK;
		}
		if (FAGMGGJEEDO.AKCEOIFPLMA != null)
		{
			if (AKCEOIFPLMA == null)
			{
				EHLIFPPFBJN = new EMNBFCMAIDN();
			}
			EHLIFPPFBJN.MergeFrom(FAGMGGJEEDO.EHLIFPPFBJN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OALHHACEIPK != 0)
		{
			num ^= OALHHACEIPK.GetHashCode();
		}
		if (AKCEOIFPLMA != null)
		{
			num ^= EHLIFPPFBJN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IMIHNLKFLGJ(IMIHNLKFLGJ FAGMGGJEEDO)
		: this()
	{
		DLOKCFHGOMI = FAGMGGJEEDO.DLOKCFHGOMI;
		AKCEOIFPLMA = ((FAGMGGJEEDO.AKCEOIFPLMA != null) ? FAGMGGJEEDO.AKCEOIFPLMA.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OALHHACEIPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OALHHACEIPK);
		}
		if (AKCEOIFPLMA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EHLIFPPFBJN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMIHNLKFLGJ);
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
				OALHHACEIPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (AKCEOIFPLMA == null)
				{
					EHLIFPPFBJN = new EMNBFCMAIDN();
				}
				NJLELAOLJLP.ReadMessage(EHLIFPPFBJN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IMIHNLKFLGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OALHHACEIPK != FAGMGGJEEDO.OALHHACEIPK)
		{
			return false;
		}
		if (!object.Equals(EHLIFPPFBJN, FAGMGGJEEDO.EHLIFPPFBJN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OALHHACEIPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OALHHACEIPK);
		}
		if (AKCEOIFPLMA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EHLIFPPFBJN);
		}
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
	public IMIHNLKFLGJ()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
