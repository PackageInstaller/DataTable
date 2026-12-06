using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GCMEIEFNOOG : IMessage<GCMEIEFNOOG>, IMessage, IEquatable<GCMEIEFNOOG>, IDeepCloneable<GCMEIEFNOOG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GCMEIEFNOOG> MMNJJHHIGGP = new MessageParser<GCMEIEFNOOG>(() => new GCMEIEFNOOG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CJKNAADOOHC = 1;

	private uint MEOKILPIJBK;

	public const int HPDLAFCJPCJ = 2;

	private DAFJBIAPLNJ FOLNKNNLHNE;

	public const int AONOAIBODND = 3;

	private string HFIHPKENMCJ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GCMEIEFNOOG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(202);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public DAFJBIAPLNJ NGGBHGDCFFG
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string HDHMIKAJJJD
	{
		get
		{
			return HFIHPKENMCJ;
		}
		set
		{
			HFIHPKENMCJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCMEIEFNOOG(GCMEIEFNOOG FAGMGGJEEDO)
		: this()
	{
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		FOLNKNNLHNE = ((FAGMGGJEEDO.FOLNKNNLHNE != null) ? FAGMGGJEEDO.FOLNKNNLHNE.Clone() : null);
		HFIHPKENMCJ = FAGMGGJEEDO.HFIHPKENMCJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 29415u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GCMEIEFNOOG FAGMGGJEEDO)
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
				NGGBHGDCFFG = new DAFJBIAPLNJ();
			}
			NGGBHGDCFFG.MergeFrom(FAGMGGJEEDO.NGGBHGDCFFG);
		}
		if (FAGMGGJEEDO.HDHMIKAJJJD.Length != 0)
		{
			HDHMIKAJJJD = FAGMGGJEEDO.HDHMIKAJJJD;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (HDHMIKAJJJD.Length != 0)
		{
			num ^= HDHMIKAJJJD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCMEIEFNOOG Clone()
	{
		return new GCMEIEFNOOG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GCMEIEFNOOG FAGMGGJEEDO)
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
		if (HDHMIKAJJJD != FAGMGGJEEDO.HDHMIKAJJJD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
					NGGBHGDCFFG = new DAFJBIAPLNJ();
				}
				NJLELAOLJLP.ReadMessage(NGGBHGDCFFG);
				break;
			case 26u:
				HDHMIKAJJJD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (HDHMIKAJJJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HDHMIKAJJJD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCMEIEFNOOG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (HDHMIKAJJJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HDHMIKAJJJD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCMEIEFNOOG()
	{
	}
}
