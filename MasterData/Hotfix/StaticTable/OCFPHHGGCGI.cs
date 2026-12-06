using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OCFPHHGGCGI : FNJFJGIKAEC, IMessage<OCFPHHGGCGI>, IMessage, IEquatable<OCFPHHGGCGI>, IDeepCloneable<OCFPHHGGCGI>
{
	private static readonly MessageParser<OCFPHHGGCGI> MMNJJHHIGGP = new MessageParser<OCFPHHGGCGI>(() => new OCFPHHGGCGI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LJLEIFHOOJE = 2;

	private static readonly FieldCodec<uint> MFPIELIHNFE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> ICAEBIGDDCP = new RepeatedField<uint>();

	public const int MLHNPMKKCGL = 3;

	private string HOCOELALJCN = "";

	public const int KPIBKDHLEIA = 4;

	private string NENJFHPMMPJ = "";

	public const int GGBIJGEAJJE = 5;

	private string FANPCKMOFNK = "";

	public const int DNPJAGBNHEA = 6;

	private uint LDBCKPEHEEP;

	public const int EOHEDGBLBHD = 7;

	private string EAHJFPAKIOH = "";

	public const int JFPHNDEMIEK = 8;

	private uint KLGHJGADNKC;

	public const int BHOEEEOLPHF = 9;

	private uint GHKFOPIHFOK;

	public const int KCOODOFBAPF = 10;

	private uint JDFPCLHKDHC;

	[DebuggerNonUserCode]
	public static MessageParser<OCFPHHGGCGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreCashInteractReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> MBFMPGDLIKN => ICAEBIGDDCP;

	[DebuggerNonUserCode]
	public string GKAJGGPDEPI
	{
		get
		{
			return HOCOELALJCN;
		}
		set
		{
			HOCOELALJCN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PKLGACBDJPG
	{
		get
		{
			return NENJFHPMMPJ;
		}
		set
		{
			NENJFHPMMPJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FBNNFCCJGBN
	{
		get
		{
			return FANPCKMOFNK;
		}
		set
		{
			FANPCKMOFNK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DBMHKCFIJFL
	{
		get
		{
			return LDBCKPEHEEP;
		}
		set
		{
			LDBCKPEHEEP = value;
		}
	}

	[DebuggerNonUserCode]
	public string ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint PBHHECOBOFA
	{
		get
		{
			return GHKFOPIHFOK;
		}
		set
		{
			GHKFOPIHFOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GPCIFLCECJG
	{
		get
		{
			return JDFPCLHKDHC;
		}
		set
		{
			JDFPCLHKDHC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> JDPLBAMGNAN => MBFMPGDLIKN;

	public string CONEILLICCH => GKAJGGPDEPI;

	public string LJCDACMECBD => PKLGACBDJPG;

	public string HEHGOKEBIPF => FBNNFCCJGBN;

	public uint APOICOEDKMA => DBMHKCFIJFL;

	public string EFAOABPGIJN => ODABMLGKIBL;

	public uint GAOLLCBEAPP => PFMGBJIDGNE;

	public uint OMFMJBFAIID => PBHHECOBOFA;

	public uint BMGHKLDDAKK => GPCIFLCECJG;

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
		num += ICAEBIGDDCP.CalculateSize(MFPIELIHNFE);
		if (GKAJGGPDEPI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GKAJGGPDEPI);
		}
		if (PKLGACBDJPG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PKLGACBDJPG);
		}
		if (FBNNFCCJGBN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FBNNFCCJGBN);
		}
		if (DBMHKCFIJFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBMHKCFIJFL);
		}
		if (ODABMLGKIBL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ODABMLGKIBL);
		}
		if (PFMGBJIDGNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFMGBJIDGNE);
		}
		if (PBHHECOBOFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBHHECOBOFA);
		}
		if (GPCIFLCECJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPCIFLCECJG);
		}
		return num;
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
			case 18u:
				ICAEBIGDDCP.AddEntriesFrom(NJLELAOLJLP, MFPIELIHNFE);
				break;
			case 26u:
				GKAJGGPDEPI = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				PKLGACBDJPG = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				FBNNFCCJGBN = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				DBMHKCFIJFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				ODABMLGKIBL = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				PFMGBJIDGNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PBHHECOBOFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				GPCIFLCECJG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OCFPHHGGCGI(OCFPHHGGCGI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICAEBIGDDCP = FAGMGGJEEDO.ICAEBIGDDCP.Clone();
		HOCOELALJCN = FAGMGGJEEDO.HOCOELALJCN;
		NENJFHPMMPJ = FAGMGGJEEDO.NENJFHPMMPJ;
		FANPCKMOFNK = FAGMGGJEEDO.FANPCKMOFNK;
		LDBCKPEHEEP = FAGMGGJEEDO.LDBCKPEHEEP;
		EAHJFPAKIOH = FAGMGGJEEDO.EAHJFPAKIOH;
		KLGHJGADNKC = FAGMGGJEEDO.KLGHJGADNKC;
		GHKFOPIHFOK = FAGMGGJEEDO.GHKFOPIHFOK;
		JDFPCLHKDHC = FAGMGGJEEDO.JDFPCLHKDHC;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OCFPHHGGCGI);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public OCFPHHGGCGI Clone()
	{
		return new OCFPHHGGCGI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OCFPHHGGCGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			ICAEBIGDDCP.Add(FAGMGGJEEDO.ICAEBIGDDCP);
			if (FAGMGGJEEDO.GKAJGGPDEPI.Length != 0)
			{
				GKAJGGPDEPI = FAGMGGJEEDO.GKAJGGPDEPI;
			}
			if (FAGMGGJEEDO.PKLGACBDJPG.Length != 0)
			{
				PKLGACBDJPG = FAGMGGJEEDO.PKLGACBDJPG;
			}
			if (FAGMGGJEEDO.FBNNFCCJGBN.Length != 0)
			{
				FBNNFCCJGBN = FAGMGGJEEDO.FBNNFCCJGBN;
			}
			if (FAGMGGJEEDO.DBMHKCFIJFL != 0)
			{
				DBMHKCFIJFL = FAGMGGJEEDO.DBMHKCFIJFL;
			}
			if (FAGMGGJEEDO.ODABMLGKIBL.Length != 0)
			{
				ODABMLGKIBL = FAGMGGJEEDO.ODABMLGKIBL;
			}
			if (FAGMGGJEEDO.PFMGBJIDGNE != 0)
			{
				PFMGBJIDGNE = FAGMGGJEEDO.PFMGBJIDGNE;
			}
			if (FAGMGGJEEDO.PBHHECOBOFA != 0)
			{
				PBHHECOBOFA = FAGMGGJEEDO.PBHHECOBOFA;
			}
			if (FAGMGGJEEDO.GPCIFLCECJG != 0)
			{
				GPCIFLCECJG = FAGMGGJEEDO.GPCIFLCECJG;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OCFPHHGGCGI FAGMGGJEEDO)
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
		if (!ICAEBIGDDCP.Equals(FAGMGGJEEDO.ICAEBIGDDCP))
		{
			return false;
		}
		if (GKAJGGPDEPI != FAGMGGJEEDO.GKAJGGPDEPI)
		{
			return false;
		}
		if (PKLGACBDJPG != FAGMGGJEEDO.PKLGACBDJPG)
		{
			return false;
		}
		if (FBNNFCCJGBN != FAGMGGJEEDO.FBNNFCCJGBN)
		{
			return false;
		}
		if (DBMHKCFIJFL != FAGMGGJEEDO.DBMHKCFIJFL)
		{
			return false;
		}
		if (ODABMLGKIBL != FAGMGGJEEDO.ODABMLGKIBL)
		{
			return false;
		}
		if (PFMGBJIDGNE != FAGMGGJEEDO.PFMGBJIDGNE)
		{
			return false;
		}
		if (PBHHECOBOFA != FAGMGGJEEDO.PBHHECOBOFA)
		{
			return false;
		}
		if (GPCIFLCECJG != FAGMGGJEEDO.GPCIFLCECJG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OCFPHHGGCGI()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= ICAEBIGDDCP.GetHashCode();
		if (GKAJGGPDEPI.Length != 0)
		{
			num ^= GKAJGGPDEPI.GetHashCode();
		}
		if (PKLGACBDJPG.Length != 0)
		{
			num ^= PKLGACBDJPG.GetHashCode();
		}
		if (FBNNFCCJGBN.Length != 0)
		{
			num ^= FBNNFCCJGBN.GetHashCode();
		}
		if (DBMHKCFIJFL != 0)
		{
			num ^= DBMHKCFIJFL.GetHashCode();
		}
		if (ODABMLGKIBL.Length != 0)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (PFMGBJIDGNE != 0)
		{
			num ^= PFMGBJIDGNE.GetHashCode();
		}
		if (PBHHECOBOFA != 0)
		{
			num ^= PBHHECOBOFA.GetHashCode();
		}
		if (GPCIFLCECJG != 0)
		{
			num ^= GPCIFLCECJG.GetHashCode();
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
		ICAEBIGDDCP.WriteTo(PIDKCNDGKEF, MFPIELIHNFE);
		if (GKAJGGPDEPI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GKAJGGPDEPI);
		}
		if (PKLGACBDJPG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PKLGACBDJPG);
		}
		if (FBNNFCCJGBN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FBNNFCCJGBN);
		}
		if (DBMHKCFIJFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DBMHKCFIJFL);
		}
		if (ODABMLGKIBL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(ODABMLGKIBL);
		}
		if (PFMGBJIDGNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PFMGBJIDGNE);
		}
		if (PBHHECOBOFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PBHHECOBOFA);
		}
		if (GPCIFLCECJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(GPCIFLCECJG);
		}
	}
}
