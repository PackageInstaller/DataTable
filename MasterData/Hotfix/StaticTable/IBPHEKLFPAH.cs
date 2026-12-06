using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBPHEKLFPAH : global::LINLNMOMNGG<IBMJNGGPBFA>, IMessage<IBPHEKLFPAH>, IMessage, IEquatable<IBPHEKLFPAH>, IDeepCloneable<IBPHEKLFPAH>
{
	private static readonly MessageParser<IBPHEKLFPAH> MMNJJHHIGGP = new MessageParser<IBPHEKLFPAH>(() => new IBPHEKLFPAH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IBMJNGGPBFA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IBMJNGGPBFA.IDHIIDONIOL);

	private readonly RepeatedField<IBMJNGGPBFA> LOMMLHFDEBO = new RepeatedField<IBMJNGGPBFA>();

	[DebuggerNonUserCode]
	public static MessageParser<IBPHEKLFPAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeSettlementReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IBMJNGGPBFA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IBPHEKLFPAH Clone()
	{
		return new IBPHEKLFPAH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IBPHEKLFPAH FAGMGGJEEDO)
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
	public IBPHEKLFPAH()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<IBMJNGGPBFA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBPHEKLFPAH FAGMGGJEEDO)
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
	public IBPHEKLFPAH(IBPHEKLFPAH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBPHEKLFPAH);
	}
}
