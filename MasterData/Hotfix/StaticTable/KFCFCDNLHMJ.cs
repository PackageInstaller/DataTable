using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KFCFCDNLHMJ : FNJFJGIKAEC, IMessage<KFCFCDNLHMJ>, IMessage, IEquatable<KFCFCDNLHMJ>, IDeepCloneable<KFCFCDNLHMJ>
{
	private static readonly MessageParser<KFCFCDNLHMJ> MMNJJHHIGGP = new MessageParser<KFCFCDNLHMJ>(() => new KFCFCDNLHMJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JOCJLIIFEKL = 2;

	private static readonly FieldCodec<uint> CBHFEGFLHID = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JDGHCDEJDMK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KFCFCDNLHMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueStagePlanReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> BEDKNNMLHEO => JDGHCDEJDMK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> MFGGMCDBMPC => BEDKNNMLHEO;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KFCFCDNLHMJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KFCFCDNLHMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			JDGHCDEJDMK.Add(FAGMGGJEEDO.JDGHCDEJDMK);
		}
	}

	[DebuggerNonUserCode]
	public KFCFCDNLHMJ(KFCFCDNLHMJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JDGHCDEJDMK = FAGMGGJEEDO.JDGHCDEJDMK.Clone();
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
				JDGHCDEJDMK.AddEntriesFrom(NJLELAOLJLP, CBHFEGFLHID);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + JDGHCDEJDMK.CalculateSize(CBHFEGFLHID);
	}

	[DebuggerNonUserCode]
	public KFCFCDNLHMJ Clone()
	{
		return new KFCFCDNLHMJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		JDGHCDEJDMK.WriteTo(PIDKCNDGKEF, CBHFEGFLHID);
	}

	[DebuggerNonUserCode]
	public bool Equals(KFCFCDNLHMJ FAGMGGJEEDO)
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
		if (!JDGHCDEJDMK.Equals(FAGMGGJEEDO.JDGHCDEJDMK))
		{
			return false;
		}
		return true;
	}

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
		return num ^ JDGHCDEJDMK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFCFCDNLHMJ);
	}
}
