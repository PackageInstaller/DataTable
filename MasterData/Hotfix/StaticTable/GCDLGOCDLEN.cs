using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GCDLGOCDLEN : global::LINLNMOMNGG<PGCFGCPGOCP>, IMessage<GCDLGOCDLEN>, IMessage, IEquatable<GCDLGOCDLEN>, IDeepCloneable<GCDLGOCDLEN>
{
	private static readonly MessageParser<GCDLGOCDLEN> MMNJJHHIGGP = new MessageParser<GCDLGOCDLEN>(() => new GCDLGOCDLEN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PGCFGCPGOCP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PGCFGCPGOCP.IDHIIDONIOL);

	private readonly RepeatedField<PGCFGCPGOCP> LOMMLHFDEBO = new RepeatedField<PGCFGCPGOCP>();

	[DebuggerNonUserCode]
	public static MessageParser<GCDLGOCDLEN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyHandmadeGiftListReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PGCFGCPGOCP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCDLGOCDLEN);
	}

	[DebuggerNonUserCode]
	public bool Equals(GCDLGOCDLEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GCDLGOCDLEN()
	{
	}

	public override RepeatedField<PGCFGCPGOCP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GCDLGOCDLEN Clone()
	{
		return new GCDLGOCDLEN(this);
	}

	[DebuggerNonUserCode]
	public GCDLGOCDLEN(GCDLGOCDLEN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCDLGOCDLEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
