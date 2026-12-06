using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FPCBPEPCOAD : FNJFJGIKAEC, IMessage<FPCBPEPCOAD>, IMessage, IEquatable<FPCBPEPCOAD>, IDeepCloneable<FPCBPEPCOAD>
{
	private static readonly MessageParser<FPCBPEPCOAD> MMNJJHHIGGP = new MessageParser<FPCBPEPCOAD>(() => new FPCBPEPCOAD());

	public const int AJFCHHFPGDI = 1;

	private long DFEEDFJNKBI;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FPCBPEPCOAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityHintReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public long NAFCCLINFFN
	{
		get
		{
			return DFEEDFJNKBI;
		}
		set
		{
			DFEEDFJNKBI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NAFCCLINFFN != 0L)
		{
			num ^= NAFCCLINFFN.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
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
				NAFCCLINFFN = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FPCBPEPCOAD()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NAFCCLINFFN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NAFCCLINFFN);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(FPCBPEPCOAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NAFCCLINFFN != FAGMGGJEEDO.NAFCCLINFFN)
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
	public FPCBPEPCOAD Clone()
	{
		return new FPCBPEPCOAD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FPCBPEPCOAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NAFCCLINFFN != 0L)
			{
				NAFCCLINFFN = FAGMGGJEEDO.NAFCCLINFFN;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NAFCCLINFFN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(NAFCCLINFFN);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPCBPEPCOAD);
	}

	[DebuggerNonUserCode]
	public FPCBPEPCOAD(FPCBPEPCOAD FAGMGGJEEDO)
		: this()
	{
		DFEEDFJNKBI = FAGMGGJEEDO.DFEEDFJNKBI;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return NAFCCLINFFN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
