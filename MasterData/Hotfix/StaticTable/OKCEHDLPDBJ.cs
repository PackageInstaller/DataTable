using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OKCEHDLPDBJ : FNJFJGIKAEC, IMessage<OKCEHDLPDBJ>, IMessage, IEquatable<OKCEHDLPDBJ>, IDeepCloneable<OKCEHDLPDBJ>
{
	private static readonly MessageParser<OKCEHDLPDBJ> MMNJJHHIGGP = new MessageParser<OKCEHDLPDBJ>(() => new OKCEHDLPDBJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NMEJHFOEFIG = 2;

	private uint PHHKBLAPOLN;

	[DebuggerNonUserCode]
	public static MessageParser<OKCEHDLPDBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponStarRecoverReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PCHJHNEAPGG
	{
		get
		{
			return PHHKBLAPOLN;
		}
		set
		{
			PHHKBLAPOLN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LGBKMADJNPD => PCHJHNEAPGG;

	[DebuggerNonUserCode]
	public OKCEHDLPDBJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OKCEHDLPDBJ FAGMGGJEEDO)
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
		if (PCHJHNEAPGG != FAGMGGJEEDO.PCHJHNEAPGG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OKCEHDLPDBJ(OKCEHDLPDBJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PHHKBLAPOLN = FAGMGGJEEDO.PHHKBLAPOLN;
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
	public OKCEHDLPDBJ Clone()
	{
		return new OKCEHDLPDBJ(this);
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
				PCHJHNEAPGG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKCEHDLPDBJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PCHJHNEAPGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCHJHNEAPGG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PCHJHNEAPGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PCHJHNEAPGG);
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
		if (PCHJHNEAPGG != 0)
		{
			num ^= PCHJHNEAPGG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKCEHDLPDBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PCHJHNEAPGG != 0)
			{
				PCHJHNEAPGG = FAGMGGJEEDO.PCHJHNEAPGG;
			}
		}
	}
}
