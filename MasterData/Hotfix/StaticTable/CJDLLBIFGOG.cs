using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CJDLLBIFGOG : FNJFJGIKAEC, IMessage<CJDLLBIFGOG>, IMessage, IEquatable<CJDLLBIFGOG>, IDeepCloneable<CJDLLBIFGOG>
{
	private static readonly MessageParser<CJDLLBIFGOG> MMNJJHHIGGP = new MessageParser<CJDLLBIFGOG>(() => new CJDLLBIFGOG());

	public const int KOFDGMEODAN = 1;

	private uint AJFADCFMLEH;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CJDLLBIFGOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxTicketRaidReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LEIOBOKFGHM
	{
		get
		{
			return AJFADCFMLEH;
		}
		set
		{
			AJFADCFMLEH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJDLLBIFGOG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LEIOBOKFGHM != 0)
		{
			num ^= LEIOBOKFGHM.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	public override long GetID()
	{
		return LEIOBOKFGHM;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LEIOBOKFGHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEIOBOKFGHM);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CJDLLBIFGOG(CJDLLBIFGOG FAGMGGJEEDO)
		: this()
	{
		AJFADCFMLEH = FAGMGGJEEDO.AJFADCFMLEH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
				LEIOBOKFGHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CJDLLBIFGOG Clone()
	{
		return new CJDLLBIFGOG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CJDLLBIFGOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LEIOBOKFGHM != FAGMGGJEEDO.LEIOBOKFGHM)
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
	public CJDLLBIFGOG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CJDLLBIFGOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LEIOBOKFGHM != 0)
			{
				LEIOBOKFGHM = FAGMGGJEEDO.LEIOBOKFGHM;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LEIOBOKFGHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LEIOBOKFGHM);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}
}
