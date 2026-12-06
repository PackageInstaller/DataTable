using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EKIPJLDFEKE : global::LINLNMOMNGG<GGCJNLGIJMO>, IMessage<EKIPJLDFEKE>, IMessage, IEquatable<EKIPJLDFEKE>, IDeepCloneable<EKIPJLDFEKE>
{
	private static readonly MessageParser<EKIPJLDFEKE> MMNJJHHIGGP = new MessageParser<EKIPJLDFEKE>(() => new EKIPJLDFEKE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GGCJNLGIJMO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GGCJNLGIJMO.IDHIIDONIOL);

	private readonly RepeatedField<GGCJNLGIJMO> LOMMLHFDEBO = new RepeatedField<GGCJNLGIJMO>();

	[DebuggerNonUserCode]
	public static MessageParser<EKIPJLDFEKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarPhaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GGCJNLGIJMO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EKIPJLDFEKE Clone()
	{
		return new EKIPJLDFEKE(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(EKIPJLDFEKE FAGMGGJEEDO)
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

	public override RepeatedField<GGCJNLGIJMO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EKIPJLDFEKE(EKIPJLDFEKE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EKIPJLDFEKE FAGMGGJEEDO)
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
	public EKIPJLDFEKE()
	{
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKIPJLDFEKE);
	}
}
