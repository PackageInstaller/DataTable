using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JFKDIEIOCMD : FNJFJGIKAEC, IMessage<JFKDIEIOCMD>, IMessage, IEquatable<JFKDIEIOCMD>, IDeepCloneable<JFKDIEIOCMD>
{
	private static readonly MessageParser<JFKDIEIOCMD> MMNJJHHIGGP = new MessageParser<JFKDIEIOCMD>(() => new JFKDIEIOCMD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OLKBFIGCHCP = 2;

	private JPKBLHJDOAI CCODHGKAEHK;

	public const int JCPFIHABGJF = 3;

	private uint EBCFFIJJPBG;

	[DebuggerNonUserCode]
	public static MessageParser<JFKDIEIOCMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxBossBattleGradeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI DJABACCPEIB
	{
		get
		{
			return CCODHGKAEHK;
		}
		set
		{
			CCODHGKAEHK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LBAHFFPMGPP => DJABACCPEIB;

	public uint PLBJLNMMDCI => FMGBEOFMIDM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFKDIEIOCMD);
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
				if (CCODHGKAEHK == null)
				{
					CCODHGKAEHK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CCODHGKAEHK);
				break;
			case 24u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JFKDIEIOCMD Clone()
	{
		return new JFKDIEIOCMD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JFKDIEIOCMD FAGMGGJEEDO)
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
		if (!object.Equals(DJABACCPEIB, FAGMGGJEEDO.DJABACCPEIB))
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JFKDIEIOCMD(JFKDIEIOCMD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DJABACCPEIB = ((FAGMGGJEEDO.CCODHGKAEHK != null) ? FAGMGGJEEDO.DJABACCPEIB.Clone() : null);
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CCODHGKAEHK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DJABACCPEIB);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CCODHGKAEHK != null)
		{
			num ^= DJABACCPEIB.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CCODHGKAEHK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DJABACCPEIB);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JFKDIEIOCMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CCODHGKAEHK != null)
		{
			if (CCODHGKAEHK == null)
			{
				CCODHGKAEHK = new JPKBLHJDOAI();
			}
			DJABACCPEIB.MergeFrom(FAGMGGJEEDO.DJABACCPEIB);
		}
		if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
		{
			FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
		}
	}

	[DebuggerNonUserCode]
	public JFKDIEIOCMD()
	{
	}
}
