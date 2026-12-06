using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FAHIPJJNJOE : global::LINLNMOMNGG<IAIFOCOKFKP>, IMessage<FAHIPJJNJOE>, IMessage, IEquatable<FAHIPJJNJOE>, IDeepCloneable<FAHIPJJNJOE>
{
	private static readonly MessageParser<FAHIPJJNJOE> MMNJJHHIGGP = new MessageParser<FAHIPJJNJOE>(() => new FAHIPJJNJOE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IAIFOCOKFKP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IAIFOCOKFKP.IDHIIDONIOL);

	private readonly RepeatedField<IAIFOCOKFKP> LOMMLHFDEBO = new RepeatedField<IAIFOCOKFKP>();

	[DebuggerNonUserCode]
	public static MessageParser<FAHIPJJNJOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonEntryReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IAIFOCOKFKP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FAHIPJJNJOE(FAHIPJJNJOE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FAHIPJJNJOE FAGMGGJEEDO)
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
	public FAHIPJJNJOE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FAHIPJJNJOE FAGMGGJEEDO)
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

	public override RepeatedField<IAIFOCOKFKP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FAHIPJJNJOE Clone()
	{
		return new FAHIPJJNJOE(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAHIPJJNJOE);
	}
}
