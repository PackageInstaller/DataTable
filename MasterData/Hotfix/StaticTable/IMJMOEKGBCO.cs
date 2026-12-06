using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IMJMOEKGBCO : FNJFJGIKAEC, IMessage<IMJMOEKGBCO>, IMessage, IEquatable<IMJMOEKGBCO>, IDeepCloneable<IMJMOEKGBCO>
{
	private static readonly MessageParser<IMJMOEKGBCO> MMNJJHHIGGP = new MessageParser<IMJMOEKGBCO>(() => new IMJMOEKGBCO());

	public const int BGNDCMLAJKG = 1;

	private uint GOOMFKNPAGK;

	public const int BPGHPFIOLFJ = 2;

	private static readonly FieldCodec<uint> NNBIAFLINMO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BLGFJPIEIEI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IMJMOEKGBCO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySpotLocationReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KNKCLHLNLGG
	{
		get
		{
			return GOOMFKNPAGK;
		}
		set
		{
			GOOMFKNPAGK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IEFEGJGGKMH => BLGFJPIEIEI;

	[DebuggerNonUserCode]
	public IMJMOEKGBCO(IMJMOEKGBCO FAGMGGJEEDO)
		: this()
	{
		GOOMFKNPAGK = FAGMGGJEEDO.GOOMFKNPAGK;
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KNKCLHLNLGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNKCLHLNLGG);
		}
		return num + BLGFJPIEIEI.CalculateSize(NNBIAFLINMO);
	}

	[DebuggerNonUserCode]
	public IMJMOEKGBCO()
	{
	}

	[DebuggerNonUserCode]
	public IMJMOEKGBCO Clone()
	{
		return new IMJMOEKGBCO(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IMJMOEKGBCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KNKCLHLNLGG != 0)
			{
				KNKCLHLNLGG = FAGMGGJEEDO.KNKCLHLNLGG;
			}
			BLGFJPIEIEI.Add(FAGMGGJEEDO.BLGFJPIEIEI);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KNKCLHLNLGG != 0)
		{
			num ^= KNKCLHLNLGG.GetHashCode();
		}
		return num ^ BLGFJPIEIEI.GetHashCode();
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
				KNKCLHLNLGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BLGFJPIEIEI.AddEntriesFrom(NJLELAOLJLP, NNBIAFLINMO);
				break;
			}
		}
	}

	public override long GetID()
	{
		return KNKCLHLNLGG;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMJMOEKGBCO);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KNKCLHLNLGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KNKCLHLNLGG);
		}
		BLGFJPIEIEI.WriteTo(PIDKCNDGKEF, NNBIAFLINMO);
	}

	[DebuggerNonUserCode]
	public bool Equals(IMJMOEKGBCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KNKCLHLNLGG != FAGMGGJEEDO.KNKCLHLNLGG)
		{
			return false;
		}
		if (!BLGFJPIEIEI.Equals(FAGMGGJEEDO.BLGFJPIEIEI))
		{
			return false;
		}
		return true;
	}
}
