using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BCMNEMGLKOD : FNJFJGIKAEC, IMessage<BCMNEMGLKOD>, IMessage, IEquatable<BCMNEMGLKOD>, IDeepCloneable<BCMNEMGLKOD>
{
	private static readonly MessageParser<BCMNEMGLKOD> MMNJJHHIGGP = new MessageParser<BCMNEMGLKOD>(() => new BCMNEMGLKOD());

	public const int FCPKHBCLEBL = 1;

	private uint OGCAINKGCKJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BCMNEMGLKOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GameplayBattleReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MOFHFDEKMEG
	{
		get
		{
			return OGCAINKGCKJ;
		}
		set
		{
			OGCAINKGCKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void MergeFrom(BCMNEMGLKOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MOFHFDEKMEG != 0)
			{
				MOFHFDEKMEG = FAGMGGJEEDO.MOFHFDEKMEG;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MOFHFDEKMEG != 0)
		{
			num ^= MOFHFDEKMEG.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BCMNEMGLKOD()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MOFHFDEKMEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MOFHFDEKMEG);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BCMNEMGLKOD);
	}

	[DebuggerNonUserCode]
	public bool Equals(BCMNEMGLKOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MOFHFDEKMEG != FAGMGGJEEDO.MOFHFDEKMEG)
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
				MOFHFDEKMEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	public override long GetID()
	{
		return MOFHFDEKMEG;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MOFHFDEKMEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOFHFDEKMEG);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public BCMNEMGLKOD Clone()
	{
		return new BCMNEMGLKOD(this);
	}

	[DebuggerNonUserCode]
	public BCMNEMGLKOD(BCMNEMGLKOD FAGMGGJEEDO)
		: this()
	{
		OGCAINKGCKJ = FAGMGGJEEDO.OGCAINKGCKJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}
}
