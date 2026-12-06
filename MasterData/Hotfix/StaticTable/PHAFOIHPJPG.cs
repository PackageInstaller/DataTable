using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PHAFOIHPJPG : global::LINLNMOMNGG<DKBMEEBBBKN>, IMessage<PHAFOIHPJPG>, IMessage, IEquatable<PHAFOIHPJPG>, IDeepCloneable<PHAFOIHPJPG>
{
	private static readonly MessageParser<PHAFOIHPJPG> MMNJJHHIGGP = new MessageParser<PHAFOIHPJPG>(() => new PHAFOIHPJPG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DKBMEEBBBKN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DKBMEEBBBKN.IDHIIDONIOL);

	private readonly RepeatedField<DKBMEEBBBKN> LOMMLHFDEBO = new RepeatedField<DKBMEEBBBKN>();

	[DebuggerNonUserCode]
	public static MessageParser<PHAFOIHPJPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleLogicScriptReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DKBMEEBBBKN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PHAFOIHPJPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<DKBMEEBBBKN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(PHAFOIHPJPG FAGMGGJEEDO)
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
	public PHAFOIHPJPG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHAFOIHPJPG);
	}

	[DebuggerNonUserCode]
	public PHAFOIHPJPG(PHAFOIHPJPG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PHAFOIHPJPG Clone()
	{
		return new PHAFOIHPJPG(this);
	}
}
