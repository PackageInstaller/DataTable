using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDOCKFEFFNH : FNJFJGIKAEC, IMessage<KDOCKFEFFNH>, IMessage, IEquatable<KDOCKFEFFNH>, IDeepCloneable<KDOCKFEFFNH>
{
	private static readonly MessageParser<KDOCKFEFFNH> MMNJJHHIGGP = new MessageParser<KDOCKFEFFNH>(() => new KDOCKFEFFNH());

	public const int ADOMIMJPHNE = 1;

	private int FOAMBMDHMOD;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<int> KDIKPJJACML = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> NAJBBPEDLOM = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<KDOCKFEFFNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspVoiceReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int CIABAKDFDMN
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
	public RepeatedField<int> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDOCKFEFFNH);
	}

	[DebuggerNonUserCode]
	public KDOCKFEFFNH()
	{
	}

	public override long GetID()
	{
		return CIABAKDFDMN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CIABAKDFDMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CIABAKDFDMN);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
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
				CIABAKDFDMN = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KDOCKFEFFNH(KDOCKFEFFNH FAGMGGJEEDO)
		: this()
	{
		FOAMBMDHMOD = FAGMGGJEEDO.FOAMBMDHMOD;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public KDOCKFEFFNH Clone()
	{
		return new KDOCKFEFFNH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDOCKFEFFNH FAGMGGJEEDO)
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
	public bool Equals(KDOCKFEFFNH FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CIABAKDFDMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(CIABAKDFDMN);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}
}
