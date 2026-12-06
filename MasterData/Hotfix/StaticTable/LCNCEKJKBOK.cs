using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LCNCEKJKBOK : global::LINLNMOMNGG<OFIDBMOEFKA>, IMessage<LCNCEKJKBOK>, IMessage, IEquatable<LCNCEKJKBOK>, IDeepCloneable<LCNCEKJKBOK>
{
	private static readonly MessageParser<LCNCEKJKBOK> MMNJJHHIGGP = new MessageParser<LCNCEKJKBOK>(() => new LCNCEKJKBOK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OFIDBMOEFKA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OFIDBMOEFKA.IDHIIDONIOL);

	private readonly RepeatedField<OFIDBMOEFKA> LOMMLHFDEBO = new RepeatedField<OFIDBMOEFKA>();

	[DebuggerNonUserCode]
	public static MessageParser<LCNCEKJKBOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonLayerReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OFIDBMOEFKA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCNCEKJKBOK);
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(LCNCEKJKBOK FAGMGGJEEDO)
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
	public LCNCEKJKBOK(LCNCEKJKBOK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LCNCEKJKBOK Clone()
	{
		return new LCNCEKJKBOK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LCNCEKJKBOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LCNCEKJKBOK()
	{
	}

	public override RepeatedField<OFIDBMOEFKA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
