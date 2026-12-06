using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HNPNHOCJFFO : FNJFJGIKAEC, IMessage<HNPNHOCJFFO>, IMessage, IEquatable<HNPNHOCJFFO>, IDeepCloneable<HNPNHOCJFFO>
{
	private static readonly MessageParser<HNPNHOCJFFO> MMNJJHHIGGP = new MessageParser<HNPNHOCJFFO>(() => new HNPNHOCJFFO());

	public const int AELPPABBHLH = 1;

	private uint LIIFMGHAJHF;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HNPNHOCJFFO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterRelationReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ILMHHMIHCFL
	{
		get
		{
			return LIIFMGHAJHF;
		}
		set
		{
			LIIFMGHAJHF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public HNPNHOCJFFO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ILMHHMIHCFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILMHHMIHCFL);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	public override long GetID()
	{
		return ILMHHMIHCFL;
	}

	[DebuggerNonUserCode]
	public HNPNHOCJFFO Clone()
	{
		return new HNPNHOCJFFO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNPNHOCJFFO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ILMHHMIHCFL != 0)
		{
			num ^= ILMHHMIHCFL.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(HNPNHOCJFFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ILMHHMIHCFL != FAGMGGJEEDO.ILMHHMIHCFL)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ILMHHMIHCFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ILMHHMIHCFL);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HNPNHOCJFFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ILMHHMIHCFL != 0)
			{
				ILMHHMIHCFL = FAGMGGJEEDO.ILMHHMIHCFL;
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
	public HNPNHOCJFFO(HNPNHOCJFFO FAGMGGJEEDO)
		: this()
	{
		LIIFMGHAJHF = FAGMGGJEEDO.LIIFMGHAJHF;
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
				ILMHHMIHCFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}
}
