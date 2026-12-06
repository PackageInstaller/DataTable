using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKIPNKFBBKB : global::LINLNMOMNGG<KMIHDEMGKHI>, IMessage<OKIPNKFBBKB>, IMessage, IEquatable<OKIPNKFBBKB>, IDeepCloneable<OKIPNKFBBKB>
{
	private static readonly MessageParser<OKIPNKFBBKB> MMNJJHHIGGP = new MessageParser<OKIPNKFBBKB>(() => new OKIPNKFBBKB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KMIHDEMGKHI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KMIHDEMGKHI.IDHIIDONIOL);

	private readonly RepeatedField<KMIHDEMGKHI> LOMMLHFDEBO = new RepeatedField<KMIHDEMGKHI>();

	[DebuggerNonUserCode]
	public static MessageParser<OKIPNKFBBKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonItemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KMIHDEMGKHI> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<KMIHDEMGKHI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OKIPNKFBBKB(OKIPNKFBBKB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKIPNKFBBKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKIPNKFBBKB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OKIPNKFBBKB()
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OKIPNKFBBKB Clone()
	{
		return new OKIPNKFBBKB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OKIPNKFBBKB FAGMGGJEEDO)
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
}
