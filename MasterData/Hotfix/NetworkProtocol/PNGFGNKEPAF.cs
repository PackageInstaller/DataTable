using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PNGFGNKEPAF : IMessage<PNGFGNKEPAF>, IMessage, IEquatable<PNGFGNKEPAF>, IDeepCloneable<PNGFGNKEPAF>, IBufferMessage
{
	private static readonly MessageParser<PNGFGNKEPAF> MMNJJHHIGGP = new MessageParser<PNGFGNKEPAF>(() => new PNGFGNKEPAF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int CMONHJJFEDM = 2;

	private uint LPCMCEFFNCK;

	public const int PACIOEMBIMJ = 3;

	private uint JMEMIHGCIIO;

	public const int MGOBGABJPAH = 4;

	private uint ECDFHGINCPC;

	public const int NJGGGGKPCMM = 5;

	private uint CLAENELCGNH;

	public const int MPOBEHPHHJI = 6;

	private uint CNHOMPHOCJF;

	public const int AHGIGIBIHKI = 7;

	private CKDAPIHINHK KMDBELGPELP;

	public const int HANHMELMOAB = 8;

	private uint OGOGNEBEBMP;

	public const int HKGDDBKCNBL = 9;

	private uint EBICKKANKAK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PNGFGNKEPAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(60);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KJAMPLGJFNO
	{
		get
		{
			return LPCMCEFFNCK;
		}
		set
		{
			LPCMCEFFNCK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MDBIIGKLMBB
	{
		get
		{
			return JMEMIHGCIIO;
		}
		set
		{
			JMEMIHGCIIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PJMFPFLMDLL
	{
		get
		{
			return CLAENELCGNH;
		}
		set
		{
			CLAENELCGNH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JLAGKOLBDPF
	{
		get
		{
			return CNHOMPHOCJF;
		}
		set
		{
			CNHOMPHOCJF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CKDAPIHINHK LCHOFNCHLGE
	{
		get
		{
			return KMDBELGPELP;
		}
		set
		{
			KMDBELGPELP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FGEKFKPFBBB
	{
		get
		{
			return OGOGNEBEBMP;
		}
		set
		{
			OGOGNEBEBMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KDLDDGGLGFI
	{
		get
		{
			return EBICKKANKAK;
		}
		set
		{
			EBICKKANKAK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PNGFGNKEPAF(PNGFGNKEPAF FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		LPCMCEFFNCK = FAGMGGJEEDO.LPCMCEFFNCK;
		JMEMIHGCIIO = FAGMGGJEEDO.JMEMIHGCIIO;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		CLAENELCGNH = FAGMGGJEEDO.CLAENELCGNH;
		CNHOMPHOCJF = FAGMGGJEEDO.CNHOMPHOCJF;
		KMDBELGPELP = FAGMGGJEEDO.KMDBELGPELP;
		OGOGNEBEBMP = FAGMGGJEEDO.OGOGNEBEBMP;
		EBICKKANKAK = FAGMGGJEEDO.EBICKKANKAK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (KJAMPLGJFNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJAMPLGJFNO);
		}
		if (MDBIIGKLMBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDBIIGKLMBB);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (PJMFPFLMDLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJMFPFLMDLL);
		}
		if (JLAGKOLBDPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLAGKOLBDPF);
		}
		if (LCHOFNCHLGE != CKDAPIHINHK.NoneNull)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LCHOFNCHLGE);
		}
		if (FGEKFKPFBBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGEKFKPFBBB);
		}
		if (KDLDDGGLGFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDLDDGGLGFI);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNGFGNKEPAF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (KJAMPLGJFNO != 0)
		{
			num ^= KJAMPLGJFNO.GetHashCode();
		}
		if (MDBIIGKLMBB != 0)
		{
			num ^= MDBIIGKLMBB.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (PJMFPFLMDLL != 0)
		{
			num ^= PJMFPFLMDLL.GetHashCode();
		}
		if (JLAGKOLBDPF != 0)
		{
			num ^= JLAGKOLBDPF.GetHashCode();
		}
		if (LCHOFNCHLGE != CKDAPIHINHK.NoneNull)
		{
			num ^= LCHOFNCHLGE.GetHashCode();
		}
		if (FGEKFKPFBBB != 0)
		{
			num ^= FGEKFKPFBBB.GetHashCode();
		}
		if (KDLDDGGLGFI != 0)
		{
			num ^= KDLDDGGLGFI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (KJAMPLGJFNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KJAMPLGJFNO);
		}
		if (MDBIIGKLMBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MDBIIGKLMBB);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (PJMFPFLMDLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PJMFPFLMDLL);
		}
		if (JLAGKOLBDPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JLAGKOLBDPF);
		}
		if (LCHOFNCHLGE != CKDAPIHINHK.NoneNull)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteEnum((int)LCHOFNCHLGE);
		}
		if (FGEKFKPFBBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FGEKFKPFBBB);
		}
		if (KDLDDGGLGFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(KDLDDGGLGFI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PNGFGNKEPAF()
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
	public bool Equals(PNGFGNKEPAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (KJAMPLGJFNO != FAGMGGJEEDO.KJAMPLGJFNO)
		{
			return false;
		}
		if (MDBIIGKLMBB != FAGMGGJEEDO.MDBIIGKLMBB)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (PJMFPFLMDLL != FAGMGGJEEDO.PJMFPFLMDLL)
		{
			return false;
		}
		if (JLAGKOLBDPF != FAGMGGJEEDO.JLAGKOLBDPF)
		{
			return false;
		}
		if (LCHOFNCHLGE != FAGMGGJEEDO.LCHOFNCHLGE)
		{
			return false;
		}
		if (FGEKFKPFBBB != FAGMGGJEEDO.FGEKFKPFBBB)
		{
			return false;
		}
		if (KDLDDGGLGFI != FAGMGGJEEDO.KDLDDGGLGFI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KJAMPLGJFNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MDBIIGKLMBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PJMFPFLMDLL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JLAGKOLBDPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LCHOFNCHLGE = (CKDAPIHINHK)NJLELAOLJLP.ReadEnum();
				break;
			case 64u:
				FGEKFKPFBBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				KDLDDGGLGFI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNGFGNKEPAF Clone()
	{
		return new PNGFGNKEPAF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PNGFGNKEPAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.KJAMPLGJFNO != 0)
			{
				KJAMPLGJFNO = FAGMGGJEEDO.KJAMPLGJFNO;
			}
			if (FAGMGGJEEDO.MDBIIGKLMBB != 0)
			{
				MDBIIGKLMBB = FAGMGGJEEDO.MDBIIGKLMBB;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.PJMFPFLMDLL != 0)
			{
				PJMFPFLMDLL = FAGMGGJEEDO.PJMFPFLMDLL;
			}
			if (FAGMGGJEEDO.JLAGKOLBDPF != 0)
			{
				JLAGKOLBDPF = FAGMGGJEEDO.JLAGKOLBDPF;
			}
			if (FAGMGGJEEDO.LCHOFNCHLGE != CKDAPIHINHK.NoneNull)
			{
				LCHOFNCHLGE = FAGMGGJEEDO.LCHOFNCHLGE;
			}
			if (FAGMGGJEEDO.FGEKFKPFBBB != 0)
			{
				FGEKFKPFBBB = FAGMGGJEEDO.FGEKFKPFBBB;
			}
			if (FAGMGGJEEDO.KDLDDGGLGFI != 0)
			{
				KDLDDGGLGFI = FAGMGGJEEDO.KDLDDGGLGFI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
