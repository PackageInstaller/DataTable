using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class POAKFPDCHCF : FNJFJGIKAEC, IMessage<POAKFPDCHCF>, IMessage, IEquatable<POAKFPDCHCF>, IDeepCloneable<POAKFPDCHCF>
{
	private static readonly MessageParser<POAKFPDCHCF> MMNJJHHIGGP = new MessageParser<POAKFPDCHCF>(() => new POAKFPDCHCF());

	public const int JJGPPMMHFDK = 1;

	private uint NHNGPKPODFG;

	public const int JKDIFLCEFCE = 2;

	private uint AJCAOLCPKLJ;

	public const int FFJICOELCMI = 3;

	private static readonly FieldCodec<uint> KBGGCPEGIJD = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GDNNKIADOEE = new RepeatedField<uint>();

	public const int DGFDCLGIKLC = 4;

	private bool FAEKCGMAMMM;

	public const int BKPHLGDFPCH = 5;

	private uint MJJOHABAGBH;

	public const int ACJOIOJCNFI = 6;

	private static readonly MapField<uint, uint>.Codec OKIJNAADGFM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> OHHNPFCDMGA = new MapField<uint, uint>();

	public const int LDIMMFMEHID = 7;

	private JPKBLHJDOAI LCPEMHDIMIO;

	public const int MGOBGABJPAH = 8;

	private uint ECDFHGINCPC;

	public const int PIALJNGBJAN = 9;

	private uint IMDIDEOPGNP;

	public const int HHPKHFMFDCA = 10;

	private uint BEPLJBLNJHC;

	public const int FEFFECFBENK = 11;

	private string OKILCHDOKNJ = "";

	public const int KDNDIOKOEIB = 12;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int JLKEICDJKFL = 13;

	private static readonly FieldCodec<string> MKKLFGIBLOF = FieldCodec.ForString(106u);

	private readonly RepeatedField<string> LGMNKMEOFLA = new RepeatedField<string>();

	public const int AEFLNCGNPNG = 14;

	private uint KFFNMHBEAIC;

	public const int FBOJOEFMBEL = 15;

	private uint BGIJNLNIJJF;

	[DebuggerNonUserCode]
	public static MessageParser<POAKFPDCHCF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EKOGLCCPAPK
	{
		get
		{
			return NHNGPKPODFG;
		}
		set
		{
			NHNGPKPODFG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MCKPDPHDGPE => GDNNKIADOEE;

	[DebuggerNonUserCode]
	public bool NDOHFEGLJOC
	{
		get
		{
			return FAEKCGMAMMM;
		}
		set
		{
			FAEKCGMAMMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBMALCOBPLO
	{
		get
		{
			return MJJOHABAGBH;
		}
		set
		{
			MJJOHABAGBH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JINKPHMFNAN => OHHNPFCDMGA;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LGAPKKMEMLO
	{
		get
		{
			return LCPEMHDIMIO;
		}
		set
		{
			LCPEMHDIMIO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JKPBLMGCFBP
	{
		get
		{
			return IMDIDEOPGNP;
		}
		set
		{
			IMDIDEOPGNP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FNEANFKKEGH
	{
		get
		{
			return BEPLJBLNJHC;
		}
		set
		{
			BEPLJBLNJHC = value;
		}
	}

	[DebuggerNonUserCode]
	public string LHBLLKLFLMO
	{
		get
		{
			return OKILCHDOKNJ;
		}
		set
		{
			OKILCHDOKNJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public RepeatedField<string> JDDCLOEFNBG => LGMNKMEOFLA;

	[DebuggerNonUserCode]
	public uint DGHHDPMHDAG
	{
		get
		{
			return KFFNMHBEAIC;
		}
		set
		{
			KFFNMHBEAIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFDJFJODPBD
	{
		get
		{
			return BGIJNLNIJJF;
		}
		set
		{
			BGIJNLNIJJF = value;
		}
	}

	public uint MCFFCOHPAJP => EKOGLCCPAPK;

	public uint FDDMBOMMIPI => BDFOCHGIHLA;

	public RepeatedField<uint> EMFLAKIJLKP => MCKPDPHDGPE;

	public bool KAMOOMIPGHD => NDOHFEGLJOC;

	public uint DOOMPPCCIDO => LBMALCOBPLO;

	public MapField<uint, uint> HJIEKEMOAPE => JINKPHMFNAN;

	public JPKBLHJDOAI OKJLOMCJKKH => LGAPKKMEMLO;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public uint EHDGFHEKNMC => JKPBLMGCFBP;

	public uint FEDNBMLDFPE => FNEANFKKEGH;

	public string GFFGPEFPMMF => LHBLLKLFLMO;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public RepeatedField<string> COLAKCDFLMJ => JDDCLOEFNBG;

	public uint NMNEGHKEJHB => DGHHDPMHDAG;

	public uint EFDIAOMJGHG => PFDJFJODPBD;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EKOGLCCPAPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKOGLCCPAPK);
		}
		if (BDFOCHGIHLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDFOCHGIHLA);
		}
		num += GDNNKIADOEE.CalculateSize(KBGGCPEGIJD);
		if (NDOHFEGLJOC)
		{
			num += 2;
		}
		if (LBMALCOBPLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMALCOBPLO);
		}
		num += OHHNPFCDMGA.CalculateSize(OKIJNAADGFM);
		if (LCPEMHDIMIO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LGAPKKMEMLO);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (JKPBLMGCFBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKPBLMGCFBP);
		}
		if (FNEANFKKEGH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNEANFKKEGH);
		}
		if (LHBLLKLFLMO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LHBLLKLFLMO);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		num += LGMNKMEOFLA.CalculateSize(MKKLFGIBLOF);
		if (DGHHDPMHDAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGHHDPMHDAG);
		}
		if (PFDJFJODPBD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFDJFJODPBD);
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
				EKOGLCCPAPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BDFOCHGIHLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				GDNNKIADOEE.AddEntriesFrom(NJLELAOLJLP, KBGGCPEGIJD);
				break;
			case 32u:
				NDOHFEGLJOC = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				LBMALCOBPLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				OHHNPFCDMGA.AddEntriesFrom(NJLELAOLJLP, OKIJNAADGFM);
				break;
			case 58u:
				if (LCPEMHDIMIO == null)
				{
					LCPEMHDIMIO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LCPEMHDIMIO);
				break;
			case 64u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				JKPBLMGCFBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				FNEANFKKEGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				LHBLLKLFLMO = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 106u:
				LGMNKMEOFLA.AddEntriesFrom(NJLELAOLJLP, MKKLFGIBLOF);
				break;
			case 112u:
				DGHHDPMHDAG = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				PFDJFJODPBD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return EKOGLCCPAPK;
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
		if (EKOGLCCPAPK != 0)
		{
			num ^= EKOGLCCPAPK.GetHashCode();
		}
		if (BDFOCHGIHLA != 0)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		num ^= GDNNKIADOEE.GetHashCode();
		if (NDOHFEGLJOC)
		{
			num ^= NDOHFEGLJOC.GetHashCode();
		}
		if (LBMALCOBPLO != 0)
		{
			num ^= LBMALCOBPLO.GetHashCode();
		}
		num ^= JINKPHMFNAN.GetHashCode();
		if (LCPEMHDIMIO != null)
		{
			num ^= LGAPKKMEMLO.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (JKPBLMGCFBP != 0)
		{
			num ^= JKPBLMGCFBP.GetHashCode();
		}
		if (FNEANFKKEGH != 0)
		{
			num ^= FNEANFKKEGH.GetHashCode();
		}
		if (LHBLLKLFLMO.Length != 0)
		{
			num ^= LHBLLKLFLMO.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		num ^= LGMNKMEOFLA.GetHashCode();
		if (DGHHDPMHDAG != 0)
		{
			num ^= DGHHDPMHDAG.GetHashCode();
		}
		if (PFDJFJODPBD != 0)
		{
			num ^= PFDJFJODPBD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public POAKFPDCHCF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(POAKFPDCHCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EKOGLCCPAPK != 0)
		{
			EKOGLCCPAPK = FAGMGGJEEDO.EKOGLCCPAPK;
		}
		if (FAGMGGJEEDO.BDFOCHGIHLA != 0)
		{
			BDFOCHGIHLA = FAGMGGJEEDO.BDFOCHGIHLA;
		}
		GDNNKIADOEE.Add(FAGMGGJEEDO.GDNNKIADOEE);
		if (FAGMGGJEEDO.NDOHFEGLJOC)
		{
			NDOHFEGLJOC = FAGMGGJEEDO.NDOHFEGLJOC;
		}
		if (FAGMGGJEEDO.LBMALCOBPLO != 0)
		{
			LBMALCOBPLO = FAGMGGJEEDO.LBMALCOBPLO;
		}
		OHHNPFCDMGA.Add(FAGMGGJEEDO.OHHNPFCDMGA);
		if (FAGMGGJEEDO.LCPEMHDIMIO != null)
		{
			if (LCPEMHDIMIO == null)
			{
				LCPEMHDIMIO = new JPKBLHJDOAI();
			}
			LGAPKKMEMLO.MergeFrom(FAGMGGJEEDO.LGAPKKMEMLO);
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.JKPBLMGCFBP != 0)
		{
			JKPBLMGCFBP = FAGMGGJEEDO.JKPBLMGCFBP;
		}
		if (FAGMGGJEEDO.FNEANFKKEGH != 0)
		{
			FNEANFKKEGH = FAGMGGJEEDO.FNEANFKKEGH;
		}
		if (FAGMGGJEEDO.LHBLLKLFLMO.Length != 0)
		{
			LHBLLKLFLMO = FAGMGGJEEDO.LHBLLKLFLMO;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		LGMNKMEOFLA.Add(FAGMGGJEEDO.LGMNKMEOFLA);
		if (FAGMGGJEEDO.DGHHDPMHDAG != 0)
		{
			DGHHDPMHDAG = FAGMGGJEEDO.DGHHDPMHDAG;
		}
		if (FAGMGGJEEDO.PFDJFJODPBD != 0)
		{
			PFDJFJODPBD = FAGMGGJEEDO.PFDJFJODPBD;
		}
	}

	[DebuggerNonUserCode]
	public POAKFPDCHCF Clone()
	{
		return new POAKFPDCHCF(this);
	}

	[DebuggerNonUserCode]
	public POAKFPDCHCF(POAKFPDCHCF FAGMGGJEEDO)
		: this()
	{
		NHNGPKPODFG = FAGMGGJEEDO.NHNGPKPODFG;
		AJCAOLCPKLJ = FAGMGGJEEDO.AJCAOLCPKLJ;
		GDNNKIADOEE = FAGMGGJEEDO.GDNNKIADOEE.Clone();
		FAEKCGMAMMM = FAGMGGJEEDO.FAEKCGMAMMM;
		MJJOHABAGBH = FAGMGGJEEDO.MJJOHABAGBH;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA.Clone();
		LGAPKKMEMLO = ((FAGMGGJEEDO.LCPEMHDIMIO != null) ? FAGMGGJEEDO.LGAPKKMEMLO.Clone() : null);
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		IMDIDEOPGNP = FAGMGGJEEDO.IMDIDEOPGNP;
		BEPLJBLNJHC = FAGMGGJEEDO.BEPLJBLNJHC;
		OKILCHDOKNJ = FAGMGGJEEDO.OKILCHDOKNJ;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		LGMNKMEOFLA = FAGMGGJEEDO.LGMNKMEOFLA.Clone();
		KFFNMHBEAIC = FAGMGGJEEDO.KFFNMHBEAIC;
		BGIJNLNIJJF = FAGMGGJEEDO.BGIJNLNIJJF;
	}

	[DebuggerNonUserCode]
	public bool Equals(POAKFPDCHCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EKOGLCCPAPK != FAGMGGJEEDO.EKOGLCCPAPK)
		{
			return false;
		}
		if (BDFOCHGIHLA != FAGMGGJEEDO.BDFOCHGIHLA)
		{
			return false;
		}
		if (!GDNNKIADOEE.Equals(FAGMGGJEEDO.GDNNKIADOEE))
		{
			return false;
		}
		if (NDOHFEGLJOC != FAGMGGJEEDO.NDOHFEGLJOC)
		{
			return false;
		}
		if (LBMALCOBPLO != FAGMGGJEEDO.LBMALCOBPLO)
		{
			return false;
		}
		if (!JINKPHMFNAN.Equals(FAGMGGJEEDO.JINKPHMFNAN))
		{
			return false;
		}
		if (!object.Equals(LGAPKKMEMLO, FAGMGGJEEDO.LGAPKKMEMLO))
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (JKPBLMGCFBP != FAGMGGJEEDO.JKPBLMGCFBP)
		{
			return false;
		}
		if (FNEANFKKEGH != FAGMGGJEEDO.FNEANFKKEGH)
		{
			return false;
		}
		if (LHBLLKLFLMO != FAGMGGJEEDO.LHBLLKLFLMO)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!LGMNKMEOFLA.Equals(FAGMGGJEEDO.LGMNKMEOFLA))
		{
			return false;
		}
		if (DGHHDPMHDAG != FAGMGGJEEDO.DGHHDPMHDAG)
		{
			return false;
		}
		if (PFDJFJODPBD != FAGMGGJEEDO.PFDJFJODPBD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POAKFPDCHCF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EKOGLCCPAPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EKOGLCCPAPK);
		}
		if (BDFOCHGIHLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BDFOCHGIHLA);
		}
		GDNNKIADOEE.WriteTo(PIDKCNDGKEF, KBGGCPEGIJD);
		if (NDOHFEGLJOC)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(NDOHFEGLJOC);
		}
		if (LBMALCOBPLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LBMALCOBPLO);
		}
		OHHNPFCDMGA.WriteTo(PIDKCNDGKEF, OKIJNAADGFM);
		if (LCPEMHDIMIO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LGAPKKMEMLO);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (JKPBLMGCFBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JKPBLMGCFBP);
		}
		if (FNEANFKKEGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FNEANFKKEGH);
		}
		if (LHBLLKLFLMO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(LHBLLKLFLMO);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		LGMNKMEOFLA.WriteTo(PIDKCNDGKEF, MKKLFGIBLOF);
		if (DGHHDPMHDAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(DGHHDPMHDAG);
		}
		if (PFDJFJODPBD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(PFDJFJODPBD);
		}
	}
}
