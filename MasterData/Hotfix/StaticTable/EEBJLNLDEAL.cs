using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EEBJLNLDEAL : FNJFJGIKAEC, IMessage<EEBJLNLDEAL>, IMessage, IEquatable<EEBJLNLDEAL>, IDeepCloneable<EEBJLNLDEAL>
{
	private static readonly MessageParser<EEBJLNLDEAL> MMNJJHHIGGP = new MessageParser<EEBJLNLDEAL>(() => new EEBJLNLDEAL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IDCHNCFACIO = 2;

	private uint PBHBHOMAMPN;

	public const int AABLJDOADHH = 3;

	private uint MFFEBIKJAMF;

	public const int MDLGBJKNMMK = 4;

	private MFOFMKEIPHH COJCBFKACCD;

	public const int DJGNMKEIMEK = 5;

	private uint JIBHHIOHEJH;

	public const int OODGDCNAFFK = 6;

	private bool LFNNIAGFMOJ;

	public const int CALLOGMEJAD = 7;

	private bool CJEEPMBNOJK;

	public const int AFDLJKJACPF = 8;

	private uint ENKHHFMNEDH;

	[DebuggerNonUserCode]
	public static MessageParser<EEBJLNLDEAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FJIHPPGMJMA
	{
		get
		{
			return PBHBHOMAMPN;
		}
		set
		{
			PBHBHOMAMPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EIDGGAEMHDF
	{
		get
		{
			return MFFEBIKJAMF;
		}
		set
		{
			MFFEBIKJAMF = value;
		}
	}

	[DebuggerNonUserCode]
	public MFOFMKEIPHH AFCKCGOPEPP
	{
		get
		{
			return COJCBFKACCD;
		}
		set
		{
			COJCBFKACCD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BLDJLHNKEBF
	{
		get
		{
			return JIBHHIOHEJH;
		}
		set
		{
			JIBHHIOHEJH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HDPNHAEOFGA
	{
		get
		{
			return LFNNIAGFMOJ;
		}
		set
		{
			LFNNIAGFMOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FJCKNDEFDKB
	{
		get
		{
			return CJEEPMBNOJK;
		}
		set
		{
			CJEEPMBNOJK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JECALPKCGAH
	{
		get
		{
			return ENKHHFMNEDH;
		}
		set
		{
			ENKHHFMNEDH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DHEBALHNDKJ => FJIHPPGMJMA;

	public uint BLDLIAGGOMN => EIDGGAEMHDF;

	public MFOFMKEIPHH AFIBIPACKNA => AFCKCGOPEPP;

	public uint AIDLFEKGCJF => BLDJLHNKEBF;

	public bool EFEDLGEPFIK => HDPNHAEOFGA;

	public bool IDJOLHPECMD => FJCKNDEFDKB;

	public uint OCHPJOOGPJG => JECALPKCGAH;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EEBJLNLDEAL(EEBJLNLDEAL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBHBHOMAMPN = FAGMGGJEEDO.PBHBHOMAMPN;
		MFFEBIKJAMF = FAGMGGJEEDO.MFFEBIKJAMF;
		COJCBFKACCD = FAGMGGJEEDO.COJCBFKACCD;
		JIBHHIOHEJH = FAGMGGJEEDO.JIBHHIOHEJH;
		LFNNIAGFMOJ = FAGMGGJEEDO.LFNNIAGFMOJ;
		CJEEPMBNOJK = FAGMGGJEEDO.CJEEPMBNOJK;
		ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FJIHPPGMJMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJIHPPGMJMA);
		}
		if (EIDGGAEMHDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIDGGAEMHDF);
		}
		if (AFCKCGOPEPP != MFOFMKEIPHH.DungeonNull)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AFCKCGOPEPP);
		}
		if (BLDJLHNKEBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLDJLHNKEBF);
		}
		if (HDPNHAEOFGA)
		{
			num += 2;
		}
		if (FJCKNDEFDKB)
		{
			num += 2;
		}
		if (JECALPKCGAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JECALPKCGAH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EEBJLNLDEAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FJIHPPGMJMA != 0)
			{
				FJIHPPGMJMA = FAGMGGJEEDO.FJIHPPGMJMA;
			}
			if (FAGMGGJEEDO.EIDGGAEMHDF != 0)
			{
				EIDGGAEMHDF = FAGMGGJEEDO.EIDGGAEMHDF;
			}
			if (FAGMGGJEEDO.AFCKCGOPEPP != MFOFMKEIPHH.DungeonNull)
			{
				AFCKCGOPEPP = FAGMGGJEEDO.AFCKCGOPEPP;
			}
			if (FAGMGGJEEDO.BLDJLHNKEBF != 0)
			{
				BLDJLHNKEBF = FAGMGGJEEDO.BLDJLHNKEBF;
			}
			if (FAGMGGJEEDO.HDPNHAEOFGA)
			{
				HDPNHAEOFGA = FAGMGGJEEDO.HDPNHAEOFGA;
			}
			if (FAGMGGJEEDO.FJCKNDEFDKB)
			{
				FJCKNDEFDKB = FAGMGGJEEDO.FJCKNDEFDKB;
			}
			if (FAGMGGJEEDO.JECALPKCGAH != 0)
			{
				JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH;
			}
		}
	}

	[DebuggerNonUserCode]
	public EEBJLNLDEAL Clone()
	{
		return new EEBJLNLDEAL(this);
	}

	[DebuggerNonUserCode]
	public EEBJLNLDEAL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EEBJLNLDEAL FAGMGGJEEDO)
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
		if (FJIHPPGMJMA != FAGMGGJEEDO.FJIHPPGMJMA)
		{
			return false;
		}
		if (EIDGGAEMHDF != FAGMGGJEEDO.EIDGGAEMHDF)
		{
			return false;
		}
		if (AFCKCGOPEPP != FAGMGGJEEDO.AFCKCGOPEPP)
		{
			return false;
		}
		if (BLDJLHNKEBF != FAGMGGJEEDO.BLDJLHNKEBF)
		{
			return false;
		}
		if (HDPNHAEOFGA != FAGMGGJEEDO.HDPNHAEOFGA)
		{
			return false;
		}
		if (FJCKNDEFDKB != FAGMGGJEEDO.FJCKNDEFDKB)
		{
			return false;
		}
		if (JECALPKCGAH != FAGMGGJEEDO.JECALPKCGAH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FJIHPPGMJMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FJIHPPGMJMA);
		}
		if (EIDGGAEMHDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EIDGGAEMHDF);
		}
		if (AFCKCGOPEPP != MFOFMKEIPHH.DungeonNull)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)AFCKCGOPEPP);
		}
		if (BLDJLHNKEBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BLDJLHNKEBF);
		}
		if (HDPNHAEOFGA)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(HDPNHAEOFGA);
		}
		if (FJCKNDEFDKB)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(FJCKNDEFDKB);
		}
		if (JECALPKCGAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JECALPKCGAH);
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
		if (FJIHPPGMJMA != 0)
		{
			num ^= FJIHPPGMJMA.GetHashCode();
		}
		if (EIDGGAEMHDF != 0)
		{
			num ^= EIDGGAEMHDF.GetHashCode();
		}
		if (AFCKCGOPEPP != MFOFMKEIPHH.DungeonNull)
		{
			num ^= AFCKCGOPEPP.GetHashCode();
		}
		if (BLDJLHNKEBF != 0)
		{
			num ^= BLDJLHNKEBF.GetHashCode();
		}
		if (HDPNHAEOFGA)
		{
			num ^= HDPNHAEOFGA.GetHashCode();
		}
		if (FJCKNDEFDKB)
		{
			num ^= FJCKNDEFDKB.GetHashCode();
		}
		if (JECALPKCGAH != 0)
		{
			num ^= JECALPKCGAH.GetHashCode();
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
				FJIHPPGMJMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EIDGGAEMHDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				COJCBFKACCD = (MFOFMKEIPHH)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
				BLDJLHNKEBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HDPNHAEOFGA = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				FJCKNDEFDKB = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				JECALPKCGAH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EEBJLNLDEAL);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
