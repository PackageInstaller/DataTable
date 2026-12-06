using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MLDJBAIKIAH : global::LINLNMOMNGG<MKBIFEPDEBO>, IMessage<MLDJBAIKIAH>, IMessage, IEquatable<MLDJBAIKIAH>, IDeepCloneable<MLDJBAIKIAH>
{
	private static readonly MessageParser<MLDJBAIKIAH> MMNJJHHIGGP = new MessageParser<MLDJBAIKIAH>(() => new MLDJBAIKIAH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MKBIFEPDEBO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MKBIFEPDEBO.IDHIIDONIOL);

	private readonly RepeatedField<MKBIFEPDEBO> LOMMLHFDEBO = new RepeatedField<MKBIFEPDEBO>();

	[DebuggerNonUserCode]
	public static MessageParser<MLDJBAIKIAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpMatchinglimitReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MKBIFEPDEBO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MLDJBAIKIAH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLDJBAIKIAH);
	}

	[DebuggerNonUserCode]
	public bool Equals(MLDJBAIKIAH FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MLDJBAIKIAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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

	public override RepeatedField<MKBIFEPDEBO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MLDJBAIKIAH(MLDJBAIKIAH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MLDJBAIKIAH Clone()
	{
		return new MLDJBAIKIAH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
