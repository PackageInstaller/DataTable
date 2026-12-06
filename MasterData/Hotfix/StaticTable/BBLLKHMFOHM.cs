using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BBLLKHMFOHM : FNJFJGIKAEC, IMessage<BBLLKHMFOHM>, IMessage, IEquatable<BBLLKHMFOHM>, IDeepCloneable<BBLLKHMFOHM>
{
	private static readonly MessageParser<BBLLKHMFOHM> MMNJJHHIGGP = new MessageParser<BBLLKHMFOHM>(() => new BBLLKHMFOHM());

	public const int DECGGIIJIKP = 1;

	private uint MOPJNFMDPEG;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BBLLKHMFOHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaClothesRewardReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IHFKPKKOAGP
	{
		get
		{
			return MOPJNFMDPEG;
		}
		set
		{
			MOPJNFMDPEG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public BBLLKHMFOHM(BBLLKHMFOHM FAGMGGJEEDO)
		: this()
	{
		MOPJNFMDPEG = FAGMGGJEEDO.MOPJNFMDPEG;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IHFKPKKOAGP != 0)
		{
			num ^= IHFKPKKOAGP.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BBLLKHMFOHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IHFKPKKOAGP != 0)
			{
				IHFKPKKOAGP = FAGMGGJEEDO.IHFKPKKOAGP;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public BBLLKHMFOHM Clone()
	{
		return new BBLLKHMFOHM(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IHFKPKKOAGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHFKPKKOAGP);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBLLKHMFOHM);
	}

	public override long GetID()
	{
		return IHFKPKKOAGP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IHFKPKKOAGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IHFKPKKOAGP);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BBLLKHMFOHM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BBLLKHMFOHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IHFKPKKOAGP != FAGMGGJEEDO.IHFKPKKOAGP)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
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
				IHFKPKKOAGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}
}
