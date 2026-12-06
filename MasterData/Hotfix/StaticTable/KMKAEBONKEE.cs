using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KMKAEBONKEE : global::LINLNMOMNGG<GHBCHNCGMFH>, IMessage<KMKAEBONKEE>, IMessage, IEquatable<KMKAEBONKEE>, IDeepCloneable<KMKAEBONKEE>
{
	private static readonly MessageParser<KMKAEBONKEE> MMNJJHHIGGP = new MessageParser<KMKAEBONKEE>(() => new KMKAEBONKEE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GHBCHNCGMFH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GHBCHNCGMFH.IDHIIDONIOL);

	private readonly RepeatedField<GHBCHNCGMFH> LOMMLHFDEBO = new RepeatedField<GHBCHNCGMFH>();

	[DebuggerNonUserCode]
	public static MessageParser<KMKAEBONKEE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CandycatchStageReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GHBCHNCGMFH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KMKAEBONKEE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KMKAEBONKEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KMKAEBONKEE(KMKAEBONKEE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KMKAEBONKEE()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<GHBCHNCGMFH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KMKAEBONKEE Clone()
	{
		return new KMKAEBONKEE(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(KMKAEBONKEE FAGMGGJEEDO)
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
}
