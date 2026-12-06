using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGONNANCBFG : FNJFJGIKAEC, IMessage<KGONNANCBFG>, IMessage, IEquatable<KGONNANCBFG>, IDeepCloneable<KGONNANCBFG>
{
	private static readonly MessageParser<KGONNANCBFG> MMNJJHHIGGP = new MessageParser<KGONNANCBFG>(() => new KGONNANCBFG());

	public const int BEBFENMNEHO = 1;

	private uint OPHOAJPIMID;

	public const int KONLBBJILLL = 2;

	private static readonly FieldCodec<uint> CFGKBOACDND = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NOFGHPGMGED = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KGONNANCBFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2AvatarGroupTypeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NMNNDHHFFIC
	{
		get
		{
			return OPHOAJPIMID;
		}
		set
		{
			OPHOAJPIMID = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMAPAFHFMIK => NOFGHPGMGED;

	[DebuggerNonUserCode]
	public KGONNANCBFG Clone()
	{
		return new KGONNANCBFG(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NMNNDHHFFIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNNDHHFFIC);
		}
		return num + NOFGHPGMGED.CalculateSize(CFGKBOACDND);
	}

	public override long GetID()
	{
		return NMNNDHHFFIC;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NMNNDHHFFIC != 0)
		{
			num ^= NMNNDHHFFIC.GetHashCode();
		}
		return num ^ NOFGHPGMGED.GetHashCode();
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
				NMNNDHHFFIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NOFGHPGMGED.AddEntriesFrom(NJLELAOLJLP, CFGKBOACDND);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KGONNANCBFG(KGONNANCBFG FAGMGGJEEDO)
		: this()
	{
		OPHOAJPIMID = FAGMGGJEEDO.OPHOAJPIMID;
		NOFGHPGMGED = FAGMGGJEEDO.NOFGHPGMGED.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NMNNDHHFFIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NMNNDHHFFIC);
		}
		NOFGHPGMGED.WriteTo(PIDKCNDGKEF, CFGKBOACDND);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGONNANCBFG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KGONNANCBFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NMNNDHHFFIC != 0)
			{
				NMNNDHHFFIC = FAGMGGJEEDO.NMNNDHHFFIC;
			}
			NOFGHPGMGED.Add(FAGMGGJEEDO.NOFGHPGMGED);
		}
	}

	[DebuggerNonUserCode]
	public KGONNANCBFG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KGONNANCBFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NMNNDHHFFIC != FAGMGGJEEDO.NMNNDHHFFIC)
		{
			return false;
		}
		if (!NOFGHPGMGED.Equals(FAGMGGJEEDO.NOFGHPGMGED))
		{
			return false;
		}
		return true;
	}
}
