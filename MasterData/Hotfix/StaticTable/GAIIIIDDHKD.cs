using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GAIIIIDDHKD : global::LINLNMOMNGG<IIKNGIJCJPD>, IMessage<GAIIIIDDHKD>, IMessage, IEquatable<GAIIIIDDHKD>, IDeepCloneable<GAIIIIDDHKD>
{
	private static readonly MessageParser<GAIIIIDDHKD> MMNJJHHIGGP = new MessageParser<GAIIIIDDHKD>(() => new GAIIIIDDHKD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IIKNGIJCJPD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IIKNGIJCJPD.IDHIIDONIOL);

	private readonly RepeatedField<IIKNGIJCJPD> LOMMLHFDEBO = new RepeatedField<IIKNGIJCJPD>();

	[DebuggerNonUserCode]
	public static MessageParser<GAIIIIDDHKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LotteryV2PhaseBelongReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IIKNGIJCJPD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GAIIIIDDHKD(GAIIIIDDHKD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GAIIIIDDHKD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GAIIIIDDHKD()
	{
	}

	[DebuggerNonUserCode]
	public GAIIIIDDHKD Clone()
	{
		return new GAIIIIDDHKD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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

	public override RepeatedField<IIKNGIJCJPD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GAIIIIDDHKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GAIIIIDDHKD FAGMGGJEEDO)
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
}
