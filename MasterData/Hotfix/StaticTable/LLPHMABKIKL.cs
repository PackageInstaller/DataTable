using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LLPHMABKIKL : FNJFJGIKAEC, IMessage<LLPHMABKIKL>, IMessage, IEquatable<LLPHMABKIKL>, IDeepCloneable<LLPHMABKIKL>
{
	private static readonly MessageParser<LLPHMABKIKL> MMNJJHHIGGP = new MessageParser<LLPHMABKIKL>(() => new LLPHMABKIKL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DPHNMAENKNN = 2;

	private string EDIBCJPAIDI = "";

	public const int LNALPLINMAC = 3;

	private string MGJNPELIBCP = "";

	public const int GGOECJMOCLC = 4;

	private string BIEBIKNGKIC = "";

	public const int MBKDANLEPDK = 5;

	private uint GCMIOPOCHGH;

	public const int LKMFBFFEDAK = 6;

	private uint JIBLHLBHOCC;

	public const int KFCPKKOMDBD = 7;

	private uint FDBKCDIOHJO;

	public const int OGGIFLDNIKP = 8;

	private uint FBJOIKJPDHF;

	[DebuggerNonUserCode]
	public static MessageParser<LLPHMABKIKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AvgPlotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PGOIBKFGLIA
	{
		get
		{
			return EDIBCJPAIDI;
		}
		set
		{
			EDIBCJPAIDI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GPEKJDPNFKE
	{
		get
		{
			return MGJNPELIBCP;
		}
		set
		{
			MGJNPELIBCP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EJNJEKKMDMC
	{
		get
		{
			return FDBKCDIOHJO;
		}
		set
		{
			FDBKCDIOHJO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CCGKLPIIDHM
	{
		get
		{
			return FBJOIKJPDHF;
		}
		set
		{
			FBJOIKJPDHF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string DJAJFGJAAFC => PGOIBKFGLIA;

	public string DGGEHBFKFJN => GPEKJDPNFKE;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint PAPNJOHELJJ => GICFPAGICGE;

	public uint DFBAFHBCNMN => EJNJEKKMDMC;

	public uint CJPAPMBMOFM => CCGKLPIIDHM;

	[DebuggerNonUserCode]
	public LLPHMABKIKL(LLPHMABKIKL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EDIBCJPAIDI = FAGMGGJEEDO.EDIBCJPAIDI;
		MGJNPELIBCP = FAGMGGJEEDO.MGJNPELIBCP;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		FDBKCDIOHJO = FAGMGGJEEDO.FDBKCDIOHJO;
		FBJOIKJPDHF = FAGMGGJEEDO.FBJOIKJPDHF;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PGOIBKFGLIA.Length != 0)
		{
			num ^= PGOIBKFGLIA.GetHashCode();
		}
		if (GPEKJDPNFKE.Length != 0)
		{
			num ^= GPEKJDPNFKE.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (EJNJEKKMDMC != 0)
		{
			num ^= EJNJEKKMDMC.GetHashCode();
		}
		if (CCGKLPIIDHM != 0)
		{
			num ^= CCGKLPIIDHM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LLPHMABKIKL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PGOIBKFGLIA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PGOIBKFGLIA);
		}
		if (GPEKJDPNFKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPEKJDPNFKE);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (EJNJEKKMDMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EJNJEKKMDMC);
		}
		if (CCGKLPIIDHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CCGKLPIIDHM);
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
		if (PGOIBKFGLIA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PGOIBKFGLIA);
		}
		if (GPEKJDPNFKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPEKJDPNFKE);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (EJNJEKKMDMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJNJEKKMDMC);
		}
		if (CCGKLPIIDHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCGKLPIIDHM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LLPHMABKIKL Clone()
	{
		return new LLPHMABKIKL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLPHMABKIKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PGOIBKFGLIA.Length != 0)
			{
				PGOIBKFGLIA = FAGMGGJEEDO.PGOIBKFGLIA;
			}
			if (FAGMGGJEEDO.GPEKJDPNFKE.Length != 0)
			{
				GPEKJDPNFKE = FAGMGGJEEDO.GPEKJDPNFKE;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.EJNJEKKMDMC != 0)
			{
				EJNJEKKMDMC = FAGMGGJEEDO.EJNJEKKMDMC;
			}
			if (FAGMGGJEEDO.CCGKLPIIDHM != 0)
			{
				CCGKLPIIDHM = FAGMGGJEEDO.CCGKLPIIDHM;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLPHMABKIKL);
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
				PGOIBKFGLIA = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				GPEKJDPNFKE = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EJNJEKKMDMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CCGKLPIIDHM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LLPHMABKIKL FAGMGGJEEDO)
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
		if (PGOIBKFGLIA != FAGMGGJEEDO.PGOIBKFGLIA)
		{
			return false;
		}
		if (GPEKJDPNFKE != FAGMGGJEEDO.GPEKJDPNFKE)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (EJNJEKKMDMC != FAGMGGJEEDO.EJNJEKKMDMC)
		{
			return false;
		}
		if (CCGKLPIIDHM != FAGMGGJEEDO.CCGKLPIIDHM)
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
