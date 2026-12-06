using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MEPCGBPLBCN : FNJFJGIKAEC, IMessage<MEPCGBPLBCN>, IMessage, IEquatable<MEPCGBPLBCN>, IDeepCloneable<MEPCGBPLBCN>
{
	private static readonly MessageParser<MEPCGBPLBCN> MMNJJHHIGGP = new MessageParser<MEPCGBPLBCN>(() => new MEPCGBPLBCN());

	public const int PMCJCDGEONL = 1;

	private uint KMPIAKPNIMF;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MEPCGBPLBCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattleDairybuffReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MHGAHHKJAFJ
	{
		get
		{
			return KMPIAKPNIMF;
		}
		set
		{
			KMPIAKPNIMF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEPCGBPLBCN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MHGAHHKJAFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHGAHHKJAFJ);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public MEPCGBPLBCN Clone()
	{
		return new MEPCGBPLBCN(this);
	}

	[DebuggerNonUserCode]
	public MEPCGBPLBCN(MEPCGBPLBCN FAGMGGJEEDO)
		: this()
	{
		KMPIAKPNIMF = FAGMGGJEEDO.KMPIAKPNIMF;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MHGAHHKJAFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MHGAHHKJAFJ);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(MEPCGBPLBCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MHGAHHKJAFJ != FAGMGGJEEDO.MHGAHHKJAFJ)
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
	public MEPCGBPLBCN()
	{
	}

	public override long GetID()
	{
		return MHGAHHKJAFJ;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MHGAHHKJAFJ != 0)
		{
			num ^= MHGAHHKJAFJ.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MEPCGBPLBCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MHGAHHKJAFJ != 0)
			{
				MHGAHHKJAFJ = FAGMGGJEEDO.MHGAHHKJAFJ;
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
				MHGAHHKJAFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}
}
