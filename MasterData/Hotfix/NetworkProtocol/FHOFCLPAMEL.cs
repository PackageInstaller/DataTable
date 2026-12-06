using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FHOFCLPAMEL : IMessage<FHOFCLPAMEL>, IMessage, IEquatable<FHOFCLPAMEL>, IDeepCloneable<FHOFCLPAMEL>, IBufferMessage
{
	private static readonly MessageParser<FHOFCLPAMEL> MMNJJHHIGGP = new MessageParser<FHOFCLPAMEL>(() => new FHOFCLPAMEL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DACPKBFJEJK = 1;

	private uint BFPKBMJMIMO;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int LPDMKABEHLJ = 3;

	private uint PPEKMLDDNND;

	public const int HFMCMOJKAOP = 4;

	private uint PFCBENCOBAJ;

	public const int POBNBPCKKHN = 5;

	private uint DOHGEPDAIKB;

	public const int ACAOOIHDPBO = 6;

	private uint NMOJFFNJNMC;

	public const int LGJGEALGIBK = 7;

	private uint JCGGNJMJEHE;

	public const int JHNFLJGMLJN = 8;

	private uint OCCELBOOKHD;

	public const int GJNIJOFJKNE = 9;

	private uint DPJBHLDALCO;

	public const int DMBLANODMLL = 10;

	private uint AKOBLLEIPPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FHOFCLPAMEL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(112);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BPJCJIHPGAO
	{
		get
		{
			return PFCBENCOBAJ;
		}
		set
		{
			PFCBENCOBAJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KHGDAPBCJLA
	{
		get
		{
			return DOHGEPDAIKB;
		}
		set
		{
			DOHGEPDAIKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KDIGCFFCEJM
	{
		get
		{
			return NMOJFFNJNMC;
		}
		set
		{
			NMOJFFNJNMC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint OOHIGDCLJMD
	{
		get
		{
			return DPJBHLDALCO;
		}
		set
		{
			DPJBHLDALCO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MBDABOECGJH
	{
		get
		{
			return AKOBLLEIPPI;
		}
		set
		{
			AKOBLLEIPPI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHOFCLPAMEL(FHOFCLPAMEL FAGMGGJEEDO)
		: this()
	{
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		PFCBENCOBAJ = FAGMGGJEEDO.PFCBENCOBAJ;
		DOHGEPDAIKB = FAGMGGJEEDO.DOHGEPDAIKB;
		NMOJFFNJNMC = FAGMGGJEEDO.NMOJFFNJNMC;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		DPJBHLDALCO = FAGMGGJEEDO.DPJBHLDALCO;
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI;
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
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BPJCJIHPGAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KHGDAPBCJLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KDIGCFFCEJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OOHIGDCLJMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MBDABOECGJH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (BPJCJIHPGAO != 0)
		{
			num ^= BPJCJIHPGAO.GetHashCode();
		}
		if (KHGDAPBCJLA != 0)
		{
			num ^= KHGDAPBCJLA.GetHashCode();
		}
		if (KDIGCFFCEJM != 0)
		{
			num ^= KDIGCFFCEJM.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (OOHIGDCLJMD != 0)
		{
			num ^= OOHIGDCLJMD.GetHashCode();
		}
		if (MBDABOECGJH != 0)
		{
			num ^= MBDABOECGJH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHOFCLPAMEL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHOFCLPAMEL Clone()
	{
		return new FHOFCLPAMEL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (BPJCJIHPGAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPJCJIHPGAO);
		}
		if (KHGDAPBCJLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHGDAPBCJLA);
		}
		if (KDIGCFFCEJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDIGCFFCEJM);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (OOHIGDCLJMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOHIGDCLJMD);
		}
		if (MBDABOECGJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBDABOECGJH);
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
	public void MergeFrom(FHOFCLPAMEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.BPJCJIHPGAO != 0)
			{
				BPJCJIHPGAO = FAGMGGJEEDO.BPJCJIHPGAO;
			}
			if (FAGMGGJEEDO.KHGDAPBCJLA != 0)
			{
				KHGDAPBCJLA = FAGMGGJEEDO.KHGDAPBCJLA;
			}
			if (FAGMGGJEEDO.KDIGCFFCEJM != 0)
			{
				KDIGCFFCEJM = FAGMGGJEEDO.KDIGCFFCEJM;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.OOHIGDCLJMD != 0)
			{
				OOHIGDCLJMD = FAGMGGJEEDO.OOHIGDCLJMD;
			}
			if (FAGMGGJEEDO.MBDABOECGJH != 0)
			{
				MBDABOECGJH = FAGMGGJEEDO.MBDABOECGJH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHOFCLPAMEL()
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
	public bool Equals(FHOFCLPAMEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (BPJCJIHPGAO != FAGMGGJEEDO.BPJCJIHPGAO)
		{
			return false;
		}
		if (KHGDAPBCJLA != FAGMGGJEEDO.KHGDAPBCJLA)
		{
			return false;
		}
		if (KDIGCFFCEJM != FAGMGGJEEDO.KDIGCFFCEJM)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (OOHIGDCLJMD != FAGMGGJEEDO.OOHIGDCLJMD)
		{
			return false;
		}
		if (MBDABOECGJH != FAGMGGJEEDO.MBDABOECGJH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (BPJCJIHPGAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BPJCJIHPGAO);
		}
		if (KHGDAPBCJLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KHGDAPBCJLA);
		}
		if (KDIGCFFCEJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KDIGCFFCEJM);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (OOHIGDCLJMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OOHIGDCLJMD);
		}
		if (MBDABOECGJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MBDABOECGJH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
