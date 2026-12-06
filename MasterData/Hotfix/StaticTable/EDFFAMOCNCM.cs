using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EDFFAMOCNCM : FNJFJGIKAEC, IMessage<EDFFAMOCNCM>, IMessage, IEquatable<EDFFAMOCNCM>, IDeepCloneable<EDFFAMOCNCM>
{
	private static readonly MessageParser<EDFFAMOCNCM> MMNJJHHIGGP = new MessageParser<EDFFAMOCNCM>(() => new EDFFAMOCNCM());

	public const int LPGBBNAJJDI = 1;

	private uint GHGICCKKGLJ;

	public const int ACGHGLLJJJP = 2;

	private static readonly FieldCodec<uint> APKOEKLHBDG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LNHPJJNENCC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EDFFAMOCNCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitSubReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PPOMIMKADIJ
	{
		get
		{
			return GHGICCKKGLJ;
		}
		set
		{
			GHGICCKKGLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CBNANIEIDMO => LNHPJJNENCC;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PPOMIMKADIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PPOMIMKADIJ);
		}
		LNHPJJNENCC.WriteTo(PIDKCNDGKEF, APKOEKLHBDG);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDFFAMOCNCM);
	}

	[DebuggerNonUserCode]
	public EDFFAMOCNCM()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PPOMIMKADIJ != 0)
		{
			num ^= PPOMIMKADIJ.GetHashCode();
		}
		return num ^ LNHPJJNENCC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EDFFAMOCNCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PPOMIMKADIJ != 0)
			{
				PPOMIMKADIJ = FAGMGGJEEDO.PPOMIMKADIJ;
			}
			LNHPJJNENCC.Add(FAGMGGJEEDO.LNHPJJNENCC);
		}
	}

	[DebuggerNonUserCode]
	public EDFFAMOCNCM Clone()
	{
		return new EDFFAMOCNCM(this);
	}

	[DebuggerNonUserCode]
	public EDFFAMOCNCM(EDFFAMOCNCM FAGMGGJEEDO)
		: this()
	{
		GHGICCKKGLJ = FAGMGGJEEDO.GHGICCKKGLJ;
		LNHPJJNENCC = FAGMGGJEEDO.LNHPJJNENCC.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PPOMIMKADIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPOMIMKADIJ);
		}
		return num + LNHPJJNENCC.CalculateSize(APKOEKLHBDG);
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
				PPOMIMKADIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LNHPJJNENCC.AddEntriesFrom(NJLELAOLJLP, APKOEKLHBDG);
				break;
			}
		}
	}

	public override long GetID()
	{
		return PPOMIMKADIJ;
	}

	[DebuggerNonUserCode]
	public bool Equals(EDFFAMOCNCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PPOMIMKADIJ != FAGMGGJEEDO.PPOMIMKADIJ)
		{
			return false;
		}
		if (!LNHPJJNENCC.Equals(FAGMGGJEEDO.LNHPJJNENCC))
		{
			return false;
		}
		return true;
	}
}
