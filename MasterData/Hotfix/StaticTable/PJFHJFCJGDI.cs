using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PJFHJFCJGDI : global::LINLNMOMNGG<JNEFJMNGPKP>, IMessage<PJFHJFCJGDI>, IMessage, IEquatable<PJFHJFCJGDI>, IDeepCloneable<PJFHJFCJGDI>
{
	private static readonly MessageParser<PJFHJFCJGDI> MMNJJHHIGGP = new MessageParser<PJFHJFCJGDI>(() => new PJFHJFCJGDI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JNEFJMNGPKP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JNEFJMNGPKP.IDHIIDONIOL);

	private readonly RepeatedField<JNEFJMNGPKP> LOMMLHFDEBO = new RepeatedField<JNEFJMNGPKP>();

	[DebuggerNonUserCode]
	public static MessageParser<PJFHJFCJGDI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyScoreRankReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JNEFJMNGPKP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(PJFHJFCJGDI FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PJFHJFCJGDI(PJFHJFCJGDI FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PJFHJFCJGDI Clone()
	{
		return new PJFHJFCJGDI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PJFHJFCJGDI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PJFHJFCJGDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PJFHJFCJGDI()
	{
	}

	public override RepeatedField<JNEFJMNGPKP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
