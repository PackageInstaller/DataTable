using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IFGMHAGOFKL : FNJFJGIKAEC, IMessage<IFGMHAGOFKL>, IMessage, IEquatable<IFGMHAGOFKL>, IDeepCloneable<IFGMHAGOFKL>
{
	private static readonly MessageParser<IFGMHAGOFKL> MMNJJHHIGGP = new MessageParser<IFGMHAGOFKL>(() => new IFGMHAGOFKL());

	public const int LJLEIFHOOJE = 1;

	private uint ICAEBIGDDCP;

	public const int HFKIDKMCJMG = 2;

	private static readonly FieldCodec<uint> DJELBMFMGAB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LIMACCIAOCK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IFGMHAGOFKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyInterLimitedByInterTypeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MBFMPGDLIKN
	{
		get
		{
			return ICAEBIGDDCP;
		}
		set
		{
			ICAEBIGDDCP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OOHGMMINDGJ => LIMACCIAOCK;

	[DebuggerNonUserCode]
	public void MergeFrom(IFGMHAGOFKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MBFMPGDLIKN != 0)
			{
				MBFMPGDLIKN = FAGMGGJEEDO.MBFMPGDLIKN;
			}
			LIMACCIAOCK.Add(FAGMGGJEEDO.LIMACCIAOCK);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MBFMPGDLIKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBFMPGDLIKN);
		}
		return num + LIMACCIAOCK.CalculateSize(DJELBMFMGAB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MBFMPGDLIKN != 0)
		{
			num ^= MBFMPGDLIKN.GetHashCode();
		}
		return num ^ LIMACCIAOCK.GetHashCode();
	}

	public override long GetID()
	{
		return MBFMPGDLIKN;
	}

	[DebuggerNonUserCode]
	public bool Equals(IFGMHAGOFKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MBFMPGDLIKN != FAGMGGJEEDO.MBFMPGDLIKN)
		{
			return false;
		}
		if (!LIMACCIAOCK.Equals(FAGMGGJEEDO.LIMACCIAOCK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFGMHAGOFKL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IFGMHAGOFKL Clone()
	{
		return new IFGMHAGOFKL(this);
	}

	[DebuggerNonUserCode]
	public IFGMHAGOFKL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MBFMPGDLIKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MBFMPGDLIKN);
		}
		LIMACCIAOCK.WriteTo(PIDKCNDGKEF, DJELBMFMGAB);
	}

	[DebuggerNonUserCode]
	public IFGMHAGOFKL(IFGMHAGOFKL FAGMGGJEEDO)
		: this()
	{
		ICAEBIGDDCP = FAGMGGJEEDO.ICAEBIGDDCP;
		LIMACCIAOCK = FAGMGGJEEDO.LIMACCIAOCK.Clone();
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
				MBFMPGDLIKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LIMACCIAOCK.AddEntriesFrom(NJLELAOLJLP, DJELBMFMGAB);
				break;
			}
		}
	}
}
