using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KJACPEDKPJN : global::LINLNMOMNGG<HFJGCOAAHHK>, IMessage<KJACPEDKPJN>, IMessage, IEquatable<KJACPEDKPJN>, IDeepCloneable<KJACPEDKPJN>
{
	private static readonly MessageParser<KJACPEDKPJN> MMNJJHHIGGP = new MessageParser<KJACPEDKPJN>(() => new KJACPEDKPJN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HFJGCOAAHHK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HFJGCOAAHHK.IDHIIDONIOL);

	private readonly RepeatedField<HFJGCOAAHHK> LOMMLHFDEBO = new RepeatedField<HFJGCOAAHHK>();

	[DebuggerNonUserCode]
	public static MessageParser<KJACPEDKPJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleSummonedReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HFJGCOAAHHK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<HFJGCOAAHHK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KJACPEDKPJN Clone()
	{
		return new KJACPEDKPJN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KJACPEDKPJN FAGMGGJEEDO)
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
	public void MergeFrom(KJACPEDKPJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJACPEDKPJN);
	}

	[DebuggerNonUserCode]
	public KJACPEDKPJN()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KJACPEDKPJN(KJACPEDKPJN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
}
