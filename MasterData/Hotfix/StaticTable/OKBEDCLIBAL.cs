using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OKBEDCLIBAL : FNJFJGIKAEC, IMessage<OKBEDCLIBAL>, IMessage, IEquatable<OKBEDCLIBAL>, IDeepCloneable<OKBEDCLIBAL>
{
	private static readonly MessageParser<OKBEDCLIBAL> MMNJJHHIGGP = new MessageParser<OKBEDCLIBAL>(() => new OKBEDCLIBAL());

	public const int PFEOLANIEIO = 1;

	private uint OLIPKAMPHLN;

	public const int KHHLMMEKGMD = 2;

	private uint OCGGDPOMALA;

	[DebuggerNonUserCode]
	public static MessageParser<OKBEDCLIBAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2DialogueTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ACKKEJFBADC
	{
		get
		{
			return OLIPKAMPHLN;
		}
		set
		{
			OLIPKAMPHLN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EMKCLGHMPGB
	{
		get
		{
			return OCGGDPOMALA;
		}
		set
		{
			OCGGDPOMALA = value;
		}
	}

	public uint JFNDJMMLDHM => ACKKEJFBADC;

	public uint IHNJPCIMJAN => EMKCLGHMPGB;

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
				ACKKEJFBADC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EMKCLGHMPGB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return ACKKEJFBADC;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKBEDCLIBAL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ACKKEJFBADC != 0)
		{
			num ^= ACKKEJFBADC.GetHashCode();
		}
		if (EMKCLGHMPGB != 0)
		{
			num ^= EMKCLGHMPGB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ACKKEJFBADC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACKKEJFBADC);
		}
		if (EMKCLGHMPGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMKCLGHMPGB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OKBEDCLIBAL Clone()
	{
		return new OKBEDCLIBAL(this);
	}

	[DebuggerNonUserCode]
	public OKBEDCLIBAL()
	{
	}

	[DebuggerNonUserCode]
	public OKBEDCLIBAL(OKBEDCLIBAL FAGMGGJEEDO)
		: this()
	{
		OLIPKAMPHLN = FAGMGGJEEDO.OLIPKAMPHLN;
		OCGGDPOMALA = FAGMGGJEEDO.OCGGDPOMALA;
	}

	[DebuggerNonUserCode]
	public bool Equals(OKBEDCLIBAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ACKKEJFBADC != FAGMGGJEEDO.ACKKEJFBADC)
		{
			return false;
		}
		if (EMKCLGHMPGB != FAGMGGJEEDO.EMKCLGHMPGB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKBEDCLIBAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ACKKEJFBADC != 0)
			{
				ACKKEJFBADC = FAGMGGJEEDO.ACKKEJFBADC;
			}
			if (FAGMGGJEEDO.EMKCLGHMPGB != 0)
			{
				EMKCLGHMPGB = FAGMGGJEEDO.EMKCLGHMPGB;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ACKKEJFBADC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ACKKEJFBADC);
		}
		if (EMKCLGHMPGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EMKCLGHMPGB);
		}
	}
}
