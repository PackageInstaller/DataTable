using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CNMMKFNGAMN : FNJFJGIKAEC, IMessage<CNMMKFNGAMN>, IMessage, IEquatable<CNMMKFNGAMN>, IDeepCloneable<CNMMKFNGAMN>
{
	private static readonly MessageParser<CNMMKFNGAMN> MMNJJHHIGGP = new MessageParser<CNMMKFNGAMN>(() => new CNMMKFNGAMN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ADPDJHAPKEB = 2;

	private uint OCFEFLMNFDH;

	public const int LGJGEALGIBK = 3;

	private uint JCGGNJMJEHE;

	public const int OFBJPNLLDHP = 4;

	private uint AKOMHHLPDNB;

	public const int MBKDANLEPDK = 5;

	private uint GCMIOPOCHGH;

	public const int HFNEDOLDPOE = 6;

	private uint JCJCNHJNLHA;

	public const int DFANBHCBACN = 7;

	private string AJNDMHMKELE = "";

	public const int LIEICNJBGDA = 8;

	private string OCAOALLPNGF = "";

	public const int DJLPDMAFMLH = 9;

	private string FFNELNHIMMI = "";

	public const int HAACDMAOHMH = 10;

	private string OMJKEKGKHJB = "";

	public const int HJGAMILCFKD = 11;

	private uint PHKICILMGIO;

	public const int OIMEDAIIGBC = 12;

	private bool DGHIABGMADP;

	public const int LJLEIFHOOJE = 13;

	private uint ICAEBIGDDCP;

	[DebuggerNonUserCode]
	public static MessageParser<CNMMKFNGAMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HandmadeCsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BBIPLPPPFFN
	{
		get
		{
			return OCFEFLMNFDH;
		}
		set
		{
			OCFEFLMNFDH = value;
		}
	}

	[DebuggerNonUserCode]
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
	public uint OCIPEFDNGOB
	{
		get
		{
			return AKOMHHLPDNB;
		}
		set
		{
			AKOMHHLPDNB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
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
	public string GCHBLPNDOLC
	{
		get
		{
			return AJNDMHMKELE;
		}
		set
		{
			AJNDMHMKELE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LPNLPCIPGPL
	{
		get
		{
			return OCAOALLPNGF;
		}
		set
		{
			OCAOALLPNGF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DJJKIJMMOMF
	{
		get
		{
			return FFNELNHIMMI;
		}
		set
		{
			FFNELNHIMMI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LONPCPHDLHD
	{
		get
		{
			return OMJKEKGKHJB;
		}
		set
		{
			OMJKEKGKHJB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NGLFBDAEJCB
	{
		get
		{
			return PHKICILMGIO;
		}
		set
		{
			PHKICILMGIO = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FODBJDFHHJC
	{
		get
		{
			return DGHIABGMADP;
		}
		set
		{
			DGHIABGMADP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBFMPGDLIKN
	{
		get
		{
			return ICAEBIGDDCP;
		}
		set
		{
			ICAEBIGDDCP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OIAPNLFMIFI => BBIPLPPPFFN;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	public uint MICLJJNHJEA => OCIPEFDNGOB;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public string DMLMEKCKICG => GCHBLPNDOLC;

	public string FLFACOEDHGC => LPNLPCIPGPL;

	public string BGDMCMHAOEP => DJJKIJMMOMF;

	public string NCJNDEEICPN => LONPCPHDLHD;

	public uint BBHADLCJJBB => NGLFBDAEJCB;

	public bool HCCDMFNPANN => FODBJDFHHJC;

	public uint JDPLBAMGNAN => MBFMPGDLIKN;

	[DebuggerNonUserCode]
	public bool Equals(CNMMKFNGAMN FAGMGGJEEDO)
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
		if (BBIPLPPPFFN != FAGMGGJEEDO.BBIPLPPPFFN)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (OCIPEFDNGOB != FAGMGGJEEDO.OCIPEFDNGOB)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (GCHBLPNDOLC != FAGMGGJEEDO.GCHBLPNDOLC)
		{
			return false;
		}
		if (LPNLPCIPGPL != FAGMGGJEEDO.LPNLPCIPGPL)
		{
			return false;
		}
		if (DJJKIJMMOMF != FAGMGGJEEDO.DJJKIJMMOMF)
		{
			return false;
		}
		if (LONPCPHDLHD != FAGMGGJEEDO.LONPCPHDLHD)
		{
			return false;
		}
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
		{
			return false;
		}
		if (FODBJDFHHJC != FAGMGGJEEDO.FODBJDFHHJC)
		{
			return false;
		}
		if (MBFMPGDLIKN != FAGMGGJEEDO.MBFMPGDLIKN)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNMMKFNGAMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BBIPLPPPFFN != 0)
			{
				BBIPLPPPFFN = FAGMGGJEEDO.BBIPLPPPFFN;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.OCIPEFDNGOB != 0)
			{
				OCIPEFDNGOB = FAGMGGJEEDO.OCIPEFDNGOB;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.GCHBLPNDOLC.Length != 0)
			{
				GCHBLPNDOLC = FAGMGGJEEDO.GCHBLPNDOLC;
			}
			if (FAGMGGJEEDO.LPNLPCIPGPL.Length != 0)
			{
				LPNLPCIPGPL = FAGMGGJEEDO.LPNLPCIPGPL;
			}
			if (FAGMGGJEEDO.DJJKIJMMOMF.Length != 0)
			{
				DJJKIJMMOMF = FAGMGGJEEDO.DJJKIJMMOMF;
			}
			if (FAGMGGJEEDO.LONPCPHDLHD.Length != 0)
			{
				LONPCPHDLHD = FAGMGGJEEDO.LONPCPHDLHD;
			}
			if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
			{
				NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
			}
			if (FAGMGGJEEDO.FODBJDFHHJC)
			{
				FODBJDFHHJC = FAGMGGJEEDO.FODBJDFHHJC;
			}
			if (FAGMGGJEEDO.MBFMPGDLIKN != 0)
			{
				MBFMPGDLIKN = FAGMGGJEEDO.MBFMPGDLIKN;
			}
		}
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
				BBIPLPPPFFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OCIPEFDNGOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				GCHBLPNDOLC = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				LPNLPCIPGPL = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				DJJKIJMMOMF = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				LONPCPHDLHD = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				FODBJDFHHJC = NJLELAOLJLP.ReadBool();
				break;
			case 104u:
				MBFMPGDLIKN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CNMMKFNGAMN(CNMMKFNGAMN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OCFEFLMNFDH = FAGMGGJEEDO.OCFEFLMNFDH;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		AKOMHHLPDNB = FAGMGGJEEDO.AKOMHHLPDNB;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		AJNDMHMKELE = FAGMGGJEEDO.AJNDMHMKELE;
		OCAOALLPNGF = FAGMGGJEEDO.OCAOALLPNGF;
		FFNELNHIMMI = FAGMGGJEEDO.FFNELNHIMMI;
		OMJKEKGKHJB = FAGMGGJEEDO.OMJKEKGKHJB;
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		DGHIABGMADP = FAGMGGJEEDO.DGHIABGMADP;
		ICAEBIGDDCP = FAGMGGJEEDO.ICAEBIGDDCP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CNMMKFNGAMN()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BBIPLPPPFFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBIPLPPPFFN);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (OCIPEFDNGOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIPEFDNGOB);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GCHBLPNDOLC);
		}
		if (LPNLPCIPGPL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LPNLPCIPGPL);
		}
		if (DJJKIJMMOMF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DJJKIJMMOMF);
		}
		if (LONPCPHDLHD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LONPCPHDLHD);
		}
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		if (FODBJDFHHJC)
		{
			num += 2;
		}
		if (MBFMPGDLIKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBFMPGDLIKN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BBIPLPPPFFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BBIPLPPPFFN);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (OCIPEFDNGOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OCIPEFDNGOB);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GCHBLPNDOLC);
		}
		if (LPNLPCIPGPL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(LPNLPCIPGPL);
		}
		if (DJJKIJMMOMF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(DJJKIJMMOMF);
		}
		if (LONPCPHDLHD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(LONPCPHDLHD);
		}
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		if (FODBJDFHHJC)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(FODBJDFHHJC);
		}
		if (MBFMPGDLIKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(MBFMPGDLIKN);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BBIPLPPPFFN != 0)
		{
			num ^= BBIPLPPPFFN.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (OCIPEFDNGOB != 0)
		{
			num ^= OCIPEFDNGOB.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			num ^= GCHBLPNDOLC.GetHashCode();
		}
		if (LPNLPCIPGPL.Length != 0)
		{
			num ^= LPNLPCIPGPL.GetHashCode();
		}
		if (DJJKIJMMOMF.Length != 0)
		{
			num ^= DJJKIJMMOMF.GetHashCode();
		}
		if (LONPCPHDLHD.Length != 0)
		{
			num ^= LONPCPHDLHD.GetHashCode();
		}
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		if (FODBJDFHHJC)
		{
			num ^= FODBJDFHHJC.GetHashCode();
		}
		if (MBFMPGDLIKN != 0)
		{
			num ^= MBFMPGDLIKN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNMMKFNGAMN);
	}

	[DebuggerNonUserCode]
	public CNMMKFNGAMN Clone()
	{
		return new CNMMKFNGAMN(this);
	}
}
