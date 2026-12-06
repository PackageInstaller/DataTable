using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GDDMMOAOICO : FNJFJGIKAEC, IMessage<GDDMMOAOICO>, IMessage, IEquatable<GDDMMOAOICO>, IDeepCloneable<GDDMMOAOICO>
{
	private static readonly MessageParser<GDDMMOAOICO> MMNJJHHIGGP = new MessageParser<GDDMMOAOICO>(() => new GDDMMOAOICO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OLPPEBKGNOB = 2;

	private int LCHBIDNJBKP;

	public const int OLDIFBHJHLO = 3;

	private uint AJJIICKJNOG;

	public const int GNCCNNFLLBM = 4;

	private JPKBLHJDOAI AIMOJMJHOEI;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int GIKGAJEPLEO = 6;

	private JPKBLHJDOAI GANGKBFGFDH;

	public const int GFPNHHCDNKD = 7;

	private JHCFGJPMEPJ GNKEJMDENCH;

	public const int IBBIHMDJMON = 8;

	private uint PCFPMIJGFPO;

	public const int OADOBNPMOEL = 9;

	private uint HHKEOEEIDMI;

	public const int CABNOGPEOCN = 10;

	private uint GMGGKNMDLAD;

	public const int FCJDELAKHDE = 11;

	private uint MLBDNILPDKI;

	[DebuggerNonUserCode]
	public static MessageParser<GDDMMOAOICO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspTalentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LHNKFCFEPCO
	{
		get
		{
			return LCHBIDNJBKP;
		}
		set
		{
			LCHBIDNJBKP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EJODPIAFEKM
	{
		get
		{
			return AJJIICKJNOG;
		}
		set
		{
			AJJIICKJNOG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FCBKDOHDMFF
	{
		get
		{
			return AIMOJMJHOEI;
		}
		set
		{
			AIMOJMJHOEI = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DIOBDKDOLJG
	{
		get
		{
			return GANGKBFGFDH;
		}
		set
		{
			GANGKBFGFDH = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ LGIBKMJCLAD
	{
		get
		{
			return GNKEJMDENCH;
		}
		set
		{
			GNKEJMDENCH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NJAPFKJDJBP
	{
		get
		{
			return PCFPMIJGFPO;
		}
		set
		{
			PCFPMIJGFPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PAPHDENDAHC
	{
		get
		{
			return HHKEOEEIDMI;
		}
		set
		{
			HHKEOEEIDMI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCPGNOGBHHP
	{
		get
		{
			return GMGGKNMDLAD;
		}
		set
		{
			GMGGKNMDLAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGMGGKHICJH
	{
		get
		{
			return MLBDNILPDKI;
		}
		set
		{
			MLBDNILPDKI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int CCLOIPPAACA => LHNKFCFEPCO;

	public uint MJIONNECADD => EJODPIAFEKM;

	public JPKBLHJDOAI GPBIJEBEGDA => FCBKDOHDMFF;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI DNPDEIPBKHA => DIOBDKDOLJG;

	public JHCFGJPMEPJ HKFMKBEHIHI => LGIBKMJCLAD;

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	public uint HMHLDBCNGLH => PAPHDENDAHC;

	public uint NPFBCDLMOGI => GCPGNOGBHHP;

	public uint BBOKPLCGEDH => OGMGGKHICJH;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDDMMOAOICO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LHNKFCFEPCO != 0)
		{
			num ^= LHNKFCFEPCO.GetHashCode();
		}
		if (EJODPIAFEKM != 0)
		{
			num ^= EJODPIAFEKM.GetHashCode();
		}
		if (AIMOJMJHOEI != null)
		{
			num ^= FCBKDOHDMFF.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (GANGKBFGFDH != null)
		{
			num ^= DIOBDKDOLJG.GetHashCode();
		}
		if (GNKEJMDENCH != null)
		{
			num ^= LGIBKMJCLAD.GetHashCode();
		}
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
		}
		if (PAPHDENDAHC != 0)
		{
			num ^= PAPHDENDAHC.GetHashCode();
		}
		if (GCPGNOGBHHP != 0)
		{
			num ^= GCPGNOGBHHP.GetHashCode();
		}
		if (OGMGGKHICJH != 0)
		{
			num ^= OGMGGKHICJH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDDMMOAOICO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LHNKFCFEPCO != 0)
		{
			LHNKFCFEPCO = FAGMGGJEEDO.LHNKFCFEPCO;
		}
		if (FAGMGGJEEDO.EJODPIAFEKM != 0)
		{
			EJODPIAFEKM = FAGMGGJEEDO.EJODPIAFEKM;
		}
		if (FAGMGGJEEDO.AIMOJMJHOEI != null)
		{
			if (AIMOJMJHOEI == null)
			{
				AIMOJMJHOEI = new JPKBLHJDOAI();
			}
			FCBKDOHDMFF.MergeFrom(FAGMGGJEEDO.FCBKDOHDMFF);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.GANGKBFGFDH != null)
		{
			if (GANGKBFGFDH == null)
			{
				GANGKBFGFDH = new JPKBLHJDOAI();
			}
			DIOBDKDOLJG.MergeFrom(FAGMGGJEEDO.DIOBDKDOLJG);
		}
		if (FAGMGGJEEDO.GNKEJMDENCH != null)
		{
			if (GNKEJMDENCH == null)
			{
				GNKEJMDENCH = new JHCFGJPMEPJ();
			}
			LGIBKMJCLAD.MergeFrom(FAGMGGJEEDO.LGIBKMJCLAD);
		}
		if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
		{
			NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
		}
		if (FAGMGGJEEDO.PAPHDENDAHC != 0)
		{
			PAPHDENDAHC = FAGMGGJEEDO.PAPHDENDAHC;
		}
		if (FAGMGGJEEDO.GCPGNOGBHHP != 0)
		{
			GCPGNOGBHHP = FAGMGGJEEDO.GCPGNOGBHHP;
		}
		if (FAGMGGJEEDO.OGMGGKHICJH != 0)
		{
			OGMGGKHICJH = FAGMGGJEEDO.OGMGGKHICJH;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GDDMMOAOICO(GDDMMOAOICO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LCHBIDNJBKP = FAGMGGJEEDO.LCHBIDNJBKP;
		AJJIICKJNOG = FAGMGGJEEDO.AJJIICKJNOG;
		FCBKDOHDMFF = ((FAGMGGJEEDO.AIMOJMJHOEI != null) ? FAGMGGJEEDO.FCBKDOHDMFF.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		DIOBDKDOLJG = ((FAGMGGJEEDO.GANGKBFGFDH != null) ? FAGMGGJEEDO.DIOBDKDOLJG.Clone() : null);
		LGIBKMJCLAD = ((FAGMGGJEEDO.GNKEJMDENCH != null) ? FAGMGGJEEDO.LGIBKMJCLAD.Clone() : null);
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
		HHKEOEEIDMI = FAGMGGJEEDO.HHKEOEEIDMI;
		GMGGKNMDLAD = FAGMGGJEEDO.GMGGKNMDLAD;
		MLBDNILPDKI = FAGMGGJEEDO.MLBDNILPDKI;
	}

	[DebuggerNonUserCode]
	public bool Equals(GDDMMOAOICO FAGMGGJEEDO)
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
		if (LHNKFCFEPCO != FAGMGGJEEDO.LHNKFCFEPCO)
		{
			return false;
		}
		if (EJODPIAFEKM != FAGMGGJEEDO.EJODPIAFEKM)
		{
			return false;
		}
		if (!object.Equals(FCBKDOHDMFF, FAGMGGJEEDO.FCBKDOHDMFF))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(DIOBDKDOLJG, FAGMGGJEEDO.DIOBDKDOLJG))
		{
			return false;
		}
		if (!object.Equals(LGIBKMJCLAD, FAGMGGJEEDO.LGIBKMJCLAD))
		{
			return false;
		}
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
		{
			return false;
		}
		if (PAPHDENDAHC != FAGMGGJEEDO.PAPHDENDAHC)
		{
			return false;
		}
		if (GCPGNOGBHHP != FAGMGGJEEDO.GCPGNOGBHHP)
		{
			return false;
		}
		if (OGMGGKHICJH != FAGMGGJEEDO.OGMGGKHICJH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GDDMMOAOICO Clone()
	{
		return new GDDMMOAOICO(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LHNKFCFEPCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LHNKFCFEPCO);
		}
		if (EJODPIAFEKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJODPIAFEKM);
		}
		if (AIMOJMJHOEI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FCBKDOHDMFF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (GANGKBFGFDH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DIOBDKDOLJG);
		}
		if (GNKEJMDENCH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LGIBKMJCLAD);
		}
		if (NJAPFKJDJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		if (PAPHDENDAHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAPHDENDAHC);
		}
		if (GCPGNOGBHHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCPGNOGBHHP);
		}
		if (OGMGGKHICJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGMGGKHICJH);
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
		if (LHNKFCFEPCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(LHNKFCFEPCO);
		}
		if (EJODPIAFEKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EJODPIAFEKM);
		}
		if (AIMOJMJHOEI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FCBKDOHDMFF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (GANGKBFGFDH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(DIOBDKDOLJG);
		}
		if (GNKEJMDENCH != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LGIBKMJCLAD);
		}
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
		}
		if (PAPHDENDAHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PAPHDENDAHC);
		}
		if (GCPGNOGBHHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(GCPGNOGBHHP);
		}
		if (OGMGGKHICJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OGMGGKHICJH);
		}
	}

	[DebuggerNonUserCode]
	public GDDMMOAOICO()
	{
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
				LHNKFCFEPCO = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				EJODPIAFEKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (AIMOJMJHOEI == null)
				{
					AIMOJMJHOEI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AIMOJMJHOEI);
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (GANGKBFGFDH == null)
				{
					GANGKBFGFDH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GANGKBFGFDH);
				break;
			case 58u:
				if (GNKEJMDENCH == null)
				{
					GNKEJMDENCH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(GNKEJMDENCH);
				break;
			case 64u:
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PAPHDENDAHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				GCPGNOGBHHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				OGMGGKHICJH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
