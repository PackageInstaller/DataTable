using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LLDIMDLOGOB : global::LINLNMOMNGG<JNFMDMPPKID>, IMessage<LLDIMDLOGOB>, IMessage, IEquatable<LLDIMDLOGOB>, IDeepCloneable<LLDIMDLOGOB>
{
	private static readonly MessageParser<LLDIMDLOGOB> MMNJJHHIGGP = new MessageParser<LLDIMDLOGOB>(() => new LLDIMDLOGOB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JNFMDMPPKID> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JNFMDMPPKID.IDHIIDONIOL);

	private readonly RepeatedField<JNFMDMPPKID> LOMMLHFDEBO = new RepeatedField<JNFMDMPPKID>();

	[DebuggerNonUserCode]
	public static MessageParser<LLDIMDLOGOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Avg3DContentReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JNFMDMPPKID> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LLDIMDLOGOB()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLDIMDLOGOB);
	}

	[DebuggerNonUserCode]
	public bool Equals(LLDIMDLOGOB FAGMGGJEEDO)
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

	public override RepeatedField<JNFMDMPPKID> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLDIMDLOGOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LLDIMDLOGOB(LLDIMDLOGOB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public LLDIMDLOGOB Clone()
	{
		return new LLDIMDLOGOB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
