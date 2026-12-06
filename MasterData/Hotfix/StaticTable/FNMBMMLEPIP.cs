using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FNMBMMLEPIP : FNJFJGIKAEC, IMessage<FNMBMMLEPIP>, IMessage, IEquatable<FNMBMMLEPIP>, IDeepCloneable<FNMBMMLEPIP>
{
	private static readonly MessageParser<FNMBMMLEPIP> MMNJJHHIGGP = new MessageParser<FNMBMMLEPIP>(() => new FNMBMMLEPIP());

	public const int KONLBBJILLL = 1;

	private uint NOFGHPGMGED;

	public const int BBICGJAEEOJ = 2;

	private uint OOPCICFBGLO;

	public const int BHMHMCDEFFE = 3;

	private string FIMDHNPBIBK = "";

	public const int BEBFENMNEHO = 4;

	private uint OPHOAJPIMID;

	public const int ALBKPHPLOJE = 5;

	private uint PJONKCFNAPN;

	public const int OMDBEHLIHNI = 6;

	private static readonly FieldCodec<uint> JAGDPKJDOAO = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JMOHNDKOOAN = new RepeatedField<uint>();

	public const int LJMGOFOHJAO = 7;

	private JPKBLHJDOAI MDGLPPKFAFB;

	public const int MHDMFBAFIIB = 8;

	private string MDCDIMHNDIB = "";

	public const int CNEHAHHAGCP = 9;

	private JPKBLHJDOAI COEHDKBJDFP;

	public const int GLIDLPIEIOM = 10;

	private JPKBLHJDOAI PEJGDEABHLP;

	public const int KEMIPOHLEIO = 11;

	private string KONLIMBAGJJ = "";

	public const int HOGMEJJAIEP = 12;

	private JPKBLHJDOAI KNEBLNABDHN;

	public const int PLPHHLANONE = 13;

	private uint HHGPMCPFEOL;

	public const int OODCHGCGOLB = 14;

	private uint DCEIDFAOBHG;

	public const int AEIAMNKEKPE = 15;

	private uint IODJIPFPKDP;

	public const int JHDLOGJPKPH = 16;

	private static readonly MapField<uint, uint>.Codec JANGCNOHGJB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 130u);

	private readonly MapField<uint, uint> KFKJLIIBING = new MapField<uint, uint>();

	public const int GMKKPAGMPNN = 17;

	private static readonly FieldCodec<uint> OOFPNGOILKM = FieldCodec.ForUInt32(138u);

	private readonly RepeatedField<uint> ODHMLIFNCON = new RepeatedField<uint>();

	public const int HHAGKGCGMEC = 18;

	private bool NMICMCNIJAM;

	[DebuggerNonUserCode]
	public static MessageParser<FNMBMMLEPIP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2AvatarReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMAPAFHFMIK
	{
		get
		{
			return NOFGHPGMGED;
		}
		set
		{
			NOFGHPGMGED = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCJHLDHJBDC
	{
		get
		{
			return OOPCICFBGLO;
		}
		set
		{
			OOPCICFBGLO = value;
		}
	}

	[DebuggerNonUserCode]
	public string MFEKAPNJEPA
	{
		get
		{
			return FIMDHNPBIBK;
		}
		set
		{
			FIMDHNPBIBK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NMNNDHHFFIC
	{
		get
		{
			return OPHOAJPIMID;
		}
		set
		{
			OPHOAJPIMID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HAKLEJAHAPC
	{
		get
		{
			return PJONKCFNAPN;
		}
		set
		{
			PJONKCFNAPN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GIOENGCMHKE => JMOHNDKOOAN;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LDDFOPIDMDE
	{
		get
		{
			return MDGLPPKFAFB;
		}
		set
		{
			MDGLPPKFAFB = value;
		}
	}

	[DebuggerNonUserCode]
	public string OAJJJDJFKIB
	{
		get
		{
			return MDCDIMHNDIB;
		}
		set
		{
			MDCDIMHNDIB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PIKCJACOMMH
	{
		get
		{
			return COEHDKBJDFP;
		}
		set
		{
			COEHDKBJDFP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OOBBJNPNOHN
	{
		get
		{
			return PEJGDEABHLP;
		}
		set
		{
			PEJGDEABHLP = value;
		}
	}

	[DebuggerNonUserCode]
	public string OFOCIOIBEPP
	{
		get
		{
			return KONLIMBAGJJ;
		}
		set
		{
			KONLIMBAGJJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NAHBKGBIAMO
	{
		get
		{
			return KNEBLNABDHN;
		}
		set
		{
			KNEBLNABDHN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFFKJPBFJEF
	{
		get
		{
			return HHGPMCPFEOL;
		}
		set
		{
			HHGPMCPFEOL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LNNKDBJPAPJ
	{
		get
		{
			return DCEIDFAOBHG;
		}
		set
		{
			DCEIDFAOBHG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FEHGECFACHE
	{
		get
		{
			return IODJIPFPKDP;
		}
		set
		{
			IODJIPFPKDP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FIECAHJLJOA => KFKJLIIBING;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KFMMBJLBDJC => ODHMLIFNCON;

	[DebuggerNonUserCode]
	public bool OECMMEFDBOI
	{
		get
		{
			return NMICMCNIJAM;
		}
		set
		{
			NMICMCNIJAM = value;
		}
	}

	public uint OBLCBPDOBOI => OMAPAFHFMIK;

	public uint OLLHGAKAMBF => OCJHLDHJBDC;

	public string BAIDFAAKMIN => MFEKAPNJEPA;

	public uint GNIDCNLIIBE => NMNNDHHFFIC;

	public uint LPJIPKBBGEL => HAKLEJAHAPC;

	public RepeatedField<uint> FIFBCOBFDDG => GIOENGCMHKE;

	public JPKBLHJDOAI EAJCEDBIOPF => LDDFOPIDMDE;

	public string LAAFGKBDELF => OAJJJDJFKIB;

	public JPKBLHJDOAI NPJOLLGPCEH => PIKCJACOMMH;

	public JPKBLHJDOAI DKONGDENPIF => OOBBJNPNOHN;

	public string MBLGFAHCJKB => OFOCIOIBEPP;

	public JPKBLHJDOAI FLEDMCFELLE => NAHBKGBIAMO;

	public uint NPHIFIMDPEA => NFFKJPBFJEF;

	public uint MJBGOAHCLND => LNNKDBJPAPJ;

	public uint MPLHCPEPGOJ => FEHGECFACHE;

	public MapField<uint, uint> DLMBDCBCDKP => FIECAHJLJOA;

	public RepeatedField<uint> DNHKOKPHKHP => KFMMBJLBDJC;

	public bool FDHHNNCEOME => OECMMEFDBOI;

	[DebuggerNonUserCode]
	public FNMBMMLEPIP(FNMBMMLEPIP FAGMGGJEEDO)
		: this()
	{
		NOFGHPGMGED = FAGMGGJEEDO.NOFGHPGMGED;
		OOPCICFBGLO = FAGMGGJEEDO.OOPCICFBGLO;
		FIMDHNPBIBK = FAGMGGJEEDO.FIMDHNPBIBK;
		OPHOAJPIMID = FAGMGGJEEDO.OPHOAJPIMID;
		PJONKCFNAPN = FAGMGGJEEDO.PJONKCFNAPN;
		JMOHNDKOOAN = FAGMGGJEEDO.JMOHNDKOOAN.Clone();
		LDDFOPIDMDE = ((FAGMGGJEEDO.MDGLPPKFAFB != null) ? FAGMGGJEEDO.LDDFOPIDMDE.Clone() : null);
		MDCDIMHNDIB = FAGMGGJEEDO.MDCDIMHNDIB;
		PIKCJACOMMH = ((FAGMGGJEEDO.COEHDKBJDFP != null) ? FAGMGGJEEDO.PIKCJACOMMH.Clone() : null);
		OOBBJNPNOHN = ((FAGMGGJEEDO.PEJGDEABHLP != null) ? FAGMGGJEEDO.OOBBJNPNOHN.Clone() : null);
		KONLIMBAGJJ = FAGMGGJEEDO.KONLIMBAGJJ;
		NAHBKGBIAMO = ((FAGMGGJEEDO.KNEBLNABDHN != null) ? FAGMGGJEEDO.NAHBKGBIAMO.Clone() : null);
		HHGPMCPFEOL = FAGMGGJEEDO.HHGPMCPFEOL;
		DCEIDFAOBHG = FAGMGGJEEDO.DCEIDFAOBHG;
		IODJIPFPKDP = FAGMGGJEEDO.IODJIPFPKDP;
		KFKJLIIBING = FAGMGGJEEDO.KFKJLIIBING.Clone();
		ODHMLIFNCON = FAGMGGJEEDO.ODHMLIFNCON.Clone();
		NMICMCNIJAM = FAGMGGJEEDO.NMICMCNIJAM;
	}

	[DebuggerNonUserCode]
	public FNMBMMLEPIP Clone()
	{
		return new FNMBMMLEPIP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FNMBMMLEPIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMAPAFHFMIK != 0)
		{
			OMAPAFHFMIK = FAGMGGJEEDO.OMAPAFHFMIK;
		}
		if (FAGMGGJEEDO.OCJHLDHJBDC != 0)
		{
			OCJHLDHJBDC = FAGMGGJEEDO.OCJHLDHJBDC;
		}
		if (FAGMGGJEEDO.MFEKAPNJEPA.Length != 0)
		{
			MFEKAPNJEPA = FAGMGGJEEDO.MFEKAPNJEPA;
		}
		if (FAGMGGJEEDO.NMNNDHHFFIC != 0)
		{
			NMNNDHHFFIC = FAGMGGJEEDO.NMNNDHHFFIC;
		}
		if (FAGMGGJEEDO.HAKLEJAHAPC != 0)
		{
			HAKLEJAHAPC = FAGMGGJEEDO.HAKLEJAHAPC;
		}
		JMOHNDKOOAN.Add(FAGMGGJEEDO.JMOHNDKOOAN);
		if (FAGMGGJEEDO.MDGLPPKFAFB != null)
		{
			if (MDGLPPKFAFB == null)
			{
				MDGLPPKFAFB = new JPKBLHJDOAI();
			}
			LDDFOPIDMDE.MergeFrom(FAGMGGJEEDO.LDDFOPIDMDE);
		}
		if (FAGMGGJEEDO.OAJJJDJFKIB.Length != 0)
		{
			OAJJJDJFKIB = FAGMGGJEEDO.OAJJJDJFKIB;
		}
		if (FAGMGGJEEDO.COEHDKBJDFP != null)
		{
			if (COEHDKBJDFP == null)
			{
				COEHDKBJDFP = new JPKBLHJDOAI();
			}
			PIKCJACOMMH.MergeFrom(FAGMGGJEEDO.PIKCJACOMMH);
		}
		if (FAGMGGJEEDO.PEJGDEABHLP != null)
		{
			if (PEJGDEABHLP == null)
			{
				PEJGDEABHLP = new JPKBLHJDOAI();
			}
			OOBBJNPNOHN.MergeFrom(FAGMGGJEEDO.OOBBJNPNOHN);
		}
		if (FAGMGGJEEDO.OFOCIOIBEPP.Length != 0)
		{
			OFOCIOIBEPP = FAGMGGJEEDO.OFOCIOIBEPP;
		}
		if (FAGMGGJEEDO.KNEBLNABDHN != null)
		{
			if (KNEBLNABDHN == null)
			{
				KNEBLNABDHN = new JPKBLHJDOAI();
			}
			NAHBKGBIAMO.MergeFrom(FAGMGGJEEDO.NAHBKGBIAMO);
		}
		if (FAGMGGJEEDO.NFFKJPBFJEF != 0)
		{
			NFFKJPBFJEF = FAGMGGJEEDO.NFFKJPBFJEF;
		}
		if (FAGMGGJEEDO.LNNKDBJPAPJ != 0)
		{
			LNNKDBJPAPJ = FAGMGGJEEDO.LNNKDBJPAPJ;
		}
		if (FAGMGGJEEDO.FEHGECFACHE != 0)
		{
			FEHGECFACHE = FAGMGGJEEDO.FEHGECFACHE;
		}
		KFKJLIIBING.Add(FAGMGGJEEDO.KFKJLIIBING);
		ODHMLIFNCON.Add(FAGMGGJEEDO.ODHMLIFNCON);
		if (FAGMGGJEEDO.OECMMEFDBOI)
		{
			OECMMEFDBOI = FAGMGGJEEDO.OECMMEFDBOI;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNMBMMLEPIP);
	}

	[DebuggerNonUserCode]
	public bool Equals(FNMBMMLEPIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMAPAFHFMIK != FAGMGGJEEDO.OMAPAFHFMIK)
		{
			return false;
		}
		if (OCJHLDHJBDC != FAGMGGJEEDO.OCJHLDHJBDC)
		{
			return false;
		}
		if (MFEKAPNJEPA != FAGMGGJEEDO.MFEKAPNJEPA)
		{
			return false;
		}
		if (NMNNDHHFFIC != FAGMGGJEEDO.NMNNDHHFFIC)
		{
			return false;
		}
		if (HAKLEJAHAPC != FAGMGGJEEDO.HAKLEJAHAPC)
		{
			return false;
		}
		if (!JMOHNDKOOAN.Equals(FAGMGGJEEDO.JMOHNDKOOAN))
		{
			return false;
		}
		if (!object.Equals(LDDFOPIDMDE, FAGMGGJEEDO.LDDFOPIDMDE))
		{
			return false;
		}
		if (OAJJJDJFKIB != FAGMGGJEEDO.OAJJJDJFKIB)
		{
			return false;
		}
		if (!object.Equals(PIKCJACOMMH, FAGMGGJEEDO.PIKCJACOMMH))
		{
			return false;
		}
		if (!object.Equals(OOBBJNPNOHN, FAGMGGJEEDO.OOBBJNPNOHN))
		{
			return false;
		}
		if (OFOCIOIBEPP != FAGMGGJEEDO.OFOCIOIBEPP)
		{
			return false;
		}
		if (!object.Equals(NAHBKGBIAMO, FAGMGGJEEDO.NAHBKGBIAMO))
		{
			return false;
		}
		if (NFFKJPBFJEF != FAGMGGJEEDO.NFFKJPBFJEF)
		{
			return false;
		}
		if (LNNKDBJPAPJ != FAGMGGJEEDO.LNNKDBJPAPJ)
		{
			return false;
		}
		if (FEHGECFACHE != FAGMGGJEEDO.FEHGECFACHE)
		{
			return false;
		}
		if (!FIECAHJLJOA.Equals(FAGMGGJEEDO.FIECAHJLJOA))
		{
			return false;
		}
		if (!ODHMLIFNCON.Equals(FAGMGGJEEDO.ODHMLIFNCON))
		{
			return false;
		}
		if (OECMMEFDBOI != FAGMGGJEEDO.OECMMEFDBOI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMAPAFHFMIK != 0)
		{
			num ^= OMAPAFHFMIK.GetHashCode();
		}
		if (OCJHLDHJBDC != 0)
		{
			num ^= OCJHLDHJBDC.GetHashCode();
		}
		if (MFEKAPNJEPA.Length != 0)
		{
			num ^= MFEKAPNJEPA.GetHashCode();
		}
		if (NMNNDHHFFIC != 0)
		{
			num ^= NMNNDHHFFIC.GetHashCode();
		}
		if (HAKLEJAHAPC != 0)
		{
			num ^= HAKLEJAHAPC.GetHashCode();
		}
		num ^= JMOHNDKOOAN.GetHashCode();
		if (MDGLPPKFAFB != null)
		{
			num ^= LDDFOPIDMDE.GetHashCode();
		}
		if (OAJJJDJFKIB.Length != 0)
		{
			num ^= OAJJJDJFKIB.GetHashCode();
		}
		if (COEHDKBJDFP != null)
		{
			num ^= PIKCJACOMMH.GetHashCode();
		}
		if (PEJGDEABHLP != null)
		{
			num ^= OOBBJNPNOHN.GetHashCode();
		}
		if (OFOCIOIBEPP.Length != 0)
		{
			num ^= OFOCIOIBEPP.GetHashCode();
		}
		if (KNEBLNABDHN != null)
		{
			num ^= NAHBKGBIAMO.GetHashCode();
		}
		if (NFFKJPBFJEF != 0)
		{
			num ^= NFFKJPBFJEF.GetHashCode();
		}
		if (LNNKDBJPAPJ != 0)
		{
			num ^= LNNKDBJPAPJ.GetHashCode();
		}
		if (FEHGECFACHE != 0)
		{
			num ^= FEHGECFACHE.GetHashCode();
		}
		num ^= FIECAHJLJOA.GetHashCode();
		num ^= ODHMLIFNCON.GetHashCode();
		if (OECMMEFDBOI)
		{
			num ^= OECMMEFDBOI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMAPAFHFMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMAPAFHFMIK);
		}
		if (OCJHLDHJBDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OCJHLDHJBDC);
		}
		if (MFEKAPNJEPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MFEKAPNJEPA);
		}
		if (NMNNDHHFFIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NMNNDHHFFIC);
		}
		if (HAKLEJAHAPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HAKLEJAHAPC);
		}
		JMOHNDKOOAN.WriteTo(PIDKCNDGKEF, JAGDPKJDOAO);
		if (MDGLPPKFAFB != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LDDFOPIDMDE);
		}
		if (OAJJJDJFKIB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(OAJJJDJFKIB);
		}
		if (COEHDKBJDFP != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(PIKCJACOMMH);
		}
		if (PEJGDEABHLP != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(OOBBJNPNOHN);
		}
		if (OFOCIOIBEPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(OFOCIOIBEPP);
		}
		if (KNEBLNABDHN != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(NAHBKGBIAMO);
		}
		if (NFFKJPBFJEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(NFFKJPBFJEF);
		}
		if (LNNKDBJPAPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(LNNKDBJPAPJ);
		}
		if (FEHGECFACHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(FEHGECFACHE);
		}
		KFKJLIIBING.WriteTo(PIDKCNDGKEF, JANGCNOHGJB);
		ODHMLIFNCON.WriteTo(PIDKCNDGKEF, OOFPNGOILKM);
		if (OECMMEFDBOI)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteBool(OECMMEFDBOI);
		}
	}

	public override long GetID()
	{
		return OMAPAFHFMIK;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMAPAFHFMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMAPAFHFMIK);
		}
		if (OCJHLDHJBDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCJHLDHJBDC);
		}
		if (MFEKAPNJEPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MFEKAPNJEPA);
		}
		if (NMNNDHHFFIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNNDHHFFIC);
		}
		if (HAKLEJAHAPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAKLEJAHAPC);
		}
		num += JMOHNDKOOAN.CalculateSize(JAGDPKJDOAO);
		if (MDGLPPKFAFB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LDDFOPIDMDE);
		}
		if (OAJJJDJFKIB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OAJJJDJFKIB);
		}
		if (COEHDKBJDFP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PIKCJACOMMH);
		}
		if (PEJGDEABHLP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OOBBJNPNOHN);
		}
		if (OFOCIOIBEPP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OFOCIOIBEPP);
		}
		if (KNEBLNABDHN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NAHBKGBIAMO);
		}
		if (NFFKJPBFJEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFFKJPBFJEF);
		}
		if (LNNKDBJPAPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LNNKDBJPAPJ);
		}
		if (FEHGECFACHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEHGECFACHE);
		}
		num += KFKJLIIBING.CalculateSize(JANGCNOHGJB);
		num += ODHMLIFNCON.CalculateSize(OOFPNGOILKM);
		if (OECMMEFDBOI)
		{
			num += 3;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				OMAPAFHFMIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OCJHLDHJBDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MFEKAPNJEPA = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				NMNNDHHFFIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HAKLEJAHAPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				JMOHNDKOOAN.AddEntriesFrom(NJLELAOLJLP, JAGDPKJDOAO);
				break;
			case 58u:
				if (MDGLPPKFAFB == null)
				{
					MDGLPPKFAFB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MDGLPPKFAFB);
				break;
			case 66u:
				OAJJJDJFKIB = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				if (COEHDKBJDFP == null)
				{
					COEHDKBJDFP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(COEHDKBJDFP);
				break;
			case 82u:
				if (PEJGDEABHLP == null)
				{
					PEJGDEABHLP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PEJGDEABHLP);
				break;
			case 90u:
				OFOCIOIBEPP = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				if (KNEBLNABDHN == null)
				{
					KNEBLNABDHN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KNEBLNABDHN);
				break;
			case 104u:
				NFFKJPBFJEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				LNNKDBJPAPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				FEHGECFACHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
				KFKJLIIBING.AddEntriesFrom(NJLELAOLJLP, JANGCNOHGJB);
				break;
			case 136u:
			case 138u:
				ODHMLIFNCON.AddEntriesFrom(NJLELAOLJLP, OOFPNGOILKM);
				break;
			case 144u:
				OECMMEFDBOI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FNMBMMLEPIP()
	{
	}
}
