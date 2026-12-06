using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EHOKCEDKIHA : FNJFJGIKAEC, IMessage<EHOKCEDKIHA>, IMessage, IEquatable<EHOKCEDKIHA>, IDeepCloneable<EHOKCEDKIHA>
{
	private static readonly MessageParser<EHOKCEDKIHA> MMNJJHHIGGP = new MessageParser<EHOKCEDKIHA>(() => new EHOKCEDKIHA());

	public const int MDEBBNPGAJJ = 1;

	private uint KLOAJHMENFF;

	public const int HJMMHGHFJOI = 2;

	private JPKBLHJDOAI JEFMLMPKEIB;

	public const int BBDJJICJJPA = 3;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 4;

	private uint ILMJGEDPJPN;

	public const int FNMCGLBDFLE = 5;

	private uint LJECEHADFGE;

	public const int BHFJEENIMAH = 6;

	private uint BHDNJECHABP;

	public const int PFPBEEMBPMA = 7;

	private uint KJMAHCLANJM;

	public const int CKOMCLJOJFI = 8;

	private uint KGDMOLJLJHB;

	public const int ENEPLLHODIB = 9;

	private uint NBNBKLJFLCJ;

	public const int HGMLOGLEBBM = 10;

	private uint JNBAFEFKGLN;

	[DebuggerNonUserCode]
	public static MessageParser<EHOKCEDKIHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureUnlockReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MIGCHIKPBIL
	{
		get
		{
			return KLOAJHMENFF;
		}
		set
		{
			KLOAJHMENFF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IJJFKJJDLNF
	{
		get
		{
			return JEFMLMPKEIB;
		}
		set
		{
			JEFMLMPKEIB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKDAGLLAMKB
	{
		get
		{
			return LJECEHADFGE;
		}
		set
		{
			LJECEHADFGE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AEPHFEFIGGM
	{
		get
		{
			return BHDNJECHABP;
		}
		set
		{
			BHDNJECHABP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HEGBFAIENNA
	{
		get
		{
			return KJMAHCLANJM;
		}
		set
		{
			KJMAHCLANJM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IJIGKJONFIF
	{
		get
		{
			return KGDMOLJLJHB;
		}
		set
		{
			KGDMOLJLJHB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IIBBFIKLKGA
	{
		get
		{
			return NBNBKLJFLCJ;
		}
		set
		{
			NBNBKLJFLCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OONHIKJGODG
	{
		get
		{
			return JNBAFEFKGLN;
		}
		set
		{
			JNBAFEFKGLN = value;
		}
	}

	public uint IDFIBFNELBG => MIGCHIKPBIL;

	public JPKBLHJDOAI OELKBOJDKKB => IJJFKJJDLNF;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public uint KCPPDJDPNHJ => OKDAGLLAMKB;

	public uint NMILCOEHABC => AEPHFEFIGGM;

	public uint GGJKEBCKKLP => HEGBFAIENNA;

	public uint DOFMPDKOKCL => IJIGKJONFIF;

	public uint MDKNKKPMLJG => IIBBFIKLKGA;

	public uint DJLLJJIECKJ => OONHIKJGODG;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MIGCHIKPBIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MIGCHIKPBIL);
		}
		if (JEFMLMPKEIB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IJJFKJJDLNF);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IJIGKJONFIF);
		}
		if (IIBBFIKLKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(IIBBFIKLKGA);
		}
		if (OONHIKJGODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OONHIKJGODG);
		}
	}

	public override long GetID()
	{
		return MIGCHIKPBIL;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHOKCEDKIHA);
	}

	[DebuggerNonUserCode]
	public EHOKCEDKIHA()
	{
	}

	[DebuggerNonUserCode]
	public EHOKCEDKIHA Clone()
	{
		return new EHOKCEDKIHA(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MIGCHIKPBIL != 0)
		{
			num ^= MIGCHIKPBIL.GetHashCode();
		}
		if (JEFMLMPKEIB != null)
		{
			num ^= IJJFKJJDLNF.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (OKDAGLLAMKB != 0)
		{
			num ^= OKDAGLLAMKB.GetHashCode();
		}
		if (AEPHFEFIGGM != 0)
		{
			num ^= AEPHFEFIGGM.GetHashCode();
		}
		if (HEGBFAIENNA != 0)
		{
			num ^= HEGBFAIENNA.GetHashCode();
		}
		if (IJIGKJONFIF != 0)
		{
			num ^= IJIGKJONFIF.GetHashCode();
		}
		if (IIBBFIKLKGA != 0)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		if (OONHIKJGODG != 0)
		{
			num ^= OONHIKJGODG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EHOKCEDKIHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MIGCHIKPBIL != 0)
		{
			MIGCHIKPBIL = FAGMGGJEEDO.MIGCHIKPBIL;
		}
		if (FAGMGGJEEDO.JEFMLMPKEIB != null)
		{
			if (JEFMLMPKEIB == null)
			{
				JEFMLMPKEIB = new JPKBLHJDOAI();
			}
			IJJFKJJDLNF.MergeFrom(FAGMGGJEEDO.IJJFKJJDLNF);
		}
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.OKDAGLLAMKB != 0)
		{
			OKDAGLLAMKB = FAGMGGJEEDO.OKDAGLLAMKB;
		}
		if (FAGMGGJEEDO.AEPHFEFIGGM != 0)
		{
			AEPHFEFIGGM = FAGMGGJEEDO.AEPHFEFIGGM;
		}
		if (FAGMGGJEEDO.HEGBFAIENNA != 0)
		{
			HEGBFAIENNA = FAGMGGJEEDO.HEGBFAIENNA;
		}
		if (FAGMGGJEEDO.IJIGKJONFIF != 0)
		{
			IJIGKJONFIF = FAGMGGJEEDO.IJIGKJONFIF;
		}
		if (FAGMGGJEEDO.IIBBFIKLKGA != 0)
		{
			IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
		}
		if (FAGMGGJEEDO.OONHIKJGODG != 0)
		{
			OONHIKJGODG = FAGMGGJEEDO.OONHIKJGODG;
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
				MIGCHIKPBIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (JEFMLMPKEIB == null)
				{
					JEFMLMPKEIB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JEFMLMPKEIB);
				break;
			case 24u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HEGBFAIENNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IJIGKJONFIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				OONHIKJGODG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MIGCHIKPBIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIGCHIKPBIL);
		}
		if (JEFMLMPKEIB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IJJFKJJDLNF);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJIGKJONFIF);
		}
		if (IIBBFIKLKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBBFIKLKGA);
		}
		if (OONHIKJGODG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OONHIKJGODG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(EHOKCEDKIHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MIGCHIKPBIL != FAGMGGJEEDO.MIGCHIKPBIL)
		{
			return false;
		}
		if (!object.Equals(IJJFKJJDLNF, FAGMGGJEEDO.IJJFKJJDLNF))
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (OKDAGLLAMKB != FAGMGGJEEDO.OKDAGLLAMKB)
		{
			return false;
		}
		if (AEPHFEFIGGM != FAGMGGJEEDO.AEPHFEFIGGM)
		{
			return false;
		}
		if (HEGBFAIENNA != FAGMGGJEEDO.HEGBFAIENNA)
		{
			return false;
		}
		if (IJIGKJONFIF != FAGMGGJEEDO.IJIGKJONFIF)
		{
			return false;
		}
		if (IIBBFIKLKGA != FAGMGGJEEDO.IIBBFIKLKGA)
		{
			return false;
		}
		if (OONHIKJGODG != FAGMGGJEEDO.OONHIKJGODG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EHOKCEDKIHA(EHOKCEDKIHA FAGMGGJEEDO)
		: this()
	{
		KLOAJHMENFF = FAGMGGJEEDO.KLOAJHMENFF;
		IJJFKJJDLNF = ((FAGMGGJEEDO.JEFMLMPKEIB != null) ? FAGMGGJEEDO.IJJFKJJDLNF.Clone() : null);
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		KJMAHCLANJM = FAGMGGJEEDO.KJMAHCLANJM;
		KGDMOLJLJHB = FAGMGGJEEDO.KGDMOLJLJHB;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		JNBAFEFKGLN = FAGMGGJEEDO.JNBAFEFKGLN;
	}
}
