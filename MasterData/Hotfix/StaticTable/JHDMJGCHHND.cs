using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JHDMJGCHHND : global::LINLNMOMNGG<PDBEEJFABON>, IMessage<JHDMJGCHHND>, IMessage, IEquatable<JHDMJGCHHND>, IDeepCloneable<JHDMJGCHHND>
{
	private static readonly MessageParser<JHDMJGCHHND> MMNJJHHIGGP = new MessageParser<JHDMJGCHHND>(() => new JHDMJGCHHND());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PDBEEJFABON> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PDBEEJFABON.IDHIIDONIOL);

	private readonly RepeatedField<PDBEEJFABON> LOMMLHFDEBO = new RepeatedField<PDBEEJFABON>();

	[DebuggerNonUserCode]
	public static MessageParser<JHDMJGCHHND> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BpTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PDBEEJFABON> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JHDMJGCHHND Clone()
	{
		return new JHDMJGCHHND(this);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JHDMJGCHHND(JHDMJGCHHND FAGMGGJEEDO)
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
	public bool Equals(JHDMJGCHHND FAGMGGJEEDO)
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

	public override RepeatedField<PDBEEJFABON> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JHDMJGCHHND()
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
		return Equals(FAGMGGJEEDO as JHDMJGCHHND);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHDMJGCHHND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
