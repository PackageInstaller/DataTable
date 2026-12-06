using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBAGJKDFMID : FNJFJGIKAEC, IMessage<IBAGJKDFMID>, IMessage, IEquatable<IBAGJKDFMID>, IDeepCloneable<IBAGJKDFMID>
{
	private static readonly MessageParser<IBAGJKDFMID> MMNJJHHIGGP = new MessageParser<IBAGJKDFMID>(() => new IBAGJKDFMID());

	public const int NKHDMCGPNBA = 1;

	private uint BJMNBNGPDCP;

	public const int JDNOFOONMDK = 2;

	private static readonly FieldCodec<uint> PCDDPPNFBFO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HBIFOIEEMPK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IBAGJKDFMID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgameWitnessReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OKCIGIOEJIB
	{
		get
		{
			return BJMNBNGPDCP;
		}
		set
		{
			BJMNBNGPDCP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FOCADKENHOP => HBIFOIEEMPK;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OKCIGIOEJIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKCIGIOEJIB);
		}
		return num + HBIFOIEEMPK.CalculateSize(PCDDPPNFBFO);
	}

	[DebuggerNonUserCode]
	public IBAGJKDFMID(IBAGJKDFMID FAGMGGJEEDO)
		: this()
	{
		BJMNBNGPDCP = FAGMGGJEEDO.BJMNBNGPDCP;
		HBIFOIEEMPK = FAGMGGJEEDO.HBIFOIEEMPK.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OKCIGIOEJIB != 0)
		{
			num ^= OKCIGIOEJIB.GetHashCode();
		}
		return num ^ HBIFOIEEMPK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OKCIGIOEJIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OKCIGIOEJIB);
		}
		HBIFOIEEMPK.WriteTo(PIDKCNDGKEF, PCDDPPNFBFO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBAGJKDFMID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OKCIGIOEJIB != 0)
			{
				OKCIGIOEJIB = FAGMGGJEEDO.OKCIGIOEJIB;
			}
			HBIFOIEEMPK.Add(FAGMGGJEEDO.HBIFOIEEMPK);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBAGJKDFMID);
	}

	public override long GetID()
	{
		return OKCIGIOEJIB;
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
				OKCIGIOEJIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				HBIFOIEEMPK.AddEntriesFrom(NJLELAOLJLP, PCDDPPNFBFO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IBAGJKDFMID()
	{
	}

	[DebuggerNonUserCode]
	public IBAGJKDFMID Clone()
	{
		return new IBAGJKDFMID(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IBAGJKDFMID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OKCIGIOEJIB != FAGMGGJEEDO.OKCIGIOEJIB)
		{
			return false;
		}
		if (!HBIFOIEEMPK.Equals(FAGMGGJEEDO.HBIFOIEEMPK))
		{
			return false;
		}
		return true;
	}
}
