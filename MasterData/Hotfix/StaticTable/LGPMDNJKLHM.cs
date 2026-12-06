using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LGPMDNJKLHM : FNJFJGIKAEC, IMessage<LGPMDNJKLHM>, IMessage, IEquatable<LGPMDNJKLHM>, IDeepCloneable<LGPMDNJKLHM>
{
	private static readonly MessageParser<LGPMDNJKLHM> MMNJJHHIGGP = new MessageParser<LGPMDNJKLHM>(() => new LGPMDNJKLHM());

	public const int OHMBDNMNMBD = 1;

	private uint FEKEKIMEKPG;

	public const int LHLLHEFLANJ = 2;

	private uint CGGNCOGJACN;

	[DebuggerNonUserCode]
	public static MessageParser<LGPMDNJKLHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkillBlockReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PPDNHDBFLLD
	{
		get
		{
			return FEKEKIMEKPG;
		}
		set
		{
			FEKEKIMEKPG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KHGPMMKEILD
	{
		get
		{
			return CGGNCOGJACN;
		}
		set
		{
			CGGNCOGJACN = value;
		}
	}

	public uint OFAAOMNNDFP => PPDNHDBFLLD;

	public uint BIDNAEFCIMO => KHGPMMKEILD;

	[DebuggerNonUserCode]
	public LGPMDNJKLHM(LGPMDNJKLHM FAGMGGJEEDO)
		: this()
	{
		FEKEKIMEKPG = FAGMGGJEEDO.FEKEKIMEKPG;
		CGGNCOGJACN = FAGMGGJEEDO.CGGNCOGJACN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGPMDNJKLHM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LGPMDNJKLHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PPDNHDBFLLD != 0)
			{
				PPDNHDBFLLD = FAGMGGJEEDO.PPDNHDBFLLD;
			}
			if (FAGMGGJEEDO.KHGPMMKEILD != 0)
			{
				KHGPMMKEILD = FAGMGGJEEDO.KHGPMMKEILD;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PPDNHDBFLLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PPDNHDBFLLD);
		}
		if (KHGPMMKEILD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KHGPMMKEILD);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LGPMDNJKLHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PPDNHDBFLLD != FAGMGGJEEDO.PPDNHDBFLLD)
		{
			return false;
		}
		if (KHGPMMKEILD != FAGMGGJEEDO.KHGPMMKEILD)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return PPDNHDBFLLD;
	}

	[DebuggerNonUserCode]
	public LGPMDNJKLHM Clone()
	{
		return new LGPMDNJKLHM(this);
	}

	[DebuggerNonUserCode]
	public LGPMDNJKLHM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PPDNHDBFLLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPDNHDBFLLD);
		}
		if (KHGPMMKEILD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHGPMMKEILD);
		}
		return num;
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
				PPDNHDBFLLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KHGPMMKEILD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PPDNHDBFLLD != 0)
		{
			num ^= PPDNHDBFLLD.GetHashCode();
		}
		if (KHGPMMKEILD != 0)
		{
			num ^= KHGPMMKEILD.GetHashCode();
		}
		return num;
	}
}
