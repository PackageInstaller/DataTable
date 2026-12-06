using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NBGGIOEFELL : global::LINLNMOMNGG<EHFANEJCICO>, IMessage<NBGGIOEFELL>, IMessage, IEquatable<NBGGIOEFELL>, IDeepCloneable<NBGGIOEFELL>
{
	private static readonly MessageParser<NBGGIOEFELL> MMNJJHHIGGP = new MessageParser<NBGGIOEFELL>(() => new NBGGIOEFELL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EHFANEJCICO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EHFANEJCICO.IDHIIDONIOL);

	private readonly RepeatedField<EHFANEJCICO> LOMMLHFDEBO = new RepeatedField<EHFANEJCICO>();

	[DebuggerNonUserCode]
	public static MessageParser<NBGGIOEFELL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponModCodGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EHFANEJCICO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<EHFANEJCICO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBGGIOEFELL);
	}

	[DebuggerNonUserCode]
	public NBGGIOEFELL Clone()
	{
		return new NBGGIOEFELL(this);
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NBGGIOEFELL(NBGGIOEFELL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(NBGGIOEFELL FAGMGGJEEDO)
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
	public NBGGIOEFELL()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NBGGIOEFELL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
