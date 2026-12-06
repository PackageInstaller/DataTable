using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LKBHJJANNFJ : global::LINLNMOMNGG<LAGPCGHMOKH>, IMessage<LKBHJJANNFJ>, IMessage, IEquatable<LKBHJJANNFJ>, IDeepCloneable<LKBHJJANNFJ>
{
	private static readonly MessageParser<LKBHJJANNFJ> MMNJJHHIGGP = new MessageParser<LKBHJJANNFJ>(() => new LKBHJJANNFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LAGPCGHMOKH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LAGPCGHMOKH.IDHIIDONIOL);

	private readonly RepeatedField<LAGPCGHMOKH> LOMMLHFDEBO = new RepeatedField<LAGPCGHMOKH>();

	[DebuggerNonUserCode]
	public static MessageParser<LKBHJJANNFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CoreReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LAGPCGHMOKH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LKBHJJANNFJ Clone()
	{
		return new LKBHJJANNFJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKBHJJANNFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LKBHJJANNFJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public LKBHJJANNFJ(LKBHJJANNFJ FAGMGGJEEDO)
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
	public LKBHJJANNFJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKBHJJANNFJ);
	}

	public override RepeatedField<LAGPCGHMOKH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
