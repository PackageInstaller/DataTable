using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BCBHMGMGKOI : FNJFJGIKAEC, IMessage<BCBHMGMGKOI>, IMessage, IEquatable<BCBHMGMGKOI>, IDeepCloneable<BCBHMGMGKOI>
{
	private static readonly MessageParser<BCBHMGMGKOI> MMNJJHHIGGP = new MessageParser<BCBHMGMGKOI>(() => new BCBHMGMGKOI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int FBDAEOFLDFI = 3;

	private uint MPCICAPJNON;

	public const int DLPOKGDJOHA = 4;

	private uint AEBBJOBFJML;

	public const int DEBJMGKMNJL = 5;

	private uint IIINEBFGPMM;

	public const int DOGBDDINKNA = 6;

	private uint LJICPCFACIF;

	public const int MDLEKBBGBME = 7;

	private uint FBMGDOHIDJI;

	public const int DPHACMNFKHK = 8;

	private uint EFJAMKDMKMC;

	public const int GJIGACDPMPK = 9;

	private uint LOFHODLAJOF;

	[DebuggerNonUserCode]
	public static MessageParser<BCBHMGMGKOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterVoiceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LNKGGAMBIDN
	{
		get
		{
			return MPCICAPJNON;
		}
		set
		{
			MPCICAPJNON = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCHFKPAIDIJ
	{
		get
		{
			return AEBBJOBFJML;
		}
		set
		{
			AEBBJOBFJML = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DNPPFGPGIGC
	{
		get
		{
			return IIINEBFGPMM;
		}
		set
		{
			IIINEBFGPMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ANGLPNEHDMB
	{
		get
		{
			return LJICPCFACIF;
		}
		set
		{
			LJICPCFACIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AJFKBPFKGLI
	{
		get
		{
			return FBMGDOHIDJI;
		}
		set
		{
			FBMGDOHIDJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DJCCFLOBIGK
	{
		get
		{
			return EFJAMKDMKMC;
		}
		set
		{
			EFJAMKDMKMC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LFKNJJOCMHA
	{
		get
		{
			return LOFHODLAJOF;
		}
		set
		{
			LOFHODLAJOF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint FLNPDDMFBEO => LNKGGAMBIDN;

	public uint CDLADJCEBOC => MCHFKPAIDIJ;

	public uint LDAJBBNCGAA => DNPPFGPGIGC;

	public uint JAEMMAMECAP => ANGLPNEHDMB;

	public uint OHPKOEDNGLG => AJFKBPFKGLI;

	public uint MJAJJANMAJB => DJCCFLOBIGK;

	public uint EPHBINBEBOO => LFKNJJOCMHA;

	[DebuggerNonUserCode]
	public void MergeFrom(BCBHMGMGKOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.LNKGGAMBIDN != 0)
			{
				LNKGGAMBIDN = FAGMGGJEEDO.LNKGGAMBIDN;
			}
			if (FAGMGGJEEDO.MCHFKPAIDIJ != 0)
			{
				MCHFKPAIDIJ = FAGMGGJEEDO.MCHFKPAIDIJ;
			}
			if (FAGMGGJEEDO.DNPPFGPGIGC != 0)
			{
				DNPPFGPGIGC = FAGMGGJEEDO.DNPPFGPGIGC;
			}
			if (FAGMGGJEEDO.ANGLPNEHDMB != 0)
			{
				ANGLPNEHDMB = FAGMGGJEEDO.ANGLPNEHDMB;
			}
			if (FAGMGGJEEDO.AJFKBPFKGLI != 0)
			{
				AJFKBPFKGLI = FAGMGGJEEDO.AJFKBPFKGLI;
			}
			if (FAGMGGJEEDO.DJCCFLOBIGK != 0)
			{
				DJCCFLOBIGK = FAGMGGJEEDO.DJCCFLOBIGK;
			}
			if (FAGMGGJEEDO.LFKNJJOCMHA != 0)
			{
				LFKNJJOCMHA = FAGMGGJEEDO.LFKNJJOCMHA;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BCBHMGMGKOI);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (LNKGGAMBIDN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LNKGGAMBIDN);
		}
		if (MCHFKPAIDIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCHFKPAIDIJ);
		}
		if (DNPPFGPGIGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNPPFGPGIGC);
		}
		if (ANGLPNEHDMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANGLPNEHDMB);
		}
		if (AJFKBPFKGLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJFKBPFKGLI);
		}
		if (DJCCFLOBIGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DJCCFLOBIGK);
		}
		if (LFKNJJOCMHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFKNJJOCMHA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BCBHMGMGKOI()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (LNKGGAMBIDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LNKGGAMBIDN);
		}
		if (MCHFKPAIDIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MCHFKPAIDIJ);
		}
		if (DNPPFGPGIGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DNPPFGPGIGC);
		}
		if (ANGLPNEHDMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ANGLPNEHDMB);
		}
		if (AJFKBPFKGLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AJFKBPFKGLI);
		}
		if (DJCCFLOBIGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(DJCCFLOBIGK);
		}
		if (LFKNJJOCMHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LFKNJJOCMHA);
		}
	}

	[DebuggerNonUserCode]
	public BCBHMGMGKOI Clone()
	{
		return new BCBHMGMGKOI(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (LNKGGAMBIDN != 0)
		{
			num ^= LNKGGAMBIDN.GetHashCode();
		}
		if (MCHFKPAIDIJ != 0)
		{
			num ^= MCHFKPAIDIJ.GetHashCode();
		}
		if (DNPPFGPGIGC != 0)
		{
			num ^= DNPPFGPGIGC.GetHashCode();
		}
		if (ANGLPNEHDMB != 0)
		{
			num ^= ANGLPNEHDMB.GetHashCode();
		}
		if (AJFKBPFKGLI != 0)
		{
			num ^= AJFKBPFKGLI.GetHashCode();
		}
		if (DJCCFLOBIGK != 0)
		{
			num ^= DJCCFLOBIGK.GetHashCode();
		}
		if (LFKNJJOCMHA != 0)
		{
			num ^= LFKNJJOCMHA.GetHashCode();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LNKGGAMBIDN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MCHFKPAIDIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DNPPFGPGIGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ANGLPNEHDMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				AJFKBPFKGLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				DJCCFLOBIGK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				LFKNJJOCMHA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BCBHMGMGKOI FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (LNKGGAMBIDN != FAGMGGJEEDO.LNKGGAMBIDN)
		{
			return false;
		}
		if (MCHFKPAIDIJ != FAGMGGJEEDO.MCHFKPAIDIJ)
		{
			return false;
		}
		if (DNPPFGPGIGC != FAGMGGJEEDO.DNPPFGPGIGC)
		{
			return false;
		}
		if (ANGLPNEHDMB != FAGMGGJEEDO.ANGLPNEHDMB)
		{
			return false;
		}
		if (AJFKBPFKGLI != FAGMGGJEEDO.AJFKBPFKGLI)
		{
			return false;
		}
		if (DJCCFLOBIGK != FAGMGGJEEDO.DJCCFLOBIGK)
		{
			return false;
		}
		if (LFKNJJOCMHA != FAGMGGJEEDO.LFKNJJOCMHA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BCBHMGMGKOI(BCBHMGMGKOI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MPCICAPJNON = FAGMGGJEEDO.MPCICAPJNON;
		AEBBJOBFJML = FAGMGGJEEDO.AEBBJOBFJML;
		IIINEBFGPMM = FAGMGGJEEDO.IIINEBFGPMM;
		LJICPCFACIF = FAGMGGJEEDO.LJICPCFACIF;
		FBMGDOHIDJI = FAGMGGJEEDO.FBMGDOHIDJI;
		EFJAMKDMKMC = FAGMGGJEEDO.EFJAMKDMKMC;
		LOFHODLAJOF = FAGMGGJEEDO.LOFHODLAJOF;
	}
}
