using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BAGIHBPBGEH : FNJFJGIKAEC, IMessage<BAGIHBPBGEH>, IMessage, IEquatable<BAGIHBPBGEH>, IDeepCloneable<BAGIHBPBGEH>
{
	private static readonly MessageParser<BAGIHBPBGEH> MMNJJHHIGGP = new MessageParser<BAGIHBPBGEH>(() => new BAGIHBPBGEH());

	public const int CJMJADBIMLB = 1;

	private uint HNFIOKBPHLB;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BAGIHBPBGEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzActivityPhaseReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LLEPEHNGJIM
	{
		get
		{
			return HNFIOKBPHLB;
		}
		set
		{
			HNFIOKBPHLB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LLEPEHNGJIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLEPEHNGJIM);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LLEPEHNGJIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LLEPEHNGJIM);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(BAGIHBPBGEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LLEPEHNGJIM != FAGMGGJEEDO.LLEPEHNGJIM)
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
				LLEPEHNGJIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BAGIHBPBGEH(BAGIHBPBGEH FAGMGGJEEDO)
		: this()
	{
		HNFIOKBPHLB = FAGMGGJEEDO.HNFIOKBPHLB;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BAGIHBPBGEH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LLEPEHNGJIM != 0)
		{
			num ^= LLEPEHNGJIM.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BAGIHBPBGEH()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return LLEPEHNGJIM;
	}

	[DebuggerNonUserCode]
	public BAGIHBPBGEH Clone()
	{
		return new BAGIHBPBGEH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BAGIHBPBGEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LLEPEHNGJIM != 0)
			{
				LLEPEHNGJIM = FAGMGGJEEDO.LLEPEHNGJIM;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}
}
