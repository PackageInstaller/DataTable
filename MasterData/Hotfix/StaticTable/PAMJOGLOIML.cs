using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PAMJOGLOIML : global::LINLNMOMNGG<LEHLFIHMDPK>, IMessage<PAMJOGLOIML>, IMessage, IEquatable<PAMJOGLOIML>, IDeepCloneable<PAMJOGLOIML>
{
	private static readonly MessageParser<PAMJOGLOIML> MMNJJHHIGGP = new MessageParser<PAMJOGLOIML>(() => new PAMJOGLOIML());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LEHLFIHMDPK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LEHLFIHMDPK.IDHIIDONIOL);

	private readonly RepeatedField<LEHLFIHMDPK> LOMMLHFDEBO = new RepeatedField<LEHLFIHMDPK>();

	[DebuggerNonUserCode]
	public static MessageParser<PAMJOGLOIML> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFurnitureReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LEHLFIHMDPK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PAMJOGLOIML()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PAMJOGLOIML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(PAMJOGLOIML FAGMGGJEEDO)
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
	public PAMJOGLOIML(PAMJOGLOIML FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PAMJOGLOIML Clone()
	{
		return new PAMJOGLOIML(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PAMJOGLOIML);
	}

	public override RepeatedField<LEHLFIHMDPK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
