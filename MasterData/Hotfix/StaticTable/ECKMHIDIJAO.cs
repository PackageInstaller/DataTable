using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECKMHIDIJAO : FNJFJGIKAEC, IMessage<ECKMHIDIJAO>, IMessage, IEquatable<ECKMHIDIJAO>, IDeepCloneable<ECKMHIDIJAO>
{
	private static readonly MessageParser<ECKMHIDIJAO> MMNJJHHIGGP = new MessageParser<ECKMHIDIJAO>(() => new ECKMHIDIJAO());

	public const int HIMHCIKKMFC = 1;

	private int JLEAPKHJMFE;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ECKMHIDIJAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyShopAsideReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int CBNJDGIPEPA
	{
		get
		{
			return JLEAPKHJMFE;
		}
		set
		{
			JLEAPKHJMFE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBNJDGIPEPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(CBNJDGIPEPA);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBNJDGIPEPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CBNJDGIPEPA);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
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
				CBNJDGIPEPA = NJLELAOLJLP.ReadInt32();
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

	[DebuggerNonUserCode]
	public bool Equals(ECKMHIDIJAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBNJDGIPEPA != FAGMGGJEEDO.CBNJDGIPEPA)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return CBNJDGIPEPA;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECKMHIDIJAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBNJDGIPEPA != 0)
			{
				CBNJDGIPEPA = FAGMGGJEEDO.CBNJDGIPEPA;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBNJDGIPEPA != 0)
		{
			num ^= CBNJDGIPEPA.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ECKMHIDIJAO(ECKMHIDIJAO FAGMGGJEEDO)
		: this()
	{
		JLEAPKHJMFE = FAGMGGJEEDO.JLEAPKHJMFE;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public ECKMHIDIJAO Clone()
	{
		return new ECKMHIDIJAO(this);
	}

	[DebuggerNonUserCode]
	public ECKMHIDIJAO()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECKMHIDIJAO);
	}
}
