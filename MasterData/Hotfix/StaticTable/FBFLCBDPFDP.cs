using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FBFLCBDPFDP : global::LINLNMOMNGG<LMNEJFKDELK>, IMessage<FBFLCBDPFDP>, IMessage, IEquatable<FBFLCBDPFDP>, IDeepCloneable<FBFLCBDPFDP>
{
	private static readonly MessageParser<FBFLCBDPFDP> MMNJJHHIGGP = new MessageParser<FBFLCBDPFDP>(() => new FBFLCBDPFDP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LMNEJFKDELK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LMNEJFKDELK.IDHIIDONIOL);

	private readonly RepeatedField<LMNEJFKDELK> LOMMLHFDEBO = new RepeatedField<LMNEJFKDELK>();

	[DebuggerNonUserCode]
	public static MessageParser<FBFLCBDPFDP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleQuestionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LMNEJFKDELK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(FBFLCBDPFDP FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBFLCBDPFDP);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<LMNEJFKDELK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FBFLCBDPFDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FBFLCBDPFDP()
	{
	}

	[DebuggerNonUserCode]
	public FBFLCBDPFDP Clone()
	{
		return new FBFLCBDPFDP(this);
	}

	[DebuggerNonUserCode]
	public FBFLCBDPFDP(FBFLCBDPFDP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
