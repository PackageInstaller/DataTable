using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NLHIODDGEHI : IMessage<NLHIODDGEHI>, IMessage, IEquatable<NLHIODDGEHI>, IDeepCloneable<NLHIODDGEHI>, IBufferMessage
{
	private static readonly MessageParser<NLHIODDGEHI> MMNJJHHIGGP = new MessageParser<NLHIODDGEHI>(() => new NLHIODDGEHI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHLPGLMLKEG = 1;

	private uint AFIEKLAFENK;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int JHNFLJGMLJN = 4;

	private uint OCCELBOOKHD;

	public const int OHDLDDKACKN = 5;

	private uint OHEKKFEFIIN;

	public const int FFGJLPNKGKB = 6;

	private uint NAKIDIGKCAE;

	public const int LPDMKABEHLJ = 7;

	private uint PPEKMLDDNND;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NLHIODDGEHI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(147);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint APCHGALNNDA
	{
		get
		{
			return AFIEKLAFENK;
		}
		set
		{
			AFIEKLAFENK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint APEDAHFFBEK
	{
		get
		{
			return NAKIDIGKCAE;
		}
		set
		{
			NAKIDIGKCAE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
		}
		if (APEDAHFFBEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(APEDAHFFBEK);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (APCHGALNNDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
		}
		if (APEDAHFFBEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APEDAHFFBEK);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (APEDAHFFBEK != 0)
		{
			num ^= APEDAHFFBEK.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLHIODDGEHI(NLHIODDGEHI FAGMGGJEEDO)
		: this()
	{
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		NAKIDIGKCAE = FAGMGGJEEDO.NAKIDIGKCAE;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				APEDAHFFBEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLHIODDGEHI()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLHIODDGEHI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLHIODDGEHI Clone()
	{
		return new NLHIODDGEHI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NLHIODDGEHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (APEDAHFFBEK != FAGMGGJEEDO.APEDAHFFBEK)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NLHIODDGEHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.APCHGALNNDA != 0)
			{
				APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
			}
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.APEDAHFFBEK != 0)
			{
				APEDAHFFBEK = FAGMGGJEEDO.APEDAHFFBEK;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
