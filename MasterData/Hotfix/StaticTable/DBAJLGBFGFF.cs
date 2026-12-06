using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DBAJLGBFGFF : global::LINLNMOMNGG<LCNDODPFMJK>, IMessage<DBAJLGBFGFF>, IMessage, IEquatable<DBAJLGBFGFF>, IDeepCloneable<DBAJLGBFGFF>
{
	private static readonly MessageParser<DBAJLGBFGFF> MMNJJHHIGGP = new MessageParser<DBAJLGBFGFF>(() => new DBAJLGBFGFF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LCNDODPFMJK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LCNDODPFMJK.IDHIIDONIOL);

	private readonly RepeatedField<LCNDODPFMJK> LOMMLHFDEBO = new RepeatedField<LCNDODPFMJK>();

	[DebuggerNonUserCode]
	public static MessageParser<DBAJLGBFGFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IdcardTitleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LCNDODPFMJK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBAJLGBFGFF);
	}

	[DebuggerNonUserCode]
	public bool Equals(DBAJLGBFGFF FAGMGGJEEDO)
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

	public override RepeatedField<LCNDODPFMJK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DBAJLGBFGFF Clone()
	{
		return new DBAJLGBFGFF(this);
	}

	[DebuggerNonUserCode]
	public DBAJLGBFGFF(DBAJLGBFGFF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DBAJLGBFGFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DBAJLGBFGFF()
	{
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

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
