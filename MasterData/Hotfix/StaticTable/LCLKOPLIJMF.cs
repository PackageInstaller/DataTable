using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LCLKOPLIJMF : FNJFJGIKAEC, IMessage<LCLKOPLIJMF>, IMessage, IEquatable<LCLKOPLIJMF>, IDeepCloneable<LCLKOPLIJMF>
{
	private static readonly MessageParser<LCLKOPLIJMF> MMNJJHHIGGP = new MessageParser<LCLKOPLIJMF>(() => new LCLKOPLIJMF());

	public const int ALDEEKIPABG = 1;

	private int DKIANOJEEND;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LCLKOPLIJMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SummaryBaseReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int FMDKCDIEPOO
	{
		get
		{
			return DKIANOJEEND;
		}
		set
		{
			DKIANOJEEND = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FMDKCDIEPOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(FMDKCDIEPOO);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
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
				FMDKCDIEPOO = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCLKOPLIJMF);
	}

	[DebuggerNonUserCode]
	public bool Equals(LCLKOPLIJMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FMDKCDIEPOO != FAGMGGJEEDO.FMDKCDIEPOO)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (FMDKCDIEPOO != 0)
		{
			num ^= FMDKCDIEPOO.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LCLKOPLIJMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FMDKCDIEPOO != 0)
			{
				FMDKCDIEPOO = FAGMGGJEEDO.FMDKCDIEPOO;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	public override long GetID()
	{
		return FMDKCDIEPOO;
	}

	[DebuggerNonUserCode]
	public LCLKOPLIJMF(LCLKOPLIJMF FAGMGGJEEDO)
		: this()
	{
		DKIANOJEEND = FAGMGGJEEDO.DKIANOJEEND;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public LCLKOPLIJMF Clone()
	{
		return new LCLKOPLIJMF(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FMDKCDIEPOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FMDKCDIEPOO);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public LCLKOPLIJMF()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
