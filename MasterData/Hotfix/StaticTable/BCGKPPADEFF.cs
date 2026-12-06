using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BCGKPPADEFF : FNJFJGIKAEC, IMessage<BCGKPPADEFF>, IMessage, IEquatable<BCGKPPADEFF>, IDeepCloneable<BCGKPPADEFF>
{
	private static readonly MessageParser<BCGKPPADEFF> MMNJJHHIGGP = new MessageParser<BCGKPPADEFF>(() => new BCGKPPADEFF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int DIAGJAFMLDG = 3;

	private uint OEAKHJBJOGL;

	public const int DKJKFLBJHDN = 4;

	private uint HAGAJFIDGDA;

	public const int ALDOCJALAEJ = 5;

	private JPKBLHJDOAI DKGAEIOKFDB;

	public const int AALHKFHBOCM = 6;

	private static readonly FieldCodec<uint> OGIGKPHHLLE = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> OMLOJJDBFPH = new RepeatedField<uint>();

	public const int FJMLNFDHMCO = 7;

	private uint GKBKDIGIGFP;

	public const int DBJNJFNLOCA = 8;

	private uint JIDLPPILCBJ;

	public const int CGJINBPJOKF = 9;

	private uint EKFIAKGCPOC;

	[DebuggerNonUserCode]
	public static MessageParser<BCGKPPADEFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyShopSpecialRefreshReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public uint ACFKGECKPCP
	{
		get
		{
			return OEAKHJBJOGL;
		}
		set
		{
			OEAKHJBJOGL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AOMBMMLINJJ
	{
		get
		{
			return HAGAJFIDGDA;
		}
		set
		{
			HAGAJFIDGDA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OEMEPAPOFAB
	{
		get
		{
			return DKGAEIOKFDB;
		}
		set
		{
			DKGAEIOKFDB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LGKKBAIADIO => OMLOJJDBFPH;

	[DebuggerNonUserCode]
	public uint LPPGBGPPOHD
	{
		get
		{
			return GKBKDIGIGFP;
		}
		set
		{
			GKBKDIGIGFP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPCPBGFEHJJ
	{
		get
		{
			return JIDLPPILCBJ;
		}
		set
		{
			JIDLPPILCBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EBGEFPCFPIK
	{
		get
		{
			return EKFIAKGCPOC;
		}
		set
		{
			EKFIAKGCPOC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint OLHFFECDNFK => ACFKGECKPCP;

	public uint MEABEPELKID => AOMBMMLINJJ;

	public JPKBLHJDOAI CHNNKOOINLC => OEMEPAPOFAB;

	public RepeatedField<uint> KJEGDNJCILP => LGKKBAIADIO;

	public uint HBKHEIPIGLF => LPPGBGPPOHD;

	public uint GJFECHACHOI => JPCPBGFEHJJ;

	public uint PCGELFABHFL => EBGEFPCFPIK;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (ACFKGECKPCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ACFKGECKPCP);
		}
		if (AOMBMMLINJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AOMBMMLINJJ);
		}
		if (DKGAEIOKFDB != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(OEMEPAPOFAB);
		}
		OMLOJJDBFPH.WriteTo(PIDKCNDGKEF, OGIGKPHHLLE);
		if (LPPGBGPPOHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LPPGBGPPOHD);
		}
		if (JPCPBGFEHJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JPCPBGFEHJJ);
		}
		if (EBGEFPCFPIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EBGEFPCFPIK);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (ACFKGECKPCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACFKGECKPCP);
		}
		if (AOMBMMLINJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOMBMMLINJJ);
		}
		if (DKGAEIOKFDB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OEMEPAPOFAB);
		}
		num += OMLOJJDBFPH.CalculateSize(OGIGKPHHLLE);
		if (LPPGBGPPOHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPPGBGPPOHD);
		}
		if (JPCPBGFEHJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPCPBGFEHJJ);
		}
		if (EBGEFPCFPIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBGEFPCFPIK);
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
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (ACFKGECKPCP != 0)
		{
			num ^= ACFKGECKPCP.GetHashCode();
		}
		if (AOMBMMLINJJ != 0)
		{
			num ^= AOMBMMLINJJ.GetHashCode();
		}
		if (DKGAEIOKFDB != null)
		{
			num ^= OEMEPAPOFAB.GetHashCode();
		}
		num ^= OMLOJJDBFPH.GetHashCode();
		if (LPPGBGPPOHD != 0)
		{
			num ^= LPPGBGPPOHD.GetHashCode();
		}
		if (JPCPBGFEHJJ != 0)
		{
			num ^= JPCPBGFEHJJ.GetHashCode();
		}
		if (EBGEFPCFPIK != 0)
		{
			num ^= EBGEFPCFPIK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BCGKPPADEFF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BCGKPPADEFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.ACFKGECKPCP != 0)
		{
			ACFKGECKPCP = FAGMGGJEEDO.ACFKGECKPCP;
		}
		if (FAGMGGJEEDO.AOMBMMLINJJ != 0)
		{
			AOMBMMLINJJ = FAGMGGJEEDO.AOMBMMLINJJ;
		}
		if (FAGMGGJEEDO.DKGAEIOKFDB != null)
		{
			if (DKGAEIOKFDB == null)
			{
				DKGAEIOKFDB = new JPKBLHJDOAI();
			}
			OEMEPAPOFAB.MergeFrom(FAGMGGJEEDO.OEMEPAPOFAB);
		}
		OMLOJJDBFPH.Add(FAGMGGJEEDO.OMLOJJDBFPH);
		if (FAGMGGJEEDO.LPPGBGPPOHD != 0)
		{
			LPPGBGPPOHD = FAGMGGJEEDO.LPPGBGPPOHD;
		}
		if (FAGMGGJEEDO.JPCPBGFEHJJ != 0)
		{
			JPCPBGFEHJJ = FAGMGGJEEDO.JPCPBGFEHJJ;
		}
		if (FAGMGGJEEDO.EBGEFPCFPIK != 0)
		{
			EBGEFPCFPIK = FAGMGGJEEDO.EBGEFPCFPIK;
		}
	}

	[DebuggerNonUserCode]
	public BCGKPPADEFF()
	{
	}

	[DebuggerNonUserCode]
	public BCGKPPADEFF(BCGKPPADEFF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		OEAKHJBJOGL = FAGMGGJEEDO.OEAKHJBJOGL;
		HAGAJFIDGDA = FAGMGGJEEDO.HAGAJFIDGDA;
		OEMEPAPOFAB = ((FAGMGGJEEDO.DKGAEIOKFDB != null) ? FAGMGGJEEDO.OEMEPAPOFAB.Clone() : null);
		OMLOJJDBFPH = FAGMGGJEEDO.OMLOJJDBFPH.Clone();
		GKBKDIGIGFP = FAGMGGJEEDO.GKBKDIGIGFP;
		JIDLPPILCBJ = FAGMGGJEEDO.JIDLPPILCBJ;
		EKFIAKGCPOC = FAGMGGJEEDO.EKFIAKGCPOC;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(BCGKPPADEFF FAGMGGJEEDO)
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
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (ACFKGECKPCP != FAGMGGJEEDO.ACFKGECKPCP)
		{
			return false;
		}
		if (AOMBMMLINJJ != FAGMGGJEEDO.AOMBMMLINJJ)
		{
			return false;
		}
		if (!object.Equals(OEMEPAPOFAB, FAGMGGJEEDO.OEMEPAPOFAB))
		{
			return false;
		}
		if (!OMLOJJDBFPH.Equals(FAGMGGJEEDO.OMLOJJDBFPH))
		{
			return false;
		}
		if (LPPGBGPPOHD != FAGMGGJEEDO.LPPGBGPPOHD)
		{
			return false;
		}
		if (JPCPBGFEHJJ != FAGMGGJEEDO.JPCPBGFEHJJ)
		{
			return false;
		}
		if (EBGEFPCFPIK != FAGMGGJEEDO.EBGEFPCFPIK)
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ACFKGECKPCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AOMBMMLINJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (DKGAEIOKFDB == null)
				{
					DKGAEIOKFDB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DKGAEIOKFDB);
				break;
			case 48u:
			case 50u:
				OMLOJJDBFPH.AddEntriesFrom(NJLELAOLJLP, OGIGKPHHLLE);
				break;
			case 56u:
				LPPGBGPPOHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JPCPBGFEHJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EBGEFPCFPIK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BCGKPPADEFF Clone()
	{
		return new BCGKPPADEFF(this);
	}
}
