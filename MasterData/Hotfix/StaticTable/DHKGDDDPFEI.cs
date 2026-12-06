using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHKGDDDPFEI : FNJFJGIKAEC, IMessage<DHKGDDDPFEI>, IMessage, IEquatable<DHKGDDDPFEI>, IDeepCloneable<DHKGDDDPFEI>
{
	private static readonly MessageParser<DHKGDDDPFEI> MMNJJHHIGGP = new MessageParser<DHKGDDDPFEI>(() => new DHKGDDDPFEI());

	public const int ONHKJLNBIKB = 1;

	private uint NCJDIALEBIA;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DHKGDDDPFEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SlgTimelineReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CLKPPOONIGL
	{
		get
		{
			return NCJDIALEBIA;
		}
		set
		{
			NCJDIALEBIA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	public override long GetID()
	{
		return CLKPPOONIGL;
	}

	[DebuggerNonUserCode]
	public bool Equals(DHKGDDDPFEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CLKPPOONIGL != FAGMGGJEEDO.CLKPPOONIGL)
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
	public DHKGDDDPFEI(DHKGDDDPFEI FAGMGGJEEDO)
		: this()
	{
		NCJDIALEBIA = FAGMGGJEEDO.NCJDIALEBIA;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CLKPPOONIGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CLKPPOONIGL);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public DHKGDDDPFEI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHKGDDDPFEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CLKPPOONIGL != 0)
			{
				CLKPPOONIGL = FAGMGGJEEDO.CLKPPOONIGL;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public DHKGDDDPFEI Clone()
	{
		return new DHKGDDDPFEI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CLKPPOONIGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CLKPPOONIGL);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHKGDDDPFEI);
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
				CLKPPOONIGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CLKPPOONIGL != 0)
		{
			num ^= CLKPPOONIGL.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
