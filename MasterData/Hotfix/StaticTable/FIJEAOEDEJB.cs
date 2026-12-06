using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FIJEAOEDEJB : global::LINLNMOMNGG<IAIFPAOLDII>, IMessage<FIJEAOEDEJB>, IMessage, IEquatable<FIJEAOEDEJB>, IDeepCloneable<FIJEAOEDEJB>
{
	private static readonly MessageParser<FIJEAOEDEJB> MMNJJHHIGGP = new MessageParser<FIJEAOEDEJB>(() => new FIJEAOEDEJB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IAIFPAOLDII> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IAIFPAOLDII.IDHIIDONIOL);

	private readonly RepeatedField<IAIFPAOLDII> LOMMLHFDEBO = new RepeatedField<IAIFPAOLDII>();

	[DebuggerNonUserCode]
	public static MessageParser<FIJEAOEDEJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TutorialPageTagsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IAIFPAOLDII> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FIJEAOEDEJB Clone()
	{
		return new FIJEAOEDEJB(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<IAIFPAOLDII> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FIJEAOEDEJB(FIJEAOEDEJB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIJEAOEDEJB);
	}

	[DebuggerNonUserCode]
	public bool Equals(FIJEAOEDEJB FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FIJEAOEDEJB FAGMGGJEEDO)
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
	public FIJEAOEDEJB()
	{
	}
}
