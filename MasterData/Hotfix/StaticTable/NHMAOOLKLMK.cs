using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NHMAOOLKLMK : FNJFJGIKAEC, IMessage<NHMAOOLKLMK>, IMessage, IEquatable<NHMAOOLKLMK>, IDeepCloneable<NHMAOOLKLMK>
{
	private static readonly MessageParser<NHMAOOLKLMK> MMNJJHHIGGP = new MessageParser<NHMAOOLKLMK>(() => new NHMAOOLKLMK());

	public const int ADOMIMJPHNE = 1;

	private uint FOAMBMDHMOD;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NHMAOOLKLMK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponStarReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CIABAKDFDMN
	{
		get
		{
			return FOAMBMDHMOD;
		}
		set
		{
			FOAMBMDHMOD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CIABAKDFDMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIABAKDFDMN);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NHMAOOLKLMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CIABAKDFDMN != 0)
			{
				CIABAKDFDMN = FAGMGGJEEDO.CIABAKDFDMN;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CIABAKDFDMN != 0)
		{
			num ^= CIABAKDFDMN.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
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
				CIABAKDFDMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return CIABAKDFDMN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CIABAKDFDMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CIABAKDFDMN);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHMAOOLKLMK);
	}

	[DebuggerNonUserCode]
	public bool Equals(NHMAOOLKLMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CIABAKDFDMN != FAGMGGJEEDO.CIABAKDFDMN)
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
	public NHMAOOLKLMK(NHMAOOLKLMK FAGMGGJEEDO)
		: this()
	{
		FOAMBMDHMOD = FAGMGGJEEDO.FOAMBMDHMOD;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public NHMAOOLKLMK Clone()
	{
		return new NHMAOOLKLMK(this);
	}

	[DebuggerNonUserCode]
	public NHMAOOLKLMK()
	{
	}
}
