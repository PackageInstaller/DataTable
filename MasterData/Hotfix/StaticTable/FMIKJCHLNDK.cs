using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FMIKJCHLNDK : FNJFJGIKAEC, IMessage<FMIKJCHLNDK>, IMessage, IEquatable<FMIKJCHLNDK>, IDeepCloneable<FMIKJCHLNDK>
{
	private static readonly MessageParser<FMIKJCHLNDK> MMNJJHHIGGP = new MessageParser<FMIKJCHLNDK>(() => new FMIKJCHLNDK());

	public const int LCLBJKNODNB = 1;

	private uint OEMOIHLBCJA;

	public const int APIHJHGDHDH = 2;

	private uint OPMPIKAENHI;

	[DebuggerNonUserCode]
	public static MessageParser<FMIKJCHLNDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantAccelerateReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KLPKPIFFEDK
	{
		get
		{
			return OEMOIHLBCJA;
		}
		set
		{
			OEMOIHLBCJA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KGAGJBEKINM
	{
		get
		{
			return OPMPIKAENHI;
		}
		set
		{
			OPMPIKAENHI = value;
		}
	}

	public uint LNBJDIKLODE => KLPKPIFFEDK;

	public uint DKNPHMJDEEP => KGAGJBEKINM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMIKJCHLNDK);
	}

	[DebuggerNonUserCode]
	public FMIKJCHLNDK()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KLPKPIFFEDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLPKPIFFEDK);
		}
		if (KGAGJBEKINM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGAGJBEKINM);
		}
		return num;
	}

	public override long GetID()
	{
		return KLPKPIFFEDK;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMIKJCHLNDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KLPKPIFFEDK != 0)
			{
				KLPKPIFFEDK = FAGMGGJEEDO.KLPKPIFFEDK;
			}
			if (FAGMGGJEEDO.KGAGJBEKINM != 0)
			{
				KGAGJBEKINM = FAGMGGJEEDO.KGAGJBEKINM;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KLPKPIFFEDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KLPKPIFFEDK);
		}
		if (KGAGJBEKINM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KGAGJBEKINM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FMIKJCHLNDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KLPKPIFFEDK != FAGMGGJEEDO.KLPKPIFFEDK)
		{
			return false;
		}
		if (KGAGJBEKINM != FAGMGGJEEDO.KGAGJBEKINM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FMIKJCHLNDK Clone()
	{
		return new FMIKJCHLNDK(this);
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
				KLPKPIFFEDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KGAGJBEKINM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KLPKPIFFEDK != 0)
		{
			num ^= KLPKPIFFEDK.GetHashCode();
		}
		if (KGAGJBEKINM != 0)
		{
			num ^= KGAGJBEKINM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FMIKJCHLNDK(FMIKJCHLNDK FAGMGGJEEDO)
		: this()
	{
		OEMOIHLBCJA = FAGMGGJEEDO.OEMOIHLBCJA;
		OPMPIKAENHI = FAGMGGJEEDO.OPMPIKAENHI;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
