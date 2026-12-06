using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LKHJINIMJKI : global::LINLNMOMNGG<AKBMBPGPPOH>, IMessage<LKHJINIMJKI>, IMessage, IEquatable<LKHJINIMJKI>, IDeepCloneable<LKHJINIMJKI>
{
	private static readonly MessageParser<LKHJINIMJKI> MMNJJHHIGGP = new MessageParser<LKHJINIMJKI>(() => new LKHJINIMJKI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AKBMBPGPPOH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AKBMBPGPPOH.IDHIIDONIOL);

	private readonly RepeatedField<AKBMBPGPPOH> LOMMLHFDEBO = new RepeatedField<AKBMBPGPPOH>();

	[DebuggerNonUserCode]
	public static MessageParser<LKHJINIMJKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipCoreChipBreakReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AKBMBPGPPOH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LKHJINIMJKI(LKHJINIMJKI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public LKHJINIMJKI Clone()
	{
		return new LKHJINIMJKI(this);
	}

	public override RepeatedField<AKBMBPGPPOH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKHJINIMJKI FAGMGGJEEDO)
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
	public LKHJINIMJKI()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKHJINIMJKI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(LKHJINIMJKI FAGMGGJEEDO)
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
}
