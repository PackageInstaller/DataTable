using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IALJNMLAABN : global::LINLNMOMNGG<HNKOMAMOFHG>, IMessage<IALJNMLAABN>, IMessage, IEquatable<IALJNMLAABN>, IDeepCloneable<IALJNMLAABN>
{
	private static readonly MessageParser<IALJNMLAABN> MMNJJHHIGGP = new MessageParser<IALJNMLAABN>(() => new IALJNMLAABN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HNKOMAMOFHG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HNKOMAMOFHG.IDHIIDONIOL);

	private readonly RepeatedField<HNKOMAMOFHG> LOMMLHFDEBO = new RepeatedField<HNKOMAMOFHG>();

	[DebuggerNonUserCode]
	public static MessageParser<IALJNMLAABN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MissionTurnReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HNKOMAMOFHG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IALJNMLAABN Clone()
	{
		return new IALJNMLAABN(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(IALJNMLAABN FAGMGGJEEDO)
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
	public IALJNMLAABN(IALJNMLAABN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<HNKOMAMOFHG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IALJNMLAABN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IALJNMLAABN FAGMGGJEEDO)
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
	public IALJNMLAABN()
	{
	}
}
