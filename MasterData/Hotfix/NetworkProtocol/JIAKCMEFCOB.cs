using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JIAKCMEFCOB : IMessage<JIAKCMEFCOB>, IMessage, IEquatable<JIAKCMEFCOB>, IDeepCloneable<JIAKCMEFCOB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JIAKCMEFCOB> MMNJJHHIGGP = new MessageParser<JIAKCMEFCOB>(() => new JIAKCMEFCOB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int CHIEBBDGLBL = 2;

	private DPBKGPPDIGP CHBPMLEONGN;

	public const int LIMJGOOJELB = 3;

	private PEKMCNBFOAJ BFMJDCHJIKG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JIAKCMEFCOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatRoomReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPBKGPPDIGP CJKEJCJKAIA
	{
		get
		{
			return CHBPMLEONGN;
		}
		set
		{
			CHBPMLEONGN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PEKMCNBFOAJ OAEKDPPHBAH
	{
		get
		{
			return BFMJDCHJIKG;
		}
		set
		{
			BFMJDCHJIKG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				if (CHBPMLEONGN == null)
				{
					CJKEJCJKAIA = new DPBKGPPDIGP();
				}
				NJLELAOLJLP.ReadMessage(CJKEJCJKAIA);
				break;
			case 26u:
				if (BFMJDCHJIKG == null)
				{
					OAEKDPPHBAH = new PEKMCNBFOAJ();
				}
				NJLELAOLJLP.ReadMessage(OAEKDPPHBAH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIAKCMEFCOB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JIAKCMEFCOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (!object.Equals(CJKEJCJKAIA, FAGMGGJEEDO.CJKEJCJKAIA))
		{
			return false;
		}
		if (!object.Equals(OAEKDPPHBAH, FAGMGGJEEDO.OAEKDPPHBAH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JIAKCMEFCOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.CHBPMLEONGN != null)
		{
			if (CHBPMLEONGN == null)
			{
				CJKEJCJKAIA = new DPBKGPPDIGP();
			}
			CJKEJCJKAIA.MergeFrom(FAGMGGJEEDO.CJKEJCJKAIA);
		}
		if (FAGMGGJEEDO.BFMJDCHJIKG != null)
		{
			if (BFMJDCHJIKG == null)
			{
				OAEKDPPHBAH = new PEKMCNBFOAJ();
			}
			OAEKDPPHBAH.MergeFrom(FAGMGGJEEDO.OAEKDPPHBAH);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (CHBPMLEONGN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CJKEJCJKAIA);
		}
		if (BFMJDCHJIKG != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OAEKDPPHBAH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIAKCMEFCOB()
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
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (CHBPMLEONGN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CJKEJCJKAIA);
		}
		if (BFMJDCHJIKG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OAEKDPPHBAH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIAKCMEFCOB(JIAKCMEFCOB FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		CHBPMLEONGN = ((FAGMGGJEEDO.CHBPMLEONGN != null) ? FAGMGGJEEDO.CHBPMLEONGN.Clone() : null);
		BFMJDCHJIKG = ((FAGMGGJEEDO.BFMJDCHJIKG != null) ? FAGMGGJEEDO.BFMJDCHJIKG.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 11703u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JIAKCMEFCOB Clone()
	{
		return new JIAKCMEFCOB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (CHBPMLEONGN != null)
		{
			num ^= CJKEJCJKAIA.GetHashCode();
		}
		if (BFMJDCHJIKG != null)
		{
			num ^= OAEKDPPHBAH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
