using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CMAPFOIKIPD : global::LINLNMOMNGG<JKONJJNGBKD>, IMessage<CMAPFOIKIPD>, IMessage, IEquatable<CMAPFOIKIPD>, IDeepCloneable<CMAPFOIKIPD>
{
	private static readonly MessageParser<CMAPFOIKIPD> MMNJJHHIGGP = new MessageParser<CMAPFOIKIPD>(() => new CMAPFOIKIPD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JKONJJNGBKD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JKONJJNGBKD.IDHIIDONIOL);

	private readonly RepeatedField<JKONJJNGBKD> LOMMLHFDEBO = new RepeatedField<JKONJJNGBKD>();

	[DebuggerNonUserCode]
	public static MessageParser<CMAPFOIKIPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LotteryTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JKONJJNGBKD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CMAPFOIKIPD Clone()
	{
		return new CMAPFOIKIPD(this);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(CMAPFOIKIPD FAGMGGJEEDO)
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
	public CMAPFOIKIPD()
	{
	}

	[DebuggerNonUserCode]
	public CMAPFOIKIPD(CMAPFOIKIPD FAGMGGJEEDO)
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
	public void MergeFrom(CMAPFOIKIPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMAPFOIKIPD);
	}

	public override RepeatedField<JKONJJNGBKD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
