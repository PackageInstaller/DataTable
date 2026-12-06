using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OOBMCHLHJAM : FNJFJGIKAEC, IMessage<OOBMCHLHJAM>, IMessage, IEquatable<OOBMCHLHJAM>, IDeepCloneable<OOBMCHLHJAM>
{
	private static readonly MessageParser<OOBMCHLHJAM> MMNJJHHIGGP = new MessageParser<OOBMCHLHJAM>(() => new OOBMCHLHJAM());

	public const int ADALOEPEAGC = 1;

	private uint DAPOPAMMALH;

	public const int BFIMIAHPOPL = 2;

	private uint BLKFFBLACDL;

	public const int ENOKFNIHHEN = 3;

	private uint OBHOACHLDGL;

	public const int NDOPJJMHCHP = 4;

	private uint IGKAJJMLCPL;

	public const int DAEIPLKBFOI = 5;

	private uint OFKOHJEOMKG;

	public const int HJLHLPHLOAL = 6;

	private uint OLOMLEAOLIK;

	public const int PLPHNDFHNPM = 7;

	private uint LBJBAKGAHFF;

	public const int OMIMINEIOCB = 8;

	private uint DNLDINDKIJJ;

	public const int AIBDGHMJBLE = 9;

	private static readonly MapField<uint, uint>.Codec EEFKABNPKHH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> FMBIHANBGOM = new MapField<uint, uint>();

	public const int JLFBADAHIDH = 10;

	private uint DCPIJEGDDLG;

	public const int HJCDGBGCDKD = 11;

	private uint BHAGMEKCACF;

	public const int LGLPJBIHMIE = 12;

	private uint NMEDAOFPOBI;

	public const int CFJGBOFALMO = 13;

	private uint FJIEFCOFCDE;

	public const int HBGCLIOAPDE = 14;

	private uint CIMGFIIIDJD;

	public const int LLHFACBAACO = 15;

	private uint JPONPMEHONK;

	public const int HHHKGNLJFMH = 16;

	private uint GJHEGDCMLOG;

	[DebuggerNonUserCode]
	public static MessageParser<OOBMCHLHJAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NNGJKGLBDDL
	{
		get
		{
			return DAPOPAMMALH;
		}
		set
		{
			DAPOPAMMALH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MJFPOACMJHK
	{
		get
		{
			return BLKFFBLACDL;
		}
		set
		{
			BLKFFBLACDL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ENCJIGPCAII
	{
		get
		{
			return OBHOACHLDGL;
		}
		set
		{
			OBHOACHLDGL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MAKGGDBFAIH
	{
		get
		{
			return IGKAJJMLCPL;
		}
		set
		{
			IGKAJJMLCPL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BONBNPEBLOM
	{
		get
		{
			return OFKOHJEOMKG;
		}
		set
		{
			OFKOHJEOMKG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ODHEEPAHILF
	{
		get
		{
			return OLOMLEAOLIK;
		}
		set
		{
			OLOMLEAOLIK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMGKLAEJKEA
	{
		get
		{
			return LBJBAKGAHFF;
		}
		set
		{
			LBJBAKGAHFF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MNAIJLGLJJE
	{
		get
		{
			return DNLDINDKIJJ;
		}
		set
		{
			DNLDINDKIJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FPLDIMKBKEN => FMBIHANBGOM;

	[DebuggerNonUserCode]
	public uint BFPNCIIGAGC
	{
		get
		{
			return DCPIJEGDDLG;
		}
		set
		{
			DCPIJEGDDLG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DJIFCOKGHPN
	{
		get
		{
			return BHAGMEKCACF;
		}
		set
		{
			BHAGMEKCACF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOAPMBGJJKA
	{
		get
		{
			return NMEDAOFPOBI;
		}
		set
		{
			NMEDAOFPOBI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LAMMOCFFPBL
	{
		get
		{
			return FJIEFCOFCDE;
		}
		set
		{
			FJIEFCOFCDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ODOOKNBGFJE
	{
		get
		{
			return CIMGFIIIDJD;
		}
		set
		{
			CIMGFIIIDJD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCNDLFKJMGI
	{
		get
		{
			return JPONPMEHONK;
		}
		set
		{
			JPONPMEHONK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJJEPJCBDHE
	{
		get
		{
			return GJHEGDCMLOG;
		}
		set
		{
			GJHEGDCMLOG = value;
		}
	}

	[DebuggerNonUserCode]
	public OOBMCHLHJAM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NNGJKGLBDDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NNGJKGLBDDL);
		}
		if (MJFPOACMJHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJFPOACMJHK);
		}
		if (ENCJIGPCAII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENCJIGPCAII);
		}
		if (MAKGGDBFAIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAKGGDBFAIH);
		}
		if (BONBNPEBLOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BONBNPEBLOM);
		}
		if (ODHEEPAHILF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODHEEPAHILF);
		}
		if (DMGKLAEJKEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMGKLAEJKEA);
		}
		if (MNAIJLGLJJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNAIJLGLJJE);
		}
		num += FMBIHANBGOM.CalculateSize(EEFKABNPKHH);
		if (BFPNCIIGAGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFPNCIIGAGC);
		}
		if (DJIFCOKGHPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DJIFCOKGHPN);
		}
		if (BOAPMBGJJKA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOAPMBGJJKA);
		}
		if (LAMMOCFFPBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAMMOCFFPBL);
		}
		if (ODOOKNBGFJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODOOKNBGFJE);
		}
		if (MCNDLFKJMGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCNDLFKJMGI);
		}
		if (FJJEPJCBDHE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FJJEPJCBDHE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NNGJKGLBDDL != 0)
		{
			num ^= NNGJKGLBDDL.GetHashCode();
		}
		if (MJFPOACMJHK != 0)
		{
			num ^= MJFPOACMJHK.GetHashCode();
		}
		if (ENCJIGPCAII != 0)
		{
			num ^= ENCJIGPCAII.GetHashCode();
		}
		if (MAKGGDBFAIH != 0)
		{
			num ^= MAKGGDBFAIH.GetHashCode();
		}
		if (BONBNPEBLOM != 0)
		{
			num ^= BONBNPEBLOM.GetHashCode();
		}
		if (ODHEEPAHILF != 0)
		{
			num ^= ODHEEPAHILF.GetHashCode();
		}
		if (DMGKLAEJKEA != 0)
		{
			num ^= DMGKLAEJKEA.GetHashCode();
		}
		if (MNAIJLGLJJE != 0)
		{
			num ^= MNAIJLGLJJE.GetHashCode();
		}
		num ^= FPLDIMKBKEN.GetHashCode();
		if (BFPNCIIGAGC != 0)
		{
			num ^= BFPNCIIGAGC.GetHashCode();
		}
		if (DJIFCOKGHPN != 0)
		{
			num ^= DJIFCOKGHPN.GetHashCode();
		}
		if (BOAPMBGJJKA != 0)
		{
			num ^= BOAPMBGJJKA.GetHashCode();
		}
		if (LAMMOCFFPBL != 0)
		{
			num ^= LAMMOCFFPBL.GetHashCode();
		}
		if (ODOOKNBGFJE != 0)
		{
			num ^= ODOOKNBGFJE.GetHashCode();
		}
		if (MCNDLFKJMGI != 0)
		{
			num ^= MCNDLFKJMGI.GetHashCode();
		}
		if (FJJEPJCBDHE != 0)
		{
			num ^= FJJEPJCBDHE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NNGJKGLBDDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NNGJKGLBDDL);
		}
		if (MJFPOACMJHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MJFPOACMJHK);
		}
		if (ENCJIGPCAII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ENCJIGPCAII);
		}
		if (MAKGGDBFAIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MAKGGDBFAIH);
		}
		if (BONBNPEBLOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BONBNPEBLOM);
		}
		if (ODHEEPAHILF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ODHEEPAHILF);
		}
		if (DMGKLAEJKEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DMGKLAEJKEA);
		}
		if (MNAIJLGLJJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MNAIJLGLJJE);
		}
		FMBIHANBGOM.WriteTo(PIDKCNDGKEF, EEFKABNPKHH);
		if (BFPNCIIGAGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(BFPNCIIGAGC);
		}
		if (DJIFCOKGHPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(DJIFCOKGHPN);
		}
		if (BOAPMBGJJKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(BOAPMBGJJKA);
		}
		if (LAMMOCFFPBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(LAMMOCFFPBL);
		}
		if (ODOOKNBGFJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(ODOOKNBGFJE);
		}
		if (MCNDLFKJMGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(MCNDLFKJMGI);
		}
		if (FJJEPJCBDHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(FJJEPJCBDHE);
		}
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
				NNGJKGLBDDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MJFPOACMJHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ENCJIGPCAII = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MAKGGDBFAIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BONBNPEBLOM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ODHEEPAHILF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				DMGKLAEJKEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MNAIJLGLJJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				FMBIHANBGOM.AddEntriesFrom(NJLELAOLJLP, EEFKABNPKHH);
				break;
			case 80u:
				BFPNCIIGAGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				DJIFCOKGHPN = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				BOAPMBGJJKA = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				LAMMOCFFPBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				ODOOKNBGFJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				MCNDLFKJMGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				FJJEPJCBDHE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OOBMCHLHJAM(OOBMCHLHJAM FAGMGGJEEDO)
		: this()
	{
		DAPOPAMMALH = FAGMGGJEEDO.DAPOPAMMALH;
		BLKFFBLACDL = FAGMGGJEEDO.BLKFFBLACDL;
		OBHOACHLDGL = FAGMGGJEEDO.OBHOACHLDGL;
		IGKAJJMLCPL = FAGMGGJEEDO.IGKAJJMLCPL;
		OFKOHJEOMKG = FAGMGGJEEDO.OFKOHJEOMKG;
		OLOMLEAOLIK = FAGMGGJEEDO.OLOMLEAOLIK;
		LBJBAKGAHFF = FAGMGGJEEDO.LBJBAKGAHFF;
		DNLDINDKIJJ = FAGMGGJEEDO.DNLDINDKIJJ;
		FMBIHANBGOM = FAGMGGJEEDO.FMBIHANBGOM.Clone();
		DCPIJEGDDLG = FAGMGGJEEDO.DCPIJEGDDLG;
		BHAGMEKCACF = FAGMGGJEEDO.BHAGMEKCACF;
		NMEDAOFPOBI = FAGMGGJEEDO.NMEDAOFPOBI;
		FJIEFCOFCDE = FAGMGGJEEDO.FJIEFCOFCDE;
		CIMGFIIIDJD = FAGMGGJEEDO.CIMGFIIIDJD;
		JPONPMEHONK = FAGMGGJEEDO.JPONPMEHONK;
		GJHEGDCMLOG = FAGMGGJEEDO.GJHEGDCMLOG;
	}

	[DebuggerNonUserCode]
	public bool Equals(OOBMCHLHJAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NNGJKGLBDDL != FAGMGGJEEDO.NNGJKGLBDDL)
		{
			return false;
		}
		if (MJFPOACMJHK != FAGMGGJEEDO.MJFPOACMJHK)
		{
			return false;
		}
		if (ENCJIGPCAII != FAGMGGJEEDO.ENCJIGPCAII)
		{
			return false;
		}
		if (MAKGGDBFAIH != FAGMGGJEEDO.MAKGGDBFAIH)
		{
			return false;
		}
		if (BONBNPEBLOM != FAGMGGJEEDO.BONBNPEBLOM)
		{
			return false;
		}
		if (ODHEEPAHILF != FAGMGGJEEDO.ODHEEPAHILF)
		{
			return false;
		}
		if (DMGKLAEJKEA != FAGMGGJEEDO.DMGKLAEJKEA)
		{
			return false;
		}
		if (MNAIJLGLJJE != FAGMGGJEEDO.MNAIJLGLJJE)
		{
			return false;
		}
		if (!FPLDIMKBKEN.Equals(FAGMGGJEEDO.FPLDIMKBKEN))
		{
			return false;
		}
		if (BFPNCIIGAGC != FAGMGGJEEDO.BFPNCIIGAGC)
		{
			return false;
		}
		if (DJIFCOKGHPN != FAGMGGJEEDO.DJIFCOKGHPN)
		{
			return false;
		}
		if (BOAPMBGJJKA != FAGMGGJEEDO.BOAPMBGJJKA)
		{
			return false;
		}
		if (LAMMOCFFPBL != FAGMGGJEEDO.LAMMOCFFPBL)
		{
			return false;
		}
		if (ODOOKNBGFJE != FAGMGGJEEDO.ODOOKNBGFJE)
		{
			return false;
		}
		if (MCNDLFKJMGI != FAGMGGJEEDO.MCNDLFKJMGI)
		{
			return false;
		}
		if (FJJEPJCBDHE != FAGMGGJEEDO.FJJEPJCBDHE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOBMCHLHJAM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OOBMCHLHJAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NNGJKGLBDDL != 0)
			{
				NNGJKGLBDDL = FAGMGGJEEDO.NNGJKGLBDDL;
			}
			if (FAGMGGJEEDO.MJFPOACMJHK != 0)
			{
				MJFPOACMJHK = FAGMGGJEEDO.MJFPOACMJHK;
			}
			if (FAGMGGJEEDO.ENCJIGPCAII != 0)
			{
				ENCJIGPCAII = FAGMGGJEEDO.ENCJIGPCAII;
			}
			if (FAGMGGJEEDO.MAKGGDBFAIH != 0)
			{
				MAKGGDBFAIH = FAGMGGJEEDO.MAKGGDBFAIH;
			}
			if (FAGMGGJEEDO.BONBNPEBLOM != 0)
			{
				BONBNPEBLOM = FAGMGGJEEDO.BONBNPEBLOM;
			}
			if (FAGMGGJEEDO.ODHEEPAHILF != 0)
			{
				ODHEEPAHILF = FAGMGGJEEDO.ODHEEPAHILF;
			}
			if (FAGMGGJEEDO.DMGKLAEJKEA != 0)
			{
				DMGKLAEJKEA = FAGMGGJEEDO.DMGKLAEJKEA;
			}
			if (FAGMGGJEEDO.MNAIJLGLJJE != 0)
			{
				MNAIJLGLJJE = FAGMGGJEEDO.MNAIJLGLJJE;
			}
			FMBIHANBGOM.Add(FAGMGGJEEDO.FMBIHANBGOM);
			if (FAGMGGJEEDO.BFPNCIIGAGC != 0)
			{
				BFPNCIIGAGC = FAGMGGJEEDO.BFPNCIIGAGC;
			}
			if (FAGMGGJEEDO.DJIFCOKGHPN != 0)
			{
				DJIFCOKGHPN = FAGMGGJEEDO.DJIFCOKGHPN;
			}
			if (FAGMGGJEEDO.BOAPMBGJJKA != 0)
			{
				BOAPMBGJJKA = FAGMGGJEEDO.BOAPMBGJJKA;
			}
			if (FAGMGGJEEDO.LAMMOCFFPBL != 0)
			{
				LAMMOCFFPBL = FAGMGGJEEDO.LAMMOCFFPBL;
			}
			if (FAGMGGJEEDO.ODOOKNBGFJE != 0)
			{
				ODOOKNBGFJE = FAGMGGJEEDO.ODOOKNBGFJE;
			}
			if (FAGMGGJEEDO.MCNDLFKJMGI != 0)
			{
				MCNDLFKJMGI = FAGMGGJEEDO.MCNDLFKJMGI;
			}
			if (FAGMGGJEEDO.FJJEPJCBDHE != 0)
			{
				FJJEPJCBDHE = FAGMGGJEEDO.FJJEPJCBDHE;
			}
		}
	}

	[DebuggerNonUserCode]
	public OOBMCHLHJAM Clone()
	{
		return new OOBMCHLHJAM(this);
	}

	public override long GetID()
	{
		return 0L;
	}
}
