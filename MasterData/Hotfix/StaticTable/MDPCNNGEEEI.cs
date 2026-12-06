using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MDPCNNGEEEI : global::LINLNMOMNGG<ODNPIEFOHDH>, IMessage<MDPCNNGEEEI>, IMessage, IEquatable<MDPCNNGEEEI>, IDeepCloneable<MDPCNNGEEEI>
{
	private static readonly MessageParser<MDPCNNGEEEI> MMNJJHHIGGP = new MessageParser<MDPCNNGEEEI>(() => new MDPCNNGEEEI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ODNPIEFOHDH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ODNPIEFOHDH.IDHIIDONIOL);

	private readonly RepeatedField<ODNPIEFOHDH> LOMMLHFDEBO = new RepeatedField<ODNPIEFOHDH>();

	[DebuggerNonUserCode]
	public static MessageParser<MDPCNNGEEEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GroundTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ODNPIEFOHDH> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public bool Equals(MDPCNNGEEEI FAGMGGJEEDO)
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
	public MDPCNNGEEEI(MDPCNNGEEEI FAGMGGJEEDO)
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
	public MDPCNNGEEEI()
	{
	}

	[DebuggerNonUserCode]
	public MDPCNNGEEEI Clone()
	{
		return new MDPCNNGEEEI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MDPCNNGEEEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<ODNPIEFOHDH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MDPCNNGEEEI);
	}
}
