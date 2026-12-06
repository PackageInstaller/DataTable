using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDDIGCBHHOE : global::LINLNMOMNGG<ILFGMIDOFMI>, IMessage<KDDIGCBHHOE>, IMessage, IEquatable<KDDIGCBHHOE>, IDeepCloneable<KDDIGCBHHOE>
{
	private static readonly MessageParser<KDDIGCBHHOE> MMNJJHHIGGP = new MessageParser<KDDIGCBHHOE>(() => new KDDIGCBHHOE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ILFGMIDOFMI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ILFGMIDOFMI.IDHIIDONIOL);

	private readonly RepeatedField<ILFGMIDOFMI> LOMMLHFDEBO = new RepeatedField<ILFGMIDOFMI>();

	[DebuggerNonUserCode]
	public static MessageParser<KDDIGCBHHOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameScoreMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ILFGMIDOFMI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KDDIGCBHHOE Clone()
	{
		return new KDDIGCBHHOE(this);
	}

	[DebuggerNonUserCode]
	public KDDIGCBHHOE(KDDIGCBHHOE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(KDDIGCBHHOE FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<ILFGMIDOFMI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDDIGCBHHOE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDDIGCBHHOE FAGMGGJEEDO)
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
	public KDDIGCBHHOE()
	{
	}
}
