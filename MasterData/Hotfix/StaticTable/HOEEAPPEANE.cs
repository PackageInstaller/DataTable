using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOEEAPPEANE : FNJFJGIKAEC, IMessage<HOEEAPPEANE>, IMessage, IEquatable<HOEEAPPEANE>, IDeepCloneable<HOEEAPPEANE>
{
	private static readonly MessageParser<HOEEAPPEANE> MMNJJHHIGGP = new MessageParser<HOEEAPPEANE>(() => new HOEEAPPEANE());

	public const int PIFOHCLBJGF = 1;

	private uint MHJJIDKKMGD;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HOEEAPPEANE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoadingPicReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint AOJLKMGGJCD
	{
		get
		{
			return MHJJIDKKMGD;
		}
		set
		{
			MHJJIDKKMGD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public HOEEAPPEANE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HOEEAPPEANE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AOJLKMGGJCD != 0)
			{
				AOJLKMGGJCD = FAGMGGJEEDO.AOJLKMGGJCD;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public HOEEAPPEANE(HOEEAPPEANE FAGMGGJEEDO)
		: this()
	{
		MHJJIDKKMGD = FAGMGGJEEDO.MHJJIDKKMGD;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOEEAPPEANE);
	}

	[DebuggerNonUserCode]
	public HOEEAPPEANE Clone()
	{
		return new HOEEAPPEANE(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (AOJLKMGGJCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AOJLKMGGJCD);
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
				AOJLKMGGJCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HOEEAPPEANE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AOJLKMGGJCD != FAGMGGJEEDO.AOJLKMGGJCD)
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
		if (AOJLKMGGJCD != 0)
		{
			num ^= AOJLKMGGJCD.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AOJLKMGGJCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOJLKMGGJCD);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	public override long GetID()
	{
		return AOJLKMGGJCD;
	}
}
