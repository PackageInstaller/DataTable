using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BLKJMLMEPMM : FNJFJGIKAEC, IMessage<BLKJMLMEPMM>, IMessage, IEquatable<BLKJMLMEPMM>, IDeepCloneable<BLKJMLMEPMM>
{
	private static readonly MessageParser<BLKJMLMEPMM> MMNJJHHIGGP = new MessageParser<BLKJMLMEPMM>(() => new BLKJMLMEPMM());

	public const int EFFEKFKDCHB = 1;

	private uint JJFGJKKHPGA;

	public const int CDJDGFICLKB = 2;

	private static readonly FieldCodec<uint> BDGJONBOBLE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> DODDBMOHJEM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BLKJMLMEPMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ReadmeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EHPFGALMLKD
	{
		get
		{
			return JJFGJKKHPGA;
		}
		set
		{
			JJFGJKKHPGA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LKOFFGEAJNJ => DODDBMOHJEM;

	public uint EECOHNJLHGC => EHPFGALMLKD;

	public RepeatedField<uint> GOKKOCDHCGC => LKOFFGEAJNJ;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EHPFGALMLKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EHPFGALMLKD);
		}
		DODDBMOHJEM.WriteTo(PIDKCNDGKEF, BDGJONBOBLE);
	}

	[DebuggerNonUserCode]
	public bool Equals(BLKJMLMEPMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EHPFGALMLKD != FAGMGGJEEDO.EHPFGALMLKD)
		{
			return false;
		}
		if (!DODDBMOHJEM.Equals(FAGMGGJEEDO.DODDBMOHJEM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BLKJMLMEPMM Clone()
	{
		return new BLKJMLMEPMM(this);
	}

	[DebuggerNonUserCode]
	public BLKJMLMEPMM(BLKJMLMEPMM FAGMGGJEEDO)
		: this()
	{
		JJFGJKKHPGA = FAGMGGJEEDO.JJFGJKKHPGA;
		DODDBMOHJEM = FAGMGGJEEDO.DODDBMOHJEM.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EHPFGALMLKD != 0)
		{
			num ^= EHPFGALMLKD.GetHashCode();
		}
		return num ^ DODDBMOHJEM.GetHashCode();
	}

	public override long GetID()
	{
		return EHPFGALMLKD;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EHPFGALMLKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EHPFGALMLKD);
		}
		return num + DODDBMOHJEM.CalculateSize(BDGJONBOBLE);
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
				EHPFGALMLKD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				DODDBMOHJEM.AddEntriesFrom(NJLELAOLJLP, BDGJONBOBLE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLKJMLMEPMM);
	}

	[DebuggerNonUserCode]
	public BLKJMLMEPMM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLKJMLMEPMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EHPFGALMLKD != 0)
			{
				EHPFGALMLKD = FAGMGGJEEDO.EHPFGALMLKD;
			}
			DODDBMOHJEM.Add(FAGMGGJEEDO.DODDBMOHJEM);
		}
	}
}
