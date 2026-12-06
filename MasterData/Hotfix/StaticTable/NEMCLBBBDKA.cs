using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NEMCLBBBDKA : global::LINLNMOMNGG<AKKFFDMIEGD>, IMessage<NEMCLBBBDKA>, IMessage, IEquatable<NEMCLBBBDKA>, IDeepCloneable<NEMCLBBBDKA>
{
	private static readonly MessageParser<NEMCLBBBDKA> MMNJJHHIGGP = new MessageParser<NEMCLBBBDKA>(() => new NEMCLBBBDKA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AKKFFDMIEGD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AKKFFDMIEGD.IDHIIDONIOL);

	private readonly RepeatedField<AKKFFDMIEGD> LOMMLHFDEBO = new RepeatedField<AKKFFDMIEGD>();

	[DebuggerNonUserCode]
	public static MessageParser<NEMCLBBBDKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OrderConfigReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AKKFFDMIEGD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NEMCLBBBDKA(NEMCLBBBDKA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NEMCLBBBDKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public NEMCLBBBDKA()
	{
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
	public NEMCLBBBDKA Clone()
	{
		return new NEMCLBBBDKA(this);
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
	public bool Equals(NEMCLBBBDKA FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as NEMCLBBBDKA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<AKKFFDMIEGD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
