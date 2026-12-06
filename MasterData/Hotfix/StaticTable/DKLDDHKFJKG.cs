using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DKLDDHKFJKG : global::LINLNMOMNGG<IHFHCENLHCO>, IMessage<DKLDDHKFJKG>, IMessage, IEquatable<DKLDDHKFJKG>, IDeepCloneable<DKLDDHKFJKG>
{
	private static readonly MessageParser<DKLDDHKFJKG> MMNJJHHIGGP = new MessageParser<DKLDDHKFJKG>(() => new DKLDDHKFJKG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IHFHCENLHCO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IHFHCENLHCO.IDHIIDONIOL);

	private readonly RepeatedField<IHFHCENLHCO> LOMMLHFDEBO = new RepeatedField<IHFHCENLHCO>();

	[DebuggerNonUserCode]
	public static MessageParser<DKLDDHKFJKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonCharReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IHFHCENLHCO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKLDDHKFJKG);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DKLDDHKFJKG FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DKLDDHKFJKG FAGMGGJEEDO)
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

	public override RepeatedField<IHFHCENLHCO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DKLDDHKFJKG Clone()
	{
		return new DKLDDHKFJKG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DKLDDHKFJKG()
	{
	}

	[DebuggerNonUserCode]
	public DKLDDHKFJKG(DKLDDHKFJKG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
