using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OEJLHLHPAFE : global::LINLNMOMNGG<IBAGJKDFMID>, IMessage<OEJLHLHPAFE>, IMessage, IEquatable<OEJLHLHPAFE>, IDeepCloneable<OEJLHLHPAFE>
{
	private static readonly MessageParser<OEJLHLHPAFE> MMNJJHHIGGP = new MessageParser<OEJLHLHPAFE>(() => new OEJLHLHPAFE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IBAGJKDFMID> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IBAGJKDFMID.IDHIIDONIOL);

	private readonly RepeatedField<IBAGJKDFMID> LOMMLHFDEBO = new RepeatedField<IBAGJKDFMID>();

	[DebuggerNonUserCode]
	public static MessageParser<OEJLHLHPAFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgameWitnessReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IBAGJKDFMID> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OEJLHLHPAFE()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OEJLHLHPAFE Clone()
	{
		return new OEJLHLHPAFE(this);
	}

	public override RepeatedField<IBAGJKDFMID> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OEJLHLHPAFE(OEJLHLHPAFE FAGMGGJEEDO)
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
	public void MergeFrom(OEJLHLHPAFE FAGMGGJEEDO)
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
	public bool Equals(OEJLHLHPAFE FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEJLHLHPAFE);
	}
}
