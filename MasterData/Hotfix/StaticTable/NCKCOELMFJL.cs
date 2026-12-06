using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCKCOELMFJL : FNJFJGIKAEC, IMessage<NCKCOELMFJL>, IMessage, IEquatable<NCKCOELMFJL>, IDeepCloneable<NCKCOELMFJL>
{
	private static readonly MessageParser<NCKCOELMFJL> MMNJJHHIGGP = new MessageParser<NCKCOELMFJL>(() => new NCKCOELMFJL());

	public const int GPPAGIMFGCF = 1;

	private uint HIOLBIDDNIN;

	public const int ACGHGLLJJJP = 2;

	private static readonly FieldCodec<uint> APKOEKLHBDG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LNHPJJNENCC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NCKCOELMFJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LAFAKKGLMGN
	{
		get
		{
			return HIOLBIDDNIN;
		}
		set
		{
			HIOLBIDDNIN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CBNANIEIDMO => LNHPJJNENCC;

	[DebuggerNonUserCode]
	public bool Equals(NCKCOELMFJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LAFAKKGLMGN != FAGMGGJEEDO.LAFAKKGLMGN)
		{
			return false;
		}
		if (!LNHPJJNENCC.Equals(FAGMGGJEEDO.LNHPJJNENCC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NCKCOELMFJL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LAFAKKGLMGN != 0)
		{
			num ^= LAFAKKGLMGN.GetHashCode();
		}
		return num ^ LNHPJJNENCC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NCKCOELMFJL Clone()
	{
		return new NCKCOELMFJL(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LAFAKKGLMGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAFAKKGLMGN);
		}
		return num + LNHPJJNENCC.CalculateSize(APKOEKLHBDG);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCKCOELMFJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LAFAKKGLMGN != 0)
			{
				LAFAKKGLMGN = FAGMGGJEEDO.LAFAKKGLMGN;
			}
			LNHPJJNENCC.Add(FAGMGGJEEDO.LNHPJJNENCC);
		}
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
				LAFAKKGLMGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LNHPJJNENCC.AddEntriesFrom(NJLELAOLJLP, APKOEKLHBDG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCKCOELMFJL);
	}

	public override long GetID()
	{
		return LAFAKKGLMGN;
	}

	[DebuggerNonUserCode]
	public NCKCOELMFJL(NCKCOELMFJL FAGMGGJEEDO)
		: this()
	{
		HIOLBIDDNIN = FAGMGGJEEDO.HIOLBIDDNIN;
		LNHPJJNENCC = FAGMGGJEEDO.LNHPJJNENCC.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LAFAKKGLMGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LAFAKKGLMGN);
		}
		LNHPJJNENCC.WriteTo(PIDKCNDGKEF, APKOEKLHBDG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
