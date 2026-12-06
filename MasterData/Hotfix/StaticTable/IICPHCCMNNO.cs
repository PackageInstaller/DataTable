using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IICPHCCMNNO : global::LINLNMOMNGG<KOAOMHEHHKJ>, IMessage<IICPHCCMNNO>, IMessage, IEquatable<IICPHCCMNNO>, IDeepCloneable<IICPHCCMNNO>
{
	private static readonly MessageParser<IICPHCCMNNO> MMNJJHHIGGP = new MessageParser<IICPHCCMNNO>(() => new IICPHCCMNNO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KOAOMHEHHKJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KOAOMHEHHKJ.IDHIIDONIOL);

	private readonly RepeatedField<KOAOMHEHHKJ> LOMMLHFDEBO = new RepeatedField<KOAOMHEHHKJ>();

	[DebuggerNonUserCode]
	public static MessageParser<IICPHCCMNNO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookProficiencyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KOAOMHEHHKJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IICPHCCMNNO Clone()
	{
		return new IICPHCCMNNO(this);
	}

	[DebuggerNonUserCode]
	public IICPHCCMNNO(IICPHCCMNNO FAGMGGJEEDO)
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
	public bool Equals(IICPHCCMNNO FAGMGGJEEDO)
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
	public void MergeFrom(IICPHCCMNNO FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IICPHCCMNNO);
	}

	[DebuggerNonUserCode]
	public IICPHCCMNNO()
	{
	}

	public override RepeatedField<KOAOMHEHHKJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
