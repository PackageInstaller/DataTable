using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONBANJHMGNC : FNJFJGIKAEC, IMessage<ONBANJHMGNC>, IMessage, IEquatable<ONBANJHMGNC>, IDeepCloneable<ONBANJHMGNC>
{
	private static readonly MessageParser<ONBANJHMGNC> MMNJJHHIGGP = new MessageParser<ONBANJHMGNC>(() => new ONBANJHMGNC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ABHKBLDEMAC = 2;

	private static readonly FieldCodec<uint> BDBAKCNCGNP = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FEHLMJCDMMC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ONBANJHMGNC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueShopPlanReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> NIBJHALEPAG => FEHLMJCDMMC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> FCJAIGEAMOD => NIBJHALEPAG;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		FEHLMJCDMMC.WriteTo(PIDKCNDGKEF, BDBAKCNCGNP);
	}

	[DebuggerNonUserCode]
	public ONBANJHMGNC Clone()
	{
		return new ONBANJHMGNC(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONBANJHMGNC);
	}

	[DebuggerNonUserCode]
	public ONBANJHMGNC()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ FEHLMJCDMMC.GetHashCode();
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
				FEHLMJCDMMC.AddEntriesFrom(NJLELAOLJLP, BDBAKCNCGNP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ONBANJHMGNC(ONBANJHMGNC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FEHLMJCDMMC = FAGMGGJEEDO.FEHLMJCDMMC.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ONBANJHMGNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			FEHLMJCDMMC.Add(FAGMGGJEEDO.FEHLMJCDMMC);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ONBANJHMGNC FAGMGGJEEDO)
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
		if (!FEHLMJCDMMC.Equals(FAGMGGJEEDO.FEHLMJCDMMC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + FEHLMJCDMMC.CalculateSize(BDBAKCNCGNP);
	}
}
