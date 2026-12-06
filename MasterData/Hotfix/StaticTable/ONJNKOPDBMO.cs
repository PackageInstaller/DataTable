using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONJNKOPDBMO : FNJFJGIKAEC, IMessage<ONJNKOPDBMO>, IMessage, IEquatable<ONJNKOPDBMO>, IDeepCloneable<ONJNKOPDBMO>
{
	private static readonly MessageParser<ONJNKOPDBMO> MMNJJHHIGGP = new MessageParser<ONJNKOPDBMO>(() => new ONJNKOPDBMO());

	public const int KPPEMLAHHCP = 1;

	private uint LAFJJPBJMIM;

	public const int HPINMAHEBMN = 2;

	private static readonly FieldCodec<uint> OBDELFIMGJD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HKJHCFCKHKP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ONJNKOPDBMO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMapReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CPJCPJPOPCB
	{
		get
		{
			return LAFJJPBJMIM;
		}
		set
		{
			LAFJJPBJMIM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IBFCOFNPBJI => HKJHCFCKHKP;

	public uint KPPCBPDFHKP => CPJCPJPOPCB;

	public RepeatedField<uint> EGDAAMPIGMA => IBFCOFNPBJI;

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
				CPJCPJPOPCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				HKJHCFCKHKP.AddEntriesFrom(NJLELAOLJLP, OBDELFIMGJD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ONJNKOPDBMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CPJCPJPOPCB != FAGMGGJEEDO.CPJCPJPOPCB)
		{
			return false;
		}
		if (!HKJHCFCKHKP.Equals(FAGMGGJEEDO.HKJHCFCKHKP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CPJCPJPOPCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CPJCPJPOPCB);
		}
		HKJHCFCKHKP.WriteTo(PIDKCNDGKEF, OBDELFIMGJD);
	}

	public override long GetID()
	{
		return CPJCPJPOPCB;
	}

	[DebuggerNonUserCode]
	public ONJNKOPDBMO()
	{
	}

	[DebuggerNonUserCode]
	public ONJNKOPDBMO(ONJNKOPDBMO FAGMGGJEEDO)
		: this()
	{
		LAFJJPBJMIM = FAGMGGJEEDO.LAFJJPBJMIM;
		HKJHCFCKHKP = FAGMGGJEEDO.HKJHCFCKHKP.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CPJCPJPOPCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPJCPJPOPCB);
		}
		return num + HKJHCFCKHKP.CalculateSize(OBDELFIMGJD);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONJNKOPDBMO);
	}

	[DebuggerNonUserCode]
	public ONJNKOPDBMO Clone()
	{
		return new ONJNKOPDBMO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CPJCPJPOPCB != 0)
		{
			num ^= CPJCPJPOPCB.GetHashCode();
		}
		return num ^ HKJHCFCKHKP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ONJNKOPDBMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CPJCPJPOPCB != 0)
			{
				CPJCPJPOPCB = FAGMGGJEEDO.CPJCPJPOPCB;
			}
			HKJHCFCKHKP.Add(FAGMGGJEEDO.HKJHCFCKHKP);
		}
	}
}
