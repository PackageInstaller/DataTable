using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HJEJFMIBOKN : global::LINLNMOMNGG<COKFLEMBHPL>, IMessage<HJEJFMIBOKN>, IMessage, IEquatable<HJEJFMIBOKN>, IDeepCloneable<HJEJFMIBOKN>
{
	private static readonly MessageParser<HJEJFMIBOKN> MMNJJHHIGGP = new MessageParser<HJEJFMIBOKN>(() => new HJEJFMIBOKN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<COKFLEMBHPL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, COKFLEMBHPL.IDHIIDONIOL);

	private readonly RepeatedField<COKFLEMBHPL> LOMMLHFDEBO = new RepeatedField<COKFLEMBHPL>();

	[DebuggerNonUserCode]
	public static MessageParser<HJEJFMIBOKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EndgameScoreRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<COKFLEMBHPL> MDOEPDEILIN => LOMMLHFDEBO;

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
	public HJEJFMIBOKN(HJEJFMIBOKN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(HJEJFMIBOKN FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJEJFMIBOKN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HJEJFMIBOKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<COKFLEMBHPL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HJEJFMIBOKN()
	{
	}

	[DebuggerNonUserCode]
	public HJEJFMIBOKN Clone()
	{
		return new HJEJFMIBOKN(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
