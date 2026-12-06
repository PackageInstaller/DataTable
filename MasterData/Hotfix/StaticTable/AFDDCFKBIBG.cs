using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AFDDCFKBIBG : FNJFJGIKAEC, IMessage<AFDDCFKBIBG>, IMessage, IEquatable<AFDDCFKBIBG>, IDeepCloneable<AFDDCFKBIBG>
{
	private static readonly MessageParser<AFDDCFKBIBG> MMNJJHHIGGP = new MessageParser<AFDDCFKBIBG>(() => new AFDDCFKBIBG());

	public const int ACGHGLLJJJP = 1;

	private uint LNHPJJNENCC;

	public const int BPGHPFIOLFJ = 2;

	private static readonly FieldCodec<uint> NNBIAFLINMO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BLGFJPIEIEI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<AFDDCFKBIBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitActionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CBNANIEIDMO
	{
		get
		{
			return LNHPJJNENCC;
		}
		set
		{
			LNHPJJNENCC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IEFEGJGGKMH => BLGFJPIEIEI;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBNANIEIDMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBNANIEIDMO);
		}
		return num + BLGFJPIEIEI.CalculateSize(NNBIAFLINMO);
	}

	[DebuggerNonUserCode]
	public AFDDCFKBIBG(AFDDCFKBIBG FAGMGGJEEDO)
		: this()
	{
		LNHPJJNENCC = FAGMGGJEEDO.LNHPJJNENCC;
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI.Clone();
	}

	[DebuggerNonUserCode]
	public AFDDCFKBIBG Clone()
	{
		return new AFDDCFKBIBG(this);
	}

	public override long GetID()
	{
		return CBNANIEIDMO;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBNANIEIDMO != 0)
		{
			num ^= CBNANIEIDMO.GetHashCode();
		}
		return num ^ BLGFJPIEIEI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(AFDDCFKBIBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBNANIEIDMO != FAGMGGJEEDO.CBNANIEIDMO)
		{
			return false;
		}
		if (!BLGFJPIEIEI.Equals(FAGMGGJEEDO.BLGFJPIEIEI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBNANIEIDMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBNANIEIDMO);
		}
		BLGFJPIEIEI.WriteTo(PIDKCNDGKEF, NNBIAFLINMO);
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
				CBNANIEIDMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BLGFJPIEIEI.AddEntriesFrom(NJLELAOLJLP, NNBIAFLINMO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AFDDCFKBIBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBNANIEIDMO != 0)
			{
				CBNANIEIDMO = FAGMGGJEEDO.CBNANIEIDMO;
			}
			BLGFJPIEIEI.Add(FAGMGGJEEDO.BLGFJPIEIEI);
		}
	}

	[DebuggerNonUserCode]
	public AFDDCFKBIBG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFDDCFKBIBG);
	}
}
