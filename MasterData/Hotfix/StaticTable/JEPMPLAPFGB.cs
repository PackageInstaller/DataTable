using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JEPMPLAPFGB : global::LINLNMOMNGG<OMPPPPLGCLH>, IMessage<JEPMPLAPFGB>, IMessage, IEquatable<JEPMPLAPFGB>, IDeepCloneable<JEPMPLAPFGB>
{
	private static readonly MessageParser<JEPMPLAPFGB> MMNJJHHIGGP = new MessageParser<JEPMPLAPFGB>(() => new JEPMPLAPFGB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OMPPPPLGCLH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OMPPPPLGCLH.IDHIIDONIOL);

	private readonly RepeatedField<OMPPPPLGCLH> LOMMLHFDEBO = new RepeatedField<OMPPPPLGCLH>();

	[DebuggerNonUserCode]
	public static MessageParser<JEPMPLAPFGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OMPPPPLGCLH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JEPMPLAPFGB(JEPMPLAPFGB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<OMPPPPLGCLH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEPMPLAPFGB);
	}

	[DebuggerNonUserCode]
	public bool Equals(JEPMPLAPFGB FAGMGGJEEDO)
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
	public JEPMPLAPFGB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEPMPLAPFGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JEPMPLAPFGB Clone()
	{
		return new JEPMPLAPFGB(this);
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
}
