using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BDCFPKIHEMP : FNJFJGIKAEC, IMessage<BDCFPKIHEMP>, IMessage, IEquatable<BDCFPKIHEMP>, IDeepCloneable<BDCFPKIHEMP>
{
	private static readonly MessageParser<BDCFPKIHEMP> MMNJJHHIGGP = new MessageParser<BDCFPKIHEMP>(() => new BDCFPKIHEMP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGFLONMNMFC = 2;

	private uint CKODECENGKI;

	public const int DOBONPOHPKE = 3;

	private uint OLGEKMIJDJJ;

	public const int JHNFLJGMLJN = 4;

	private uint OCCELBOOKHD;

	public const int ABBOPANDNGF = 5;

	private uint ADMMJIAAKMO;

	public const int JGBAAJDJIOI = 6;

	private string HEBEBFMDEHO = "";

	[DebuggerNonUserCode]
	public static MessageParser<BDCFPKIHEMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovSkillTimelineClipReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ILHJJCKDBCP
	{
		get
		{
			return CKODECENGKI;
		}
		set
		{
			CKODECENGKI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PPOFNKALPOG
	{
		get
		{
			return ADMMJIAAKMO;
		}
		set
		{
			ADMMJIAAKMO = value;
		}
	}

	[DebuggerNonUserCode]
	public string OKGDADKEBFL
	{
		get
		{
			return HEBEBFMDEHO;
		}
		set
		{
			HEBEBFMDEHO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JDCHODILKEM => ILHJJCKDBCP;

	public uint ACFFDNHHDGH => OLFFCCHBKAN;

	public uint MKLGCENPBKL => FHGFCABIMMN;

	public uint DDPBBHHJOAN => PPOFNKALPOG;

	public string OHONBAIHFMB => OKGDADKEBFL;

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
				ILHJJCKDBCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PPOFNKALPOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				OKGDADKEBFL = NJLELAOLJLP.ReadString();
				break;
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
		if (ILHJJCKDBCP != 0)
		{
			num ^= ILHJJCKDBCP.GetHashCode();
		}
		if (OLFFCCHBKAN != 0)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (PPOFNKALPOG != 0)
		{
			num ^= PPOFNKALPOG.GetHashCode();
		}
		if (OKGDADKEBFL.Length != 0)
		{
			num ^= OKGDADKEBFL.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDCFPKIHEMP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BDCFPKIHEMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ILHJJCKDBCP != 0)
			{
				ILHJJCKDBCP = FAGMGGJEEDO.ILHJJCKDBCP;
			}
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.PPOFNKALPOG != 0)
			{
				PPOFNKALPOG = FAGMGGJEEDO.PPOFNKALPOG;
			}
			if (FAGMGGJEEDO.OKGDADKEBFL.Length != 0)
			{
				OKGDADKEBFL = FAGMGGJEEDO.OKGDADKEBFL;
			}
		}
	}

	[DebuggerNonUserCode]
	public BDCFPKIHEMP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BDCFPKIHEMP FAGMGGJEEDO)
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
		if (ILHJJCKDBCP != FAGMGGJEEDO.ILHJJCKDBCP)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (PPOFNKALPOG != FAGMGGJEEDO.PPOFNKALPOG)
		{
			return false;
		}
		if (OKGDADKEBFL != FAGMGGJEEDO.OKGDADKEBFL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ILHJJCKDBCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILHJJCKDBCP);
		}
		if (OLFFCCHBKAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLFFCCHBKAN);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (PPOFNKALPOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPOFNKALPOG);
		}
		if (OKGDADKEBFL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKGDADKEBFL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BDCFPKIHEMP(BDCFPKIHEMP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CKODECENGKI = FAGMGGJEEDO.CKODECENGKI;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		ADMMJIAAKMO = FAGMGGJEEDO.ADMMJIAAKMO;
		HEBEBFMDEHO = FAGMGGJEEDO.HEBEBFMDEHO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ILHJJCKDBCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ILHJJCKDBCP);
		}
		if (OLFFCCHBKAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OLFFCCHBKAN);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (PPOFNKALPOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PPOFNKALPOG);
		}
		if (OKGDADKEBFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OKGDADKEBFL);
		}
	}

	[DebuggerNonUserCode]
	public BDCFPKIHEMP Clone()
	{
		return new BDCFPKIHEMP(this);
	}
}
