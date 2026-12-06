using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BGNBGGFNNKA : FNJFJGIKAEC, IMessage<BGNBGGFNNKA>, IMessage, IEquatable<BGNBGGFNNKA>, IDeepCloneable<BGNBGGFNNKA>
{
	private static readonly MessageParser<BGNBGGFNNKA> MMNJJHHIGGP = new MessageParser<BGNBGGFNNKA>(() => new BGNBGGFNNKA());

	public const int NIEDNMCBEID = 1;

	private uint HFAKAOFCGGP;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BGNBGGFNNKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CandycatchItemDropReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CMPFBMAGEAL
	{
		get
		{
			return HFAKAOFCGGP;
		}
		set
		{
			HFAKAOFCGGP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CMPFBMAGEAL != 0)
		{
			num ^= CMPFBMAGEAL.GetHashCode();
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
				CMPFBMAGEAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CMPFBMAGEAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CMPFBMAGEAL);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGNBGGFNNKA);
	}

	[DebuggerNonUserCode]
	public BGNBGGFNNKA Clone()
	{
		return new BGNBGGFNNKA(this);
	}

	public override long GetID()
	{
		return CMPFBMAGEAL;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BGNBGGFNNKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CMPFBMAGEAL != 0)
			{
				CMPFBMAGEAL = FAGMGGJEEDO.CMPFBMAGEAL;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CMPFBMAGEAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMPFBMAGEAL);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(BGNBGGFNNKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CMPFBMAGEAL != FAGMGGJEEDO.CMPFBMAGEAL)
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
	public BGNBGGFNNKA(BGNBGGFNNKA FAGMGGJEEDO)
		: this()
	{
		HFAKAOFCGGP = FAGMGGJEEDO.HFAKAOFCGGP;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public BGNBGGFNNKA()
	{
	}
}
