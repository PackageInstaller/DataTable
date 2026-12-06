using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NPMNHFOAPPF : FNJFJGIKAEC, IMessage<NPMNHFOAPPF>, IMessage, IEquatable<NPMNHFOAPPF>, IDeepCloneable<NPMNHFOAPPF>
{
	private static readonly MessageParser<NPMNHFOAPPF> MMNJJHHIGGP = new MessageParser<NPMNHFOAPPF>(() => new NPMNHFOAPPF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int KLBHHDDOALP = 3;

	private uint FJHMANDKNMG;

	public const int CGDHBOHMGBD = 4;

	private uint EIHNKGDOOMM;

	public const int HODKFCPFCGH = 5;

	private JPKBLHJDOAI MFJFGAIAPOJ;

	public const int MFCNCADBAEI = 6;

	private JPKBLHJDOAI LBLPGKLDHML;

	public const int KMKHPHNMHGN = 7;

	private uint LKBMGEBHEKJ;

	[DebuggerNonUserCode]
	public static MessageParser<NPMNHFOAPPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => VoiceLoveReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OJJBAEICBJF
	{
		get
		{
			return FJHMANDKNMG;
		}
		set
		{
			FJHMANDKNMG = value;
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
	public JPKBLHJDOAI JGKKPFDPMMP
	{
		get
		{
			return MFJFGAIAPOJ;
		}
		set
		{
			MFJFGAIAPOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NMELECGBCJM
	{
		get
		{
			return LBLPGKLDHML;
		}
		set
		{
			LBLPGKLDHML = value;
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

	public uint CFOCGEJILOI => OJJBAEICBJF;

	public uint OGKIHDKIKKP => BPDCCFBLEAK;

	public JPKBLHJDOAI HCOFMKGEPLK => JGKKPFDPMMP;

	public JPKBLHJDOAI OHMPBKJHAEB => NMELECGBCJM;

	public uint FCKECCJMLBP => ILNEHNDLJKC;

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
		if (OJJBAEICBJF != 0)
		{
			num ^= OJJBAEICBJF.GetHashCode();
		}
		if (BPDCCFBLEAK != 0)
		{
			num ^= BPDCCFBLEAK.GetHashCode();
		}
		if (MFJFGAIAPOJ != null)
		{
			num ^= JGKKPFDPMMP.GetHashCode();
		}
		if (LBLPGKLDHML != null)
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
				OJJBAEICBJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BPDCCFBLEAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (MFJFGAIAPOJ == null)
				{
					MFJFGAIAPOJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MFJFGAIAPOJ);
				break;
			case 50u:
				if (LBLPGKLDHML == null)
				{
					LBLPGKLDHML = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBLPGKLDHML);
				break;
			case 56u:
				ILNEHNDLJKC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NPMNHFOAPPF(NPMNHFOAPPF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		FJHMANDKNMG = FAGMGGJEEDO.FJHMANDKNMG;
		EIHNKGDOOMM = FAGMGGJEEDO.EIHNKGDOOMM;
		JGKKPFDPMMP = ((FAGMGGJEEDO.MFJFGAIAPOJ != null) ? FAGMGGJEEDO.JGKKPFDPMMP.Clone() : null);
		NMELECGBCJM = ((FAGMGGJEEDO.LBLPGKLDHML != null) ? FAGMGGJEEDO.NMELECGBCJM.Clone() : null);
		LKBMGEBHEKJ = FAGMGGJEEDO.LKBMGEBHEKJ;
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
		if (OJJBAEICBJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OJJBAEICBJF);
		}
		if (BPDCCFBLEAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BPDCCFBLEAK);
		}
		if (MFJFGAIAPOJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(JGKKPFDPMMP);
		}
		if (LBLPGKLDHML != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NMELECGBCJM);
		}
		if (ILNEHNDLJKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ILNEHNDLJKC);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPMNHFOAPPF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPMNHFOAPPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.OJJBAEICBJF != 0)
		{
			OJJBAEICBJF = FAGMGGJEEDO.OJJBAEICBJF;
		}
		if (FAGMGGJEEDO.BPDCCFBLEAK != 0)
		{
			BPDCCFBLEAK = FAGMGGJEEDO.BPDCCFBLEAK;
		}
		if (FAGMGGJEEDO.MFJFGAIAPOJ != null)
		{
			if (MFJFGAIAPOJ == null)
			{
				MFJFGAIAPOJ = new JPKBLHJDOAI();
			}
			JGKKPFDPMMP.MergeFrom(FAGMGGJEEDO.JGKKPFDPMMP);
		}
		if (FAGMGGJEEDO.LBLPGKLDHML != null)
		{
			if (LBLPGKLDHML == null)
			{
				LBLPGKLDHML = new JPKBLHJDOAI();
			}
			NMELECGBCJM.MergeFrom(FAGMGGJEEDO.NMELECGBCJM);
		}
		if (FAGMGGJEEDO.ILNEHNDLJKC != 0)
		{
			ILNEHNDLJKC = FAGMGGJEEDO.ILNEHNDLJKC;
		}
	}

	[DebuggerNonUserCode]
	public NPMNHFOAPPF()
	{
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
		if (OJJBAEICBJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJJBAEICBJF);
		}
		if (BPDCCFBLEAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPDCCFBLEAK);
		}
		if (MFJFGAIAPOJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JGKKPFDPMMP);
		}
		if (LBLPGKLDHML != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NMELECGBCJM);
		}
		if (ILNEHNDLJKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILNEHNDLJKC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NPMNHFOAPPF Clone()
	{
		return new NPMNHFOAPPF(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(NPMNHFOAPPF FAGMGGJEEDO)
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
		if (OJJBAEICBJF != FAGMGGJEEDO.OJJBAEICBJF)
		{
			return false;
		}
		if (BPDCCFBLEAK != FAGMGGJEEDO.BPDCCFBLEAK)
		{
			return false;
		}
		if (!object.Equals(JGKKPFDPMMP, FAGMGGJEEDO.JGKKPFDPMMP))
		{
			return false;
		}
		if (!object.Equals(NMELECGBCJM, FAGMGGJEEDO.NMELECGBCJM))
		{
			return false;
		}
		if (ILNEHNDLJKC != FAGMGGJEEDO.ILNEHNDLJKC)
		{
			return false;
		}
		return true;
	}
}
