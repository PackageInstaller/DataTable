using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBKJCDJBNGM : global::LINLNMOMNGG<DICHBKPMNOC>, IMessage<IBKJCDJBNGM>, IMessage, IEquatable<IBKJCDJBNGM>, IDeepCloneable<IBKJCDJBNGM>
{
	private static readonly MessageParser<IBKJCDJBNGM> MMNJJHHIGGP = new MessageParser<IBKJCDJBNGM>(() => new IBKJCDJBNGM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DICHBKPMNOC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DICHBKPMNOC.IDHIIDONIOL);

	private readonly RepeatedField<DICHBKPMNOC> LOMMLHFDEBO = new RepeatedField<DICHBKPMNOC>();

	[DebuggerNonUserCode]
	public static MessageParser<IBKJCDJBNGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CardflipMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DICHBKPMNOC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IBKJCDJBNGM(IBKJCDJBNGM FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IBKJCDJBNGM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(IBKJCDJBNGM FAGMGGJEEDO)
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
	public IBKJCDJBNGM Clone()
	{
		return new IBKJCDJBNGM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<DICHBKPMNOC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBKJCDJBNGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBKJCDJBNGM);
	}
}
