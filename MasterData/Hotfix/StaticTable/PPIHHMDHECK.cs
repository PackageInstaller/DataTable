using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PPIHHMDHECK : FNJFJGIKAEC, IMessage<PPIHHMDHECK>, IMessage, IEquatable<PPIHHMDHECK>, IDeepCloneable<PPIHHMDHECK>
{
	private static readonly MessageParser<PPIHHMDHECK> MMNJJHHIGGP = new MessageParser<PPIHHMDHECK>(() => new PPIHHMDHECK());

	public const int JKDIFLCEFCE = 1;

	private uint AJCAOLCPKLJ;

	public const int JJGPPMMHFDK = 2;

	private static readonly FieldCodec<uint> LFKBLEJCFAH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NHNGPKPODFG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PPIHHMDHECK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EKOGLCCPAPK => NHNGPKPODFG;

	[DebuggerNonUserCode]
	public PPIHHMDHECK Clone()
	{
		return new PPIHHMDHECK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PPIHHMDHECK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BDFOCHGIHLA != FAGMGGJEEDO.BDFOCHGIHLA)
		{
			return false;
		}
		if (!NHNGPKPODFG.Equals(FAGMGGJEEDO.NHNGPKPODFG))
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
	public PPIHHMDHECK(PPIHHMDHECK FAGMGGJEEDO)
		: this()
	{
		AJCAOLCPKLJ = FAGMGGJEEDO.AJCAOLCPKLJ;
		NHNGPKPODFG = FAGMGGJEEDO.NHNGPKPODFG.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BDFOCHGIHLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDFOCHGIHLA);
		}
		return num + NHNGPKPODFG.CalculateSize(LFKBLEJCFAH);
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
				BDFOCHGIHLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NHNGPKPODFG.AddEntriesFrom(NJLELAOLJLP, LFKBLEJCFAH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BDFOCHGIHLA != 0)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		return num ^ NHNGPKPODFG.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BDFOCHGIHLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BDFOCHGIHLA);
		}
		NHNGPKPODFG.WriteTo(PIDKCNDGKEF, LFKBLEJCFAH);
	}

	public override long GetID()
	{
		return BDFOCHGIHLA;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPIHHMDHECK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BDFOCHGIHLA != 0)
			{
				BDFOCHGIHLA = FAGMGGJEEDO.BDFOCHGIHLA;
			}
			NHNGPKPODFG.Add(FAGMGGJEEDO.NHNGPKPODFG);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPIHHMDHECK);
	}

	[DebuggerNonUserCode]
	public PPIHHMDHECK()
	{
	}
}
