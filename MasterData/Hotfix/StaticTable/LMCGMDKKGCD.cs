using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMCGMDKKGCD : FNJFJGIKAEC, IMessage<LMCGMDKKGCD>, IMessage, IEquatable<LMCGMDKKGCD>, IDeepCloneable<LMCGMDKKGCD>
{
	private static readonly MessageParser<LMCGMDKKGCD> MMNJJHHIGGP = new MessageParser<LMCGMDKKGCD>(() => new LMCGMDKKGCD());

	public const int CCBNAFCODNB = 1;

	private uint EAGHOAJIIFB;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LMCGMDKKGCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityBingoReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public LMCGMDKKGCD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMCGMDKKGCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
			{
				ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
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
		return Equals(FAGMGGJEEDO as LMCGMDKKGCD);
	}

	[DebuggerNonUserCode]
	public LMCGMDKKGCD(LMCGMDKKGCD FAGMGGJEEDO)
		: this()
	{
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(LMCGMDKKGCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LMCGMDKKGCD Clone()
	{
		return new LMCGMDKKGCD(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	public override long GetID()
	{
		return ACHCCCDNPPM;
	}
}
