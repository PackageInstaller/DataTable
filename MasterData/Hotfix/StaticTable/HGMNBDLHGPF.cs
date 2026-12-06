using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HGMNBDLHGPF : FNJFJGIKAEC, IMessage<HGMNBDLHGPF>, IMessage, IEquatable<HGMNBDLHGPF>, IDeepCloneable<HGMNBDLHGPF>
{
	private static readonly MessageParser<HGMNBDLHGPF> MMNJJHHIGGP = new MessageParser<HGMNBDLHGPF>(() => new HGMNBDLHGPF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int GDKHBOOJABM = 4;

	private uint AGOIOPCCHFG;

	public const int JEBJOKALAAE = 5;

	private uint FJCILPPAGPA;

	public const int CGPNOFBMOCC = 6;

	private int MOKPCBHEEGL;

	public const int MBHKIFENKBI = 7;

	private int FDFONCIGAML;

	public const int GMKCODOEFMP = 8;

	private int CNPDGMFDEHL;

	public const int NBIMMCEPFJL = 9;

	private int MMLPBLFMBJF;

	public const int LGJGEALGIBK = 10;

	private int JCGGNJMJEHE;

	public const int MGOBGABJPAH = 11;

	private int ECDFHGINCPC;

	[DebuggerNonUserCode]
	public static MessageParser<HGMNBDLHGPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessTemplateReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJIJACOOENG
	{
		get
		{
			return FJCILPPAGPA;
		}
		set
		{
			FJCILPPAGPA = value;
		}
	}

	[DebuggerNonUserCode]
	public int BJINKGJJLAK
	{
		get
		{
			return MOKPCBHEEGL;
		}
		set
		{
			MOKPCBHEEGL = value;
		}
	}

	[DebuggerNonUserCode]
	public int EJCFMPEIFAA
	{
		get
		{
			return FDFONCIGAML;
		}
		set
		{
			FDFONCIGAML = value;
		}
	}

	[DebuggerNonUserCode]
	public int KFLAFEFHCME
	{
		get
		{
			return CNPDGMFDEHL;
		}
		set
		{
			CNPDGMFDEHL = value;
		}
	}

	[DebuggerNonUserCode]
	public int OPMIPBAOOJK
	{
		get
		{
			return MMLPBLFMBJF;
		}
		set
		{
			MMLPBLFMBJF = value;
		}
	}

	[DebuggerNonUserCode]
	public int OOPCDMFNNIE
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
	public int LDGIGHCJCIM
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint DFEOLOMNKLF => FNLEFMLEHNK;

	public uint AMJJCFHKBCD => LJIJACOOENG;

	public int JBJBANDMKHA => BJINKGJJLAK;

	public int LOKIKBMJLHO => EJCFMPEIFAA;

	public int NNFKEMAFNDI => KFLAFEFHCME;

	public int NDOGFFBIJPG => OPMIPBAOOJK;

	public int CFPDINLKEEA => OOPCDMFNNIE;

	public int GOLBJICPKEE => LDGIGHCJCIM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
		}
		if (LJIJACOOENG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJIJACOOENG);
		}
		if (BJINKGJJLAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJINKGJJLAK);
		}
		if (EJCFMPEIFAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EJCFMPEIFAA);
		}
		if (KFLAFEFHCME != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KFLAFEFHCME);
		}
		if (OPMIPBAOOJK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OPMIPBAOOJK);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OOPCDMFNNIE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LDGIGHCJCIM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (LJIJACOOENG != 0)
		{
			num ^= LJIJACOOENG.GetHashCode();
		}
		if (BJINKGJJLAK != 0)
		{
			num ^= BJINKGJJLAK.GetHashCode();
		}
		if (EJCFMPEIFAA != 0)
		{
			num ^= EJCFMPEIFAA.GetHashCode();
		}
		if (KFLAFEFHCME != 0)
		{
			num ^= KFLAFEFHCME.GetHashCode();
		}
		if (OPMIPBAOOJK != 0)
		{
			num ^= OPMIPBAOOJK.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HGMNBDLHGPF(HGMNBDLHGPF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		FJCILPPAGPA = FAGMGGJEEDO.FJCILPPAGPA;
		MOKPCBHEEGL = FAGMGGJEEDO.MOKPCBHEEGL;
		FDFONCIGAML = FAGMGGJEEDO.FDFONCIGAML;
		CNPDGMFDEHL = FAGMGGJEEDO.CNPDGMFDEHL;
		MMLPBLFMBJF = FAGMGGJEEDO.MMLPBLFMBJF;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
		}
		if (LJIJACOOENG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LJIJACOOENG);
		}
		if (BJINKGJJLAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(BJINKGJJLAK);
		}
		if (EJCFMPEIFAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(EJCFMPEIFAA);
		}
		if (KFLAFEFHCME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(KFLAFEFHCME);
		}
		if (OPMIPBAOOJK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(OPMIPBAOOJK);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(OOPCDMFNNIE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(LDGIGHCJCIM);
		}
	}

	[DebuggerNonUserCode]
	public HGMNBDLHGPF Clone()
	{
		return new HGMNBDLHGPF(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HGMNBDLHGPF);
	}

	[DebuggerNonUserCode]
	public HGMNBDLHGPF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HGMNBDLHGPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
			{
				FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
			}
			if (FAGMGGJEEDO.LJIJACOOENG != 0)
			{
				LJIJACOOENG = FAGMGGJEEDO.LJIJACOOENG;
			}
			if (FAGMGGJEEDO.BJINKGJJLAK != 0)
			{
				BJINKGJJLAK = FAGMGGJEEDO.BJINKGJJLAK;
			}
			if (FAGMGGJEEDO.EJCFMPEIFAA != 0)
			{
				EJCFMPEIFAA = FAGMGGJEEDO.EJCFMPEIFAA;
			}
			if (FAGMGGJEEDO.KFLAFEFHCME != 0)
			{
				KFLAFEFHCME = FAGMGGJEEDO.KFLAFEFHCME;
			}
			if (FAGMGGJEEDO.OPMIPBAOOJK != 0)
			{
				OPMIPBAOOJK = FAGMGGJEEDO.OPMIPBAOOJK;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HGMNBDLHGPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (LJIJACOOENG != FAGMGGJEEDO.LJIJACOOENG)
		{
			return false;
		}
		if (BJINKGJJLAK != FAGMGGJEEDO.BJINKGJJLAK)
		{
			return false;
		}
		if (EJCFMPEIFAA != FAGMGGJEEDO.EJCFMPEIFAA)
		{
			return false;
		}
		if (KFLAFEFHCME != FAGMGGJEEDO.KFLAFEFHCME)
		{
			return false;
		}
		if (OPMIPBAOOJK != FAGMGGJEEDO.OPMIPBAOOJK)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LJIJACOOENG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BJINKGJJLAK = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				EJCFMPEIFAA = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				KFLAFEFHCME = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				OPMIPBAOOJK = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
