using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BLMOKOLNLPM : global::LINLNMOMNGG<OKMGEHFELJB>, IMessage<BLMOKOLNLPM>, IMessage, IEquatable<BLMOKOLNLPM>, IDeepCloneable<BLMOKOLNLPM>
{
	private static readonly MessageParser<BLMOKOLNLPM> MMNJJHHIGGP = new MessageParser<BLMOKOLNLPM>(() => new BLMOKOLNLPM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OKMGEHFELJB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OKMGEHFELJB.IDHIIDONIOL);

	private readonly RepeatedField<OKMGEHFELJB> LOMMLHFDEBO = new RepeatedField<OKMGEHFELJB>();

	[DebuggerNonUserCode]
	public static MessageParser<BLMOKOLNLPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventStageReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OKMGEHFELJB> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void MergeFrom(BLMOKOLNLPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BLMOKOLNLPM(BLMOKOLNLPM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLMOKOLNLPM);
	}

	public override RepeatedField<OKMGEHFELJB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BLMOKOLNLPM Clone()
	{
		return new BLMOKOLNLPM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BLMOKOLNLPM FAGMGGJEEDO)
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
	public BLMOKOLNLPM()
	{
	}
}
