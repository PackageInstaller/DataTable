using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ACPGIPAFMEK : FNJFJGIKAEC, IMessage<ACPGIPAFMEK>, IMessage, IEquatable<ACPGIPAFMEK>, IDeepCloneable<ACPGIPAFMEK>
{
	private static readonly MessageParser<ACPGIPAFMEK> MMNJJHHIGGP = new MessageParser<ACPGIPAFMEK>(() => new ACPGIPAFMEK());

	public const int EJHIGEIJKDK = 1;

	private uint BOLKGHMIINA;

	public const int ACGHGLLJJJP = 2;

	private static readonly FieldCodec<uint> APKOEKLHBDG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LNHPJJNENCC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ACPGIPAFMEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitThemeGrpReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GLDNBCBEKBC
	{
		get
		{
			return BOLKGHMIINA;
		}
		set
		{
			BOLKGHMIINA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CBNANIEIDMO => LNHPJJNENCC;

	[DebuggerNonUserCode]
	public void MergeFrom(ACPGIPAFMEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GLDNBCBEKBC != 0)
			{
				GLDNBCBEKBC = FAGMGGJEEDO.GLDNBCBEKBC;
			}
			LNHPJJNENCC.Add(FAGMGGJEEDO.LNHPJJNENCC);
		}
	}

	public override long GetID()
	{
		return GLDNBCBEKBC;
	}

	[DebuggerNonUserCode]
	public ACPGIPAFMEK Clone()
	{
		return new ACPGIPAFMEK(this);
	}

	[DebuggerNonUserCode]
	public ACPGIPAFMEK()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GLDNBCBEKBC != 0)
		{
			num ^= GLDNBCBEKBC.GetHashCode();
		}
		return num ^ LNHPJJNENCC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ACPGIPAFMEK(ACPGIPAFMEK FAGMGGJEEDO)
		: this()
	{
		BOLKGHMIINA = FAGMGGJEEDO.BOLKGHMIINA;
		LNHPJJNENCC = FAGMGGJEEDO.LNHPJJNENCC.Clone();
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
				GLDNBCBEKBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LNHPJJNENCC.AddEntriesFrom(NJLELAOLJLP, APKOEKLHBDG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GLDNBCBEKBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLDNBCBEKBC);
		}
		return num + LNHPJJNENCC.CalculateSize(APKOEKLHBDG);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ACPGIPAFMEK);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GLDNBCBEKBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GLDNBCBEKBC);
		}
		LNHPJJNENCC.WriteTo(PIDKCNDGKEF, APKOEKLHBDG);
	}

	[DebuggerNonUserCode]
	public bool Equals(ACPGIPAFMEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GLDNBCBEKBC != FAGMGGJEEDO.GLDNBCBEKBC)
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
