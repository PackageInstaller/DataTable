using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KNKJBIHFLOC : FNJFJGIKAEC, IMessage<KNKJBIHFLOC>, IMessage, IEquatable<KNKJBIHFLOC>, IDeepCloneable<KNKJBIHFLOC>
{
	private static readonly MessageParser<KNKJBIHFLOC> MMNJJHHIGGP = new MessageParser<KNKJBIHFLOC>(() => new KNKJBIHFLOC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GANKEBNFFPP = 2;

	private string JILNJOKIOAI = "";

	public const int CNEPJNDPPCA = 3;

	private string PINDONDCIKI = "";

	public const int HFIAOHHLHJH = 4;

	private string DIFGFJFNPHI = "";

	public const int HAJMBGCBPPN = 5;

	private string BFKIFGODPKL = "";

	public const int IKJAPCMBDEO = 6;

	private string LHLCLJOJDHE = "";

	public const int EOPDBBPIDLL = 7;

	private string DLAKMOHFJON = "";

	public const int PHMEIJMCNOA = 8;

	private string AAAOPBBFOIL = "";

	public const int OJGOMPDOEAP = 9;

	private string MCMLFNMKGAH = "";

	public const int OOGGDFKPFJN = 10;

	private string FOFPIAKFABH = "";

	[DebuggerNonUserCode]
	public static MessageParser<KNKJBIHFLOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CustomcameraReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OPBJNNCBBCB
	{
		get
		{
			return JILNJOKIOAI;
		}
		set
		{
			JILNJOKIOAI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OBFMJAHMGIP
	{
		get
		{
			return PINDONDCIKI;
		}
		set
		{
			PINDONDCIKI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HAKNENGGKFA
	{
		get
		{
			return DIFGFJFNPHI;
		}
		set
		{
			DIFGFJFNPHI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ABNMAPMNEJK
	{
		get
		{
			return BFKIFGODPKL;
		}
		set
		{
			BFKIFGODPKL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MPGLFLPFDIB
	{
		get
		{
			return LHLCLJOJDHE;
		}
		set
		{
			LHLCLJOJDHE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KPDOLLNGOBP
	{
		get
		{
			return DLAKMOHFJON;
		}
		set
		{
			DLAKMOHFJON = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KPHHBKIOPGF
	{
		get
		{
			return AAAOPBBFOIL;
		}
		set
		{
			AAAOPBBFOIL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DBKJBEHLAFM
	{
		get
		{
			return MCMLFNMKGAH;
		}
		set
		{
			MCMLFNMKGAH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BBCNJCJCBAH
	{
		get
		{
			return FOFPIAKFABH;
		}
		set
		{
			FOFPIAKFABH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string MBPIADIGPGO => OPBJNNCBBCB;

	public string BLDFKPEBLKK => OBFMJAHMGIP;

	public string DLNEILLPAEE => HAKNENGGKFA;

	public string DFOKBMJJBBC => ABNMAPMNEJK;

	public string DJNEPPIKPPE => MPGLFLPFDIB;

	public string HAHJNBJDPDJ => KPDOLLNGOBP;

	public string PCCNMAEPGEG => KPHHBKIOPGF;

	public string EPMGPJFEDPF => DBKJBEHLAFM;

	public string CJBCJLJPGIF => BBCNJCJCBAH;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNKJBIHFLOC);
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
				OPBJNNCBBCB = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OBFMJAHMGIP = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				HAKNENGGKFA = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				ABNMAPMNEJK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				MPGLFLPFDIB = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				KPDOLLNGOBP = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				KPHHBKIOPGF = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				DBKJBEHLAFM = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				BBCNJCJCBAH = NJLELAOLJLP.ReadString();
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
		if (OPBJNNCBBCB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OPBJNNCBBCB);
		}
		if (OBFMJAHMGIP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OBFMJAHMGIP);
		}
		if (HAKNENGGKFA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HAKNENGGKFA);
		}
		if (ABNMAPMNEJK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(ABNMAPMNEJK);
		}
		if (MPGLFLPFDIB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MPGLFLPFDIB);
		}
		if (KPDOLLNGOBP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(KPDOLLNGOBP);
		}
		if (KPHHBKIOPGF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(KPHHBKIOPGF);
		}
		if (DBKJBEHLAFM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(DBKJBEHLAFM);
		}
		if (BBCNJCJCBAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(BBCNJCJCBAH);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KNKJBIHFLOC FAGMGGJEEDO)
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
		if (OPBJNNCBBCB != FAGMGGJEEDO.OPBJNNCBBCB)
		{
			return false;
		}
		if (OBFMJAHMGIP != FAGMGGJEEDO.OBFMJAHMGIP)
		{
			return false;
		}
		if (HAKNENGGKFA != FAGMGGJEEDO.HAKNENGGKFA)
		{
			return false;
		}
		if (ABNMAPMNEJK != FAGMGGJEEDO.ABNMAPMNEJK)
		{
			return false;
		}
		if (MPGLFLPFDIB != FAGMGGJEEDO.MPGLFLPFDIB)
		{
			return false;
		}
		if (KPDOLLNGOBP != FAGMGGJEEDO.KPDOLLNGOBP)
		{
			return false;
		}
		if (KPHHBKIOPGF != FAGMGGJEEDO.KPHHBKIOPGF)
		{
			return false;
		}
		if (DBKJBEHLAFM != FAGMGGJEEDO.DBKJBEHLAFM)
		{
			return false;
		}
		if (BBCNJCJCBAH != FAGMGGJEEDO.BBCNJCJCBAH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OPBJNNCBBCB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPBJNNCBBCB);
		}
		if (OBFMJAHMGIP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBFMJAHMGIP);
		}
		if (HAKNENGGKFA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HAKNENGGKFA);
		}
		if (ABNMAPMNEJK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ABNMAPMNEJK);
		}
		if (MPGLFLPFDIB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MPGLFLPFDIB);
		}
		if (KPDOLLNGOBP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KPDOLLNGOBP);
		}
		if (KPHHBKIOPGF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KPHHBKIOPGF);
		}
		if (DBKJBEHLAFM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DBKJBEHLAFM);
		}
		if (BBCNJCJCBAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BBCNJCJCBAH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KNKJBIHFLOC(KNKJBIHFLOC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JILNJOKIOAI = FAGMGGJEEDO.JILNJOKIOAI;
		PINDONDCIKI = FAGMGGJEEDO.PINDONDCIKI;
		DIFGFJFNPHI = FAGMGGJEEDO.DIFGFJFNPHI;
		BFKIFGODPKL = FAGMGGJEEDO.BFKIFGODPKL;
		LHLCLJOJDHE = FAGMGGJEEDO.LHLCLJOJDHE;
		DLAKMOHFJON = FAGMGGJEEDO.DLAKMOHFJON;
		AAAOPBBFOIL = FAGMGGJEEDO.AAAOPBBFOIL;
		MCMLFNMKGAH = FAGMGGJEEDO.MCMLFNMKGAH;
		FOFPIAKFABH = FAGMGGJEEDO.FOFPIAKFABH;
	}

	[DebuggerNonUserCode]
	public KNKJBIHFLOC()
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
		if (OPBJNNCBBCB.Length != 0)
		{
			num ^= OPBJNNCBBCB.GetHashCode();
		}
		if (OBFMJAHMGIP.Length != 0)
		{
			num ^= OBFMJAHMGIP.GetHashCode();
		}
		if (HAKNENGGKFA.Length != 0)
		{
			num ^= HAKNENGGKFA.GetHashCode();
		}
		if (ABNMAPMNEJK.Length != 0)
		{
			num ^= ABNMAPMNEJK.GetHashCode();
		}
		if (MPGLFLPFDIB.Length != 0)
		{
			num ^= MPGLFLPFDIB.GetHashCode();
		}
		if (KPDOLLNGOBP.Length != 0)
		{
			num ^= KPDOLLNGOBP.GetHashCode();
		}
		if (KPHHBKIOPGF.Length != 0)
		{
			num ^= KPHHBKIOPGF.GetHashCode();
		}
		if (DBKJBEHLAFM.Length != 0)
		{
			num ^= DBKJBEHLAFM.GetHashCode();
		}
		if (BBCNJCJCBAH.Length != 0)
		{
			num ^= BBCNJCJCBAH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KNKJBIHFLOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OPBJNNCBBCB.Length != 0)
			{
				OPBJNNCBBCB = FAGMGGJEEDO.OPBJNNCBBCB;
			}
			if (FAGMGGJEEDO.OBFMJAHMGIP.Length != 0)
			{
				OBFMJAHMGIP = FAGMGGJEEDO.OBFMJAHMGIP;
			}
			if (FAGMGGJEEDO.HAKNENGGKFA.Length != 0)
			{
				HAKNENGGKFA = FAGMGGJEEDO.HAKNENGGKFA;
			}
			if (FAGMGGJEEDO.ABNMAPMNEJK.Length != 0)
			{
				ABNMAPMNEJK = FAGMGGJEEDO.ABNMAPMNEJK;
			}
			if (FAGMGGJEEDO.MPGLFLPFDIB.Length != 0)
			{
				MPGLFLPFDIB = FAGMGGJEEDO.MPGLFLPFDIB;
			}
			if (FAGMGGJEEDO.KPDOLLNGOBP.Length != 0)
			{
				KPDOLLNGOBP = FAGMGGJEEDO.KPDOLLNGOBP;
			}
			if (FAGMGGJEEDO.KPHHBKIOPGF.Length != 0)
			{
				KPHHBKIOPGF = FAGMGGJEEDO.KPHHBKIOPGF;
			}
			if (FAGMGGJEEDO.DBKJBEHLAFM.Length != 0)
			{
				DBKJBEHLAFM = FAGMGGJEEDO.DBKJBEHLAFM;
			}
			if (FAGMGGJEEDO.BBCNJCJCBAH.Length != 0)
			{
				BBCNJCJCBAH = FAGMGGJEEDO.BBCNJCJCBAH;
			}
		}
	}

	[DebuggerNonUserCode]
	public KNKJBIHFLOC Clone()
	{
		return new KNKJBIHFLOC(this);
	}
}
