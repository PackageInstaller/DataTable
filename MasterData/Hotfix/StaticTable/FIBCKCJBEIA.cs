using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FIBCKCJBEIA : global::LINLNMOMNGG<DJBOECAFAOB>, IMessage<FIBCKCJBEIA>, IMessage, IEquatable<FIBCKCJBEIA>, IDeepCloneable<FIBCKCJBEIA>
{
	private static readonly MessageParser<FIBCKCJBEIA> MMNJJHHIGGP = new MessageParser<FIBCKCJBEIA>(() => new FIBCKCJBEIA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DJBOECAFAOB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DJBOECAFAOB.IDHIIDONIOL);

	private readonly RepeatedField<DJBOECAFAOB> LOMMLHFDEBO = new RepeatedField<DJBOECAFAOB>();

	[DebuggerNonUserCode]
	public static MessageParser<FIBCKCJBEIA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspVoiceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DJBOECAFAOB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(FIBCKCJBEIA FAGMGGJEEDO)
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

	public override RepeatedField<DJBOECAFAOB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FIBCKCJBEIA()
	{
	}

	[DebuggerNonUserCode]
	public FIBCKCJBEIA Clone()
	{
		return new FIBCKCJBEIA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FIBCKCJBEIA(FIBCKCJBEIA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIBCKCJBEIA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FIBCKCJBEIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
