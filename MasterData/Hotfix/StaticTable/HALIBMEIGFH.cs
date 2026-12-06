using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HALIBMEIGFH : FNJFJGIKAEC, IMessage<HALIBMEIGFH>, IMessage, IEquatable<HALIBMEIGFH>, IDeepCloneable<HALIBMEIGFH>
{
	private static readonly MessageParser<HALIBMEIGFH> MMNJJHHIGGP = new MessageParser<HALIBMEIGFH>(() => new HALIBMEIGFH());

	public const int EKJEKMCIOOH = 1;

	private uint LIIHLGMNBHJ;

	public const int ACGHGLLJJJP = 2;

	private static readonly FieldCodec<uint> APKOEKLHBDG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LNHPJJNENCC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HALIBMEIGFH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitGroupComboReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PDMKPKOJOFD
	{
		get
		{
			return LIIHLGMNBHJ;
		}
		set
		{
			LIIHLGMNBHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CBNANIEIDMO => LNHPJJNENCC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HALIBMEIGFH);
	}

	public override long GetID()
	{
		return PDMKPKOJOFD;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PDMKPKOJOFD != 0)
		{
			num ^= PDMKPKOJOFD.GetHashCode();
		}
		return num ^ LNHPJJNENCC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HALIBMEIGFH(HALIBMEIGFH FAGMGGJEEDO)
		: this()
	{
		LIIHLGMNBHJ = FAGMGGJEEDO.LIIHLGMNBHJ;
		LNHPJJNENCC = FAGMGGJEEDO.LNHPJJNENCC.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(HALIBMEIGFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PDMKPKOJOFD != FAGMGGJEEDO.PDMKPKOJOFD)
		{
			return false;
		}
		if (!LNHPJJNENCC.Equals(FAGMGGJEEDO.LNHPJJNENCC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PDMKPKOJOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDMKPKOJOFD);
		}
		return num + LNHPJJNENCC.CalculateSize(APKOEKLHBDG);
	}

	[DebuggerNonUserCode]
	public HALIBMEIGFH Clone()
	{
		return new HALIBMEIGFH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HALIBMEIGFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PDMKPKOJOFD != 0)
			{
				PDMKPKOJOFD = FAGMGGJEEDO.PDMKPKOJOFD;
			}
			LNHPJJNENCC.Add(FAGMGGJEEDO.LNHPJJNENCC);
		}
	}

	[DebuggerNonUserCode]
	public HALIBMEIGFH()
	{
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
				PDMKPKOJOFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LNHPJJNENCC.AddEntriesFrom(NJLELAOLJLP, APKOEKLHBDG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PDMKPKOJOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PDMKPKOJOFD);
		}
		LNHPJJNENCC.WriteTo(PIDKCNDGKEF, APKOEKLHBDG);
	}
}
