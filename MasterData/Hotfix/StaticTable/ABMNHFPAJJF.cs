using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ABMNHFPAJJF : global::LINLNMOMNGG<KJDHGNEBEPI>, IMessage<ABMNHFPAJJF>, IMessage, IEquatable<ABMNHFPAJJF>, IDeepCloneable<ABMNHFPAJJF>
{
	private static readonly MessageParser<ABMNHFPAJJF> MMNJJHHIGGP = new MessageParser<ABMNHFPAJJF>(() => new ABMNHFPAJJF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KJDHGNEBEPI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KJDHGNEBEPI.IDHIIDONIOL);

	private readonly RepeatedField<KJDHGNEBEPI> LOMMLHFDEBO = new RepeatedField<KJDHGNEBEPI>();

	[DebuggerNonUserCode]
	public static MessageParser<ABMNHFPAJJF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpDummyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KJDHGNEBEPI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(ABMNHFPAJJF FAGMGGJEEDO)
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

	public override RepeatedField<KJDHGNEBEPI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABMNHFPAJJF);
	}

	[DebuggerNonUserCode]
	public ABMNHFPAJJF(ABMNHFPAJJF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public ABMNHFPAJJF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ABMNHFPAJJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ABMNHFPAJJF Clone()
	{
		return new ABMNHFPAJJF(this);
	}
}
