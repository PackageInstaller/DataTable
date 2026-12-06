using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NEKFFAFLLPI : global::LINLNMOMNGG<LJBEOFKBICE>, IMessage<NEKFFAFLLPI>, IMessage, IEquatable<NEKFFAFLLPI>, IDeepCloneable<NEKFFAFLLPI>
{
	private static readonly MessageParser<NEKFFAFLLPI> MMNJJHHIGGP = new MessageParser<NEKFFAFLLPI>(() => new NEKFFAFLLPI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LJBEOFKBICE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LJBEOFKBICE.IDHIIDONIOL);

	private readonly RepeatedField<LJBEOFKBICE> LOMMLHFDEBO = new RepeatedField<LJBEOFKBICE>();

	[DebuggerNonUserCode]
	public static MessageParser<NEKFFAFLLPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CodehintReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LJBEOFKBICE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NEKFFAFLLPI Clone()
	{
		return new NEKFFAFLLPI(this);
	}

	[DebuggerNonUserCode]
	public NEKFFAFLLPI(NEKFFAFLLPI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NEKFFAFLLPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<LJBEOFKBICE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public NEKFFAFLLPI()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NEKFFAFLLPI);
	}

	[DebuggerNonUserCode]
	public bool Equals(NEKFFAFLLPI FAGMGGJEEDO)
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
}
