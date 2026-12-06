using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MCKCBCIHDMG : global::LINLNMOMNGG<GKFEIGOBAHE>, IMessage<MCKCBCIHDMG>, IMessage, IEquatable<MCKCBCIHDMG>, IDeepCloneable<MCKCBCIHDMG>
{
	private static readonly MessageParser<MCKCBCIHDMG> MMNJJHHIGGP = new MessageParser<MCKCBCIHDMG>(() => new MCKCBCIHDMG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GKFEIGOBAHE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GKFEIGOBAHE.IDHIIDONIOL);

	private readonly RepeatedField<GKFEIGOBAHE> LOMMLHFDEBO = new RepeatedField<GKFEIGOBAHE>();

	[DebuggerNonUserCode]
	public static MessageParser<MCKCBCIHDMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageStrongholdReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GKFEIGOBAHE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCKCBCIHDMG);
	}

	[DebuggerNonUserCode]
	public MCKCBCIHDMG(MCKCBCIHDMG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<GKFEIGOBAHE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MCKCBCIHDMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MCKCBCIHDMG FAGMGGJEEDO)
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
	public MCKCBCIHDMG Clone()
	{
		return new MCKCBCIHDMG(this);
	}

	[DebuggerNonUserCode]
	public MCKCBCIHDMG()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
