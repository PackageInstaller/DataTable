using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BLCOELMJEDE : FNJFJGIKAEC, IMessage<BLCOELMJEDE>, IMessage, IEquatable<BLCOELMJEDE>, IDeepCloneable<BLCOELMJEDE>
{
	private static readonly MessageParser<BLCOELMJEDE> MMNJJHHIGGP = new MessageParser<BLCOELMJEDE>(() => new BLCOELMJEDE());

	public const int KONLBBJILLL = 1;

	private uint NOFGHPGMGED;

	public const int BEBFENMNEHO = 2;

	private uint OPHOAJPIMID;

	[DebuggerNonUserCode]
	public static MessageParser<BLCOELMJEDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2AvatarGroupTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMAPAFHFMIK
	{
		get
		{
			return NOFGHPGMGED;
		}
		set
		{
			NOFGHPGMGED = value;
		}
	}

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

	public uint OBLCBPDOBOI => OMAPAFHFMIK;

	public uint GNIDCNLIIBE => NMNNDHHFFIC;

	[DebuggerNonUserCode]
	public BLCOELMJEDE(BLCOELMJEDE FAGMGGJEEDO)
		: this()
	{
		NOFGHPGMGED = FAGMGGJEEDO.NOFGHPGMGED;
		OPHOAJPIMID = FAGMGGJEEDO.OPHOAJPIMID;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(BLCOELMJEDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMAPAFHFMIK != FAGMGGJEEDO.OMAPAFHFMIK)
		{
			return false;
		}
		if (NMNNDHHFFIC != FAGMGGJEEDO.NMNNDHHFFIC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLCOELMJEDE);
	}

	[DebuggerNonUserCode]
	public BLCOELMJEDE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLCOELMJEDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMAPAFHFMIK != 0)
			{
				OMAPAFHFMIK = FAGMGGJEEDO.OMAPAFHFMIK;
			}
			if (FAGMGGJEEDO.NMNNDHHFFIC != 0)
			{
				NMNNDHHFFIC = FAGMGGJEEDO.NMNNDHHFFIC;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMAPAFHFMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMAPAFHFMIK);
		}
		if (NMNNDHHFFIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NMNNDHHFFIC);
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
				OMAPAFHFMIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NMNNDHHFFIC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return OMAPAFHFMIK;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMAPAFHFMIK != 0)
		{
			num ^= OMAPAFHFMIK.GetHashCode();
		}
		if (NMNNDHHFFIC != 0)
		{
			num ^= NMNNDHHFFIC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMAPAFHFMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMAPAFHFMIK);
		}
		if (NMNNDHHFFIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNNDHHFFIC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BLCOELMJEDE Clone()
	{
		return new BLCOELMJEDE(this);
	}
}
