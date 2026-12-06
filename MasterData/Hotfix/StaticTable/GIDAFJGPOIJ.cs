using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GIDAFJGPOIJ : global::LINLNMOMNGG<OEIDBKMDFDP>, IMessage<GIDAFJGPOIJ>, IMessage, IEquatable<GIDAFJGPOIJ>, IDeepCloneable<GIDAFJGPOIJ>
{
	private static readonly MessageParser<GIDAFJGPOIJ> MMNJJHHIGGP = new MessageParser<GIDAFJGPOIJ>(() => new GIDAFJGPOIJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OEIDBKMDFDP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OEIDBKMDFDP.IDHIIDONIOL);

	private readonly RepeatedField<OEIDBKMDFDP> LOMMLHFDEBO = new RepeatedField<OEIDBKMDFDP>();

	[DebuggerNonUserCode]
	public static MessageParser<GIDAFJGPOIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OEIDBKMDFDP> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<OEIDBKMDFDP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GIDAFJGPOIJ(GIDAFJGPOIJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public GIDAFJGPOIJ()
	{
	}

	[DebuggerNonUserCode]
	public GIDAFJGPOIJ Clone()
	{
		return new GIDAFJGPOIJ(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GIDAFJGPOIJ FAGMGGJEEDO)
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
	public bool Equals(GIDAFJGPOIJ FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as GIDAFJGPOIJ);
	}
}
