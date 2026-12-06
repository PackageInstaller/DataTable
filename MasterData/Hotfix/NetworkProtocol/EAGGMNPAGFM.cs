using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class EAGGMNPAGFM : IMessage<EAGGMNPAGFM>, IMessage, IEquatable<EAGGMNPAGFM>, IDeepCloneable<EAGGMNPAGFM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EAGGMNPAGFM> MMNJJHHIGGP = new MessageParser<EAGGMNPAGFM>(() => new EAGGMNPAGFM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CJKNAADOOHC = 1;

	private uint MEOKILPIJBK;

	public const int HPDLAFCJPCJ = 2;

	private KDLAEFGBEME FOLNKNNLHNE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EAGGMNPAGFM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(210);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ACIBPBNJPFD
	{
		get
		{
			return MEOKILPIJBK;
		}
		set
		{
			MEOKILPIJBK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDLAEFGBEME NGGBHGDCFFG
	{
		get
		{
			return FOLNKNNLHNE;
		}
		set
		{
			FOLNKNNLHNE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ACIBPBNJPFD != 0)
		{
			num ^= ACIBPBNJPFD.GetHashCode();
		}
		if (FOLNKNNLHNE != null)
		{
			num ^= NGGBHGDCFFG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ACIBPBNJPFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
		}
		if (FOLNKNNLHNE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NGGBHGDCFFG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAGGMNPAGFM(EAGGMNPAGFM FAGMGGJEEDO)
		: this()
	{
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		FOLNKNNLHNE = ((FAGMGGJEEDO.FOLNKNNLHNE != null) ? FAGMGGJEEDO.FOLNKNNLHNE.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAGGMNPAGFM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EAGGMNPAGFM Clone()
	{
		return new EAGGMNPAGFM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EAGGMNPAGFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
		{
			return false;
		}
		if (!object.Equals(NGGBHGDCFFG, FAGMGGJEEDO.NGGBHGDCFFG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EAGGMNPAGFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
		{
			ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
		}
		if (FAGMGGJEEDO.FOLNKNNLHNE != null)
		{
			if (FOLNKNNLHNE == null)
			{
				NGGBHGDCFFG = new KDLAEFGBEME();
			}
			NGGBHGDCFFG.MergeFrom(FAGMGGJEEDO.NGGBHGDCFFG);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ACIBPBNJPFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
		}
		if (FOLNKNNLHNE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NGGBHGDCFFG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAGGMNPAGFM()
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
				ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (FOLNKNNLHNE == null)
				{
					NGGBHGDCFFG = new KDLAEFGBEME();
				}
				NJLELAOLJLP.ReadMessage(NGGBHGDCFFG);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29423u;
	}
}
