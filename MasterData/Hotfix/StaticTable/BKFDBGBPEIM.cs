using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BKFDBGBPEIM : FNJFJGIKAEC, IMessage<BKFDBGBPEIM>, IMessage, IEquatable<BKFDBGBPEIM>, IDeepCloneable<BKFDBGBPEIM>
{
	private static readonly MessageParser<BKFDBGBPEIM> MMNJJHHIGGP = new MessageParser<BKFDBGBPEIM>(() => new BKFDBGBPEIM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int MBKDANLEPDK = 3;

	private double GCMIOPOCHGH;

	public const int MJBPDGNDJGN = 4;

	private double HEGLOHLJPIK;

	public const int ODGAJMHOMNC = 5;

	private int HMPEAJJNGEH;

	public const int MLECFIKKAPI = 6;

	private int NDMFPCFFMCO;

	public const int EPIOEDGCAKL = 7;

	private double PDEGJDAKIFC;

	public const int OPPJGNAGJAD = 8;

	private double AFLNDJPIDPM;

	public const int KOGPJNLPIAP = 9;

	private double BCPDAICIHKG;

	[DebuggerNonUserCode]
	public static MessageParser<BKFDBGBPEIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MnShootMonsterSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double NLCEOGLCJCH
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
	public double CEHCLFNIAGB
	{
		get
		{
			return HEGLOHLJPIK;
		}
		set
		{
			HEGLOHLJPIK = value;
		}
	}

	[DebuggerNonUserCode]
	public int AAHAIKPCJNC
	{
		get
		{
			return HMPEAJJNGEH;
		}
		set
		{
			HMPEAJJNGEH = value;
		}
	}

	[DebuggerNonUserCode]
	public int DOIKNOJGGDL
	{
		get
		{
			return NDMFPCFFMCO;
		}
		set
		{
			NDMFPCFFMCO = value;
		}
	}

	[DebuggerNonUserCode]
	public double IMEJIFAKFHK
	{
		get
		{
			return PDEGJDAKIFC;
		}
		set
		{
			PDEGJDAKIFC = value;
		}
	}

	[DebuggerNonUserCode]
	public double AMKNLPFBLEL
	{
		get
		{
			return AFLNDJPIDPM;
		}
		set
		{
			AFLNDJPIDPM = value;
		}
	}

	[DebuggerNonUserCode]
	public double IOGPPMLPBDE
	{
		get
		{
			return BCPDAICIHKG;
		}
		set
		{
			BCPDAICIHKG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public double PAPJDGEPNMB => NLCEOGLCJCH;

	public double DJDIEELCCBG => CEHCLFNIAGB;

	public int FOAFELJDNIJ => AAHAIKPCJNC;

	public int LOKMLJIFKIO => DOIKNOJGGDL;

	public double CBJMBGJMGIC => IMEJIFAKFHK;

	public double BOJGHFMAGEF => AMKNLPFBLEL;

	public double FMDDONDECMJ => IOGPPMLPBDE;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0.0)
		{
			num += 9;
		}
		if (CEHCLFNIAGB != 0.0)
		{
			num += 9;
		}
		if (AAHAIKPCJNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AAHAIKPCJNC);
		}
		if (DOIKNOJGGDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DOIKNOJGGDL);
		}
		if (IMEJIFAKFHK != 0.0)
		{
			num += 9;
		}
		if (AMKNLPFBLEL != 0.0)
		{
			num += 9;
		}
		if (IOGPPMLPBDE != 0.0)
		{
			num += 9;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(BKFDBGBPEIM FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (CEHCLFNIAGB != FAGMGGJEEDO.CEHCLFNIAGB)
		{
			return false;
		}
		if (AAHAIKPCJNC != FAGMGGJEEDO.AAHAIKPCJNC)
		{
			return false;
		}
		if (DOIKNOJGGDL != FAGMGGJEEDO.DOIKNOJGGDL)
		{
			return false;
		}
		if (IMEJIFAKFHK != FAGMGGJEEDO.IMEJIFAKFHK)
		{
			return false;
		}
		if (AMKNLPFBLEL != FAGMGGJEEDO.AMKNLPFBLEL)
		{
			return false;
		}
		if (IOGPPMLPBDE != FAGMGGJEEDO.IOGPPMLPBDE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BKFDBGBPEIM(BKFDBGBPEIM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HEGLOHLJPIK = FAGMGGJEEDO.HEGLOHLJPIK;
		HMPEAJJNGEH = FAGMGGJEEDO.HMPEAJJNGEH;
		NDMFPCFFMCO = FAGMGGJEEDO.NDMFPCFFMCO;
		PDEGJDAKIFC = FAGMGGJEEDO.PDEGJDAKIFC;
		AFLNDJPIDPM = FAGMGGJEEDO.AFLNDJPIDPM;
		BCPDAICIHKG = FAGMGGJEEDO.BCPDAICIHKG;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BKFDBGBPEIM()
	{
	}

	[DebuggerNonUserCode]
	public BKFDBGBPEIM Clone()
	{
		return new BKFDBGBPEIM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0.0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (CEHCLFNIAGB != 0.0)
		{
			num ^= CEHCLFNIAGB.GetHashCode();
		}
		if (AAHAIKPCJNC != 0)
		{
			num ^= AAHAIKPCJNC.GetHashCode();
		}
		if (DOIKNOJGGDL != 0)
		{
			num ^= DOIKNOJGGDL.GetHashCode();
		}
		if (IMEJIFAKFHK != 0.0)
		{
			num ^= IMEJIFAKFHK.GetHashCode();
		}
		if (AMKNLPFBLEL != 0.0)
		{
			num ^= AMKNLPFBLEL.GetHashCode();
		}
		if (IOGPPMLPBDE != 0.0)
		{
			num ^= IOGPPMLPBDE.GetHashCode();
		}
		return num;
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
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 25u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadDouble();
				break;
			case 33u:
				CEHCLFNIAGB = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
				AAHAIKPCJNC = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				DOIKNOJGGDL = NJLELAOLJLP.ReadInt32();
				break;
			case 57u:
				IMEJIFAKFHK = NJLELAOLJLP.ReadDouble();
				break;
			case 65u:
				AMKNLPFBLEL = NJLELAOLJLP.ReadDouble();
				break;
			case 73u:
				IOGPPMLPBDE = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(NLCEOGLCJCH);
		}
		if (CEHCLFNIAGB != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(CEHCLFNIAGB);
		}
		if (AAHAIKPCJNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(AAHAIKPCJNC);
		}
		if (DOIKNOJGGDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(DOIKNOJGGDL);
		}
		if (IMEJIFAKFHK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(57);
			PIDKCNDGKEF.WriteDouble(IMEJIFAKFHK);
		}
		if (AMKNLPFBLEL != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(65);
			PIDKCNDGKEF.WriteDouble(AMKNLPFBLEL);
		}
		if (IOGPPMLPBDE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(73);
			PIDKCNDGKEF.WriteDouble(IOGPPMLPBDE);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKFDBGBPEIM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BKFDBGBPEIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0.0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.CEHCLFNIAGB != 0.0)
			{
				CEHCLFNIAGB = FAGMGGJEEDO.CEHCLFNIAGB;
			}
			if (FAGMGGJEEDO.AAHAIKPCJNC != 0)
			{
				AAHAIKPCJNC = FAGMGGJEEDO.AAHAIKPCJNC;
			}
			if (FAGMGGJEEDO.DOIKNOJGGDL != 0)
			{
				DOIKNOJGGDL = FAGMGGJEEDO.DOIKNOJGGDL;
			}
			if (FAGMGGJEEDO.IMEJIFAKFHK != 0.0)
			{
				IMEJIFAKFHK = FAGMGGJEEDO.IMEJIFAKFHK;
			}
			if (FAGMGGJEEDO.AMKNLPFBLEL != 0.0)
			{
				AMKNLPFBLEL = FAGMGGJEEDO.AMKNLPFBLEL;
			}
			if (FAGMGGJEEDO.IOGPPMLPBDE != 0.0)
			{
				IOGPPMLPBDE = FAGMGGJEEDO.IOGPPMLPBDE;
			}
		}
	}
}
