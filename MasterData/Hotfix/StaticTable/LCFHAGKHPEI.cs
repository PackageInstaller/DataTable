using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LCFHAGKHPEI : global::LINLNMOMNGG<LKIICGIDLKP>, IMessage<LCFHAGKHPEI>, IMessage, IEquatable<LCFHAGKHPEI>, IDeepCloneable<LCFHAGKHPEI>
{
	private static readonly MessageParser<LCFHAGKHPEI> MMNJJHHIGGP = new MessageParser<LCFHAGKHPEI>(() => new LCFHAGKHPEI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKIICGIDLKP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKIICGIDLKP.IDHIIDONIOL);

	private readonly RepeatedField<LKIICGIDLKP> LOMMLHFDEBO = new RepeatedField<LKIICGIDLKP>();

	[DebuggerNonUserCode]
	public static MessageParser<LCFHAGKHPEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AsmrAudioEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKIICGIDLKP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCFHAGKHPEI);
	}

	[DebuggerNonUserCode]
	public LCFHAGKHPEI(LCFHAGKHPEI FAGMGGJEEDO)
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
	public LCFHAGKHPEI Clone()
	{
		return new LCFHAGKHPEI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LCFHAGKHPEI FAGMGGJEEDO)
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
	public LCFHAGKHPEI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LCFHAGKHPEI FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<LKIICGIDLKP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
