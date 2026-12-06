using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KPCANHPENPG : FNJFJGIKAEC, IMessage<KPCANHPENPG>, IMessage, IEquatable<KPCANHPENPG>, IDeepCloneable<KPCANHPENPG>
{
	private static readonly MessageParser<KPCANHPENPG> MMNJJHHIGGP = new MessageParser<KPCANHPENPG>(() => new KPCANHPENPG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HKDOMPLDFIC = 2;

	private uint JPLOHDEPKAA;

	public const int OJNMKDFEPDK = 3;

	private uint NCGLPJPMHHA;

	public const int PCHINHMNJPN = 4;

	private uint AIJLDEFFDCA;

	public const int BIICEMCLLMA = 5;

	private uint KOAPMAALNFO;

	public const int PGGLCDNGDEI = 6;

	private uint LFCNGJAGBCI;

	[DebuggerNonUserCode]
	public static MessageParser<KPCANHPENPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootEnemyExtraUpReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BIGINJNKIPA
	{
		get
		{
			return JPLOHDEPKAA;
		}
		set
		{
			JPLOHDEPKAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LEEFIOMNKGI
	{
		get
		{
			return NCGLPJPMHHA;
		}
		set
		{
			NCGLPJPMHHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GKMMMDDJPKP
	{
		get
		{
			return AIJLDEFFDCA;
		}
		set
		{
			AIJLDEFFDCA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HDMMLJKMDHH
	{
		get
		{
			return KOAPMAALNFO;
		}
		set
		{
			KOAPMAALNFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OEPKKAGGGAK
	{
		get
		{
			return LFCNGJAGBCI;
		}
		set
		{
			LFCNGJAGBCI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MIBCGNGAJNJ => BIGINJNKIPA;

	public uint FDNLIHECDIK => LEEFIOMNKGI;

	public uint BOGGNHBIBPJ => GKMMMDDJPKP;

	public uint NDABKLOHHOH => HDMMLJKMDHH;

	public uint HFKLGLENAJM => OEPKKAGGGAK;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KPCANHPENPG(KPCANHPENPG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JPLOHDEPKAA = FAGMGGJEEDO.JPLOHDEPKAA;
		NCGLPJPMHHA = FAGMGGJEEDO.NCGLPJPMHHA;
		AIJLDEFFDCA = FAGMGGJEEDO.AIJLDEFFDCA;
		KOAPMAALNFO = FAGMGGJEEDO.KOAPMAALNFO;
		LFCNGJAGBCI = FAGMGGJEEDO.LFCNGJAGBCI;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIGINJNKIPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIGINJNKIPA);
		}
		if (LEEFIOMNKGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEEFIOMNKGI);
		}
		if (GKMMMDDJPKP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKMMMDDJPKP);
		}
		if (HDMMLJKMDHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDMMLJKMDHH);
		}
		if (OEPKKAGGGAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEPKKAGGGAK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KPCANHPENPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BIGINJNKIPA != 0)
			{
				BIGINJNKIPA = FAGMGGJEEDO.BIGINJNKIPA;
			}
			if (FAGMGGJEEDO.LEEFIOMNKGI != 0)
			{
				LEEFIOMNKGI = FAGMGGJEEDO.LEEFIOMNKGI;
			}
			if (FAGMGGJEEDO.GKMMMDDJPKP != 0)
			{
				GKMMMDDJPKP = FAGMGGJEEDO.GKMMMDDJPKP;
			}
			if (FAGMGGJEEDO.HDMMLJKMDHH != 0)
			{
				HDMMLJKMDHH = FAGMGGJEEDO.HDMMLJKMDHH;
			}
			if (FAGMGGJEEDO.OEPKKAGGGAK != 0)
			{
				OEPKKAGGGAK = FAGMGGJEEDO.OEPKKAGGGAK;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIGINJNKIPA != 0)
		{
			num ^= BIGINJNKIPA.GetHashCode();
		}
		if (LEEFIOMNKGI != 0)
		{
			num ^= LEEFIOMNKGI.GetHashCode();
		}
		if (GKMMMDDJPKP != 0)
		{
			num ^= GKMMMDDJPKP.GetHashCode();
		}
		if (HDMMLJKMDHH != 0)
		{
			num ^= HDMMLJKMDHH.GetHashCode();
		}
		if (OEPKKAGGGAK != 0)
		{
			num ^= OEPKKAGGGAK.GetHashCode();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BIGINJNKIPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LEEFIOMNKGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GKMMMDDJPKP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HDMMLJKMDHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OEPKKAGGGAK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPCANHPENPG);
	}

	[DebuggerNonUserCode]
	public KPCANHPENPG()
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
		if (BIGINJNKIPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BIGINJNKIPA);
		}
		if (LEEFIOMNKGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LEEFIOMNKGI);
		}
		if (GKMMMDDJPKP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GKMMMDDJPKP);
		}
		if (HDMMLJKMDHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HDMMLJKMDHH);
		}
		if (OEPKKAGGGAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OEPKKAGGGAK);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KPCANHPENPG FAGMGGJEEDO)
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
		if (BIGINJNKIPA != FAGMGGJEEDO.BIGINJNKIPA)
		{
			return false;
		}
		if (LEEFIOMNKGI != FAGMGGJEEDO.LEEFIOMNKGI)
		{
			return false;
		}
		if (GKMMMDDJPKP != FAGMGGJEEDO.GKMMMDDJPKP)
		{
			return false;
		}
		if (HDMMLJKMDHH != FAGMGGJEEDO.HDMMLJKMDHH)
		{
			return false;
		}
		if (OEPKKAGGGAK != FAGMGGJEEDO.OEPKKAGGGAK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KPCANHPENPG Clone()
	{
		return new KPCANHPENPG(this);
	}
}
