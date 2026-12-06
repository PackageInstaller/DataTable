using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EGADGHKJCIC : FNJFJGIKAEC, IMessage<EGADGHKJCIC>, IMessage, IEquatable<EGADGHKJCIC>, IDeepCloneable<EGADGHKJCIC>
{
	private static readonly MessageParser<EGADGHKJCIC> MMNJJHHIGGP = new MessageParser<EGADGHKJCIC>(() => new EGADGHKJCIC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LLHCLDPMIDD = 2;

	private string PGCGBLGDMJI = "";

	public const int OMGIHBDPKLA = 3;

	private string HNJNDOOFJEO = "";

	[DebuggerNonUserCode]
	public static MessageParser<EGADGHKJCIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MnShootMonsterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string KEJMKOHBONK
	{
		get
		{
			return PGCGBLGDMJI;
		}
		set
		{
			PGCGBLGDMJI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PEJHJCMIFHL
	{
		get
		{
			return HNJNDOOFJEO;
		}
		set
		{
			HNJNDOOFJEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string NEKLFMKNHNC => KEJMKOHBONK;

	public string ENLMGGLOEFO => PEJHJCMIFHL;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EGADGHKJCIC Clone()
	{
		return new EGADGHKJCIC(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KEJMKOHBONK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KEJMKOHBONK);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PEJHJCMIFHL);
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
		if (KEJMKOHBONK.Length != 0)
		{
			num ^= KEJMKOHBONK.GetHashCode();
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num ^= PEJHJCMIFHL.GetHashCode();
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
			case 18u:
				KEJMKOHBONK = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				PEJHJCMIFHL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EGADGHKJCIC()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EGADGHKJCIC(EGADGHKJCIC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PGCGBLGDMJI = FAGMGGJEEDO.PGCGBLGDMJI;
		HNJNDOOFJEO = FAGMGGJEEDO.HNJNDOOFJEO;
	}

	[DebuggerNonUserCode]
	public bool Equals(EGADGHKJCIC FAGMGGJEEDO)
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
		if (KEJMKOHBONK != FAGMGGJEEDO.KEJMKOHBONK)
		{
			return false;
		}
		if (PEJHJCMIFHL != FAGMGGJEEDO.PEJHJCMIFHL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EGADGHKJCIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KEJMKOHBONK.Length != 0)
			{
				KEJMKOHBONK = FAGMGGJEEDO.KEJMKOHBONK;
			}
			if (FAGMGGJEEDO.PEJHJCMIFHL.Length != 0)
			{
				PEJHJCMIFHL = FAGMGGJEEDO.PEJHJCMIFHL;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGADGHKJCIC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KEJMKOHBONK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(KEJMKOHBONK);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PEJHJCMIFHL);
		}
	}
}
