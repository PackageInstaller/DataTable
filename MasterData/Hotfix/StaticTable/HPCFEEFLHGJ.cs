using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HPCFEEFLHGJ : FNJFJGIKAEC, IMessage<HPCFEEFLHGJ>, IMessage, IEquatable<HPCFEEFLHGJ>, IDeepCloneable<HPCFEEFLHGJ>
{
	private static readonly MessageParser<HPCFEEFLHGJ> MMNJJHHIGGP = new MessageParser<HPCFEEFLHGJ>(() => new HPCFEEFLHGJ());

	public const int BEHPBBFNDMO = 1;

	private uint LKELOPHJIEH;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HPCFEEFLHGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ClothesGradeGroupReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public HPCFEEFLHGJ(HPCFEEFLHGJ FAGMGGJEEDO)
		: this()
	{
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GEHDGIPELJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	public override long GetID()
	{
		return GEHDGIPELJC;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPCFEEFLHGJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HPCFEEFLHGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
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
	public HPCFEEFLHGJ Clone()
	{
		return new HPCFEEFLHGJ(this);
	}

	[DebuggerNonUserCode]
	public HPCFEEFLHGJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HPCFEEFLHGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GEHDGIPELJC != 0)
			{
				GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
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
				GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}
}
