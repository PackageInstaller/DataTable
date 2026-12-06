using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AEOHJKHDFFI : FNJFJGIKAEC, IMessage<AEOHJKHDFFI>, IMessage, IEquatable<AEOHJKHDFFI>, IDeepCloneable<AEOHJKHDFFI>
{
	private static readonly MessageParser<AEOHJKHDFFI> MMNJJHHIGGP = new MessageParser<AEOHJKHDFFI>(() => new AEOHJKHDFFI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JGBKCDDACBN = 2;

	private static readonly FieldCodec<uint> MNOKOLELKJI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> IABHDFGEIKK = new RepeatedField<uint>();

	public const int ECANKDOGKNG = 3;

	private uint DLFEMIGOLEB;

	[DebuggerNonUserCode]
	public static MessageParser<AEOHJKHDFFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModFixReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OJCCLPHJJGB => IABHDFGEIKK;

	[DebuggerNonUserCode]
	public uint GPKIDEBDECK
	{
		get
		{
			return DLFEMIGOLEB;
		}
		set
		{
			DLFEMIGOLEB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> ICMBLMOGINJ => OJCCLPHJJGB;

	public uint FEILLKLMKAE => GPKIDEBDECK;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEOHJKHDFFI);
	}

	[DebuggerNonUserCode]
	public AEOHJKHDFFI(AEOHJKHDFFI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IABHDFGEIKK = FAGMGGJEEDO.IABHDFGEIKK.Clone();
		DLFEMIGOLEB = FAGMGGJEEDO.DLFEMIGOLEB;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += IABHDFGEIKK.CalculateSize(MNOKOLELKJI);
		if (GPKIDEBDECK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPKIDEBDECK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(AEOHJKHDFFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!IABHDFGEIKK.Equals(FAGMGGJEEDO.IABHDFGEIKK))
		{
			return false;
		}
		if (GPKIDEBDECK != FAGMGGJEEDO.GPKIDEBDECK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AEOHJKHDFFI Clone()
	{
		return new AEOHJKHDFFI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AEOHJKHDFFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			IABHDFGEIKK.Add(FAGMGGJEEDO.IABHDFGEIKK);
			if (FAGMGGJEEDO.GPKIDEBDECK != 0)
			{
				GPKIDEBDECK = FAGMGGJEEDO.GPKIDEBDECK;
			}
		}
	}

	[DebuggerNonUserCode]
	public AEOHJKHDFFI()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= IABHDFGEIKK.GetHashCode();
		if (GPKIDEBDECK != 0)
		{
			num ^= GPKIDEBDECK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		IABHDFGEIKK.WriteTo(PIDKCNDGKEF, MNOKOLELKJI);
		if (GPKIDEBDECK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GPKIDEBDECK);
		}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				IABHDFGEIKK.AddEntriesFrom(NJLELAOLJLP, MNOKOLELKJI);
				break;
			case 24u:
				GPKIDEBDECK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
