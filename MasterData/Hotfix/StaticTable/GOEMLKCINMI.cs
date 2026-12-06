using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GOEMLKCINMI : FNJFJGIKAEC, IMessage<GOEMLKCINMI>, IMessage, IEquatable<GOEMLKCINMI>, IDeepCloneable<GOEMLKCINMI>
{
	private static readonly MessageParser<GOEMLKCINMI> MMNJJHHIGGP = new MessageParser<GOEMLKCINMI>(() => new GOEMLKCINMI());

	public const int ODJAHPPJDMG = 1;

	private uint CLONAIDKBKF;

	public const int KLMPKLJIMDC = 2;

	private uint CEIGAEIGLJM;

	public const int OOHGOEFDICM = 3;

	private uint DMALPODJMAK;

	public const int MAKGMABILDN = 4;

	private uint JBDEOECBCJP;

	public const int ABGAEEMNGEC = 5;

	private uint OIHKBEDBANM;

	[DebuggerNonUserCode]
	public static MessageParser<GOEMLKCINMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemVersionOpenReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EPNBCNNBCHI
	{
		get
		{
			return CLONAIDKBKF;
		}
		set
		{
			CLONAIDKBKF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EEEFMEBCLKN
	{
		get
		{
			return CEIGAEIGLJM;
		}
		set
		{
			CEIGAEIGLJM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AIKNNEHDGEG
	{
		get
		{
			return DMALPODJMAK;
		}
		set
		{
			DMALPODJMAK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BKJFPNENMHM
	{
		get
		{
			return JBDEOECBCJP;
		}
		set
		{
			JBDEOECBCJP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KAHMOJOCOBO
	{
		get
		{
			return OIHKBEDBANM;
		}
		set
		{
			OIHKBEDBANM = value;
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GOEMLKCINMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EPNBCNNBCHI != 0)
			{
				EPNBCNNBCHI = FAGMGGJEEDO.EPNBCNNBCHI;
			}
			if (FAGMGGJEEDO.EEEFMEBCLKN != 0)
			{
				EEEFMEBCLKN = FAGMGGJEEDO.EEEFMEBCLKN;
			}
			if (FAGMGGJEEDO.AIKNNEHDGEG != 0)
			{
				AIKNNEHDGEG = FAGMGGJEEDO.AIKNNEHDGEG;
			}
			if (FAGMGGJEEDO.BKJFPNENMHM != 0)
			{
				BKJFPNENMHM = FAGMGGJEEDO.BKJFPNENMHM;
			}
			if (FAGMGGJEEDO.KAHMOJOCOBO != 0)
			{
				KAHMOJOCOBO = FAGMGGJEEDO.KAHMOJOCOBO;
			}
		}
	}

	[DebuggerNonUserCode]
	public GOEMLKCINMI()
	{
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GOEMLKCINMI);
	}

	[DebuggerNonUserCode]
	public bool Equals(GOEMLKCINMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EPNBCNNBCHI != FAGMGGJEEDO.EPNBCNNBCHI)
		{
			return false;
		}
		if (EEEFMEBCLKN != FAGMGGJEEDO.EEEFMEBCLKN)
		{
			return false;
		}
		if (AIKNNEHDGEG != FAGMGGJEEDO.AIKNNEHDGEG)
		{
			return false;
		}
		if (BKJFPNENMHM != FAGMGGJEEDO.BKJFPNENMHM)
		{
			return false;
		}
		if (KAHMOJOCOBO != FAGMGGJEEDO.KAHMOJOCOBO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EPNBCNNBCHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EPNBCNNBCHI);
		}
		if (EEEFMEBCLKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EEEFMEBCLKN);
		}
		if (AIKNNEHDGEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AIKNNEHDGEG);
		}
		if (BKJFPNENMHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BKJFPNENMHM);
		}
		if (KAHMOJOCOBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KAHMOJOCOBO);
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
				EPNBCNNBCHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EEEFMEBCLKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AIKNNEHDGEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BKJFPNENMHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KAHMOJOCOBO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EPNBCNNBCHI != 0)
		{
			num ^= EPNBCNNBCHI.GetHashCode();
		}
		if (EEEFMEBCLKN != 0)
		{
			num ^= EEEFMEBCLKN.GetHashCode();
		}
		if (AIKNNEHDGEG != 0)
		{
			num ^= AIKNNEHDGEG.GetHashCode();
		}
		if (BKJFPNENMHM != 0)
		{
			num ^= BKJFPNENMHM.GetHashCode();
		}
		if (KAHMOJOCOBO != 0)
		{
			num ^= KAHMOJOCOBO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GOEMLKCINMI(GOEMLKCINMI FAGMGGJEEDO)
		: this()
	{
		CLONAIDKBKF = FAGMGGJEEDO.CLONAIDKBKF;
		CEIGAEIGLJM = FAGMGGJEEDO.CEIGAEIGLJM;
		DMALPODJMAK = FAGMGGJEEDO.DMALPODJMAK;
		JBDEOECBCJP = FAGMGGJEEDO.JBDEOECBCJP;
		OIHKBEDBANM = FAGMGGJEEDO.OIHKBEDBANM;
	}

	[DebuggerNonUserCode]
	public GOEMLKCINMI Clone()
	{
		return new GOEMLKCINMI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EPNBCNNBCHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPNBCNNBCHI);
		}
		if (EEEFMEBCLKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEEFMEBCLKN);
		}
		if (AIKNNEHDGEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AIKNNEHDGEG);
		}
		if (BKJFPNENMHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKJFPNENMHM);
		}
		if (KAHMOJOCOBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAHMOJOCOBO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
