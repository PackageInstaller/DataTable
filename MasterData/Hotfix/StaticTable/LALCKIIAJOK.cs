using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LALCKIIAJOK : FNJFJGIKAEC, IMessage<LALCKIIAJOK>, IMessage, IEquatable<LALCKIIAJOK>, IDeepCloneable<LALCKIIAJOK>
{
	private static readonly MessageParser<LALCKIIAJOK> MMNJJHHIGGP = new MessageParser<LALCKIIAJOK>(() => new LALCKIIAJOK());

	public const int LABAOGOIFGG = 1;

	private uint KJFHEAHKAEK;

	public const int BIMHMMKKKCK = 2;

	private static readonly FieldCodec<uint> KADKDDHKBLI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CJHNGMECLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LALCKIIAJOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameProtocolMainReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PFDDFEOEFNE
	{
		get
		{
			return KJFHEAHKAEK;
		}
		set
		{
			KJFHEAHKAEK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IMEGLDFKOOA => CJHNGMECLOM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PFDDFEOEFNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFDDFEOEFNE);
		}
		CJHNGMECLOM.WriteTo(PIDKCNDGKEF, KADKDDHKBLI);
	}

	[DebuggerNonUserCode]
	public LALCKIIAJOK Clone()
	{
		return new LALCKIIAJOK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LALCKIIAJOK);
	}

	public override long GetID()
	{
		return PFDDFEOEFNE;
	}

	[DebuggerNonUserCode]
	public bool Equals(LALCKIIAJOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFDDFEOEFNE != FAGMGGJEEDO.PFDDFEOEFNE)
		{
			return false;
		}
		if (!CJHNGMECLOM.Equals(FAGMGGJEEDO.CJHNGMECLOM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LALCKIIAJOK()
	{
	}

	[DebuggerNonUserCode]
	public LALCKIIAJOK(LALCKIIAJOK FAGMGGJEEDO)
		: this()
	{
		KJFHEAHKAEK = FAGMGGJEEDO.KJFHEAHKAEK;
		CJHNGMECLOM = FAGMGGJEEDO.CJHNGMECLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LALCKIIAJOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PFDDFEOEFNE != 0)
			{
				PFDDFEOEFNE = FAGMGGJEEDO.PFDDFEOEFNE;
			}
			CJHNGMECLOM.Add(FAGMGGJEEDO.CJHNGMECLOM);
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
				PFDDFEOEFNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				CJHNGMECLOM.AddEntriesFrom(NJLELAOLJLP, KADKDDHKBLI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PFDDFEOEFNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFDDFEOEFNE);
		}
		return num + CJHNGMECLOM.CalculateSize(KADKDDHKBLI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PFDDFEOEFNE != 0)
		{
			num ^= PFDDFEOEFNE.GetHashCode();
		}
		return num ^ CJHNGMECLOM.GetHashCode();
	}
}
