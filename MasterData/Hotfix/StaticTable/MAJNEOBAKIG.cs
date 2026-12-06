using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MAJNEOBAKIG : FNJFJGIKAEC, IMessage<MAJNEOBAKIG>, IMessage, IEquatable<MAJNEOBAKIG>, IDeepCloneable<MAJNEOBAKIG>
{
	private static readonly MessageParser<MAJNEOBAKIG> MMNJJHHIGGP = new MessageParser<MAJNEOBAKIG>(() => new MAJNEOBAKIG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AFDLJKJACPF = 2;

	private uint ENKHHFMNEDH;

	public const int KFOMAIPGMAE = 3;

	private uint FDPKJEKFHII;

	public const int KJEHCBAGAOB = 4;

	private uint IIEDCGKJMOA;

	public const int FLGGJNGHMNH = 5;

	private bool NJOCNNACKLC;

	public const int BMOPIMEOIDD = 6;

	private bool BJKIOPADDMN;

	public const int DKDGKCMEKEN = 7;

	private bool JJEOKBHEGKP;

	[DebuggerNonUserCode]
	public static MessageParser<MAJNEOBAKIG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMapRoomTypeReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public uint ANPJANPAOMJ
	{
		get
		{
			return FDPKJEKFHII;
		}
		set
		{
			FDPKJEKFHII = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMCGCNPOLFP
	{
		get
		{
			return IIEDCGKJMOA;
		}
		set
		{
			IIEDCGKJMOA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IFJJMGMMFPD
	{
		get
		{
			return NJOCNNACKLC;
		}
		set
		{
			NJOCNNACKLC = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JIKJMCJHABG
	{
		get
		{
			return BJKIOPADDMN;
		}
		set
		{
			BJKIOPADDMN = value;
		}
	}

	[DebuggerNonUserCode]
	public bool EAHGOMDHCEI
	{
		get
		{
			return JJEOKBHEGKP;
		}
		set
		{
			JJEOKBHEGKP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OCHPJOOGPJG => JECALPKCGAH;

	public uint FGFLMMOMPDN => ANPJANPAOMJ;

	public uint GLDMGPKFKCO => OMCGCNPOLFP;

	public bool FBNHMJPCBHC => IFJJMGMMFPD;

	public bool FEIADOLBEOP => JIKJMCJHABG;

	public bool GBLFBFFIACD => EAHGOMDHCEI;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JECALPKCGAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JECALPKCGAH);
		}
		if (ANPJANPAOMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ANPJANPAOMJ);
		}
		if (OMCGCNPOLFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OMCGCNPOLFP);
		}
		if (IFJJMGMMFPD)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(IFJJMGMMFPD);
		}
		if (JIKJMCJHABG)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(JIKJMCJHABG);
		}
		if (EAHGOMDHCEI)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(EAHGOMDHCEI);
		}
	}

	[DebuggerNonUserCode]
	public MAJNEOBAKIG(MAJNEOBAKIG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH;
		FDPKJEKFHII = FAGMGGJEEDO.FDPKJEKFHII;
		IIEDCGKJMOA = FAGMGGJEEDO.IIEDCGKJMOA;
		NJOCNNACKLC = FAGMGGJEEDO.NJOCNNACKLC;
		BJKIOPADDMN = FAGMGGJEEDO.BJKIOPADDMN;
		JJEOKBHEGKP = FAGMGGJEEDO.JJEOKBHEGKP;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MAJNEOBAKIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JECALPKCGAH != 0)
			{
				JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH;
			}
			if (FAGMGGJEEDO.ANPJANPAOMJ != 0)
			{
				ANPJANPAOMJ = FAGMGGJEEDO.ANPJANPAOMJ;
			}
			if (FAGMGGJEEDO.OMCGCNPOLFP != 0)
			{
				OMCGCNPOLFP = FAGMGGJEEDO.OMCGCNPOLFP;
			}
			if (FAGMGGJEEDO.IFJJMGMMFPD)
			{
				IFJJMGMMFPD = FAGMGGJEEDO.IFJJMGMMFPD;
			}
			if (FAGMGGJEEDO.JIKJMCJHABG)
			{
				JIKJMCJHABG = FAGMGGJEEDO.JIKJMCJHABG;
			}
			if (FAGMGGJEEDO.EAHGOMDHCEI)
			{
				EAHGOMDHCEI = FAGMGGJEEDO.EAHGOMDHCEI;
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
		if (JECALPKCGAH != 0)
		{
			num ^= JECALPKCGAH.GetHashCode();
		}
		if (ANPJANPAOMJ != 0)
		{
			num ^= ANPJANPAOMJ.GetHashCode();
		}
		if (OMCGCNPOLFP != 0)
		{
			num ^= OMCGCNPOLFP.GetHashCode();
		}
		if (IFJJMGMMFPD)
		{
			num ^= IFJJMGMMFPD.GetHashCode();
		}
		if (JIKJMCJHABG)
		{
			num ^= JIKJMCJHABG.GetHashCode();
		}
		if (EAHGOMDHCEI)
		{
			num ^= EAHGOMDHCEI.GetHashCode();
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
				JECALPKCGAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ANPJANPAOMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OMCGCNPOLFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IFJJMGMMFPD = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				JIKJMCJHABG = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				EAHGOMDHCEI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MAJNEOBAKIG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MAJNEOBAKIG FAGMGGJEEDO)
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
		if (JECALPKCGAH != FAGMGGJEEDO.JECALPKCGAH)
		{
			return false;
		}
		if (ANPJANPAOMJ != FAGMGGJEEDO.ANPJANPAOMJ)
		{
			return false;
		}
		if (OMCGCNPOLFP != FAGMGGJEEDO.OMCGCNPOLFP)
		{
			return false;
		}
		if (IFJJMGMMFPD != FAGMGGJEEDO.IFJJMGMMFPD)
		{
			return false;
		}
		if (JIKJMCJHABG != FAGMGGJEEDO.JIKJMCJHABG)
		{
			return false;
		}
		if (EAHGOMDHCEI != FAGMGGJEEDO.EAHGOMDHCEI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MAJNEOBAKIG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JECALPKCGAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JECALPKCGAH);
		}
		if (ANPJANPAOMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANPJANPAOMJ);
		}
		if (OMCGCNPOLFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMCGCNPOLFP);
		}
		if (IFJJMGMMFPD)
		{
			num += 2;
		}
		if (JIKJMCJHABG)
		{
			num += 2;
		}
		if (EAHGOMDHCEI)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MAJNEOBAKIG Clone()
	{
		return new MAJNEOBAKIG(this);
	}
}
