using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KLDEMEKKICE : FNJFJGIKAEC, IMessage<KLDEMEKKICE>, IMessage, IEquatable<KLDEMEKKICE>, IDeepCloneable<KLDEMEKKICE>
{
	private static readonly MessageParser<KLDEMEKKICE> MMNJJHHIGGP = new MessageParser<KLDEMEKKICE>(() => new KLDEMEKKICE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MNHMFBNECDB = 2;

	private static readonly FieldCodec<uint> ADCJFJDHOPN = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> IPDOFEEEAON = new RepeatedField<uint>();

	public const int IDDCCEEDIKK = 3;

	private uint JMGDKMOLFMP;

	public const int HEJDNPFJAJD = 4;

	private static readonly MapField<uint, uint>.Codec EKMDINMFCGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> OMGJGEFHFGD = new MapField<uint, uint>();

	public const int AKNHAJBEAGD = 5;

	private uint ACDJDJJJPFE;

	public const int HBIAMGFJIPP = 6;

	private string NLIPHGEKMKE = "";

	public const int FNEKBPPEKPG = 7;

	private uint KCBKDKKLJIJ;

	public const int LNDEGNHJEMG = 8;

	private int MFCGNIIGEAL;

	public const int IHBLMEKBBHJ = 9;

	private static readonly FieldCodec<uint> GAHPNJJGGJO = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> PCIDGGHPOFG = new RepeatedField<uint>();

	public const int KEFMGKENKNO = 10;

	private string PDKEGDFNCEN = "";

	public const int JANEBMJOPPJ = 11;

	private string FEDJLODLOKB = "";

	[DebuggerNonUserCode]
	public static MessageParser<KLDEMEKKICE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> NKMDJBDACNF => IPDOFEEEAON;

	[DebuggerNonUserCode]
	public uint BNNPIGHEGDI
	{
		get
		{
			return JMGDKMOLFMP;
		}
		set
		{
			JMGDKMOLFMP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> BAAFFGEDLBK => OMGJGEFHFGD;

	[DebuggerNonUserCode]
	public uint FMBBNDGICIK
	{
		get
		{
			return ACDJDJJJPFE;
		}
		set
		{
			ACDJDJJJPFE = value;
		}
	}

	[DebuggerNonUserCode]
	public string KJMKNIGOMGO
	{
		get
		{
			return NLIPHGEKMKE;
		}
		set
		{
			NLIPHGEKMKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OINLJGAIAHL
	{
		get
		{
			return KCBKDKKLJIJ;
		}
		set
		{
			KCBKDKKLJIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CHOCADJGAKM
	{
		get
		{
			return MFCGNIIGEAL;
		}
		set
		{
			MFCGNIIGEAL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IGMOELHLMNB => PCIDGGHPOFG;

	[DebuggerNonUserCode]
	public string GCINOCHADFN
	{
		get
		{
			return PDKEGDFNCEN;
		}
		set
		{
			PDKEGDFNCEN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GDFFPHIAMAP
	{
		get
		{
			return FEDJLODLOKB;
		}
		set
		{
			FEDJLODLOKB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> LHABJFACFDL => NKMDJBDACNF;

	public uint MLDLIHPEINM => BNNPIGHEGDI;

	public MapField<uint, uint> EMPMEEGDDMO => BAAFFGEDLBK;

	public uint FGIGJGNBPAH => FMBBNDGICIK;

	public string GBLAHMJAAPE => KJMKNIGOMGO;

	public uint CGEJJBBMAJA => OINLJGAIAHL;

	public int ELOJJLILIPI => CHOCADJGAKM;

	public RepeatedField<uint> DCHICILLJMH => IGMOELHLMNB;

	public string FBGNJOEKAGM => GCINOCHADFN;

	public string ANHJMJGOCIA => GDFFPHIAMAP;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= IPDOFEEEAON.GetHashCode();
		if (BNNPIGHEGDI != 0)
		{
			num ^= BNNPIGHEGDI.GetHashCode();
		}
		num ^= BAAFFGEDLBK.GetHashCode();
		if (FMBBNDGICIK != 0)
		{
			num ^= FMBBNDGICIK.GetHashCode();
		}
		if (KJMKNIGOMGO.Length != 0)
		{
			num ^= KJMKNIGOMGO.GetHashCode();
		}
		if (OINLJGAIAHL != 0)
		{
			num ^= OINLJGAIAHL.GetHashCode();
		}
		if (CHOCADJGAKM != 0)
		{
			num ^= CHOCADJGAKM.GetHashCode();
		}
		num ^= PCIDGGHPOFG.GetHashCode();
		if (GCINOCHADFN.Length != 0)
		{
			num ^= GCINOCHADFN.GetHashCode();
		}
		if (GDFFPHIAMAP.Length != 0)
		{
			num ^= GDFFPHIAMAP.GetHashCode();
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
		IPDOFEEEAON.WriteTo(PIDKCNDGKEF, ADCJFJDHOPN);
		if (BNNPIGHEGDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BNNPIGHEGDI);
		}
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, EKMDINMFCGK);
		if (FMBBNDGICIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FMBBNDGICIK);
		}
		if (KJMKNIGOMGO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(KJMKNIGOMGO);
		}
		if (OINLJGAIAHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OINLJGAIAHL);
		}
		if (CHOCADJGAKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(CHOCADJGAKM);
		}
		PCIDGGHPOFG.WriteTo(PIDKCNDGKEF, GAHPNJJGGJO);
		if (GCINOCHADFN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(GCINOCHADFN);
		}
		if (GDFFPHIAMAP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(GDFFPHIAMAP);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLDEMEKKICE);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += IPDOFEEEAON.CalculateSize(ADCJFJDHOPN);
		if (BNNPIGHEGDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNNPIGHEGDI);
		}
		num += OMGJGEFHFGD.CalculateSize(EKMDINMFCGK);
		if (FMBBNDGICIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMBBNDGICIK);
		}
		if (KJMKNIGOMGO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KJMKNIGOMGO);
		}
		if (OINLJGAIAHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OINLJGAIAHL);
		}
		if (CHOCADJGAKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CHOCADJGAKM);
		}
		num += PCIDGGHPOFG.CalculateSize(GAHPNJJGGJO);
		if (GCINOCHADFN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GCINOCHADFN);
		}
		if (GDFFPHIAMAP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GDFFPHIAMAP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KLDEMEKKICE Clone()
	{
		return new KLDEMEKKICE(this);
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
				IPDOFEEEAON.AddEntriesFrom(NJLELAOLJLP, ADCJFJDHOPN);
				break;
			case 24u:
				BNNPIGHEGDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, EKMDINMFCGK);
				break;
			case 40u:
				FMBBNDGICIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				KJMKNIGOMGO = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				OINLJGAIAHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CHOCADJGAKM = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
			case 74u:
				PCIDGGHPOFG.AddEntriesFrom(NJLELAOLJLP, GAHPNJJGGJO);
				break;
			case 82u:
				GCINOCHADFN = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				GDFFPHIAMAP = NJLELAOLJLP.ReadString();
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
	public void MergeFrom(KLDEMEKKICE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			IPDOFEEEAON.Add(FAGMGGJEEDO.IPDOFEEEAON);
			if (FAGMGGJEEDO.BNNPIGHEGDI != 0)
			{
				BNNPIGHEGDI = FAGMGGJEEDO.BNNPIGHEGDI;
			}
			OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
			if (FAGMGGJEEDO.FMBBNDGICIK != 0)
			{
				FMBBNDGICIK = FAGMGGJEEDO.FMBBNDGICIK;
			}
			if (FAGMGGJEEDO.KJMKNIGOMGO.Length != 0)
			{
				KJMKNIGOMGO = FAGMGGJEEDO.KJMKNIGOMGO;
			}
			if (FAGMGGJEEDO.OINLJGAIAHL != 0)
			{
				OINLJGAIAHL = FAGMGGJEEDO.OINLJGAIAHL;
			}
			if (FAGMGGJEEDO.CHOCADJGAKM != 0)
			{
				CHOCADJGAKM = FAGMGGJEEDO.CHOCADJGAKM;
			}
			PCIDGGHPOFG.Add(FAGMGGJEEDO.PCIDGGHPOFG);
			if (FAGMGGJEEDO.GCINOCHADFN.Length != 0)
			{
				GCINOCHADFN = FAGMGGJEEDO.GCINOCHADFN;
			}
			if (FAGMGGJEEDO.GDFFPHIAMAP.Length != 0)
			{
				GDFFPHIAMAP = FAGMGGJEEDO.GDFFPHIAMAP;
			}
		}
	}

	[DebuggerNonUserCode]
	public KLDEMEKKICE()
	{
	}

	[DebuggerNonUserCode]
	public KLDEMEKKICE(KLDEMEKKICE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IPDOFEEEAON = FAGMGGJEEDO.IPDOFEEEAON.Clone();
		JMGDKMOLFMP = FAGMGGJEEDO.JMGDKMOLFMP;
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
		ACDJDJJJPFE = FAGMGGJEEDO.ACDJDJJJPFE;
		NLIPHGEKMKE = FAGMGGJEEDO.NLIPHGEKMKE;
		KCBKDKKLJIJ = FAGMGGJEEDO.KCBKDKKLJIJ;
		MFCGNIIGEAL = FAGMGGJEEDO.MFCGNIIGEAL;
		PCIDGGHPOFG = FAGMGGJEEDO.PCIDGGHPOFG.Clone();
		PDKEGDFNCEN = FAGMGGJEEDO.PDKEGDFNCEN;
		FEDJLODLOKB = FAGMGGJEEDO.FEDJLODLOKB;
	}

	[DebuggerNonUserCode]
	public bool Equals(KLDEMEKKICE FAGMGGJEEDO)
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
		if (!IPDOFEEEAON.Equals(FAGMGGJEEDO.IPDOFEEEAON))
		{
			return false;
		}
		if (BNNPIGHEGDI != FAGMGGJEEDO.BNNPIGHEGDI)
		{
			return false;
		}
		if (!BAAFFGEDLBK.Equals(FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (FMBBNDGICIK != FAGMGGJEEDO.FMBBNDGICIK)
		{
			return false;
		}
		if (KJMKNIGOMGO != FAGMGGJEEDO.KJMKNIGOMGO)
		{
			return false;
		}
		if (OINLJGAIAHL != FAGMGGJEEDO.OINLJGAIAHL)
		{
			return false;
		}
		if (CHOCADJGAKM != FAGMGGJEEDO.CHOCADJGAKM)
		{
			return false;
		}
		if (!PCIDGGHPOFG.Equals(FAGMGGJEEDO.PCIDGGHPOFG))
		{
			return false;
		}
		if (GCINOCHADFN != FAGMGGJEEDO.GCINOCHADFN)
		{
			return false;
		}
		if (GDFFPHIAMAP != FAGMGGJEEDO.GDFFPHIAMAP)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
