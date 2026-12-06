using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EMPGCFDEPAD : FNJFJGIKAEC, IMessage<EMPGCFDEPAD>, IMessage, IEquatable<EMPGCFDEPAD>, IDeepCloneable<EMPGCFDEPAD>
{
	private static readonly MessageParser<EMPGCFDEPAD> MMNJJHHIGGP = new MessageParser<EMPGCFDEPAD>(() => new EMPGCFDEPAD());

	public const int CIPMIFDHBIO = 1;

	private uint LKCIJJBKPOI;

	public const int MIEOHHEGMIH = 2;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int LJKNJMKEHAC = 4;

	private bool HACNDGNAION;

	public const int MMFPGCOOODP = 5;

	private static readonly FieldCodec<uint> MEHMLBKJAMF = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> MKKIHECMPDN = new RepeatedField<uint>();

	public const int IGIJBPBOMPO = 6;

	private bool MNAGGCJDALA;

	public const int EMNNPPMCGNA = 7;

	private bool KNNMCIMCNFE;

	public const int PNOEEAHLJBK = 8;

	private bool FHNCEECGHHL;

	public const int JIDPBJNGAIB = 9;

	private string MICGPPGNAOG = "";

	public const int BLPCLJOMIFF = 10;

	private uint GOANGODKIFA;

	public const int HGDPAEDOMCG = 11;

	private uint NPLJLMHKGDE;

	public const int NHMBMFOCFBK = 12;

	private double HGFOKPFFAPN;

	public const int PKDADAJBNJD = 13;

	private uint ENBOLPPDMNA;

	public const int MDMOPCMHNHG = 14;

	private string GGJJCMNIADO = "";

	public const int LLHCFJGPGPN = 15;

	private string HBINKLABKIG = "";

	public const int JKKLPENFOCE = 16;

	private string NNEDCDMLBJK = "";

	public const int CKNMJPEDKOK = 17;

	private string FGMCOEAHJPK = "";

	public const int NOMLOFEHAPB = 18;

	private static readonly FieldCodec<uint> MLOEBJBENAD = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> FHNHJIAGHHC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EMPGCFDEPAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BarrackInteractReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CIGCKFPGGLN
	{
		get
		{
			return LKCIJJBKPOI;
		}
		set
		{
			LKCIJJBKPOI = value;
		}
	}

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
	public bool JMPMDLNJKKJ
	{
		get
		{
			return HACNDGNAION;
		}
		set
		{
			HACNDGNAION = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MENELMCCCIF => MKKIHECMPDN;

	[DebuggerNonUserCode]
	public bool ADDFODHGEGP
	{
		get
		{
			return MNAGGCJDALA;
		}
		set
		{
			MNAGGCJDALA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JPOCOLJJIHD
	{
		get
		{
			return KNNMCIMCNFE;
		}
		set
		{
			KNNMCIMCNFE = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MDNIGKGBEHP
	{
		get
		{
			return FHNCEECGHHL;
		}
		set
		{
			FHNCEECGHHL = value;
		}
	}

	[DebuggerNonUserCode]
	public string OPDCFKDINGM
	{
		get
		{
			return MICGPPGNAOG;
		}
		set
		{
			MICGPPGNAOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JODMODJEBCG
	{
		get
		{
			return GOANGODKIFA;
		}
		set
		{
			GOANGODKIFA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public double BCBBDLDHJBK
	{
		get
		{
			return HGFOKPFFAPN;
		}
		set
		{
			HGFOKPFFAPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIEDMLAKAGO
	{
		get
		{
			return ENBOLPPDMNA;
		}
		set
		{
			ENBOLPPDMNA = value;
		}
	}

	[DebuggerNonUserCode]
	public string GHPOHJKBHEJ
	{
		get
		{
			return GGJJCMNIADO;
		}
		set
		{
			GGJJCMNIADO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KNJOJIPPCEP
	{
		get
		{
			return HBINKLABKIG;
		}
		set
		{
			HBINKLABKIG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IPAOLFCEGBI
	{
		get
		{
			return NNEDCDMLBJK;
		}
		set
		{
			NNEDCDMLBJK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HJCMFDJEINM
	{
		get
		{
			return FGMCOEAHJPK;
		}
		set
		{
			FGMCOEAHJPK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HOHEFNPLCLH => FHNHJIAGHHC;

	public uint DAHPEOMBIBP => CIGCKFPGGLN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public bool MBGNCCMEIFC => JMPMDLNJKKJ;

	public RepeatedField<uint> GKOJBHNLDEI => MENELMCCCIF;

	public bool GHGCCFOPMOP => ADDFODHGEGP;

	public bool KKGCFGNFJLN => JPOCOLJJIHD;

	public bool INILDFHAHPI => MDNIGKGBEHP;

	public string GCMLKHLELJG => OPDCFKDINGM;

	public uint EJEAFLAIJLG => JODMODJEBCG;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public double BLNAOJMECEA => BCBBDLDHJBK;

	public uint HPPOAIFKDBH => OIEDMLAKAGO;

	public string FPMDJCJLLFN => GHPOHJKBHEJ;

	public string EBPCPPNNFLF => KNJOJIPPCEP;

	public string INIDHDIFELN => IPAOLFCEGBI;

	public string EFBAGMDJHEE => HJCMFDJEINM;

	public RepeatedField<uint> CHNGIMPJNKH => HOHEFNPLCLH;

	public override long GetID()
	{
		return CIGCKFPGGLN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CIGCKFPGGLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIGCKFPGGLN);
		}
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (JMPMDLNJKKJ)
		{
			num += 2;
		}
		num += MKKIHECMPDN.CalculateSize(MEHMLBKJAMF);
		if (ADDFODHGEGP)
		{
			num += 2;
		}
		if (JPOCOLJJIHD)
		{
			num += 2;
		}
		if (MDNIGKGBEHP)
		{
			num += 2;
		}
		if (OPDCFKDINGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPDCFKDINGM);
		}
		if (JODMODJEBCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JODMODJEBCG);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (BCBBDLDHJBK != 0.0)
		{
			num += 9;
		}
		if (OIEDMLAKAGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIEDMLAKAGO);
		}
		if (GHPOHJKBHEJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GHPOHJKBHEJ);
		}
		if (KNJOJIPPCEP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KNJOJIPPCEP);
		}
		if (IPAOLFCEGBI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IPAOLFCEGBI);
		}
		if (HJCMFDJEINM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HJCMFDJEINM);
		}
		return num + FHNHJIAGHHC.CalculateSize(MLOEBJBENAD);
	}

	[DebuggerNonUserCode]
	public EMPGCFDEPAD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EMPGCFDEPAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CIGCKFPGGLN != FAGMGGJEEDO.CIGCKFPGGLN)
		{
			return false;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (JMPMDLNJKKJ != FAGMGGJEEDO.JMPMDLNJKKJ)
		{
			return false;
		}
		if (!MKKIHECMPDN.Equals(FAGMGGJEEDO.MKKIHECMPDN))
		{
			return false;
		}
		if (ADDFODHGEGP != FAGMGGJEEDO.ADDFODHGEGP)
		{
			return false;
		}
		if (JPOCOLJJIHD != FAGMGGJEEDO.JPOCOLJJIHD)
		{
			return false;
		}
		if (MDNIGKGBEHP != FAGMGGJEEDO.MDNIGKGBEHP)
		{
			return false;
		}
		if (OPDCFKDINGM != FAGMGGJEEDO.OPDCFKDINGM)
		{
			return false;
		}
		if (JODMODJEBCG != FAGMGGJEEDO.JODMODJEBCG)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (BCBBDLDHJBK != FAGMGGJEEDO.BCBBDLDHJBK)
		{
			return false;
		}
		if (OIEDMLAKAGO != FAGMGGJEEDO.OIEDMLAKAGO)
		{
			return false;
		}
		if (GHPOHJKBHEJ != FAGMGGJEEDO.GHPOHJKBHEJ)
		{
			return false;
		}
		if (KNJOJIPPCEP != FAGMGGJEEDO.KNJOJIPPCEP)
		{
			return false;
		}
		if (IPAOLFCEGBI != FAGMGGJEEDO.IPAOLFCEGBI)
		{
			return false;
		}
		if (HJCMFDJEINM != FAGMGGJEEDO.HJCMFDJEINM)
		{
			return false;
		}
		if (!FHNHJIAGHHC.Equals(FAGMGGJEEDO.FHNHJIAGHHC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EMPGCFDEPAD Clone()
	{
		return new EMPGCFDEPAD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EMPGCFDEPAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CIGCKFPGGLN != 0)
			{
				CIGCKFPGGLN = FAGMGGJEEDO.CIGCKFPGGLN;
			}
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.JMPMDLNJKKJ)
			{
				JMPMDLNJKKJ = FAGMGGJEEDO.JMPMDLNJKKJ;
			}
			MKKIHECMPDN.Add(FAGMGGJEEDO.MKKIHECMPDN);
			if (FAGMGGJEEDO.ADDFODHGEGP)
			{
				ADDFODHGEGP = FAGMGGJEEDO.ADDFODHGEGP;
			}
			if (FAGMGGJEEDO.JPOCOLJJIHD)
			{
				JPOCOLJJIHD = FAGMGGJEEDO.JPOCOLJJIHD;
			}
			if (FAGMGGJEEDO.MDNIGKGBEHP)
			{
				MDNIGKGBEHP = FAGMGGJEEDO.MDNIGKGBEHP;
			}
			if (FAGMGGJEEDO.OPDCFKDINGM.Length != 0)
			{
				OPDCFKDINGM = FAGMGGJEEDO.OPDCFKDINGM;
			}
			if (FAGMGGJEEDO.JODMODJEBCG != 0)
			{
				JODMODJEBCG = FAGMGGJEEDO.JODMODJEBCG;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.BCBBDLDHJBK != 0.0)
			{
				BCBBDLDHJBK = FAGMGGJEEDO.BCBBDLDHJBK;
			}
			if (FAGMGGJEEDO.OIEDMLAKAGO != 0)
			{
				OIEDMLAKAGO = FAGMGGJEEDO.OIEDMLAKAGO;
			}
			if (FAGMGGJEEDO.GHPOHJKBHEJ.Length != 0)
			{
				GHPOHJKBHEJ = FAGMGGJEEDO.GHPOHJKBHEJ;
			}
			if (FAGMGGJEEDO.KNJOJIPPCEP.Length != 0)
			{
				KNJOJIPPCEP = FAGMGGJEEDO.KNJOJIPPCEP;
			}
			if (FAGMGGJEEDO.IPAOLFCEGBI.Length != 0)
			{
				IPAOLFCEGBI = FAGMGGJEEDO.IPAOLFCEGBI;
			}
			if (FAGMGGJEEDO.HJCMFDJEINM.Length != 0)
			{
				HJCMFDJEINM = FAGMGGJEEDO.HJCMFDJEINM;
			}
			FHNHJIAGHHC.Add(FAGMGGJEEDO.FHNHJIAGHHC);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CIGCKFPGGLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CIGCKFPGGLN);
		}
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (JMPMDLNJKKJ)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(JMPMDLNJKKJ);
		}
		MKKIHECMPDN.WriteTo(PIDKCNDGKEF, MEHMLBKJAMF);
		if (ADDFODHGEGP)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(ADDFODHGEGP);
		}
		if (JPOCOLJJIHD)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(JPOCOLJJIHD);
		}
		if (MDNIGKGBEHP)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(MDNIGKGBEHP);
		}
		if (OPDCFKDINGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(OPDCFKDINGM);
		}
		if (JODMODJEBCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JODMODJEBCG);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (BCBBDLDHJBK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(97);
			PIDKCNDGKEF.WriteDouble(BCBBDLDHJBK);
		}
		if (OIEDMLAKAGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(OIEDMLAKAGO);
		}
		if (GHPOHJKBHEJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(GHPOHJKBHEJ);
		}
		if (KNJOJIPPCEP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(KNJOJIPPCEP);
		}
		if (IPAOLFCEGBI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(IPAOLFCEGBI);
		}
		if (HJCMFDJEINM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(HJCMFDJEINM);
		}
		FHNHJIAGHHC.WriteTo(PIDKCNDGKEF, MLOEBJBENAD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CIGCKFPGGLN != 0)
		{
			num ^= CIGCKFPGGLN.GetHashCode();
		}
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (JMPMDLNJKKJ)
		{
			num ^= JMPMDLNJKKJ.GetHashCode();
		}
		num ^= MKKIHECMPDN.GetHashCode();
		if (ADDFODHGEGP)
		{
			num ^= ADDFODHGEGP.GetHashCode();
		}
		if (JPOCOLJJIHD)
		{
			num ^= JPOCOLJJIHD.GetHashCode();
		}
		if (MDNIGKGBEHP)
		{
			num ^= MDNIGKGBEHP.GetHashCode();
		}
		if (OPDCFKDINGM.Length != 0)
		{
			num ^= OPDCFKDINGM.GetHashCode();
		}
		if (JODMODJEBCG != 0)
		{
			num ^= JODMODJEBCG.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (BCBBDLDHJBK != 0.0)
		{
			num ^= BCBBDLDHJBK.GetHashCode();
		}
		if (OIEDMLAKAGO != 0)
		{
			num ^= OIEDMLAKAGO.GetHashCode();
		}
		if (GHPOHJKBHEJ.Length != 0)
		{
			num ^= GHPOHJKBHEJ.GetHashCode();
		}
		if (KNJOJIPPCEP.Length != 0)
		{
			num ^= KNJOJIPPCEP.GetHashCode();
		}
		if (IPAOLFCEGBI.Length != 0)
		{
			num ^= IPAOLFCEGBI.GetHashCode();
		}
		if (HJCMFDJEINM.Length != 0)
		{
			num ^= HJCMFDJEINM.GetHashCode();
		}
		return num ^ FHNHJIAGHHC.GetHashCode();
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
				CIGCKFPGGLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JMPMDLNJKKJ = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
			case 42u:
				MKKIHECMPDN.AddEntriesFrom(NJLELAOLJLP, MEHMLBKJAMF);
				break;
			case 48u:
				ADDFODHGEGP = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				JPOCOLJJIHD = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				MDNIGKGBEHP = NJLELAOLJLP.ReadBool();
				break;
			case 74u:
				OPDCFKDINGM = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				JODMODJEBCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 97u:
				BCBBDLDHJBK = NJLELAOLJLP.ReadDouble();
				break;
			case 104u:
				OIEDMLAKAGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				GHPOHJKBHEJ = NJLELAOLJLP.ReadString();
				break;
			case 122u:
				KNJOJIPPCEP = NJLELAOLJLP.ReadString();
				break;
			case 130u:
				IPAOLFCEGBI = NJLELAOLJLP.ReadString();
				break;
			case 138u:
				HJCMFDJEINM = NJLELAOLJLP.ReadString();
				break;
			case 144u:
			case 146u:
				FHNHJIAGHHC.AddEntriesFrom(NJLELAOLJLP, MLOEBJBENAD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMPGCFDEPAD);
	}

	[DebuggerNonUserCode]
	public EMPGCFDEPAD(EMPGCFDEPAD FAGMGGJEEDO)
		: this()
	{
		LKCIJJBKPOI = FAGMGGJEEDO.LKCIJJBKPOI;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HACNDGNAION = FAGMGGJEEDO.HACNDGNAION;
		MKKIHECMPDN = FAGMGGJEEDO.MKKIHECMPDN.Clone();
		MNAGGCJDALA = FAGMGGJEEDO.MNAGGCJDALA;
		KNNMCIMCNFE = FAGMGGJEEDO.KNNMCIMCNFE;
		FHNCEECGHHL = FAGMGGJEEDO.FHNCEECGHHL;
		MICGPPGNAOG = FAGMGGJEEDO.MICGPPGNAOG;
		GOANGODKIFA = FAGMGGJEEDO.GOANGODKIFA;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		HGFOKPFFAPN = FAGMGGJEEDO.HGFOKPFFAPN;
		ENBOLPPDMNA = FAGMGGJEEDO.ENBOLPPDMNA;
		GGJJCMNIADO = FAGMGGJEEDO.GGJJCMNIADO;
		HBINKLABKIG = FAGMGGJEEDO.HBINKLABKIG;
		NNEDCDMLBJK = FAGMGGJEEDO.NNEDCDMLBJK;
		FGMCOEAHJPK = FAGMGGJEEDO.FGMCOEAHJPK;
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC.Clone();
	}
}
