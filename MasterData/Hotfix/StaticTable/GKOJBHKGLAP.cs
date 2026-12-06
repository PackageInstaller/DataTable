using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GKOJBHKGLAP : FNJFJGIKAEC, IMessage<GKOJBHKGLAP>, IMessage, IEquatable<GKOJBHKGLAP>, IDeepCloneable<GKOJBHKGLAP>
{
	private static readonly MessageParser<GKOJBHKGLAP> MMNJJHHIGGP = new MessageParser<GKOJBHKGLAP>(() => new GKOJBHKGLAP());

	public const int OBOKMIDMNPG = 1;

	private uint FJLGPGPDEOK;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GKOJBHKGLAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeGunPoolReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NKIOECJDMFF
	{
		get
		{
			return FJLGPGPDEOK;
		}
		set
		{
			FJLGPGPDEOK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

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
				NKIOECJDMFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GKOJBHKGLAP Clone()
	{
		return new GKOJBHKGLAP(this);
	}

	public override long GetID()
	{
		return NKIOECJDMFF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKOJBHKGLAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NKIOECJDMFF != 0)
			{
				NKIOECJDMFF = FAGMGGJEEDO.NKIOECJDMFF;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public GKOJBHKGLAP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NKIOECJDMFF != 0)
		{
			num ^= NKIOECJDMFF.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(GKOJBHKGLAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NKIOECJDMFF != FAGMGGJEEDO.NKIOECJDMFF)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NKIOECJDMFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NKIOECJDMFF);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public GKOJBHKGLAP(GKOJBHKGLAP FAGMGGJEEDO)
		: this()
	{
		FJLGPGPDEOK = FAGMGGJEEDO.FJLGPGPDEOK;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKOJBHKGLAP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NKIOECJDMFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKIOECJDMFF);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
