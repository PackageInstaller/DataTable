using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPLPIBHJLCN : global::LINLNMOMNGG<KCFIEHFBFDE>, IMessage<IPLPIBHJLCN>, IMessage, IEquatable<IPLPIBHJLCN>, IDeepCloneable<IPLPIBHJLCN>
{
	private static readonly MessageParser<IPLPIBHJLCN> MMNJJHHIGGP = new MessageParser<IPLPIBHJLCN>(() => new IPLPIBHJLCN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KCFIEHFBFDE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KCFIEHFBFDE.IDHIIDONIOL);

	private readonly RepeatedField<KCFIEHFBFDE> LOMMLHFDEBO = new RepeatedField<KCFIEHFBFDE>();

	[DebuggerNonUserCode]
	public static MessageParser<IPLPIBHJLCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleBuffTargetReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KCFIEHFBFDE> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override string ToString()
	{
		return string.Empty;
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
	public void MergeFrom(IPLPIBHJLCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPLPIBHJLCN);
	}

	[DebuggerNonUserCode]
	public IPLPIBHJLCN()
	{
	}

	[DebuggerNonUserCode]
	public IPLPIBHJLCN(IPLPIBHJLCN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<KCFIEHFBFDE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(IPLPIBHJLCN FAGMGGJEEDO)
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
	public IPLPIBHJLCN Clone()
	{
		return new IPLPIBHJLCN(this);
	}
}
