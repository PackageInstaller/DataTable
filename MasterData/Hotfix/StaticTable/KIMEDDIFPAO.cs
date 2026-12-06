using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KIMEDDIFPAO : global::LINLNMOMNGG<ICGGGLDFCOJ>, IMessage<KIMEDDIFPAO>, IMessage, IEquatable<KIMEDDIFPAO>, IDeepCloneable<KIMEDDIFPAO>
{
	private static readonly MessageParser<KIMEDDIFPAO> MMNJJHHIGGP = new MessageParser<KIMEDDIFPAO>(() => new KIMEDDIFPAO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ICGGGLDFCOJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ICGGGLDFCOJ.IDHIIDONIOL);

	private readonly RepeatedField<ICGGGLDFCOJ> LOMMLHFDEBO = new RepeatedField<ICGGGLDFCOJ>();

	[DebuggerNonUserCode]
	public static MessageParser<KIMEDDIFPAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PunctuationsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ICGGGLDFCOJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIMEDDIFPAO);
	}

	public override RepeatedField<ICGGGLDFCOJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public KIMEDDIFPAO(KIMEDDIFPAO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIMEDDIFPAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KIMEDDIFPAO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KIMEDDIFPAO FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KIMEDDIFPAO Clone()
	{
		return new KIMEDDIFPAO(this);
	}
}
