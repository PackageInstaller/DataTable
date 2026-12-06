using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PKNIPBDLPPP : global::LINLNMOMNGG<ONFEOKGDFMJ>, IMessage<PKNIPBDLPPP>, IMessage, IEquatable<PKNIPBDLPPP>, IDeepCloneable<PKNIPBDLPPP>
{
	private static readonly MessageParser<PKNIPBDLPPP> MMNJJHHIGGP = new MessageParser<PKNIPBDLPPP>(() => new PKNIPBDLPPP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ONFEOKGDFMJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ONFEOKGDFMJ.IDHIIDONIOL);

	private readonly RepeatedField<ONFEOKGDFMJ> LOMMLHFDEBO = new RepeatedField<ONFEOKGDFMJ>();

	[DebuggerNonUserCode]
	public static MessageParser<PKNIPBDLPPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventMediumGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ONFEOKGDFMJ> MDOEPDEILIN => LOMMLHFDEBO;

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
	public PKNIPBDLPPP Clone()
	{
		return new PKNIPBDLPPP(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKNIPBDLPPP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKNIPBDLPPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PKNIPBDLPPP FAGMGGJEEDO)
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
	public PKNIPBDLPPP(PKNIPBDLPPP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PKNIPBDLPPP()
	{
	}

	public override RepeatedField<ONFEOKGDFMJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
