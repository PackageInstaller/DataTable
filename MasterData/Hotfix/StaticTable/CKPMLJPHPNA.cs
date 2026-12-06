using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CKPMLJPHPNA : FNJFJGIKAEC, IMessage<CKPMLJPHPNA>, IMessage, IEquatable<CKPMLJPHPNA>, IDeepCloneable<CKPMLJPHPNA>
{
	private static readonly MessageParser<CKPMLJPHPNA> MMNJJHHIGGP = new MessageParser<CKPMLJPHPNA>(() => new CKPMLJPHPNA());

	public const int MJOJOCCODOF = 1;

	private uint OKCIGEFNANL;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CKPMLJPHPNA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspStageReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public bool Equals(CKPMLJPHPNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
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
	public void MergeFrom(CKPMLJPHPNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
			{
				MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public CKPMLJPHPNA()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKPMLJPHPNA);
	}

	public override long GetID()
	{
		return MKFKIGOPDGB;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CKPMLJPHPNA Clone()
	{
		return new CKPMLJPHPNA(this);
	}

	[DebuggerNonUserCode]
	public CKPMLJPHPNA(CKPMLJPHPNA FAGMGGJEEDO)
		: this()
	{
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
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
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}
}
