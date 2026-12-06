using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APBHBAGHJCD : FNJFJGIKAEC, IMessage<APBHBAGHJCD>, IMessage, IEquatable<APBHBAGHJCD>, IDeepCloneable<APBHBAGHJCD>
{
	private static readonly MessageParser<APBHBAGHJCD> MMNJJHHIGGP = new MessageParser<APBHBAGHJCD>(() => new APBHBAGHJCD());

	public const int PFEOLANIEIO = 1;

	private uint OLIPKAMPHLN;

	public const int AJEELKEBKOM = 2;

	private uint HGJDICMMJOP;

	public const int KHHLMMEKGMD = 3;

	private uint OCGGDPOMALA;

	public const int KONLBBJILLL = 4;

	private static readonly FieldCodec<uint> CFGKBOACDND = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> NOFGHPGMGED = new RepeatedField<uint>();

	public const int BBDJJICJJPA = 5;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 6;

	private uint ILMJGEDPJPN;

	public const int FNMCGLBDFLE = 7;

	private uint LJECEHADFGE;

	public const int BHFJEENIMAH = 8;

	private uint BHDNJECHABP;

	public const int PFPBEEMBPMA = 9;

	private uint KJMAHCLANJM;

	public const int CKOMCLJOJFI = 10;

	private uint KGDMOLJLJHB;

	public const int ENEPLLHODIB = 11;

	private uint NBNBKLJFLCJ;

	public const int HGMLOGLEBBM = 12;

	private uint JNBAFEFKGLN;

	public const int KDNDIOKOEIB = 13;

	private JHCFGJPMEPJ CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public static MessageParser<APBHBAGHJCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2DialogueReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ACKKEJFBADC
	{
		get
		{
			return OLIPKAMPHLN;
		}
		set
		{
			OLIPKAMPHLN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBKJMJBEAHI
	{
		get
		{
			return HGJDICMMJOP;
		}
		set
		{
			HGJDICMMJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EMKCLGHMPGB
	{
		get
		{
			return OCGGDPOMALA;
		}
		set
		{
			OCGGDPOMALA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMAPAFHFMIK => NOFGHPGMGED;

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

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = value;
		}
	}

	public uint JFNDJMMLDHM => ACKKEJFBADC;

	public uint OCFFOEAMHPL => MBKJMJBEAHI;

	public uint IHNJPCIMJAN => EMKCLGHMPGB;

	public RepeatedField<uint> OBLCBPDOBOI => OMAPAFHFMIK;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public uint KCPPDJDPNHJ => OKDAGLLAMKB;

	public uint NMILCOEHABC => AEPHFEFIGGM;

	public uint GGJKEBCKKLP => HEGBFAIENNA;

	public uint DOFMPDKOKCL => IJIGKJONFIF;

	public uint MDKNKKPMLJG => IIBBFIKLKGA;

	public uint DJLLJJIECKJ => OONHIKJGODG;

	public JHCFGJPMEPJ AGIAEBKPEIM => NLDIEBOKMDP;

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
				ACKKEJFBADC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MBKJMJBEAHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EMKCLGHMPGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				NOFGHPGMGED.AddEntriesFrom(NJLELAOLJLP, CFGKBOACDND);
				break;
			case 40u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				HEGBFAIENNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				IJIGKJONFIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				OONHIKJGODG = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				if (CCBJIGCMCBH == null)
				{
					CCBJIGCMCBH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(CCBJIGCMCBH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public APBHBAGHJCD Clone()
	{
		return new APBHBAGHJCD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(APBHBAGHJCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ACKKEJFBADC != 0)
		{
			ACKKEJFBADC = FAGMGGJEEDO.ACKKEJFBADC;
		}
		if (FAGMGGJEEDO.MBKJMJBEAHI != 0)
		{
			MBKJMJBEAHI = FAGMGGJEEDO.MBKJMJBEAHI;
		}
		if (FAGMGGJEEDO.EMKCLGHMPGB != 0)
		{
			EMKCLGHMPGB = FAGMGGJEEDO.EMKCLGHMPGB;
		}
		NOFGHPGMGED.Add(FAGMGGJEEDO.NOFGHPGMGED);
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
		if (FAGMGGJEEDO.CCBJIGCMCBH != null)
		{
			if (CCBJIGCMCBH == null)
			{
				CCBJIGCMCBH = new JHCFGJPMEPJ();
			}
			NLDIEBOKMDP.MergeFrom(FAGMGGJEEDO.NLDIEBOKMDP);
		}
	}

	[DebuggerNonUserCode]
	public APBHBAGHJCD(APBHBAGHJCD FAGMGGJEEDO)
		: this()
	{
		OLIPKAMPHLN = FAGMGGJEEDO.OLIPKAMPHLN;
		HGJDICMMJOP = FAGMGGJEEDO.HGJDICMMJOP;
		OCGGDPOMALA = FAGMGGJEEDO.OCGGDPOMALA;
		NOFGHPGMGED = FAGMGGJEEDO.NOFGHPGMGED.Clone();
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		KJMAHCLANJM = FAGMGGJEEDO.KJMAHCLANJM;
		KGDMOLJLJHB = FAGMGGJEEDO.KGDMOLJLJHB;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		JNBAFEFKGLN = FAGMGGJEEDO.JNBAFEFKGLN;
		NLDIEBOKMDP = ((FAGMGGJEEDO.CCBJIGCMCBH != null) ? FAGMGGJEEDO.NLDIEBOKMDP.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ACKKEJFBADC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ACKKEJFBADC);
		}
		if (MBKJMJBEAHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MBKJMJBEAHI);
		}
		if (EMKCLGHMPGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EMKCLGHMPGB);
		}
		NOFGHPGMGED.WriteTo(PIDKCNDGKEF, CFGKBOACDND);
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IJIGKJONFIF);
		}
		if (IIBBFIKLKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(IIBBFIKLKGA);
		}
		if (OONHIKJGODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(OONHIKJGODG);
		}
		if (CCBJIGCMCBH != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(NLDIEBOKMDP);
		}
	}

	[DebuggerNonUserCode]
	public APBHBAGHJCD()
	{
	}

	public override long GetID()
	{
		return ACKKEJFBADC;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APBHBAGHJCD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ACKKEJFBADC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACKKEJFBADC);
		}
		if (MBKJMJBEAHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBKJMJBEAHI);
		}
		if (EMKCLGHMPGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMKCLGHMPGB);
		}
		num += NOFGHPGMGED.CalculateSize(CFGKBOACDND);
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
		if (CCBJIGCMCBH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLDIEBOKMDP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ACKKEJFBADC != 0)
		{
			num ^= ACKKEJFBADC.GetHashCode();
		}
		if (MBKJMJBEAHI != 0)
		{
			num ^= MBKJMJBEAHI.GetHashCode();
		}
		if (EMKCLGHMPGB != 0)
		{
			num ^= EMKCLGHMPGB.GetHashCode();
		}
		num ^= NOFGHPGMGED.GetHashCode();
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
		if (CCBJIGCMCBH != null)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(APBHBAGHJCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ACKKEJFBADC != FAGMGGJEEDO.ACKKEJFBADC)
		{
			return false;
		}
		if (MBKJMJBEAHI != FAGMGGJEEDO.MBKJMJBEAHI)
		{
			return false;
		}
		if (EMKCLGHMPGB != FAGMGGJEEDO.EMKCLGHMPGB)
		{
			return false;
		}
		if (!NOFGHPGMGED.Equals(FAGMGGJEEDO.NOFGHPGMGED))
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
		if (!object.Equals(NLDIEBOKMDP, FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		return true;
	}
}
