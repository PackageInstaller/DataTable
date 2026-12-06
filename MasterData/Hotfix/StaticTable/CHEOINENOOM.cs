using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CHEOINENOOM : FNJFJGIKAEC, IMessage<CHEOINENOOM>, IMessage, IEquatable<CHEOINENOOM>, IDeepCloneable<CHEOINENOOM>
{
	private static readonly MessageParser<CHEOINENOOM> MMNJJHHIGGP = new MessageParser<CHEOINENOOM>(() => new CHEOINENOOM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EIDGEMGLAKN = 2;

	private static readonly MapField<uint, uint>.Codec AGFJEKKJALC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> GIGDPMDIGPJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CHEOINENOOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormGeneralReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> EMIOMIDCLOK => GIGDPMDIGPJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> CFPCCLPKFNF => EMIOMIDCLOK;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CHEOINENOOM(CHEOINENOOM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GIGDPMDIGPJ = FAGMGGJEEDO.GIGDPMDIGPJ.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CHEOINENOOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			GIGDPMDIGPJ.Add(FAGMGGJEEDO.GIGDPMDIGPJ);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ EMIOMIDCLOK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CHEOINENOOM Clone()
	{
		return new CHEOINENOOM(this);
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
			case 18u:
				GIGDPMDIGPJ.AddEntriesFrom(NJLELAOLJLP, AGFJEKKJALC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHEOINENOOM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + GIGDPMDIGPJ.CalculateSize(AGFJEKKJALC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		GIGDPMDIGPJ.WriteTo(PIDKCNDGKEF, AGFJEKKJALC);
	}

	[DebuggerNonUserCode]
	public CHEOINENOOM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CHEOINENOOM FAGMGGJEEDO)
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
		if (!EMIOMIDCLOK.Equals(FAGMGGJEEDO.EMIOMIDCLOK))
		{
			return false;
		}
		return true;
	}
}
