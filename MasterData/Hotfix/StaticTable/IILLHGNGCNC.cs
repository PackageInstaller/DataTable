using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IILLHGNGCNC : FNJFJGIKAEC, IMessage<IILLHGNGCNC>, IMessage, IEquatable<IILLHGNGCNC>, IDeepCloneable<IILLHGNGCNC>
{
	private static readonly MessageParser<IILLHGNGCNC> MMNJJHHIGGP = new MessageParser<IILLHGNGCNC>(() => new IILLHGNGCNC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKLEGPCOPEF = 2;

	private static readonly FieldCodec<uint> NFGLJLMMPJO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GMIPMHGCBPL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IILLHGNGCNC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MessageGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> IBJMNOCEFJD => GMIPMHGCBPL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> CKDNGDIBIHI => IBJMNOCEFJD;

	[DebuggerNonUserCode]
	public IILLHGNGCNC(IILLHGNGCNC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GMIPMHGCBPL = FAGMGGJEEDO.GMIPMHGCBPL.Clone();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ GMIPMHGCBPL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + GMIPMHGCBPL.CalculateSize(NFGLJLMMPJO);
	}

	[DebuggerNonUserCode]
	public bool Equals(IILLHGNGCNC FAGMGGJEEDO)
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
		if (!GMIPMHGCBPL.Equals(FAGMGGJEEDO.GMIPMHGCBPL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IILLHGNGCNC);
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
				GMIPMHGCBPL.AddEntriesFrom(NJLELAOLJLP, NFGLJLMMPJO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IILLHGNGCNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			GMIPMHGCBPL.Add(FAGMGGJEEDO.GMIPMHGCBPL);
		}
	}

	[DebuggerNonUserCode]
	public IILLHGNGCNC()
	{
	}

	[DebuggerNonUserCode]
	public IILLHGNGCNC Clone()
	{
		return new IILLHGNGCNC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		GMIPMHGCBPL.WriteTo(PIDKCNDGKEF, NFGLJLMMPJO);
	}
}
