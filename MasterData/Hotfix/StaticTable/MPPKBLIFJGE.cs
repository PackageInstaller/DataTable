using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MPPKBLIFJGE : FNJFJGIKAEC, IMessage<MPPKBLIFJGE>, IMessage, IEquatable<MPPKBLIFJGE>, IDeepCloneable<MPPKBLIFJGE>
{
	private static readonly MessageParser<MPPKBLIFJGE> MMNJJHHIGGP = new MessageParser<MPPKBLIFJGE>(() => new MPPKBLIFJGE());

	public const int FHJKBCIEDLG = 1;

	private uint CJHDCGMEFHH;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MPPKBLIFJGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GlobalTabReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MCEJNNKAPCH
	{
		get
		{
			return CJHDCGMEFHH;
		}
		set
		{
			CJHDCGMEFHH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MCEJNNKAPCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCEJNNKAPCH);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MCEJNNKAPCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCEJNNKAPCH);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public MPPKBLIFJGE(MPPKBLIFJGE FAGMGGJEEDO)
		: this()
	{
		CJHDCGMEFHH = FAGMGGJEEDO.CJHDCGMEFHH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(MPPKBLIFJGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCEJNNKAPCH != FAGMGGJEEDO.MCEJNNKAPCH)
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
				MCEJNNKAPCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MPPKBLIFJGE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MPPKBLIFJGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MCEJNNKAPCH != 0)
			{
				MCEJNNKAPCH = FAGMGGJEEDO.MCEJNNKAPCH;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	public override long GetID()
	{
		return MCEJNNKAPCH;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCEJNNKAPCH != 0)
		{
			num ^= MCEJNNKAPCH.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MPPKBLIFJGE Clone()
	{
		return new MPPKBLIFJGE(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPPKBLIFJGE);
	}
}
