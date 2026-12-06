using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JMOONBMAMLJ : FNJFJGIKAEC, IMessage<JMOONBMAMLJ>, IMessage, IEquatable<JMOONBMAMLJ>, IDeepCloneable<JMOONBMAMLJ>
{
	private static readonly MessageParser<JMOONBMAMLJ> MMNJJHHIGGP = new MessageParser<JMOONBMAMLJ>(() => new JMOONBMAMLJ());

	public const int KKJHBHBHHGC = 1;

	private uint EJANLFAKBLK;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JMOONBMAMLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchievementDetailReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public JMOONBMAMLJ Clone()
	{
		return new JMOONBMAMLJ(this);
	}

	[DebuggerNonUserCode]
	public JMOONBMAMLJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JMOONBMAMLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBMPCABEPHF != 0)
			{
				OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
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
	public int CalculateSize()
	{
		int num = 0;
		if (OBMPCABEPHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBMPCABEPHF);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(JMOONBMAMLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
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
		if (OBMPCABEPHF != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMOONBMAMLJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OBMPCABEPHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBMPCABEPHF);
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
				OBMPCABEPHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JMOONBMAMLJ(JMOONBMAMLJ FAGMGGJEEDO)
		: this()
	{
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return OBMPCABEPHF;
	}
}
