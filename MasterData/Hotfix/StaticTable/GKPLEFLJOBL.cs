using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GKPLEFLJOBL : FNJFJGIKAEC, IMessage<GKPLEFLJOBL>, IMessage, IEquatable<GKPLEFLJOBL>, IDeepCloneable<GKPLEFLJOBL>
{
	private static readonly MessageParser<GKPLEFLJOBL> MMNJJHHIGGP = new MessageParser<GKPLEFLJOBL>(() => new GKPLEFLJOBL());

	public const int NGPAJKKGMKN = 1;

	private uint PAAAFDCHCJJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GKPLEFLJOBL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerMissionGroupReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FKFPPADFNOP
	{
		get
		{
			return PAAAFDCHCJJ;
		}
		set
		{
			PAAAFDCHCJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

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
				FKFPPADFNOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GKPLEFLJOBL Clone()
	{
		return new GKPLEFLJOBL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKPLEFLJOBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FKFPPADFNOP != 0)
			{
				FKFPPADFNOP = FAGMGGJEEDO.FKFPPADFNOP;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	public override long GetID()
	{
		return FKFPPADFNOP;
	}

	[DebuggerNonUserCode]
	public bool Equals(GKPLEFLJOBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FKFPPADFNOP != FAGMGGJEEDO.FKFPPADFNOP)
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
		if (FKFPPADFNOP != 0)
		{
			num ^= FKFPPADFNOP.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GKPLEFLJOBL(GKPLEFLJOBL FAGMGGJEEDO)
		: this()
	{
		PAAAFDCHCJJ = FAGMGGJEEDO.PAAAFDCHCJJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public GKPLEFLJOBL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FKFPPADFNOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FKFPPADFNOP);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FKFPPADFNOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKFPPADFNOP);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKPLEFLJOBL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
