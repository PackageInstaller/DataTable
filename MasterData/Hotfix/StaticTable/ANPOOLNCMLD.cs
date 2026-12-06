using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ANPOOLNCMLD : global::LINLNMOMNGG<LKFPHNBPMCI>, IMessage<ANPOOLNCMLD>, IMessage, IEquatable<ANPOOLNCMLD>, IDeepCloneable<ANPOOLNCMLD>
{
	private static readonly MessageParser<ANPOOLNCMLD> MMNJJHHIGGP = new MessageParser<ANPOOLNCMLD>(() => new ANPOOLNCMLD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKFPHNBPMCI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKFPHNBPMCI.IDHIIDONIOL);

	private readonly RepeatedField<LKFPHNBPMCI> LOMMLHFDEBO = new RepeatedField<LKFPHNBPMCI>();

	[DebuggerNonUserCode]
	public static MessageParser<ANPOOLNCMLD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspSkillTReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKFPHNBPMCI> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LKFPHNBPMCI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public ANPOOLNCMLD(ANPOOLNCMLD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANPOOLNCMLD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ANPOOLNCMLD()
	{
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

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(ANPOOLNCMLD FAGMGGJEEDO)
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
	public ANPOOLNCMLD Clone()
	{
		return new ANPOOLNCMLD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ANPOOLNCMLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
