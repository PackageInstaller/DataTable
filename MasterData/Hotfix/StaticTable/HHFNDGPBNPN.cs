using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HHFNDGPBNPN : FNJFJGIKAEC, IMessage<HHFNDGPBNPN>, IMessage, IEquatable<HHFNDGPBNPN>, IDeepCloneable<HHFNDGPBNPN>
{
	private static readonly MessageParser<HHFNDGPBNPN> MMNJJHHIGGP = new MessageParser<HHFNDGPBNPN>(() => new HHFNDGPBNPN());

	public const int EGPDIPKHAAE = 1;

	private uint KLCDNJDDNBP;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HHFNDGPBNPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityGachaRewardReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HAKJIMACJMN
	{
		get
		{
			return KLCDNJDDNBP;
		}
		set
		{
			KLCDNJDDNBP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void MergeFrom(HHFNDGPBNPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HAKJIMACJMN != 0)
			{
				HAKJIMACJMN = FAGMGGJEEDO.HAKJIMACJMN;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public HHFNDGPBNPN Clone()
	{
		return new HHFNDGPBNPN(this);
	}

	[DebuggerNonUserCode]
	public HHFNDGPBNPN(HHFNDGPBNPN FAGMGGJEEDO)
		: this()
	{
		KLCDNJDDNBP = FAGMGGJEEDO.KLCDNJDDNBP;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public HHFNDGPBNPN()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HAKJIMACJMN != 0)
		{
			num ^= HAKJIMACJMN.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHFNDGPBNPN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HAKJIMACJMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAKJIMACJMN);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(HHFNDGPBNPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HAKJIMACJMN != FAGMGGJEEDO.HAKJIMACJMN)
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
				HAKJIMACJMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	public override long GetID()
	{
		return HAKJIMACJMN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HAKJIMACJMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HAKJIMACJMN);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
