using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PLOLCCNKMFF : FNJFJGIKAEC, IMessage<PLOLCCNKMFF>, IMessage, IEquatable<PLOLCCNKMFF>, IDeepCloneable<PLOLCCNKMFF>
{
	private static readonly MessageParser<PLOLCCNKMFF> MMNJJHHIGGP = new MessageParser<PLOLCCNKMFF>(() => new PLOLCCNKMFF());

	public const int LCCPONNLFDL = 1;

	private uint GGFGHKEDIDM;

	public const int MDMOLDFFMIJ = 2;

	private uint MIKPNECJENM;

	[DebuggerNonUserCode]
	public static MessageParser<PLOLCCNKMFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimRecipeMaterialReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PJANDAKLMFD
	{
		get
		{
			return GGFGHKEDIDM;
		}
		set
		{
			GGFGHKEDIDM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IAJNLAOGADE
	{
		get
		{
			return MIKPNECJENM;
		}
		set
		{
			MIKPNECJENM = value;
		}
	}

	public uint LNDDNIDDPND => PJANDAKLMFD;

	public uint HMLBFOGPODI => IAJNLAOGADE;

	public override long GetID()
	{
		return PJANDAKLMFD;
	}

	[DebuggerNonUserCode]
	public PLOLCCNKMFF()
	{
	}

	[DebuggerNonUserCode]
	public PLOLCCNKMFF(PLOLCCNKMFF FAGMGGJEEDO)
		: this()
	{
		GGFGHKEDIDM = FAGMGGJEEDO.GGFGHKEDIDM;
		MIKPNECJENM = FAGMGGJEEDO.MIKPNECJENM;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLOLCCNKMFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PJANDAKLMFD != 0)
			{
				PJANDAKLMFD = FAGMGGJEEDO.PJANDAKLMFD;
			}
			if (FAGMGGJEEDO.IAJNLAOGADE != 0)
			{
				IAJNLAOGADE = FAGMGGJEEDO.IAJNLAOGADE;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PLOLCCNKMFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PJANDAKLMFD != FAGMGGJEEDO.PJANDAKLMFD)
		{
			return false;
		}
		if (IAJNLAOGADE != FAGMGGJEEDO.IAJNLAOGADE)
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

	[DebuggerNonUserCode]
	public PLOLCCNKMFF Clone()
	{
		return new PLOLCCNKMFF(this);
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
				PJANDAKLMFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IAJNLAOGADE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PJANDAKLMFD != 0)
		{
			num ^= PJANDAKLMFD.GetHashCode();
		}
		if (IAJNLAOGADE != 0)
		{
			num ^= IAJNLAOGADE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PJANDAKLMFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJANDAKLMFD);
		}
		if (IAJNLAOGADE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAJNLAOGADE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLOLCCNKMFF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PJANDAKLMFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PJANDAKLMFD);
		}
		if (IAJNLAOGADE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IAJNLAOGADE);
		}
	}
}
