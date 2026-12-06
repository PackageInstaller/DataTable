using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DCLPNALGFKG : FNJFJGIKAEC, IMessage<DCLPNALGFKG>, IMessage, IEquatable<DCLPNALGFKG>, IDeepCloneable<DCLPNALGFKG>
{
	private static readonly MessageParser<DCLPNALGFKG> MMNJJHHIGGP = new MessageParser<DCLPNALGFKG>(() => new DCLPNALGFKG());

	public const int KONLBBJILLL = 1;

	private uint NOFGHPGMGED;

	public const int BBICGJAEEOJ = 2;

	private uint OOPCICFBGLO;

	public const int BHMHMCDEFFE = 3;

	private string FIMDHNPBIBK = "";

	public const int BEBFENMNEHO = 4;

	private uint OPHOAJPIMID;

	[DebuggerNonUserCode]
	public static MessageParser<DCLPNALGFKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeAvatarReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OCJHLDHJBDC
	{
		get
		{
			return OOPCICFBGLO;
		}
		set
		{
			OOPCICFBGLO = value;
		}
	}

	[DebuggerNonUserCode]
	public string MFEKAPNJEPA
	{
		get
		{
			return FIMDHNPBIBK;
		}
		set
		{
			FIMDHNPBIBK = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint OLLHGAKAMBF => OCJHLDHJBDC;

	public string BAIDFAAKMIN => MFEKAPNJEPA;

	public uint GNIDCNLIIBE => NMNNDHHFFIC;

	[DebuggerNonUserCode]
	public DCLPNALGFKG Clone()
	{
		return new DCLPNALGFKG(this);
	}

	[DebuggerNonUserCode]
	public DCLPNALGFKG(DCLPNALGFKG FAGMGGJEEDO)
		: this()
	{
		NOFGHPGMGED = FAGMGGJEEDO.NOFGHPGMGED;
		OOPCICFBGLO = FAGMGGJEEDO.OOPCICFBGLO;
		FIMDHNPBIBK = FAGMGGJEEDO.FIMDHNPBIBK;
		OPHOAJPIMID = FAGMGGJEEDO.OPHOAJPIMID;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMAPAFHFMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMAPAFHFMIK);
		}
		if (OCJHLDHJBDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OCJHLDHJBDC);
		}
		if (MFEKAPNJEPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MFEKAPNJEPA);
		}
		if (NMNNDHHFFIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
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
				OCJHLDHJBDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MFEKAPNJEPA = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				NMNNDHHFFIC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DCLPNALGFKG FAGMGGJEEDO)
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
		if (OCJHLDHJBDC != FAGMGGJEEDO.OCJHLDHJBDC)
		{
			return false;
		}
		if (MFEKAPNJEPA != FAGMGGJEEDO.MFEKAPNJEPA)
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
	public int CalculateSize()
	{
		int num = 0;
		if (OMAPAFHFMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMAPAFHFMIK);
		}
		if (OCJHLDHJBDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCJHLDHJBDC);
		}
		if (MFEKAPNJEPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MFEKAPNJEPA);
		}
		if (NMNNDHHFFIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNNDHHFFIC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DCLPNALGFKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMAPAFHFMIK != 0)
			{
				OMAPAFHFMIK = FAGMGGJEEDO.OMAPAFHFMIK;
			}
			if (FAGMGGJEEDO.OCJHLDHJBDC != 0)
			{
				OCJHLDHJBDC = FAGMGGJEEDO.OCJHLDHJBDC;
			}
			if (FAGMGGJEEDO.MFEKAPNJEPA.Length != 0)
			{
				MFEKAPNJEPA = FAGMGGJEEDO.MFEKAPNJEPA;
			}
			if (FAGMGGJEEDO.NMNNDHHFFIC != 0)
			{
				NMNNDHHFFIC = FAGMGGJEEDO.NMNNDHHFFIC;
			}
		}
	}

	[DebuggerNonUserCode]
	public DCLPNALGFKG()
	{
	}

	public override long GetID()
	{
		return OMAPAFHFMIK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCLPNALGFKG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMAPAFHFMIK != 0)
		{
			num ^= OMAPAFHFMIK.GetHashCode();
		}
		if (OCJHLDHJBDC != 0)
		{
			num ^= OCJHLDHJBDC.GetHashCode();
		}
		if (MFEKAPNJEPA.Length != 0)
		{
			num ^= MFEKAPNJEPA.GetHashCode();
		}
		if (NMNNDHHFFIC != 0)
		{
			num ^= NMNNDHHFFIC.GetHashCode();
		}
		return num;
	}
}
