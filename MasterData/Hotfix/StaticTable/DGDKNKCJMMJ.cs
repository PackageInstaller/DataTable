using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DGDKNKCJMMJ : global::LINLNMOMNGG<HADMJIALLOH>, IMessage<DGDKNKCJMMJ>, IMessage, IEquatable<DGDKNKCJMMJ>, IDeepCloneable<DGDKNKCJMMJ>
{
	private static readonly MessageParser<DGDKNKCJMMJ> MMNJJHHIGGP = new MessageParser<DGDKNKCJMMJ>(() => new DGDKNKCJMMJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HADMJIALLOH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HADMJIALLOH.IDHIIDONIOL);

	private readonly RepeatedField<HADMJIALLOH> LOMMLHFDEBO = new RepeatedField<HADMJIALLOH>();

	[DebuggerNonUserCode]
	public static MessageParser<DGDKNKCJMMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsQuestMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HADMJIALLOH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DGDKNKCJMMJ Clone()
	{
		return new DGDKNKCJMMJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DGDKNKCJMMJ FAGMGGJEEDO)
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
	public DGDKNKCJMMJ(DGDKNKCJMMJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<HADMJIALLOH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGDKNKCJMMJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DGDKNKCJMMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public DGDKNKCJMMJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
