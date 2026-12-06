using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GPAKKFDFFEB : FNJFJGIKAEC, IMessage<GPAKKFDFFEB>, IMessage, IEquatable<GPAKKFDFFEB>, IDeepCloneable<GPAKKFDFFEB>
{
	private static readonly MessageParser<GPAKKFDFFEB> MMNJJHHIGGP = new MessageParser<GPAKKFDFFEB>(() => new GPAKKFDFFEB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HCADNPFCBOA = 2;

	private uint KJHDPMEKIEL;

	public const int LPDMKABEHLJ = 3;

	private uint PPEKMLDDNND;

	public const int LPEDMBDKCLN = 4;

	private string FOMJKANDNLJ = "";

	public const int DOGNGHCJEIM = 5;

	private string JKHGLFBGMDF = "";

	[DebuggerNonUserCode]
	public static MessageParser<GPAKKFDFFEB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MissionAffixReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NHPBMHOLNIJ
	{
		get
		{
			return KJHDPMEKIEL;
		}
		set
		{
			KJHDPMEKIEL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public string AICNFPFBKID
	{
		get
		{
			return FOMJKANDNLJ;
		}
		set
		{
			FOMJKANDNLJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NPPAMLKFKNA
	{
		get
		{
			return JKHGLFBGMDF;
		}
		set
		{
			JKHGLFBGMDF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CJNEODFGAGP => NHPBMHOLNIJ;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public string GGPPDNNGPEK => AICNFPFBKID;

	public string OLNCLMIIDAK => NPPAMLKFKNA;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NHPBMHOLNIJ);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (AICNFPFBKID.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(AICNFPFBKID);
		}
		if (NPPAMLKFKNA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NPPAMLKFKNA);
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
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHPBMHOLNIJ);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (AICNFPFBKID.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AICNFPFBKID);
		}
		if (NPPAMLKFKNA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NPPAMLKFKNA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GPAKKFDFFEB Clone()
	{
		return new GPAKKFDFFEB(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPAKKFDFFEB);
	}

	[DebuggerNonUserCode]
	public GPAKKFDFFEB(GPAKKFDFFEB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		FOMJKANDNLJ = FAGMGGJEEDO.FOMJKANDNLJ;
		JKHGLFBGMDF = FAGMGGJEEDO.JKHGLFBGMDF;
	}

	[DebuggerNonUserCode]
	public bool Equals(GPAKKFDFFEB FAGMGGJEEDO)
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
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (AICNFPFBKID != FAGMGGJEEDO.AICNFPFBKID)
		{
			return false;
		}
		if (NPPAMLKFKNA != FAGMGGJEEDO.NPPAMLKFKNA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GPAKKFDFFEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
			{
				NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.AICNFPFBKID.Length != 0)
			{
				AICNFPFBKID = FAGMGGJEEDO.AICNFPFBKID;
			}
			if (FAGMGGJEEDO.NPPAMLKFKNA.Length != 0)
			{
				NPPAMLKFKNA = FAGMGGJEEDO.NPPAMLKFKNA;
			}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NHPBMHOLNIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				AICNFPFBKID = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				NPPAMLKFKNA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GPAKKFDFFEB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (AICNFPFBKID.Length != 0)
		{
			num ^= AICNFPFBKID.GetHashCode();
		}
		if (NPPAMLKFKNA.Length != 0)
		{
			num ^= NPPAMLKFKNA.GetHashCode();
		}
		return num;
	}
}
