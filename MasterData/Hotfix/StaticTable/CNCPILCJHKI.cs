using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CNCPILCJHKI : FNJFJGIKAEC, IMessage<CNCPILCJHKI>, IMessage, IEquatable<CNCPILCJHKI>, IDeepCloneable<CNCPILCJHKI>
{
	private static readonly MessageParser<CNCPILCJHKI> MMNJJHHIGGP = new MessageParser<CNCPILCJHKI>(() => new CNCPILCJHKI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int CGDHBOHMGBD = 3;

	private uint EIHNKGDOOMM;

	public const int HODKFCPFCGH = 4;

	private string MFJFGAIAPOJ = "";

	public const int MFCNCADBAEI = 5;

	private string LBLPGKLDHML = "";

	public const int KMKHPHNMHGN = 6;

	private uint LKBMGEBHEKJ;

	[DebuggerNonUserCode]
	public static MessageParser<CNCPILCJHKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => VoiceOthersReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BPDCCFBLEAK
	{
		get
		{
			return EIHNKGDOOMM;
		}
		set
		{
			EIHNKGDOOMM = value;
		}
	}

	[DebuggerNonUserCode]
	public string JGKKPFDPMMP
	{
		get
		{
			return MFJFGAIAPOJ;
		}
		set
		{
			MFJFGAIAPOJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NMELECGBCJM
	{
		get
		{
			return LBLPGKLDHML;
		}
		set
		{
			LBLPGKLDHML = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ILNEHNDLJKC
	{
		get
		{
			return LKBMGEBHEKJ;
		}
		set
		{
			LKBMGEBHEKJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint OGKIHDKIKKP => BPDCCFBLEAK;

	public string HCOFMKGEPLK => JGKKPFDPMMP;

	public string OHMPBKJHAEB => NMELECGBCJM;

	public uint FCKECCJMLBP => ILNEHNDLJKC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNCPILCJHKI);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BPDCCFBLEAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				JGKKPFDPMMP = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				NMELECGBCJM = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				ILNEHNDLJKC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CNCPILCJHKI()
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
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (BPDCCFBLEAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BPDCCFBLEAK);
		}
		if (JGKKPFDPMMP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JGKKPFDPMMP);
		}
		if (NMELECGBCJM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NMELECGBCJM);
		}
		if (ILNEHNDLJKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ILNEHNDLJKC);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNCPILCJHKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.BPDCCFBLEAK != 0)
			{
				BPDCCFBLEAK = FAGMGGJEEDO.BPDCCFBLEAK;
			}
			if (FAGMGGJEEDO.JGKKPFDPMMP.Length != 0)
			{
				JGKKPFDPMMP = FAGMGGJEEDO.JGKKPFDPMMP;
			}
			if (FAGMGGJEEDO.NMELECGBCJM.Length != 0)
			{
				NMELECGBCJM = FAGMGGJEEDO.NMELECGBCJM;
			}
			if (FAGMGGJEEDO.ILNEHNDLJKC != 0)
			{
				ILNEHNDLJKC = FAGMGGJEEDO.ILNEHNDLJKC;
			}
		}
	}

	[DebuggerNonUserCode]
	public CNCPILCJHKI Clone()
	{
		return new CNCPILCJHKI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CNCPILCJHKI FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (BPDCCFBLEAK != FAGMGGJEEDO.BPDCCFBLEAK)
		{
			return false;
		}
		if (JGKKPFDPMMP != FAGMGGJEEDO.JGKKPFDPMMP)
		{
			return false;
		}
		if (NMELECGBCJM != FAGMGGJEEDO.NMELECGBCJM)
		{
			return false;
		}
		if (ILNEHNDLJKC != FAGMGGJEEDO.ILNEHNDLJKC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (BPDCCFBLEAK != 0)
		{
			num ^= BPDCCFBLEAK.GetHashCode();
		}
		if (JGKKPFDPMMP.Length != 0)
		{
			num ^= JGKKPFDPMMP.GetHashCode();
		}
		if (NMELECGBCJM.Length != 0)
		{
			num ^= NMELECGBCJM.GetHashCode();
		}
		if (ILNEHNDLJKC != 0)
		{
			num ^= ILNEHNDLJKC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CNCPILCJHKI(CNCPILCJHKI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		EIHNKGDOOMM = FAGMGGJEEDO.EIHNKGDOOMM;
		MFJFGAIAPOJ = FAGMGGJEEDO.MFJFGAIAPOJ;
		LBLPGKLDHML = FAGMGGJEEDO.LBLPGKLDHML;
		LKBMGEBHEKJ = FAGMGGJEEDO.LKBMGEBHEKJ;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (BPDCCFBLEAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPDCCFBLEAK);
		}
		if (JGKKPFDPMMP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JGKKPFDPMMP);
		}
		if (NMELECGBCJM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NMELECGBCJM);
		}
		if (ILNEHNDLJKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILNEHNDLJKC);
		}
		return num;
	}
}
