using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EEMFDCBGFMC : global::LINLNMOMNGG<ENODAGAELMN>, IMessage<EEMFDCBGFMC>, IMessage, IEquatable<EEMFDCBGFMC>, IDeepCloneable<EEMFDCBGFMC>
{
	private static readonly MessageParser<EEMFDCBGFMC> MMNJJHHIGGP = new MessageParser<EEMFDCBGFMC>(() => new EEMFDCBGFMC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ENODAGAELMN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ENODAGAELMN.IDHIIDONIOL);

	private readonly RepeatedField<ENODAGAELMN> LOMMLHFDEBO = new RepeatedField<ENODAGAELMN>();

	[DebuggerNonUserCode]
	public static MessageParser<EEMFDCBGFMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMNgameDoodlejumpEnermyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ENODAGAELMN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EEMFDCBGFMC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EEMFDCBGFMC FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EEMFDCBGFMC);
	}

	public override RepeatedField<ENODAGAELMN> GHMPEKMPECH()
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
	public EEMFDCBGFMC(EEMFDCBGFMC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EEMFDCBGFMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EEMFDCBGFMC Clone()
	{
		return new EEMFDCBGFMC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
