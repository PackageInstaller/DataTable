using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NLNJCCLBEMC : FNJFJGIKAEC, IMessage<NLNJCCLBEMC>, IMessage, IEquatable<NLNJCCLBEMC>, IDeepCloneable<NLNJCCLBEMC>
{
	private static readonly MessageParser<NLNJCCLBEMC> MMNJJHHIGGP = new MessageParser<NLNJCCLBEMC>(() => new NLNJCCLBEMC());

	public const int HMJNJBEMLIA = 1;

	private uint HMOHOJJMDHK;

	public const int LPDMKABEHLJ = 2;

	private static readonly FieldCodec<uint> MNAIPCFIFFB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PPEKMLDDNND = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NLNJCCLBEMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterFileReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CANLHBDBIBC
	{
		get
		{
			return HMOHOJJMDHK;
		}
		set
		{
			HMOHOJJMDHK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMPKIALFHKL => PPEKMLDDNND;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CANLHBDBIBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CANLHBDBIBC);
		}
		PPEKMLDDNND.WriteTo(PIDKCNDGKEF, MNAIPCFIFFB);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLNJCCLBEMC);
	}

	[DebuggerNonUserCode]
	public NLNJCCLBEMC Clone()
	{
		return new NLNJCCLBEMC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLNJCCLBEMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CANLHBDBIBC != 0)
			{
				CANLHBDBIBC = FAGMGGJEEDO.CANLHBDBIBC;
			}
			PPEKMLDDNND.Add(FAGMGGJEEDO.PPEKMLDDNND);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CANLHBDBIBC != 0)
		{
			num ^= CANLHBDBIBC.GetHashCode();
		}
		return num ^ PPEKMLDDNND.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CANLHBDBIBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CANLHBDBIBC);
		}
		return num + PPEKMLDDNND.CalculateSize(MNAIPCFIFFB);
	}

	public override long GetID()
	{
		return CANLHBDBIBC;
	}

	[DebuggerNonUserCode]
	public NLNJCCLBEMC()
	{
	}

	[DebuggerNonUserCode]
	public NLNJCCLBEMC(NLNJCCLBEMC FAGMGGJEEDO)
		: this()
	{
		HMOHOJJMDHK = FAGMGGJEEDO.HMOHOJJMDHK;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND.Clone();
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
				CANLHBDBIBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PPEKMLDDNND.AddEntriesFrom(NJLELAOLJLP, MNAIPCFIFFB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NLNJCCLBEMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CANLHBDBIBC != FAGMGGJEEDO.CANLHBDBIBC)
		{
			return false;
		}
		if (!PPEKMLDDNND.Equals(FAGMGGJEEDO.PPEKMLDDNND))
		{
			return false;
		}
		return true;
	}
}
