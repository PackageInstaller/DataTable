using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MFPBCEEADJK : FNJFJGIKAEC, IMessage<MFPBCEEADJK>, IMessage, IEquatable<MFPBCEEADJK>, IDeepCloneable<MFPBCEEADJK>
{
	private static readonly MessageParser<MFPBCEEADJK> MMNJJHHIGGP = new MessageParser<MFPBCEEADJK>(() => new MFPBCEEADJK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MFEIMPBPFDG = 3;

	private string DANNGMOMDMH = "";

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int ECPAAGJAMFA = 5;

	private string NCPEGMGIJBI = "";

	public const int ALLFMMKEGPC = 6;

	private JPKBLHJDOAI OLGJPOIBPMM;

	public const int BHODGNOBLDF = 7;

	private uint HNIGLGALIOM;

	public const int HKDFAMDHAAG = 8;

	private static readonly FieldCodec<uint> PGNLHCPOFDE = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> BPPHILPLNIF = new RepeatedField<uint>();

	public const int IIKELDLOOFM = 9;

	private uint IHHBEMMENOH;

	public const int HFOIACJFGAE = 10;

	private uint DNKBBOCLHPM;

	public const int OIOIAIJKDPD = 11;

	private uint PBIAOLFIJOP;

	public const int BCNPOBPEAIN = 12;

	private uint MOGAAGLBDIH;

	public const int ONEGNKHOKNB = 13;

	private uint GAOGKDGLGIK;

	public const int GDHPBFCLHGN = 14;

	private uint GFLIJJPKGCI;

	public const int KEMGJCKANAP = 15;

	private JPKBLHJDOAI KECDGHENBFD;

	[DebuggerNonUserCode]
	public static MessageParser<MFPBCEEADJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatEntranceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string CGGDBKDMMPF
	{
		get
		{
			return DANNGMOMDMH;
		}
		set
		{
			DANNGMOMDMH = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string NOAPMNDAIFC
	{
		get
		{
			return NCPEGMGIJBI;
		}
		set
		{
			NCPEGMGIJBI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI INGKKACELNO
	{
		get
		{
			return OLGJPOIBPMM;
		}
		set
		{
			OLGJPOIBPMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EIDDONDBINN
	{
		get
		{
			return HNIGLGALIOM;
		}
		set
		{
			HNIGLGALIOM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LGMKIGJKIKE => BPPHILPLNIF;

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JNEEAFJHIFN
	{
		get
		{
			return DNKBBOCLHPM;
		}
		set
		{
			DNKBBOCLHPM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GGBCGABFAGP
	{
		get
		{
			return MOGAAGLBDIH;
		}
		set
		{
			MOGAAGLBDIH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HEAKDELLBPK
	{
		get
		{
			return GAOGKDGLGIK;
		}
		set
		{
			GAOGKDGLGIK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KFKMDBOGOGF
	{
		get
		{
			return GFLIJJPKGCI;
		}
		set
		{
			GFLIJJPKGCI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DMNNPHFLHOE
	{
		get
		{
			return KECDGHENBFD;
		}
		set
		{
			KECDGHENBFD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HOLIGFLIEDK => CGGDBKDMMPF;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string CFHPOAKGKNG => NOAPMNDAIFC;

	public JPKBLHJDOAI PJGLDKEOBNI => INGKKACELNO;

	public uint MKJLELJJMIJ => EIDDONDBINN;

	public RepeatedField<uint> FBCOBKDKNDG => LGMKIGJKIKE;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint EPKOKPLGNFI => JNEEAFJHIFN;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint PNIGHPPFBHM => GGBCGABFAGP;

	public uint JLIFLHHJAEI => HEAKDELLBPK;

	public uint AKEPCIAHMJC => KFKMDBOGOGF;

	public JPKBLHJDOAI EAFMFBELFEA => DMNNPHFLHOE;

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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				CGGDBKDMMPF = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				NOAPMNDAIFC = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (OLGJPOIBPMM == null)
				{
					OLGJPOIBPMM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OLGJPOIBPMM);
				break;
			case 56u:
				EIDDONDBINN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				BPPHILPLNIF.AddEntriesFrom(NJLELAOLJLP, PGNLHCPOFDE);
				break;
			case 72u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JNEEAFJHIFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				GGBCGABFAGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				HEAKDELLBPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				KFKMDBOGOGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				if (KECDGHENBFD == null)
				{
					KECDGHENBFD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KECDGHENBFD);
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGGDBKDMMPF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (NOAPMNDAIFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NOAPMNDAIFC);
		}
		if (OLGJPOIBPMM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(INGKKACELNO);
		}
		if (EIDDONDBINN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIDDONDBINN);
		}
		num += BPPHILPLNIF.CalculateSize(PGNLHCPOFDE);
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (JNEEAFJHIFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNEEAFJHIFN);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (GGBCGABFAGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGBCGABFAGP);
		}
		if (HEAKDELLBPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEAKDELLBPK);
		}
		if (KFKMDBOGOGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KFKMDBOGOGF);
		}
		if (KECDGHENBFD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DMNNPHFLHOE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MFPBCEEADJK()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MFPBCEEADJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.CGGDBKDMMPF.Length != 0)
		{
			CGGDBKDMMPF = FAGMGGJEEDO.CGGDBKDMMPF;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.NOAPMNDAIFC.Length != 0)
		{
			NOAPMNDAIFC = FAGMGGJEEDO.NOAPMNDAIFC;
		}
		if (FAGMGGJEEDO.OLGJPOIBPMM != null)
		{
			if (OLGJPOIBPMM == null)
			{
				OLGJPOIBPMM = new JPKBLHJDOAI();
			}
			INGKKACELNO.MergeFrom(FAGMGGJEEDO.INGKKACELNO);
		}
		if (FAGMGGJEEDO.EIDDONDBINN != 0)
		{
			EIDDONDBINN = FAGMGGJEEDO.EIDDONDBINN;
		}
		BPPHILPLNIF.Add(FAGMGGJEEDO.BPPHILPLNIF);
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.JNEEAFJHIFN != 0)
		{
			JNEEAFJHIFN = FAGMGGJEEDO.JNEEAFJHIFN;
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		if (FAGMGGJEEDO.GGBCGABFAGP != 0)
		{
			GGBCGABFAGP = FAGMGGJEEDO.GGBCGABFAGP;
		}
		if (FAGMGGJEEDO.HEAKDELLBPK != 0)
		{
			HEAKDELLBPK = FAGMGGJEEDO.HEAKDELLBPK;
		}
		if (FAGMGGJEEDO.KFKMDBOGOGF != 0)
		{
			KFKMDBOGOGF = FAGMGGJEEDO.KFKMDBOGOGF;
		}
		if (FAGMGGJEEDO.KECDGHENBFD != null)
		{
			if (KECDGHENBFD == null)
			{
				KECDGHENBFD = new JPKBLHJDOAI();
			}
			DMNNPHFLHOE.MergeFrom(FAGMGGJEEDO.DMNNPHFLHOE);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MFPBCEEADJK FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (CGGDBKDMMPF != FAGMGGJEEDO.CGGDBKDMMPF)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (NOAPMNDAIFC != FAGMGGJEEDO.NOAPMNDAIFC)
		{
			return false;
		}
		if (!object.Equals(INGKKACELNO, FAGMGGJEEDO.INGKKACELNO))
		{
			return false;
		}
		if (EIDDONDBINN != FAGMGGJEEDO.EIDDONDBINN)
		{
			return false;
		}
		if (!BPPHILPLNIF.Equals(FAGMGGJEEDO.BPPHILPLNIF))
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (JNEEAFJHIFN != FAGMGGJEEDO.JNEEAFJHIFN)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (GGBCGABFAGP != FAGMGGJEEDO.GGBCGABFAGP)
		{
			return false;
		}
		if (HEAKDELLBPK != FAGMGGJEEDO.HEAKDELLBPK)
		{
			return false;
		}
		if (KFKMDBOGOGF != FAGMGGJEEDO.KFKMDBOGOGF)
		{
			return false;
		}
		if (!object.Equals(DMNNPHFLHOE, FAGMGGJEEDO.DMNNPHFLHOE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFPBCEEADJK);
	}

	[DebuggerNonUserCode]
	public MFPBCEEADJK Clone()
	{
		return new MFPBCEEADJK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CGGDBKDMMPF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (NOAPMNDAIFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NOAPMNDAIFC);
		}
		if (OLGJPOIBPMM != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(INGKKACELNO);
		}
		if (EIDDONDBINN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EIDDONDBINN);
		}
		BPPHILPLNIF.WriteTo(PIDKCNDGKEF, PGNLHCPOFDE);
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (JNEEAFJHIFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JNEEAFJHIFN);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (GGBCGABFAGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(GGBCGABFAGP);
		}
		if (HEAKDELLBPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(HEAKDELLBPK);
		}
		if (KFKMDBOGOGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(KFKMDBOGOGF);
		}
		if (KECDGHENBFD != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(DMNNPHFLHOE);
		}
	}

	[DebuggerNonUserCode]
	public MFPBCEEADJK(MFPBCEEADJK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DANNGMOMDMH = FAGMGGJEEDO.DANNGMOMDMH;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		NCPEGMGIJBI = FAGMGGJEEDO.NCPEGMGIJBI;
		INGKKACELNO = ((FAGMGGJEEDO.OLGJPOIBPMM != null) ? FAGMGGJEEDO.INGKKACELNO.Clone() : null);
		HNIGLGALIOM = FAGMGGJEEDO.HNIGLGALIOM;
		BPPHILPLNIF = FAGMGGJEEDO.BPPHILPLNIF.Clone();
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		DNKBBOCLHPM = FAGMGGJEEDO.DNKBBOCLHPM;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		MOGAAGLBDIH = FAGMGGJEEDO.MOGAAGLBDIH;
		GAOGKDGLGIK = FAGMGGJEEDO.GAOGKDGLGIK;
		GFLIJJPKGCI = FAGMGGJEEDO.GFLIJJPKGCI;
		DMNNPHFLHOE = ((FAGMGGJEEDO.KECDGHENBFD != null) ? FAGMGGJEEDO.DMNNPHFLHOE.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num ^= CGGDBKDMMPF.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (NOAPMNDAIFC.Length != 0)
		{
			num ^= NOAPMNDAIFC.GetHashCode();
		}
		if (OLGJPOIBPMM != null)
		{
			num ^= INGKKACELNO.GetHashCode();
		}
		if (EIDDONDBINN != 0)
		{
			num ^= EIDDONDBINN.GetHashCode();
		}
		num ^= BPPHILPLNIF.GetHashCode();
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (JNEEAFJHIFN != 0)
		{
			num ^= JNEEAFJHIFN.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (GGBCGABFAGP != 0)
		{
			num ^= GGBCGABFAGP.GetHashCode();
		}
		if (HEAKDELLBPK != 0)
		{
			num ^= HEAKDELLBPK.GetHashCode();
		}
		if (KFKMDBOGOGF != 0)
		{
			num ^= KFKMDBOGOGF.GetHashCode();
		}
		if (KECDGHENBFD != null)
		{
			num ^= DMNNPHFLHOE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
