using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EFGPIEMLHEO : FNJFJGIKAEC, IMessage<EFGPIEMLHEO>, IMessage, IEquatable<EFGPIEMLHEO>, IDeepCloneable<EFGPIEMLHEO>
{
	private static readonly MessageParser<EFGPIEMLHEO> MMNJJHHIGGP = new MessageParser<EFGPIEMLHEO>(() => new EFGPIEMLHEO());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int FEILEKIGKLN = 2;

	private uint PDFJHKOHAKI;

	[DebuggerNonUserCode]
	public static MessageParser<EFGPIEMLHEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModExpItemReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LPADNGMJKDN
	{
		get
		{
			return PDFJHKOHAKI;
		}
		set
		{
			PDFJHKOHAKI = value;
		}
	}

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint GJJELKNNANN => LPADNGMJKDN;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EFGPIEMLHEO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (LPADNGMJKDN != 0)
		{
			num ^= LPADNGMJKDN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EFGPIEMLHEO(EFGPIEMLHEO FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		PDFJHKOHAKI = FAGMGGJEEDO.PDFJHKOHAKI;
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LPADNGMJKDN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (LPADNGMJKDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LPADNGMJKDN);
		}
	}

	[DebuggerNonUserCode]
	public EFGPIEMLHEO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (LPADNGMJKDN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPADNGMJKDN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EFGPIEMLHEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.LPADNGMJKDN != 0)
			{
				LPADNGMJKDN = FAGMGGJEEDO.LPADNGMJKDN;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EFGPIEMLHEO Clone()
	{
		return new EFGPIEMLHEO(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EFGPIEMLHEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (LPADNGMJKDN != FAGMGGJEEDO.LPADNGMJKDN)
		{
			return false;
		}
		return true;
	}
}
