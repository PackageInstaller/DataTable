using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DDDHLOLGHCE : global::LINLNMOMNGG<MCEAMEKECIA>, IMessage<DDDHLOLGHCE>, IMessage, IEquatable<DDDHLOLGHCE>, IDeepCloneable<DDDHLOLGHCE>
{
	private static readonly MessageParser<DDDHLOLGHCE> MMNJJHHIGGP = new MessageParser<DDDHLOLGHCE>(() => new DDDHLOLGHCE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MCEAMEKECIA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MCEAMEKECIA.IDHIIDONIOL);

	private readonly RepeatedField<MCEAMEKECIA> LOMMLHFDEBO = new RepeatedField<MCEAMEKECIA>();

	[DebuggerNonUserCode]
	public static MessageParser<DDDHLOLGHCE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEmojiReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MCEAMEKECIA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public DDDHLOLGHCE Clone()
	{
		return new DDDHLOLGHCE(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DDDHLOLGHCE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDDHLOLGHCE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDDHLOLGHCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DDDHLOLGHCE(DDDHLOLGHCE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(DDDHLOLGHCE FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<MCEAMEKECIA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
