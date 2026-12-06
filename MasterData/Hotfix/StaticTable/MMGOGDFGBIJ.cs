using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MMGOGDFGBIJ : FNJFJGIKAEC, IMessage<MMGOGDFGBIJ>, IMessage, IEquatable<MMGOGDFGBIJ>, IDeepCloneable<MMGOGDFGBIJ>
{
	private static readonly MessageParser<MMGOGDFGBIJ> MMNJJHHIGGP = new MessageParser<MMGOGDFGBIJ>(() => new MMGOGDFGBIJ());

	public const int CAJGLKKHDML = 1;

	private uint BGFGBHLGICN;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MMGOGDFGBIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UniteStarRewardReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FGCEIMGPMMK
	{
		get
		{
			return BGFGBHLGICN;
		}
		set
		{
			BGFGBHLGICN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public MMGOGDFGBIJ(MMGOGDFGBIJ FAGMGGJEEDO)
		: this()
	{
		BGFGBHLGICN = FAGMGGJEEDO.BGFGBHLGICN;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MMGOGDFGBIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FGCEIMGPMMK != 0)
			{
				FGCEIMGPMMK = FAGMGGJEEDO.FGCEIMGPMMK;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MMGOGDFGBIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FGCEIMGPMMK != FAGMGGJEEDO.FGCEIMGPMMK)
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
		if (FGCEIMGPMMK != 0)
		{
			num ^= FGCEIMGPMMK.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MMGOGDFGBIJ()
	{
	}

	public override long GetID()
	{
		return FGCEIMGPMMK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FGCEIMGPMMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FGCEIMGPMMK);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				FGCEIMGPMMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FGCEIMGPMMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGCEIMGPMMK);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public MMGOGDFGBIJ Clone()
	{
		return new MMGOGDFGBIJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMGOGDFGBIJ);
	}
}
