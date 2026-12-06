using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PAJACDPGGCJ : FNJFJGIKAEC, IMessage<PAJACDPGGCJ>, IMessage, IEquatable<PAJACDPGGCJ>, IDeepCloneable<PAJACDPGGCJ>
{
	private static readonly MessageParser<PAJACDPGGCJ> MMNJJHHIGGP = new MessageParser<PAJACDPGGCJ>(() => new PAJACDPGGCJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PHNCBOKILEF = 2;

	private string ICEJGMCDNAD = "";

	public const int ONCPAOBPKJH = 3;

	private uint CLGKJLLMCLA;

	public const int ICNENPJBHCJ = 4;

	private uint EGDAKBGHGAI;

	[DebuggerNonUserCode]
	public static MessageParser<PAJACDPGGCJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SoundTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string AEMIODFJKKJ
	{
		get
		{
			return ICEJGMCDNAD;
		}
		set
		{
			ICEJGMCDNAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IDKKJOCHDLI
	{
		get
		{
			return CLGKJLLMCLA;
		}
		set
		{
			CLGKJLLMCLA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MJOPFJMFDLL
	{
		get
		{
			return EGDAKBGHGAI;
		}
		set
		{
			EGDAKBGHGAI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public uint FBGJOMHKDEP => IDKKJOCHDLI;

	public uint AOECDNMGOLO => MJOPFJMFDLL;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (IDKKJOCHDLI != 0)
		{
			num ^= IDKKJOCHDLI.GetHashCode();
		}
		if (MJOPFJMFDLL != 0)
		{
			num ^= MJOPFJMFDLL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PAJACDPGGCJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PAJACDPGGCJ FAGMGGJEEDO)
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
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (IDKKJOCHDLI != FAGMGGJEEDO.IDKKJOCHDLI)
		{
			return false;
		}
		if (MJOPFJMFDLL != FAGMGGJEEDO.MJOPFJMFDLL)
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
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (IDKKJOCHDLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDKKJOCHDLI);
		}
		if (MJOPFJMFDLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJOPFJMFDLL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 18u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				IDKKJOCHDLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MJOPFJMFDLL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (IDKKJOCHDLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IDKKJOCHDLI);
		}
		if (MJOPFJMFDLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MJOPFJMFDLL);
		}
	}

	[DebuggerNonUserCode]
	public PAJACDPGGCJ Clone()
	{
		return new PAJACDPGGCJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PAJACDPGGCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
			if (FAGMGGJEEDO.IDKKJOCHDLI != 0)
			{
				IDKKJOCHDLI = FAGMGGJEEDO.IDKKJOCHDLI;
			}
			if (FAGMGGJEEDO.MJOPFJMFDLL != 0)
			{
				MJOPFJMFDLL = FAGMGGJEEDO.MJOPFJMFDLL;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PAJACDPGGCJ);
	}

	[DebuggerNonUserCode]
	public PAJACDPGGCJ(PAJACDPGGCJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		CLGKJLLMCLA = FAGMGGJEEDO.CLGKJLLMCLA;
		EGDAKBGHGAI = FAGMGGJEEDO.EGDAKBGHGAI;
	}
}
