using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EEFFEJFMIHH : FNJFJGIKAEC, IMessage<EEFFEJFMIHH>, IMessage, IEquatable<EEFFEJFMIHH>, IDeepCloneable<EEFFEJFMIHH>
{
	private static readonly MessageParser<EEFFEJFMIHH> MMNJJHHIGGP = new MessageParser<EEFFEJFMIHH>(() => new EEFFEJFMIHH());

	public const int MKCBGJIIGOI = 1;

	private uint CLPCHHENAMK;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EEFFEJFMIHH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2GradeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JHNKHJBCFJM
	{
		get
		{
			return CLPCHHENAMK;
		}
		set
		{
			CLPCHHENAMK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public bool Equals(EEFFEJFMIHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JHNKHJBCFJM != FAGMGGJEEDO.JHNKHJBCFJM)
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
	public void MergeFrom(EEFFEJFMIHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JHNKHJBCFJM != 0)
			{
				JHNKHJBCFJM = FAGMGGJEEDO.JHNKHJBCFJM;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public EEFFEJFMIHH(EEFFEJFMIHH FAGMGGJEEDO)
		: this()
	{
		CLPCHHENAMK = FAGMGGJEEDO.CLPCHHENAMK;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JHNKHJBCFJM != 0)
		{
			num ^= JHNKHJBCFJM.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JHNKHJBCFJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JHNKHJBCFJM);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JHNKHJBCFJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHNKHJBCFJM);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EEFFEJFMIHH);
	}

	public override long GetID()
	{
		return JHNKHJBCFJM;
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
				JHNKHJBCFJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EEFFEJFMIHH()
	{
	}

	[DebuggerNonUserCode]
	public EEFFEJFMIHH Clone()
	{
		return new EEFFEJFMIHH(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
