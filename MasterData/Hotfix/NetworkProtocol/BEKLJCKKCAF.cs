using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BEKLJCKKCAF : IMessage<BEKLJCKKCAF>, IMessage, IEquatable<BEKLJCKKCAF>, IDeepCloneable<BEKLJCKKCAF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BEKLJCKKCAF> MMNJJHHIGGP = new MessageParser<BEKLJCKKCAF>(() => new BEKLJCKKCAF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JBNAHINDJHF = 1;

	private bool CHAFEMDKCPD;

	public const int FGPCBNNPHIA = 2;

	private uint JHALNLGCLGJ;

	public const int GKJFHEMLJOI = 3;

	private uint IAIBKIHKDID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BEKLJCKKCAF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AsyncPvpReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IIHEANKAEAO
	{
		get
		{
			return CHAFEMDKCPD;
		}
		set
		{
			CHAFEMDKCPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPGNGBOPEAB
	{
		get
		{
			return JHALNLGCLGJ;
		}
		set
		{
			JHALNLGCLGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BADNHLIGBMF
	{
		get
		{
			return IAIBKIHKDID;
		}
		set
		{
			IAIBKIHKDID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IIHEANKAEAO)
		{
			num += 2;
		}
		if (KPGNGBOPEAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPGNGBOPEAB);
		}
		if (BADNHLIGBMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BADNHLIGBMF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BEKLJCKKCAF Clone()
	{
		return new BEKLJCKKCAF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BEKLJCKKCAF(BEKLJCKKCAF FAGMGGJEEDO)
		: this()
	{
		CHAFEMDKCPD = FAGMGGJEEDO.CHAFEMDKCPD;
		JHALNLGCLGJ = FAGMGGJEEDO.JHALNLGCLGJ;
		IAIBKIHKDID = FAGMGGJEEDO.IAIBKIHKDID;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 22964u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEKLJCKKCAF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IIHEANKAEAO)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(IIHEANKAEAO);
		}
		if (KPGNGBOPEAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KPGNGBOPEAB);
		}
		if (BADNHLIGBMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BADNHLIGBMF);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				IIHEANKAEAO = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				KPGNGBOPEAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BADNHLIGBMF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BEKLJCKKCAF()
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
	public void MergeFrom(BEKLJCKKCAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IIHEANKAEAO)
			{
				IIHEANKAEAO = FAGMGGJEEDO.IIHEANKAEAO;
			}
			if (FAGMGGJEEDO.KPGNGBOPEAB != 0)
			{
				KPGNGBOPEAB = FAGMGGJEEDO.KPGNGBOPEAB;
			}
			if (FAGMGGJEEDO.BADNHLIGBMF != 0)
			{
				BADNHLIGBMF = FAGMGGJEEDO.BADNHLIGBMF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IIHEANKAEAO)
		{
			num ^= IIHEANKAEAO.GetHashCode();
		}
		if (KPGNGBOPEAB != 0)
		{
			num ^= KPGNGBOPEAB.GetHashCode();
		}
		if (BADNHLIGBMF != 0)
		{
			num ^= BADNHLIGBMF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BEKLJCKKCAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IIHEANKAEAO != FAGMGGJEEDO.IIHEANKAEAO)
		{
			return false;
		}
		if (KPGNGBOPEAB != FAGMGGJEEDO.KPGNGBOPEAB)
		{
			return false;
		}
		if (BADNHLIGBMF != FAGMGGJEEDO.BADNHLIGBMF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
