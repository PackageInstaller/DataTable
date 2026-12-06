using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MEEDPCDMAIE : FNJFJGIKAEC, IMessage<MEEDPCDMAIE>, IMessage, IEquatable<MEEDPCDMAIE>, IDeepCloneable<MEEDPCDMAIE>
{
	private static readonly MessageParser<MEEDPCDMAIE> MMNJJHHIGGP = new MessageParser<MEEDPCDMAIE>(() => new MEEDPCDMAIE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MCCANMHPFKO = 2;

	private uint AIMBCENHGIM;

	public const int KHJLDEGMBPK = 3;

	private uint NONADLJIBJH;

	public const int PDIACCOECLD = 4;

	private string EKGCKLMOPGM = "";

	public const int HAMPKKNEJJN = 5;

	private string NBKKGNIBEBF = "";

	public const int EOHEDGBLBHD = 6;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int MHFOOOMLNEE = 7;

	private JPKBLHJDOAI OELFEJLCEMO;

	public const int JFPHNDEMIEK = 8;

	private uint KLGHJGADNKC;

	public const int JFADBGMLFME = 9;

	private uint LHCPLNOFPBO;

	[DebuggerNonUserCode]
	public static MessageParser<MEEDPCDMAIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleBubbleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string FJFJHNBDGDA
	{
		get
		{
			return EKGCKLMOPGM;
		}
		set
		{
			EKGCKLMOPGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FOBAMNDJMAL
	{
		get
		{
			return NBKKGNIBEBF;
		}
		set
		{
			NBKKGNIBEBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MCGAKGFHJEA
	{
		get
		{
			return OELFEJLCEMO;
		}
		set
		{
			OELFEJLCEMO = value;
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

	public string AFMGAJCPLGL => FJFJHNBDGDA;

	public string BFLKPIDPGFC => FOBAMNDJMAL;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public JPKBLHJDOAI OOCDACDOOPE => MCGAKGFHJEA;

	public uint GAOLLCBEAPP => PFMGBJIDGNE;

	public uint LOFFJPONELO => LMOCGFBLKKG;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEEDPCDMAIE);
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
		if (FJFJHNBDGDA.Length != 0)
		{
			num ^= FJFJHNBDGDA.GetHashCode();
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num ^= FOBAMNDJMAL.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (OELFEJLCEMO != null)
		{
			num ^= MCGAKGFHJEA.GetHashCode();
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
	public MEEDPCDMAIE()
	{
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
		if (FJFJHNBDGDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FOBAMNDJMAL);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MCGAKGFHJEA);
		}
		if (PFMGBJIDGNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PFMGBJIDGNE);
		}
		if (LMOCGFBLKKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LMOCGFBLKKG);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MEEDPCDMAIE FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.FJFJHNBDGDA.Length != 0)
		{
			FJFJHNBDGDA = FAGMGGJEEDO.FJFJHNBDGDA;
		}
		if (FAGMGGJEEDO.FOBAMNDJMAL.Length != 0)
		{
			FOBAMNDJMAL = FAGMGGJEEDO.FOBAMNDJMAL;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.OELFEJLCEMO != null)
		{
			if (OELFEJLCEMO == null)
			{
				OELFEJLCEMO = new JPKBLHJDOAI();
			}
			MCGAKGFHJEA.MergeFrom(FAGMGGJEEDO.MCGAKGFHJEA);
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
	public MEEDPCDMAIE(MEEDPCDMAIE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AIMBCENHGIM = FAGMGGJEEDO.AIMBCENHGIM;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		EKGCKLMOPGM = FAGMGGJEEDO.EKGCKLMOPGM;
		NBKKGNIBEBF = FAGMGGJEEDO.NBKKGNIBEBF;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		MCGAKGFHJEA = ((FAGMGGJEEDO.OELFEJLCEMO != null) ? FAGMGGJEEDO.MCGAKGFHJEA.Clone() : null);
		KLGHJGADNKC = FAGMGGJEEDO.KLGHJGADNKC;
		LHCPLNOFPBO = FAGMGGJEEDO.LHCPLNOFPBO;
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
		if (FJFJHNBDGDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FOBAMNDJMAL);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCGAKGFHJEA);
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

	[DebuggerNonUserCode]
	public bool Equals(MEEDPCDMAIE FAGMGGJEEDO)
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
		if (FJFJHNBDGDA != FAGMGGJEEDO.FJFJHNBDGDA)
		{
			return false;
		}
		if (FOBAMNDJMAL != FAGMGGJEEDO.FOBAMNDJMAL)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (!object.Equals(MCGAKGFHJEA, FAGMGGJEEDO.MCGAKGFHJEA))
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MEEDPCDMAIE Clone()
	{
		return new MEEDPCDMAIE(this);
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
				FJFJHNBDGDA = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				FOBAMNDJMAL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 58u:
				if (OELFEJLCEMO == null)
				{
					OELFEJLCEMO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OELFEJLCEMO);
				break;
			case 64u:
				PFMGBJIDGNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				LMOCGFBLKKG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
