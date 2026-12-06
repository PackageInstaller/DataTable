using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AIGPGMOFHLN : FNJFJGIKAEC, IMessage<AIGPGMOFHLN>, IMessage, IEquatable<AIGPGMOFHLN>, IDeepCloneable<AIGPGMOFHLN>
{
	private static readonly MessageParser<AIGPGMOFHLN> MMNJJHHIGGP = new MessageParser<AIGPGMOFHLN>(() => new AIGPGMOFHLN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFBJPNLLDHP = 2;

	private uint AKOMHHLPDNB;

	public const int DFANBHCBACN = 3;

	private string AJNDMHMKELE = "";

	public const int MMBCDKOJNDB = 4;

	private uint EBNIKHKJOIM;

	public const int HAACDMAOHMH = 5;

	private string OMJKEKGKHJB = "";

	public const int OIMEDAIIGBC = 6;

	private bool DGHIABGMADP;

	public const int HJGAMILCFKD = 7;

	private uint PHKICILMGIO;

	public const int PPPOALMCCOJ = 8;

	private bool MOHPLHEAMKD;

	[DebuggerNonUserCode]
	public static MessageParser<AIGPGMOFHLN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyHandmadeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CGNAKAPCHDE
	{
		get
		{
			return EBNIKHKJOIM;
		}
		set
		{
			EBNIKHKJOIM = value;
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
	public bool HPHCEPGHLNM
	{
		get
		{
			return MOHPLHEAMKD;
		}
		set
		{
			MOHPLHEAMKD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MICLJJNHJEA => OCIPEFDNGOB;

	public string DMLMEKCKICG => GCHBLPNDOLC;

	public uint AJKLCLDAEGD => CGNAKAPCHDE;

	public string NCJNDEEICPN => LONPCPHDLHD;

	public bool HCCDMFNPANN => FODBJDFHHJC;

	public uint BBHADLCJJBB => NGLFBDAEJCB;

	public bool PNAHHJMGAPC => HPHCEPGHLNM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OCIPEFDNGOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OCIPEFDNGOB);
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GCHBLPNDOLC);
		}
		if (CGNAKAPCHDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CGNAKAPCHDE);
		}
		if (LONPCPHDLHD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(LONPCPHDLHD);
		}
		if (FODBJDFHHJC)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(FODBJDFHHJC);
		}
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		if (HPHCEPGHLNM)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(HPHCEPGHLNM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIGPGMOFHLN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OCIPEFDNGOB != 0)
		{
			num ^= OCIPEFDNGOB.GetHashCode();
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			num ^= GCHBLPNDOLC.GetHashCode();
		}
		if (CGNAKAPCHDE != 0)
		{
			num ^= CGNAKAPCHDE.GetHashCode();
		}
		if (LONPCPHDLHD.Length != 0)
		{
			num ^= LONPCPHDLHD.GetHashCode();
		}
		if (FODBJDFHHJC)
		{
			num ^= FODBJDFHHJC.GetHashCode();
		}
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		if (HPHCEPGHLNM)
		{
			num ^= HPHCEPGHLNM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AIGPGMOFHLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OCIPEFDNGOB != 0)
			{
				OCIPEFDNGOB = FAGMGGJEEDO.OCIPEFDNGOB;
			}
			if (FAGMGGJEEDO.GCHBLPNDOLC.Length != 0)
			{
				GCHBLPNDOLC = FAGMGGJEEDO.GCHBLPNDOLC;
			}
			if (FAGMGGJEEDO.CGNAKAPCHDE != 0)
			{
				CGNAKAPCHDE = FAGMGGJEEDO.CGNAKAPCHDE;
			}
			if (FAGMGGJEEDO.LONPCPHDLHD.Length != 0)
			{
				LONPCPHDLHD = FAGMGGJEEDO.LONPCPHDLHD;
			}
			if (FAGMGGJEEDO.FODBJDFHHJC)
			{
				FODBJDFHHJC = FAGMGGJEEDO.FODBJDFHHJC;
			}
			if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
			{
				NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
			}
			if (FAGMGGJEEDO.HPHCEPGHLNM)
			{
				HPHCEPGHLNM = FAGMGGJEEDO.HPHCEPGHLNM;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				OCIPEFDNGOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				GCHBLPNDOLC = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				CGNAKAPCHDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				LONPCPHDLHD = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				FODBJDFHHJC = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HPHCEPGHLNM = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AIGPGMOFHLN()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AIGPGMOFHLN FAGMGGJEEDO)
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
		if (OCIPEFDNGOB != FAGMGGJEEDO.OCIPEFDNGOB)
		{
			return false;
		}
		if (GCHBLPNDOLC != FAGMGGJEEDO.GCHBLPNDOLC)
		{
			return false;
		}
		if (CGNAKAPCHDE != FAGMGGJEEDO.CGNAKAPCHDE)
		{
			return false;
		}
		if (LONPCPHDLHD != FAGMGGJEEDO.LONPCPHDLHD)
		{
			return false;
		}
		if (FODBJDFHHJC != FAGMGGJEEDO.FODBJDFHHJC)
		{
			return false;
		}
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
		{
			return false;
		}
		if (HPHCEPGHLNM != FAGMGGJEEDO.HPHCEPGHLNM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AIGPGMOFHLN(AIGPGMOFHLN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AKOMHHLPDNB = FAGMGGJEEDO.AKOMHHLPDNB;
		AJNDMHMKELE = FAGMGGJEEDO.AJNDMHMKELE;
		EBNIKHKJOIM = FAGMGGJEEDO.EBNIKHKJOIM;
		OMJKEKGKHJB = FAGMGGJEEDO.OMJKEKGKHJB;
		DGHIABGMADP = FAGMGGJEEDO.DGHIABGMADP;
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		MOHPLHEAMKD = FAGMGGJEEDO.MOHPLHEAMKD;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OCIPEFDNGOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIPEFDNGOB);
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GCHBLPNDOLC);
		}
		if (CGNAKAPCHDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGNAKAPCHDE);
		}
		if (LONPCPHDLHD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LONPCPHDLHD);
		}
		if (FODBJDFHHJC)
		{
			num += 2;
		}
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		if (HPHCEPGHLNM)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AIGPGMOFHLN Clone()
	{
		return new AIGPGMOFHLN(this);
	}
}
