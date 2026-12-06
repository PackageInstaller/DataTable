using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PEALABKEMDJ : FNJFJGIKAEC, IMessage<PEALABKEMDJ>, IMessage, IEquatable<PEALABKEMDJ>, IDeepCloneable<PEALABKEMDJ>
{
	private static readonly MessageParser<PEALABKEMDJ> MMNJJHHIGGP = new MessageParser<PEALABKEMDJ>(() => new PEALABKEMDJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MNCONDECKKC = 2;

	private ulong BNNAPDIMJCM;

	public const int BBDJJICJJPA = 3;

	private int NEMJJPOCKBM;

	public const int FNMCGLBDFLE = 4;

	private uint LJECEHADFGE;

	public const int BHFJEENIMAH = 5;

	private uint BHDNJECHABP;

	public const int PFPBEEMBPMA = 6;

	private uint KJMAHCLANJM;

	public const int CKOMCLJOJFI = 7;

	private uint KGDMOLJLJHB;

	public const int BPPIKEJKJKJ = 8;

	private uint ONEGBEBAFEP;

	[DebuggerNonUserCode]
	public static MessageParser<PEALABKEMDJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NCharmObtainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ulong ALIJMMBGPED
	{
		get
		{
			return BNNAPDIMJCM;
		}
		set
		{
			BNNAPDIMJCM = value;
		}
	}

	[DebuggerNonUserCode]
	public int CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKDAGLLAMKB
	{
		get
		{
			return LJECEHADFGE;
		}
		set
		{
			LJECEHADFGE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AEPHFEFIGGM
	{
		get
		{
			return BHDNJECHABP;
		}
		set
		{
			BHDNJECHABP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HEGBFAIENNA
	{
		get
		{
			return KJMAHCLANJM;
		}
		set
		{
			KJMAHCLANJM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IJIGKJONFIF
	{
		get
		{
			return KGDMOLJLJHB;
		}
		set
		{
			KGDMOLJLJHB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HJDANJGKIGL
	{
		get
		{
			return ONEGBEBAFEP;
		}
		set
		{
			ONEGBEBAFEP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public ulong NMMAEDOKKFC => ALIJMMBGPED;

	public int KBHJLPGODFN => CIBOJMJBJNJ;

	public uint KCPPDJDPNHJ => OKDAGLLAMKB;

	public uint NMILCOEHABC => AEPHFEFIGGM;

	public uint GGJKEBCKKLP => HEGBFAIENNA;

	public uint DOFMPDKOKCL => IJIGKJONFIF;

	public uint DCHFKDFFOFF => HJDANJGKIGL;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEALABKEMDJ);
	}

	[DebuggerNonUserCode]
	public PEALABKEMDJ(PEALABKEMDJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BNNAPDIMJCM = FAGMGGJEEDO.BNNAPDIMJCM;
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		KJMAHCLANJM = FAGMGGJEEDO.KJMAHCLANJM;
		KGDMOLJLJHB = FAGMGGJEEDO.KGDMOLJLJHB;
		ONEGBEBAFEP = FAGMGGJEEDO.ONEGBEBAFEP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ALIJMMBGPED != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(ALIJMMBGPED);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(CIBOJMJBJNJ);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IJIGKJONFIF);
		}
		if (HJDANJGKIGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HJDANJGKIGL);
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
				ALIJMMBGPED = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HEGBFAIENNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IJIGKJONFIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HJDANJGKIGL = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (ALIJMMBGPED != 0L)
		{
			num ^= ALIJMMBGPED.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (OKDAGLLAMKB != 0)
		{
			num ^= OKDAGLLAMKB.GetHashCode();
		}
		if (AEPHFEFIGGM != 0)
		{
			num ^= AEPHFEFIGGM.GetHashCode();
		}
		if (HEGBFAIENNA != 0)
		{
			num ^= HEGBFAIENNA.GetHashCode();
		}
		if (IJIGKJONFIF != 0)
		{
			num ^= IJIGKJONFIF.GetHashCode();
		}
		if (HJDANJGKIGL != 0)
		{
			num ^= HJDANJGKIGL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PEALABKEMDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ALIJMMBGPED != 0L)
			{
				ALIJMMBGPED = FAGMGGJEEDO.ALIJMMBGPED;
			}
			if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
			{
				CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
			}
			if (FAGMGGJEEDO.OKDAGLLAMKB != 0)
			{
				OKDAGLLAMKB = FAGMGGJEEDO.OKDAGLLAMKB;
			}
			if (FAGMGGJEEDO.AEPHFEFIGGM != 0)
			{
				AEPHFEFIGGM = FAGMGGJEEDO.AEPHFEFIGGM;
			}
			if (FAGMGGJEEDO.HEGBFAIENNA != 0)
			{
				HEGBFAIENNA = FAGMGGJEEDO.HEGBFAIENNA;
			}
			if (FAGMGGJEEDO.IJIGKJONFIF != 0)
			{
				IJIGKJONFIF = FAGMGGJEEDO.IJIGKJONFIF;
			}
			if (FAGMGGJEEDO.HJDANJGKIGL != 0)
			{
				HJDANJGKIGL = FAGMGGJEEDO.HJDANJGKIGL;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PEALABKEMDJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PEALABKEMDJ FAGMGGJEEDO)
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
		if (ALIJMMBGPED != FAGMGGJEEDO.ALIJMMBGPED)
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (OKDAGLLAMKB != FAGMGGJEEDO.OKDAGLLAMKB)
		{
			return false;
		}
		if (AEPHFEFIGGM != FAGMGGJEEDO.AEPHFEFIGGM)
		{
			return false;
		}
		if (HEGBFAIENNA != FAGMGGJEEDO.HEGBFAIENNA)
		{
			return false;
		}
		if (IJIGKJONFIF != FAGMGGJEEDO.IJIGKJONFIF)
		{
			return false;
		}
		if (HJDANJGKIGL != FAGMGGJEEDO.HJDANJGKIGL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ALIJMMBGPED != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ALIJMMBGPED);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CIBOJMJBJNJ);
		}
		if (OKDAGLLAMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJIGKJONFIF);
		}
		if (HJDANJGKIGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJDANJGKIGL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PEALABKEMDJ Clone()
	{
		return new PEALABKEMDJ(this);
	}
}
