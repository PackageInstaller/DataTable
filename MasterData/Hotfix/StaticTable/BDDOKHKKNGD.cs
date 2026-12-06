using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BDDOKHKKNGD : global::LINLNMOMNGG<OMCLJJJOAIM>, IMessage<BDDOKHKKNGD>, IMessage, IEquatable<BDDOKHKKNGD>, IDeepCloneable<BDDOKHKKNGD>
{
	private static readonly MessageParser<BDDOKHKKNGD> MMNJJHHIGGP = new MessageParser<BDDOKHKKNGD>(() => new BDDOKHKKNGD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OMCLJJJOAIM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OMCLJJJOAIM.IDHIIDONIOL);

	private readonly RepeatedField<OMCLJJJOAIM> LOMMLHFDEBO = new RepeatedField<OMCLJJJOAIM>();

	[DebuggerNonUserCode]
	public static MessageParser<BDDOKHKKNGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTaskNodeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OMCLJJJOAIM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<OMCLJJJOAIM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BDDOKHKKNGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BDDOKHKKNGD FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDDOKHKKNGD);
	}

	[DebuggerNonUserCode]
	public BDDOKHKKNGD()
	{
	}

	[DebuggerNonUserCode]
	public BDDOKHKKNGD Clone()
	{
		return new BDDOKHKKNGD(this);
	}

	[DebuggerNonUserCode]
	public BDDOKHKKNGD(BDDOKHKKNGD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public override string ToString()
	{
		return string.Empty;
	}
}
