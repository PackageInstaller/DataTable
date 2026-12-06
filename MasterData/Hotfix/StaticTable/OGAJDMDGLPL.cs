using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OGAJDMDGLPL : global::LINLNMOMNGG<IOCMAIHBBPM>, IMessage<OGAJDMDGLPL>, IMessage, IEquatable<OGAJDMDGLPL>, IDeepCloneable<OGAJDMDGLPL>
{
	private static readonly MessageParser<OGAJDMDGLPL> MMNJJHHIGGP = new MessageParser<OGAJDMDGLPL>(() => new OGAJDMDGLPL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IOCMAIHBBPM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IOCMAIHBBPM.IDHIIDONIOL);

	private readonly RepeatedField<IOCMAIHBBPM> LOMMLHFDEBO = new RepeatedField<IOCMAIHBBPM>();

	[DebuggerNonUserCode]
	public static MessageParser<OGAJDMDGLPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UnlockDetailReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IOCMAIHBBPM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(OGAJDMDGLPL FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public OGAJDMDGLPL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OGAJDMDGLPL Clone()
	{
		return new OGAJDMDGLPL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OGAJDMDGLPL FAGMGGJEEDO)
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
	public OGAJDMDGLPL(OGAJDMDGLPL FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<IOCMAIHBBPM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGAJDMDGLPL);
	}
}
