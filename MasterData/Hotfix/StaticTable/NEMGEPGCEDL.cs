using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NEMGEPGCEDL : global::LINLNMOMNGG<FOLKHMDOCOO>, IMessage<NEMGEPGCEDL>, IMessage, IEquatable<NEMGEPGCEDL>, IDeepCloneable<NEMGEPGCEDL>
{
	private static readonly MessageParser<NEMGEPGCEDL> MMNJJHHIGGP = new MessageParser<NEMGEPGCEDL>(() => new NEMGEPGCEDL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FOLKHMDOCOO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FOLKHMDOCOO.IDHIIDONIOL);

	private readonly RepeatedField<FOLKHMDOCOO> LOMMLHFDEBO = new RepeatedField<FOLKHMDOCOO>();

	[DebuggerNonUserCode]
	public static MessageParser<NEMGEPGCEDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDaynightReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FOLKHMDOCOO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NEMGEPGCEDL(NEMGEPGCEDL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(NEMGEPGCEDL FAGMGGJEEDO)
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
	public void MergeFrom(NEMGEPGCEDL FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NEMGEPGCEDL);
	}

	public override RepeatedField<FOLKHMDOCOO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NEMGEPGCEDL Clone()
	{
		return new NEMGEPGCEDL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NEMGEPGCEDL()
	{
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
}
