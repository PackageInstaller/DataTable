using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CKGACIBFGNJ : global::LINLNMOMNGG<KHJCKAEIBGJ>, IMessage<CKGACIBFGNJ>, IMessage, IEquatable<CKGACIBFGNJ>, IDeepCloneable<CKGACIBFGNJ>
{
	private static readonly MessageParser<CKGACIBFGNJ> MMNJJHHIGGP = new MessageParser<CKGACIBFGNJ>(() => new CKGACIBFGNJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KHJCKAEIBGJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KHJCKAEIBGJ.IDHIIDONIOL);

	private readonly RepeatedField<KHJCKAEIBGJ> LOMMLHFDEBO = new RepeatedField<KHJCKAEIBGJ>();

	[DebuggerNonUserCode]
	public static MessageParser<CKGACIBFGNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PastEventStageGoReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KHJCKAEIBGJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKGACIBFGNJ);
	}

	[DebuggerNonUserCode]
	public CKGACIBFGNJ Clone()
	{
		return new CKGACIBFGNJ(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CKGACIBFGNJ()
	{
	}

	public override RepeatedField<KHJCKAEIBGJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(CKGACIBFGNJ FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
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
	public CKGACIBFGNJ(CKGACIBFGNJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CKGACIBFGNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
