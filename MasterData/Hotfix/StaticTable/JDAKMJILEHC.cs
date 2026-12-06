using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JDAKMJILEHC : global::LINLNMOMNGG<LNKFEICAGBN>, IMessage<JDAKMJILEHC>, IMessage, IEquatable<JDAKMJILEHC>, IDeepCloneable<JDAKMJILEHC>
{
	private static readonly MessageParser<JDAKMJILEHC> MMNJJHHIGGP = new MessageParser<JDAKMJILEHC>(() => new JDAKMJILEHC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LNKFEICAGBN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LNKFEICAGBN.IDHIIDONIOL);

	private readonly RepeatedField<LNKFEICAGBN> LOMMLHFDEBO = new RepeatedField<LNKFEICAGBN>();

	[DebuggerNonUserCode]
	public static MessageParser<JDAKMJILEHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeBuildSkillReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LNKFEICAGBN> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LNKFEICAGBN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JDAKMJILEHC(JDAKMJILEHC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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

	[DebuggerNonUserCode]
	public JDAKMJILEHC()
	{
	}

	[DebuggerNonUserCode]
	public JDAKMJILEHC Clone()
	{
		return new JDAKMJILEHC(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JDAKMJILEHC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JDAKMJILEHC FAGMGGJEEDO)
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
	public void MergeFrom(JDAKMJILEHC FAGMGGJEEDO)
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
}
