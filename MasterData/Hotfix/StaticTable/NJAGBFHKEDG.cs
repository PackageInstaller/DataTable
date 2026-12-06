using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NJAGBFHKEDG : global::LINLNMOMNGG<KLELKDHAMPG>, IMessage<NJAGBFHKEDG>, IMessage, IEquatable<NJAGBFHKEDG>, IDeepCloneable<NJAGBFHKEDG>
{
	private static readonly MessageParser<NJAGBFHKEDG> MMNJJHHIGGP = new MessageParser<NJAGBFHKEDG>(() => new NJAGBFHKEDG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KLELKDHAMPG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KLELKDHAMPG.IDHIIDONIOL);

	private readonly RepeatedField<KLELKDHAMPG> LOMMLHFDEBO = new RepeatedField<KLELKDHAMPG>();

	[DebuggerNonUserCode]
	public static MessageParser<NJAGBFHKEDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossTicketPriceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KLELKDHAMPG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJAGBFHKEDG);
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
	public NJAGBFHKEDG()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(NJAGBFHKEDG FAGMGGJEEDO)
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
	public NJAGBFHKEDG Clone()
	{
		return new NJAGBFHKEDG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NJAGBFHKEDG FAGMGGJEEDO)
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

	public override RepeatedField<KLELKDHAMPG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NJAGBFHKEDG(NJAGBFHKEDG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
