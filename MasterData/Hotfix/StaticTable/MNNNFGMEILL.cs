using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNNNFGMEILL : global::LINLNMOMNGG<BLJKHMOBPJA>, IMessage<MNNNFGMEILL>, IMessage, IEquatable<MNNNFGMEILL>, IDeepCloneable<MNNNFGMEILL>
{
	private static readonly MessageParser<MNNNFGMEILL> MMNJJHHIGGP = new MessageParser<MNNNFGMEILL>(() => new MNNNFGMEILL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BLJKHMOBPJA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BLJKHMOBPJA.IDHIIDONIOL);

	private readonly RepeatedField<BLJKHMOBPJA> LOMMLHFDEBO = new RepeatedField<BLJKHMOBPJA>();

	[DebuggerNonUserCode]
	public static MessageParser<MNNNFGMEILL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkipConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BLJKHMOBPJA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MNNNFGMEILL(MNNNFGMEILL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MNNNFGMEILL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MNNNFGMEILL FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<BLJKHMOBPJA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNNNFGMEILL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNNNFGMEILL);
	}

	[DebuggerNonUserCode]
	public MNNNFGMEILL Clone()
	{
		return new MNNNFGMEILL(this);
	}
}
