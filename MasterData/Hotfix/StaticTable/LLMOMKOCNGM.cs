using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LLMOMKOCNGM : global::LINLNMOMNGG<PJJEIAAPKKL>, IMessage<LLMOMKOCNGM>, IMessage, IEquatable<LLMOMKOCNGM>, IDeepCloneable<LLMOMKOCNGM>
{
	private static readonly MessageParser<LLMOMKOCNGM> MMNJJHHIGGP = new MessageParser<LLMOMKOCNGM>(() => new LLMOMKOCNGM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PJJEIAAPKKL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PJJEIAAPKKL.IDHIIDONIOL);

	private readonly RepeatedField<PJJEIAAPKKL> LOMMLHFDEBO = new RepeatedField<PJJEIAAPKKL>();

	[DebuggerNonUserCode]
	public static MessageParser<LLMOMKOCNGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreClassifyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PJJEIAAPKKL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LLMOMKOCNGM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LLMOMKOCNGM Clone()
	{
		return new LLMOMKOCNGM(this);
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
	public bool Equals(LLMOMKOCNGM FAGMGGJEEDO)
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
	public void MergeFrom(LLMOMKOCNGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<PJJEIAAPKKL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public LLMOMKOCNGM(LLMOMKOCNGM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLMOMKOCNGM);
	}
}
