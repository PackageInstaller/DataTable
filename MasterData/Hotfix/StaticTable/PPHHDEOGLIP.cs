using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PPHHDEOGLIP : FNJFJGIKAEC, IMessage<PPHHDEOGLIP>, IMessage, IEquatable<PPHHDEOGLIP>, IDeepCloneable<PPHHDEOGLIP>
{
	private static readonly MessageParser<PPHHDEOGLIP> MMNJJHHIGGP = new MessageParser<PPHHDEOGLIP>(() => new PPHHDEOGLIP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EOLKAOLJDHC = 2;

	private uint PFMBMCOEAJH;

	[DebuggerNonUserCode]
	public static MessageParser<PPHHDEOGLIP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SettingSetIdGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FNOENKPNKHI
	{
		get
		{
			return PFMBMCOEAJH;
		}
		set
		{
			PFMBMCOEAJH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PEPBEAFNFPJ => FNOENKPNKHI;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FNOENKPNKHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FNOENKPNKHI);
		}
	}

	[DebuggerNonUserCode]
	public PPHHDEOGLIP(PPHHDEOGLIP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PFMBMCOEAJH = FAGMGGJEEDO.PFMBMCOEAJH;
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
				FNOENKPNKHI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PPHHDEOGLIP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPHHDEOGLIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FNOENKPNKHI != 0)
			{
				FNOENKPNKHI = FAGMGGJEEDO.FNOENKPNKHI;
			}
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
		if (FNOENKPNKHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNOENKPNKHI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPHHDEOGLIP);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FNOENKPNKHI != 0)
		{
			num ^= FNOENKPNKHI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PPHHDEOGLIP Clone()
	{
		return new PPHHDEOGLIP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PPHHDEOGLIP FAGMGGJEEDO)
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
		if (FNOENKPNKHI != FAGMGGJEEDO.FNOENKPNKHI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
