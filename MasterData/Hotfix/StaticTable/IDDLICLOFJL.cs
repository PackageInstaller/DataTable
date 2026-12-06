using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IDDLICLOFJL : global::LINLNMOMNGG<HHJMIOFNAOC>, IMessage<IDDLICLOFJL>, IMessage, IEquatable<IDDLICLOFJL>, IDeepCloneable<IDDLICLOFJL>
{
	private static readonly MessageParser<IDDLICLOFJL> MMNJJHHIGGP = new MessageParser<IDDLICLOFJL>(() => new IDDLICLOFJL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HHJMIOFNAOC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HHJMIOFNAOC.IDHIIDONIOL);

	private readonly RepeatedField<HHJMIOFNAOC> LOMMLHFDEBO = new RepeatedField<HHJMIOFNAOC>();

	[DebuggerNonUserCode]
	public static MessageParser<IDDLICLOFJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HHJMIOFNAOC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDDLICLOFJL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IDDLICLOFJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IDDLICLOFJL FAGMGGJEEDO)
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
	public IDDLICLOFJL()
	{
	}

	[DebuggerNonUserCode]
	public IDDLICLOFJL(IDDLICLOFJL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public IDDLICLOFJL Clone()
	{
		return new IDDLICLOFJL(this);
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

	public override RepeatedField<HHJMIOFNAOC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
