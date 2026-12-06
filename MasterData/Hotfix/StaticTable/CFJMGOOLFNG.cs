using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CFJMGOOLFNG : global::LINLNMOMNGG<MJJODONJACA>, IMessage<CFJMGOOLFNG>, IMessage, IEquatable<CFJMGOOLFNG>, IDeepCloneable<CFJMGOOLFNG>
{
	private static readonly MessageParser<CFJMGOOLFNG> MMNJJHHIGGP = new MessageParser<CFJMGOOLFNG>(() => new CFJMGOOLFNG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MJJODONJACA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MJJODONJACA.IDHIIDONIOL);

	private readonly RepeatedField<MJJODONJACA> LOMMLHFDEBO = new RepeatedField<MJJODONJACA>();

	[DebuggerNonUserCode]
	public static MessageParser<CFJMGOOLFNG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameMainReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MJJODONJACA> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<MJJODONJACA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public CFJMGOOLFNG(CFJMGOOLFNG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(CFJMGOOLFNG FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as CFJMGOOLFNG);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CFJMGOOLFNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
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
	public CFJMGOOLFNG Clone()
	{
		return new CFJMGOOLFNG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CFJMGOOLFNG()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
