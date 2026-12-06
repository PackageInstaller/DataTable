using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NDDLJIHHIBN : global::LINLNMOMNGG<FKOHNAKDHDH>, IMessage<NDDLJIHHIBN>, IMessage, IEquatable<NDDLJIHHIBN>, IDeepCloneable<NDDLJIHHIBN>
{
	private static readonly MessageParser<NDDLJIHHIBN> MMNJJHHIGGP = new MessageParser<NDDLJIHHIBN>(() => new NDDLJIHHIBN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FKOHNAKDHDH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FKOHNAKDHDH.IDHIIDONIOL);

	private readonly RepeatedField<FKOHNAKDHDH> LOMMLHFDEBO = new RepeatedField<FKOHNAKDHDH>();

	[DebuggerNonUserCode]
	public static MessageParser<NDDLJIHHIBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterDailyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FKOHNAKDHDH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<FKOHNAKDHDH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(NDDLJIHHIBN FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NDDLJIHHIBN);
	}

	[DebuggerNonUserCode]
	public NDDLJIHHIBN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NDDLJIHHIBN FAGMGGJEEDO)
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
	public NDDLJIHHIBN(NDDLJIHHIBN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NDDLJIHHIBN Clone()
	{
		return new NDDLJIHHIBN(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
