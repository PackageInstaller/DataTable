using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GHLAHDLMIHB : FNJFJGIKAEC, IMessage<GHLAHDLMIHB>, IMessage, IEquatable<GHLAHDLMIHB>, IDeepCloneable<GHLAHDLMIHB>
{
	private static readonly MessageParser<GHLAHDLMIHB> MMNJJHHIGGP = new MessageParser<GHLAHDLMIHB>(() => new GHLAHDLMIHB());

	public const int NFBHPDONBAM = 1;

	private uint FFLDBEDAGMJ;

	public const int GPPAGIMFGCF = 2;

	private static readonly FieldCodec<uint> DOPHGJLCIOJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HIOLBIDDNIN = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GHLAHDLMIHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitGroupReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GCMHBFDIFJP
	{
		get
		{
			return FFLDBEDAGMJ;
		}
		set
		{
			FFLDBEDAGMJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LAFAKKGLMGN => HIOLBIDDNIN;

	[DebuggerNonUserCode]
	public GHLAHDLMIHB()
	{
	}

	[DebuggerNonUserCode]
	public GHLAHDLMIHB Clone()
	{
		return new GHLAHDLMIHB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GCMHBFDIFJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCMHBFDIFJP);
		}
		return num + HIOLBIDDNIN.CalculateSize(DOPHGJLCIOJ);
	}

	[DebuggerNonUserCode]
	public GHLAHDLMIHB(GHLAHDLMIHB FAGMGGJEEDO)
		: this()
	{
		FFLDBEDAGMJ = FAGMGGJEEDO.FFLDBEDAGMJ;
		HIOLBIDDNIN = FAGMGGJEEDO.HIOLBIDDNIN.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GHLAHDLMIHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GCMHBFDIFJP != 0)
			{
				GCMHBFDIFJP = FAGMGGJEEDO.GCMHBFDIFJP;
			}
			HIOLBIDDNIN.Add(FAGMGGJEEDO.HIOLBIDDNIN);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GCMHBFDIFJP != 0)
		{
			num ^= GCMHBFDIFJP.GetHashCode();
		}
		return num ^ HIOLBIDDNIN.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(GHLAHDLMIHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GCMHBFDIFJP != FAGMGGJEEDO.GCMHBFDIFJP)
		{
			return false;
		}
		if (!HIOLBIDDNIN.Equals(FAGMGGJEEDO.HIOLBIDDNIN))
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
				GCMHBFDIFJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				HIOLBIDDNIN.AddEntriesFrom(NJLELAOLJLP, DOPHGJLCIOJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GCMHBFDIFJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GCMHBFDIFJP);
		}
		HIOLBIDDNIN.WriteTo(PIDKCNDGKEF, DOPHGJLCIOJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHLAHDLMIHB);
	}

	public override long GetID()
	{
		return GCMHBFDIFJP;
	}
}
