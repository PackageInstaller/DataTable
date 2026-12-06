using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FILKEFIJKEN : IMessage<FILKEFIJKEN>, IMessage, IEquatable<FILKEFIJKEN>, IDeepCloneable<FILKEFIJKEN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FILKEFIJKEN> MMNJJHHIGGP = new MessageParser<FILKEFIJKEN>(() => new FILKEFIJKEN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int COFKAKMLFGO = 1;

	private uint PBJMDGGFMAC;

	public const int JBNAHINDJHF = 2;

	private bool CHAFEMDKCPD;

	public const int FGPCBNNPHIA = 3;

	private uint JHALNLGCLGJ;

	public const int GKJFHEMLJOI = 4;

	private uint IAIBKIHKDID;

	public const int MBKDANLEPDK = 5;

	private GJDLNEPIBDK GCMIOPOCHGH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FILKEFIJKEN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PPKCPCNMHNA
	{
		get
		{
			return PBJMDGGFMAC;
		}
		set
		{
			PBJMDGGFMAC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public GJDLNEPIBDK NLCEOGLCJCH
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FILKEFIJKEN()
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
	public FILKEFIJKEN(FILKEFIJKEN FAGMGGJEEDO)
		: this()
	{
		PBJMDGGFMAC = FAGMGGJEEDO.PBJMDGGFMAC;
		CHAFEMDKCPD = FAGMGGJEEDO.CHAFEMDKCPD;
		JHALNLGCLGJ = FAGMGGJEEDO.JHALNLGCLGJ;
		IAIBKIHKDID = FAGMGGJEEDO.IAIBKIHKDID;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FILKEFIJKEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PPKCPCNMHNA != 0)
			{
				PPKCPCNMHNA = FAGMGGJEEDO.PPKCPCNMHNA;
			}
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
			if (FAGMGGJEEDO.NLCEOGLCJCH != GJDLNEPIBDK.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FILKEFIJKEN Clone()
	{
		return new FILKEFIJKEN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FILKEFIJKEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PPKCPCNMHNA != FAGMGGJEEDO.PPKCPCNMHNA)
		{
			return false;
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 21967u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FILKEFIJKEN);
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
		if (PPKCPCNMHNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PPKCPCNMHNA);
		}
		if (IIHEANKAEAO)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(IIHEANKAEAO);
		}
		if (KPGNGBOPEAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KPGNGBOPEAB);
		}
		if (BADNHLIGBMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BADNHLIGBMF);
		}
		if (NLCEOGLCJCH != GJDLNEPIBDK.None)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PPKCPCNMHNA != 0)
		{
			num ^= PPKCPCNMHNA.GetHashCode();
		}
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
		if (NLCEOGLCJCH != GJDLNEPIBDK.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				PPKCPCNMHNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IIHEANKAEAO = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				KPGNGBOPEAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BADNHLIGBMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NLCEOGLCJCH = (GJDLNEPIBDK)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PPKCPCNMHNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPKCPCNMHNA);
		}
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
		if (NLCEOGLCJCH != GJDLNEPIBDK.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
