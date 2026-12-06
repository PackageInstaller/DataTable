using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DACLJHKBJAB : FNJFJGIKAEC, IMessage<DACLJHKBJAB>, IMessage, IEquatable<DACLJHKBJAB>, IDeepCloneable<DACLJHKBJAB>
{
	private static readonly MessageParser<DACLJHKBJAB> MMNJJHHIGGP = new MessageParser<DACLJHKBJAB>(() => new DACLJHKBJAB());

	public const int MPHAKEKDLKF = 1;

	private uint NDENKBKHNPD;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DACLJHKBJAB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarStoryByDateReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MGKLKPAPDAB
	{
		get
		{
			return NDENKBKHNPD;
		}
		set
		{
			NDENKBKHNPD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DACLJHKBJAB Clone()
	{
		return new DACLJHKBJAB(this);
	}

	public override long GetID()
	{
		return MGKLKPAPDAB;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MGKLKPAPDAB != 0)
		{
			num ^= MGKLKPAPDAB.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DACLJHKBJAB(DACLJHKBJAB FAGMGGJEEDO)
		: this()
	{
		NDENKBKHNPD = FAGMGGJEEDO.NDENKBKHNPD;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DACLJHKBJAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MGKLKPAPDAB != 0)
			{
				MGKLKPAPDAB = FAGMGGJEEDO.MGKLKPAPDAB;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DACLJHKBJAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MGKLKPAPDAB != FAGMGGJEEDO.MGKLKPAPDAB)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DACLJHKBJAB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MGKLKPAPDAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MGKLKPAPDAB);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public DACLJHKBJAB()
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
				MGKLKPAPDAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MGKLKPAPDAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGKLKPAPDAB);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
