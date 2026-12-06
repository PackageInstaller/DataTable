using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AEFHAMENDDC : FNJFJGIKAEC, IMessage<AEFHAMENDDC>, IMessage, IEquatable<AEFHAMENDDC>, IDeepCloneable<AEFHAMENDDC>
{
	private static readonly MessageParser<AEFHAMENDDC> MMNJJHHIGGP = new MessageParser<AEFHAMENDDC>(() => new AEFHAMENDDC());

	public const int BBICGJAEEOJ = 1;

	private uint OOPCICFBGLO;

	public const int KONLBBJILLL = 2;

	private static readonly FieldCodec<uint> CFGKBOACDND = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NOFGHPGMGED = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<AEFHAMENDDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeAvatarReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OCJHLDHJBDC
	{
		get
		{
			return OOPCICFBGLO;
		}
		set
		{
			OOPCICFBGLO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMAPAFHFMIK => NOFGHPGMGED;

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
				OCJHLDHJBDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NOFGHPGMGED.AddEntriesFrom(NJLELAOLJLP, CFGKBOACDND);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEFHAMENDDC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OCJHLDHJBDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCJHLDHJBDC);
		}
		return num + NOFGHPGMGED.CalculateSize(CFGKBOACDND);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OCJHLDHJBDC != 0)
		{
			num ^= OCJHLDHJBDC.GetHashCode();
		}
		return num ^ NOFGHPGMGED.GetHashCode();
	}

	public override long GetID()
	{
		return OCJHLDHJBDC;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OCJHLDHJBDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OCJHLDHJBDC);
		}
		NOFGHPGMGED.WriteTo(PIDKCNDGKEF, CFGKBOACDND);
	}

	[DebuggerNonUserCode]
	public AEFHAMENDDC(AEFHAMENDDC FAGMGGJEEDO)
		: this()
	{
		OOPCICFBGLO = FAGMGGJEEDO.OOPCICFBGLO;
		NOFGHPGMGED = FAGMGGJEEDO.NOFGHPGMGED.Clone();
	}

	[DebuggerNonUserCode]
	public AEFHAMENDDC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AEFHAMENDDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OCJHLDHJBDC != FAGMGGJEEDO.OCJHLDHJBDC)
		{
			return false;
		}
		if (!NOFGHPGMGED.Equals(FAGMGGJEEDO.NOFGHPGMGED))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AEFHAMENDDC Clone()
	{
		return new AEFHAMENDDC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AEFHAMENDDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OCJHLDHJBDC != 0)
			{
				OCJHLDHJBDC = FAGMGGJEEDO.OCJHLDHJBDC;
			}
			NOFGHPGMGED.Add(FAGMGGJEEDO.NOFGHPGMGED);
		}
	}
}
