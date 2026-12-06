using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IMDPKIKGHPG : global::LINLNMOMNGG<KBBGGHPPGPP>, IMessage<IMDPKIKGHPG>, IMessage, IEquatable<IMDPKIKGHPG>, IDeepCloneable<IMDPKIKGHPG>
{
	private static readonly MessageParser<IMDPKIKGHPG> MMNJJHHIGGP = new MessageParser<IMDPKIKGHPG>(() => new IMDPKIKGHPG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KBBGGHPPGPP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KBBGGHPPGPP.IDHIIDONIOL);

	private readonly RepeatedField<KBBGGHPPGPP> LOMMLHFDEBO = new RepeatedField<KBBGGHPPGPP>();

	[DebuggerNonUserCode]
	public static MessageParser<IMDPKIKGHPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchievementChallengeClientReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KBBGGHPPGPP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IMDPKIKGHPG Clone()
	{
		return new IMDPKIKGHPG(this);
	}

	[DebuggerNonUserCode]
	public IMDPKIKGHPG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IMDPKIKGHPG FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<KBBGGHPPGPP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(IMDPKIKGHPG FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as IMDPKIKGHPG);
	}

	[DebuggerNonUserCode]
	public IMDPKIKGHPG(IMDPKIKGHPG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
