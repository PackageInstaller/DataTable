using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AHJGBCCDJOE : global::LINLNMOMNGG<MKEDHCHFELN>, IMessage<AHJGBCCDJOE>, IMessage, IEquatable<AHJGBCCDJOE>, IDeepCloneable<AHJGBCCDJOE>
{
	private static readonly MessageParser<AHJGBCCDJOE> MMNJJHHIGGP = new MessageParser<AHJGBCCDJOE>(() => new AHJGBCCDJOE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MKEDHCHFELN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MKEDHCHFELN.IDHIIDONIOL);

	private readonly RepeatedField<MKEDHCHFELN> LOMMLHFDEBO = new RepeatedField<MKEDHCHFELN>();

	[DebuggerNonUserCode]
	public static MessageParser<AHJGBCCDJOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzCarModeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MKEDHCHFELN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHJGBCCDJOE);
	}

	[DebuggerNonUserCode]
	public AHJGBCCDJOE()
	{
	}

	[DebuggerNonUserCode]
	public AHJGBCCDJOE Clone()
	{
		return new AHJGBCCDJOE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AHJGBCCDJOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<MKEDHCHFELN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public bool Equals(AHJGBCCDJOE FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AHJGBCCDJOE(AHJGBCCDJOE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
