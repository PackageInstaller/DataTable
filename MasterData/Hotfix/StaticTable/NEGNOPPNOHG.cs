using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NEGNOPPNOHG : FNJFJGIKAEC, IMessage<NEGNOPPNOHG>, IMessage, IEquatable<NEGNOPPNOHG>, IDeepCloneable<NEGNOPPNOHG>
{
	private static readonly MessageParser<NEGNOPPNOHG> MMNJJHHIGGP = new MessageParser<NEGNOPPNOHG>(() => new NEGNOPPNOHG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFOFOKHHCFE = 2;

	private static readonly FieldCodec<uint> HMPKCGHBCPM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JDKPOIEGHNN = new RepeatedField<uint>();

	public const int BGDJNHAIAIF = 3;

	private static readonly FieldCodec<uint> LKLHKNEFIIJ = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JDFNJLNCPPH = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NEGNOPPNOHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsCampConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CHEMKGMGHFJ => JDKPOIEGHNN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MAIGBCOPHLC => JDFNJLNCPPH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> NHIMNDINMDL => CHEMKGMGHFJ;

	public RepeatedField<uint> CLNHCGNIOJO => MAIGBCOPHLC;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= JDKPOIEGHNN.GetHashCode();
		return num ^ JDFNJLNCPPH.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NEGNOPPNOHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			JDKPOIEGHNN.Add(FAGMGGJEEDO.JDKPOIEGHNN);
			JDFNJLNCPPH.Add(FAGMGGJEEDO.JDFNJLNCPPH);
		}
	}

	[DebuggerNonUserCode]
	public NEGNOPPNOHG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NEGNOPPNOHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!JDKPOIEGHNN.Equals(FAGMGGJEEDO.JDKPOIEGHNN))
		{
			return false;
		}
		if (!JDFNJLNCPPH.Equals(FAGMGGJEEDO.JDFNJLNCPPH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NEGNOPPNOHG Clone()
	{
		return new NEGNOPPNOHG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NEGNOPPNOHG);
	}

	[DebuggerNonUserCode]
	public NEGNOPPNOHG(NEGNOPPNOHG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JDKPOIEGHNN = FAGMGGJEEDO.JDKPOIEGHNN.Clone();
		JDFNJLNCPPH = FAGMGGJEEDO.JDFNJLNCPPH.Clone();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JDKPOIEGHNN.AddEntriesFrom(NJLELAOLJLP, HMPKCGHBCPM);
				break;
			case 24u:
			case 26u:
				JDFNJLNCPPH.AddEntriesFrom(NJLELAOLJLP, LKLHKNEFIIJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		JDKPOIEGHNN.WriteTo(PIDKCNDGKEF, HMPKCGHBCPM);
		JDFNJLNCPPH.WriteTo(PIDKCNDGKEF, LKLHKNEFIIJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += JDKPOIEGHNN.CalculateSize(HMPKCGHBCPM);
		return num + JDFNJLNCPPH.CalculateSize(LKLHKNEFIIJ);
	}
}
