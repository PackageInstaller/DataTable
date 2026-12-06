using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OHNJNCCALDF : FNJFJGIKAEC, IMessage<OHNJNCCALDF>, IMessage, IEquatable<OHNJNCCALDF>, IDeepCloneable<OHNJNCCALDF>
{
	private static readonly MessageParser<OHNJNCCALDF> MMNJJHHIGGP = new MessageParser<OHNJNCCALDF>(() => new OHNJNCCALDF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MCCANMHPFKO = 2;

	private uint AIMBCENHGIM;

	public const int KHJLDEGMBPK = 3;

	private uint NONADLJIBJH;

	public const int LGCCKMDIPJB = 4;

	private JPKBLHJDOAI LLGMPMJLHPF;

	public const int APJJPHCJFAI = 5;

	private JPKBLHJDOAI HEOCNHJPFDP;

	public const int JFPHNDEMIEK = 6;

	private uint KLGHJGADNKC;

	public const int JFADBGMLFME = 7;

	private uint LHCPLNOFPBO;

	[DebuggerNonUserCode]
	public static MessageParser<OHNJNCCALDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleMonologueReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EINMCPJCGFG
	{
		get
		{
			return AIMBCENHGIM;
		}
		set
		{
			AIMBCENHGIM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NBLHOEDFMFH
	{
		get
		{
			return LLGMPMJLHPF;
		}
		set
		{
			LLGMPMJLHPF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GIALBMCKILN
	{
		get
		{
			return HEOCNHJPFDP;
		}
		set
		{
			HEOCNHJPFDP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFMGBJIDGNE
	{
		get
		{
			return KLGHJGADNKC;
		}
		set
		{
			KLGHJGADNKC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LMOCGFBLKKG
	{
		get
		{
			return LHCPLNOFPBO;
		}
		set
		{
			LHCPLNOFPBO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IPPKNICKMLE => EINMCPJCGFG;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public JPKBLHJDOAI JFCIKEAEPEA => NBLHOEDFMFH;

	public JPKBLHJDOAI GADMMNHEPFE => GIALBMCKILN;

	public uint GAOLLCBEAPP => PFMGBJIDGNE;

	public uint LOFFJPONELO => LMOCGFBLKKG;

	[DebuggerNonUserCode]
	public bool Equals(OHNJNCCALDF FAGMGGJEEDO)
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
		if (EINMCPJCGFG != FAGMGGJEEDO.EINMCPJCGFG)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (!object.Equals(NBLHOEDFMFH, FAGMGGJEEDO.NBLHOEDFMFH))
		{
			return false;
		}
		if (!object.Equals(GIALBMCKILN, FAGMGGJEEDO.GIALBMCKILN))
		{
			return false;
		}
		if (PFMGBJIDGNE != FAGMGGJEEDO.PFMGBJIDGNE)
		{
			return false;
		}
		if (LMOCGFBLKKG != FAGMGGJEEDO.LMOCGFBLKKG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OHNJNCCALDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EINMCPJCGFG != 0)
		{
			EINMCPJCGFG = FAGMGGJEEDO.EINMCPJCGFG;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.LLGMPMJLHPF != null)
		{
			if (LLGMPMJLHPF == null)
			{
				LLGMPMJLHPF = new JPKBLHJDOAI();
			}
			NBLHOEDFMFH.MergeFrom(FAGMGGJEEDO.NBLHOEDFMFH);
		}
		if (FAGMGGJEEDO.HEOCNHJPFDP != null)
		{
			if (HEOCNHJPFDP == null)
			{
				HEOCNHJPFDP = new JPKBLHJDOAI();
			}
			GIALBMCKILN.MergeFrom(FAGMGGJEEDO.GIALBMCKILN);
		}
		if (FAGMGGJEEDO.PFMGBJIDGNE != 0)
		{
			PFMGBJIDGNE = FAGMGGJEEDO.PFMGBJIDGNE;
		}
		if (FAGMGGJEEDO.LMOCGFBLKKG != 0)
		{
			LMOCGFBLKKG = FAGMGGJEEDO.LMOCGFBLKKG;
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
		if (EINMCPJCGFG != 0)
		{
			num ^= EINMCPJCGFG.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (LLGMPMJLHPF != null)
		{
			num ^= NBLHOEDFMFH.GetHashCode();
		}
		if (HEOCNHJPFDP != null)
		{
			num ^= GIALBMCKILN.GetHashCode();
		}
		if (PFMGBJIDGNE != 0)
		{
			num ^= PFMGBJIDGNE.GetHashCode();
		}
		if (LMOCGFBLKKG != 0)
		{
			num ^= LMOCGFBLKKG.GetHashCode();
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
		if (EINMCPJCGFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EINMCPJCGFG);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (LLGMPMJLHPF != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NBLHOEDFMFH);
		}
		if (HEOCNHJPFDP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GIALBMCKILN);
		}
		if (PFMGBJIDGNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PFMGBJIDGNE);
		}
		if (LMOCGFBLKKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LMOCGFBLKKG);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OHNJNCCALDF Clone()
	{
		return new OHNJNCCALDF(this);
	}

	[DebuggerNonUserCode]
	public OHNJNCCALDF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHNJNCCALDF);
	}

	[DebuggerNonUserCode]
	public OHNJNCCALDF(OHNJNCCALDF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AIMBCENHGIM = FAGMGGJEEDO.AIMBCENHGIM;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		NBLHOEDFMFH = ((FAGMGGJEEDO.LLGMPMJLHPF != null) ? FAGMGGJEEDO.NBLHOEDFMFH.Clone() : null);
		GIALBMCKILN = ((FAGMGGJEEDO.HEOCNHJPFDP != null) ? FAGMGGJEEDO.GIALBMCKILN.Clone() : null);
		KLGHJGADNKC = FAGMGGJEEDO.KLGHJGADNKC;
		LHCPLNOFPBO = FAGMGGJEEDO.LHCPLNOFPBO;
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
				EINMCPJCGFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (LLGMPMJLHPF == null)
				{
					LLGMPMJLHPF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LLGMPMJLHPF);
				break;
			case 42u:
				if (HEOCNHJPFDP == null)
				{
					HEOCNHJPFDP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HEOCNHJPFDP);
				break;
			case 48u:
				PFMGBJIDGNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LMOCGFBLKKG = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (EINMCPJCGFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EINMCPJCGFG);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (LLGMPMJLHPF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NBLHOEDFMFH);
		}
		if (HEOCNHJPFDP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GIALBMCKILN);
		}
		if (PFMGBJIDGNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFMGBJIDGNE);
		}
		if (LMOCGFBLKKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMOCGFBLKKG);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
