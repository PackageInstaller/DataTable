using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OHEEHDILKCE : FNJFJGIKAEC, IMessage<OHEEHDILKCE>, IMessage, IEquatable<OHEEHDILKCE>, IDeepCloneable<OHEEHDILKCE>
{
	private static readonly MessageParser<OHEEHDILKCE> MMNJJHHIGGP = new MessageParser<OHEEHDILKCE>(() => new OHEEHDILKCE());

	public const int BIMHMMKKKCK = 1;

	private uint CJHNGMECLOM;

	public const int ONDBDMNBJLM = 2;

	private static readonly FieldCodec<uint> PFHLBPAOFLG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KJNLHPJOIAL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OHEEHDILKCE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameProtocolEffectReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IMEGLDFKOOA
	{
		get
		{
			return CJHNGMECLOM;
		}
		set
		{
			CJHNGMECLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GIJACPNFDLI => KJNLHPJOIAL;

	[DebuggerNonUserCode]
	public OHEEHDILKCE()
	{
	}

	public override long GetID()
	{
		return IMEGLDFKOOA;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IMEGLDFKOOA != 0)
		{
			num ^= IMEGLDFKOOA.GetHashCode();
		}
		return num ^ KJNLHPJOIAL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IMEGLDFKOOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IMEGLDFKOOA);
		}
		KJNLHPJOIAL.WriteTo(PIDKCNDGKEF, PFHLBPAOFLG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IMEGLDFKOOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMEGLDFKOOA);
		}
		return num + KJNLHPJOIAL.CalculateSize(PFHLBPAOFLG);
	}

	[DebuggerNonUserCode]
	public bool Equals(OHEEHDILKCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IMEGLDFKOOA != FAGMGGJEEDO.IMEGLDFKOOA)
		{
			return false;
		}
		if (!KJNLHPJOIAL.Equals(FAGMGGJEEDO.KJNLHPJOIAL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OHEEHDILKCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IMEGLDFKOOA != 0)
			{
				IMEGLDFKOOA = FAGMGGJEEDO.IMEGLDFKOOA;
			}
			KJNLHPJOIAL.Add(FAGMGGJEEDO.KJNLHPJOIAL);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OHEEHDILKCE(OHEEHDILKCE FAGMGGJEEDO)
		: this()
	{
		CJHNGMECLOM = FAGMGGJEEDO.CJHNGMECLOM;
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL.Clone();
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
				IMEGLDFKOOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				KJNLHPJOIAL.AddEntriesFrom(NJLELAOLJLP, PFHLBPAOFLG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHEEHDILKCE);
	}

	[DebuggerNonUserCode]
	public OHEEHDILKCE Clone()
	{
		return new OHEEHDILKCE(this);
	}
}
