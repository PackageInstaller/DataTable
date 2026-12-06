using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFFBNCHFBGC : FNJFJGIKAEC, IMessage<OFFBNCHFBGC>, IMessage, IEquatable<OFFBNCHFBGC>, IDeepCloneable<OFFBNCHFBGC>
{
	private static readonly MessageParser<OFFBNCHFBGC> MMNJJHHIGGP = new MessageParser<OFFBNCHFBGC>(() => new OFFBNCHFBGC());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int LKBJIOKHGDL = 2;

	private static readonly FieldCodec<uint> DOOHGHFFNBB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FEAGPJOMFEL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OFFBNCHFBGC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMessageboardReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OHNMMOEDKCL => FEAGPJOMFEL;

	[DebuggerNonUserCode]
	public OFFBNCHFBGC(OFFBNCHFBGC FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		FEAGPJOMFEL = FAGMGGJEEDO.FEAGPJOMFEL.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFFBNCHFBGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			FEAGPJOMFEL.Add(FAGMGGJEEDO.FEAGPJOMFEL);
		}
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FEAGPJOMFEL.AddEntriesFrom(NJLELAOLJLP, DOOHGHFFNBB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		return num ^ FEAGPJOMFEL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OFFBNCHFBGC Clone()
	{
		return new OFFBNCHFBGC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OFFBNCHFBGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!FEAGPJOMFEL.Equals(FAGMGGJEEDO.FEAGPJOMFEL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFFBNCHFBGC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		return num + FEAGPJOMFEL.CalculateSize(DOOHGHFFNBB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		FEAGPJOMFEL.WriteTo(PIDKCNDGKEF, DOOHGHFFNBB);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OFFBNCHFBGC()
	{
	}
}
