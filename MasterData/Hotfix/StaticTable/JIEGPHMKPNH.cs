using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JIEGPHMKPNH : global::LINLNMOMNGG<BEJLHJLCOEJ>, IMessage<JIEGPHMKPNH>, IMessage, IEquatable<JIEGPHMKPNH>, IDeepCloneable<JIEGPHMKPNH>
{
	private static readonly MessageParser<JIEGPHMKPNH> MMNJJHHIGGP = new MessageParser<JIEGPHMKPNH>(() => new JIEGPHMKPNH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BEJLHJLCOEJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BEJLHJLCOEJ.IDHIIDONIOL);

	private readonly RepeatedField<BEJLHJLCOEJ> LOMMLHFDEBO = new RepeatedField<BEJLHJLCOEJ>();

	[DebuggerNonUserCode]
	public static MessageParser<JIEGPHMKPNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessCardTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BEJLHJLCOEJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JIEGPHMKPNH(JIEGPHMKPNH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<BEJLHJLCOEJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(JIEGPHMKPNH FAGMGGJEEDO)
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
	public JIEGPHMKPNH Clone()
	{
		return new JIEGPHMKPNH(this);
	}

	[DebuggerNonUserCode]
	public JIEGPHMKPNH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIEGPHMKPNH FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIEGPHMKPNH);
	}
}
