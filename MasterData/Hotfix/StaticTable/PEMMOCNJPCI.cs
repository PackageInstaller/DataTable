using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PEMMOCNJPCI : global::LINLNMOMNGG<BBKEDJFEDDH>, IMessage<PEMMOCNJPCI>, IMessage, IEquatable<PEMMOCNJPCI>, IDeepCloneable<PEMMOCNJPCI>
{
	private static readonly MessageParser<PEMMOCNJPCI> MMNJJHHIGGP = new MessageParser<PEMMOCNJPCI>(() => new PEMMOCNJPCI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BBKEDJFEDDH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BBKEDJFEDDH.IDHIIDONIOL);

	private readonly RepeatedField<BBKEDJFEDDH> LOMMLHFDEBO = new RepeatedField<BBKEDJFEDDH>();

	[DebuggerNonUserCode]
	public static MessageParser<PEMMOCNJPCI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildIndividualrewardCReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BBKEDJFEDDH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PEMMOCNJPCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEMMOCNJPCI);
	}

	public override RepeatedField<BBKEDJFEDDH> GHMPEKMPECH()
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
	public PEMMOCNJPCI Clone()
	{
		return new PEMMOCNJPCI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PEMMOCNJPCI FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PEMMOCNJPCI(PEMMOCNJPCI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PEMMOCNJPCI()
	{
	}
}
