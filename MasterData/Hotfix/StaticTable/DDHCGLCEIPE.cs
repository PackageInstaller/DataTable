using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DDHCGLCEIPE : FNJFJGIKAEC, IMessage<DDHCGLCEIPE>, IMessage, IEquatable<DDHCGLCEIPE>, IDeepCloneable<DDHCGLCEIPE>
{
	private static readonly MessageParser<DDHCGLCEIPE> MMNJJHHIGGP = new MessageParser<DDHCGLCEIPE>(() => new DDHCGLCEIPE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AOJIKAFHBCM = 2;

	private static readonly FieldCodec<uint> GDAKIMNLIJP = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MINJCIAFGBP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DDHCGLCEIPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> FCCAHKPPJDL => MINJCIAFGBP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> ODDHKLOBNFE => FCCAHKPPJDL;

	[DebuggerNonUserCode]
	public DDHCGLCEIPE Clone()
	{
		return new DDHCGLCEIPE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDHCGLCEIPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			MINJCIAFGBP.Add(FAGMGGJEEDO.MINJCIAFGBP);
		}
	}

	[DebuggerNonUserCode]
	public DDHCGLCEIPE(DDHCGLCEIPE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MINJCIAFGBP = FAGMGGJEEDO.MINJCIAFGBP.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(DDHCGLCEIPE FAGMGGJEEDO)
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
		if (!MINJCIAFGBP.Equals(FAGMGGJEEDO.MINJCIAFGBP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ MINJCIAFGBP.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + MINJCIAFGBP.CalculateSize(GDAKIMNLIJP);
	}

	[DebuggerNonUserCode]
	public DDHCGLCEIPE()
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				MINJCIAFGBP.AddEntriesFrom(NJLELAOLJLP, GDAKIMNLIJP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		MINJCIAFGBP.WriteTo(PIDKCNDGKEF, GDAKIMNLIJP);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDHCGLCEIPE);
	}
}
