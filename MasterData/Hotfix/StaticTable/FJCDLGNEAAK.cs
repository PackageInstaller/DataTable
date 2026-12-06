using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FJCDLGNEAAK : global::LINLNMOMNGG<FGLKFGFPMDD>, IMessage<FJCDLGNEAAK>, IMessage, IEquatable<FJCDLGNEAAK>, IDeepCloneable<FJCDLGNEAAK>
{
	private static readonly MessageParser<FJCDLGNEAAK> MMNJJHHIGGP = new MessageParser<FJCDLGNEAAK>(() => new FJCDLGNEAAK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FGLKFGFPMDD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FGLKFGFPMDD.IDHIIDONIOL);

	private readonly RepeatedField<FGLKFGFPMDD> LOMMLHFDEBO = new RepeatedField<FGLKFGFPMDD>();

	[DebuggerNonUserCode]
	public static MessageParser<FJCDLGNEAAK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueBuffPlanReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FGLKFGFPMDD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FJCDLGNEAAK Clone()
	{
		return new FJCDLGNEAAK(this);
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

	[DebuggerNonUserCode]
	public bool Equals(FJCDLGNEAAK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJCDLGNEAAK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJCDLGNEAAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FJCDLGNEAAK(FJCDLGNEAAK FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FJCDLGNEAAK()
	{
	}

	public override RepeatedField<FGLKFGFPMDD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
