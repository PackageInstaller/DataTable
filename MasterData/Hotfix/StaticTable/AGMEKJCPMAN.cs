using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AGMEKJCPMAN : global::LINLNMOMNGG<CAOMBOFJEJO>, IMessage<AGMEKJCPMAN>, IMessage, IEquatable<AGMEKJCPMAN>, IDeepCloneable<AGMEKJCPMAN>
{
	private static readonly MessageParser<AGMEKJCPMAN> MMNJJHHIGGP = new MessageParser<AGMEKJCPMAN>(() => new AGMEKJCPMAN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CAOMBOFJEJO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CAOMBOFJEJO.IDHIIDONIOL);

	private readonly RepeatedField<CAOMBOFJEJO> LOMMLHFDEBO = new RepeatedField<CAOMBOFJEJO>();

	[DebuggerNonUserCode]
	public static MessageParser<AGMEKJCPMAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyScoreRankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CAOMBOFJEJO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AGMEKJCPMAN(AGMEKJCPMAN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<CAOMBOFJEJO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public AGMEKJCPMAN()
	{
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
	public void MergeFrom(AGMEKJCPMAN FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public AGMEKJCPMAN Clone()
	{
		return new AGMEKJCPMAN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(AGMEKJCPMAN FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as AGMEKJCPMAN);
	}
}
