using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KONLGOFMMJO : global::LINLNMOMNGG<CANGFAFCLFG>, IMessage<KONLGOFMMJO>, IMessage, IEquatable<KONLGOFMMJO>, IDeepCloneable<KONLGOFMMJO>
{
	private static readonly MessageParser<KONLGOFMMJO> MMNJJHHIGGP = new MessageParser<KONLGOFMMJO>(() => new KONLGOFMMJO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CANGFAFCLFG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CANGFAFCLFG.IDHIIDONIOL);

	private readonly RepeatedField<CANGFAFCLFG> LOMMLHFDEBO = new RepeatedField<CANGFAFCLFG>();

	[DebuggerNonUserCode]
	public static MessageParser<KONLGOFMMJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DailyRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CANGFAFCLFG> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<CANGFAFCLFG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(KONLGOFMMJO FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KONLGOFMMJO(KONLGOFMMJO FAGMGGJEEDO)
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
	public KONLGOFMMJO()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KONLGOFMMJO Clone()
	{
		return new KONLGOFMMJO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KONLGOFMMJO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KONLGOFMMJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
