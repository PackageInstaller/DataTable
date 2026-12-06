using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PMONILPBMEA : FNJFJGIKAEC, IMessage<PMONILPBMEA>, IMessage, IEquatable<PMONILPBMEA>, IDeepCloneable<PMONILPBMEA>
{
	private static readonly MessageParser<PMONILPBMEA> MMNJJHHIGGP = new MessageParser<PMONILPBMEA>(() => new PMONILPBMEA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MFFGODJAFJK = 2;

	private static readonly FieldCodec<uint> DEDKHBGIHAO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CJKFGDENIMA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PMONILPBMEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiChooseTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> IGPFKLFJLLB => CJKFGDENIMA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> PIDPCOGGPBA => IGPFKLFJLLB;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ CJKFGDENIMA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		CJKFGDENIMA.WriteTo(PIDKCNDGKEF, DEDKHBGIHAO);
	}

	[DebuggerNonUserCode]
	public bool Equals(PMONILPBMEA FAGMGGJEEDO)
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
		if (!CJKFGDENIMA.Equals(FAGMGGJEEDO.CJKFGDENIMA))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PMONILPBMEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			CJKFGDENIMA.Add(FAGMGGJEEDO.CJKFGDENIMA);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + CJKFGDENIMA.CalculateSize(DEDKHBGIHAO);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMONILPBMEA);
	}

	[DebuggerNonUserCode]
	public PMONILPBMEA(PMONILPBMEA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CJKFGDENIMA = FAGMGGJEEDO.CJKFGDENIMA.Clone();
	}

	[DebuggerNonUserCode]
	public PMONILPBMEA()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				CJKFGDENIMA.AddEntriesFrom(NJLELAOLJLP, DEDKHBGIHAO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PMONILPBMEA Clone()
	{
		return new PMONILPBMEA(this);
	}
}
