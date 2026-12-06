using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JAJPGJAGBGP : global::LINLNMOMNGG<HGBJNCBHLCJ>, IMessage<JAJPGJAGBGP>, IMessage, IEquatable<JAJPGJAGBGP>, IDeepCloneable<JAJPGJAGBGP>
{
	private static readonly MessageParser<JAJPGJAGBGP> MMNJJHHIGGP = new MessageParser<JAJPGJAGBGP>(() => new JAJPGJAGBGP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HGBJNCBHLCJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HGBJNCBHLCJ.IDHIIDONIOL);

	private readonly RepeatedField<HGBJNCBHLCJ> LOMMLHFDEBO = new RepeatedField<HGBJNCBHLCJ>();

	[DebuggerNonUserCode]
	public static MessageParser<JAJPGJAGBGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PastEventTaskGoReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HGBJNCBHLCJ> MDOEPDEILIN => LOMMLHFDEBO;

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
	public JAJPGJAGBGP()
	{
	}

	[DebuggerNonUserCode]
	public JAJPGJAGBGP(JAJPGJAGBGP FAGMGGJEEDO)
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
	public JAJPGJAGBGP Clone()
	{
		return new JAJPGJAGBGP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JAJPGJAGBGP FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as JAJPGJAGBGP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JAJPGJAGBGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<HGBJNCBHLCJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
