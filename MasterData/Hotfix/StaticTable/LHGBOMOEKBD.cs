using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LHGBOMOEKBD : global::LINLNMOMNGG<LKEBFKNHGFC>, IMessage<LHGBOMOEKBD>, IMessage, IEquatable<LHGBOMOEKBD>, IDeepCloneable<LHGBOMOEKBD>
{
	private static readonly MessageParser<LHGBOMOEKBD> MMNJJHHIGGP = new MessageParser<LHGBOMOEKBD>(() => new LHGBOMOEKBD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKEBFKNHGFC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKEBFKNHGFC.IDHIIDONIOL);

	private readonly RepeatedField<LKEBFKNHGFC> LOMMLHFDEBO = new RepeatedField<LKEBFKNHGFC>();

	[DebuggerNonUserCode]
	public static MessageParser<LHGBOMOEKBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleUnlockReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKEBFKNHGFC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LHGBOMOEKBD()
	{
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

	public override RepeatedField<LKEBFKNHGFC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(LHGBOMOEKBD FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHGBOMOEKBD);
	}

	[DebuggerNonUserCode]
	public LHGBOMOEKBD(LHGBOMOEKBD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LHGBOMOEKBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LHGBOMOEKBD Clone()
	{
		return new LHGBOMOEKBD(this);
	}
}
