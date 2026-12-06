using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FABOPPJPOGH : global::LINLNMOMNGG<PBMEOEFEIFN>, IMessage<FABOPPJPOGH>, IMessage, IEquatable<FABOPPJPOGH>, IDeepCloneable<FABOPPJPOGH>
{
	private static readonly MessageParser<FABOPPJPOGH> MMNJJHHIGGP = new MessageParser<FABOPPJPOGH>(() => new FABOPPJPOGH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PBMEOEFEIFN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PBMEOEFEIFN.IDHIIDONIOL);

	private readonly RepeatedField<PBMEOEFEIFN> LOMMLHFDEBO = new RepeatedField<PBMEOEFEIFN>();

	[DebuggerNonUserCode]
	public static MessageParser<FABOPPJPOGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCustomizeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PBMEOEFEIFN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(FABOPPJPOGH FAGMGGJEEDO)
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
	public FABOPPJPOGH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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

	public override RepeatedField<PBMEOEFEIFN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FABOPPJPOGH Clone()
	{
		return new FABOPPJPOGH(this);
	}

	[DebuggerNonUserCode]
	public FABOPPJPOGH(FABOPPJPOGH FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FABOPPJPOGH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FABOPPJPOGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
