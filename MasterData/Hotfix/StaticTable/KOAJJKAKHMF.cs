using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KOAJJKAKHMF : global::LINLNMOMNGG<LONAPOBHLPB>, IMessage<KOAJJKAKHMF>, IMessage, IEquatable<KOAJJKAKHMF>, IDeepCloneable<KOAJJKAKHMF>
{
	private static readonly MessageParser<KOAJJKAKHMF> MMNJJHHIGGP = new MessageParser<KOAJJKAKHMF>(() => new KOAJJKAKHMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LONAPOBHLPB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LONAPOBHLPB.IDHIIDONIOL);

	private readonly RepeatedField<LONAPOBHLPB> LOMMLHFDEBO = new RepeatedField<LONAPOBHLPB>();

	[DebuggerNonUserCode]
	public static MessageParser<KOAJJKAKHMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonScoreReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LONAPOBHLPB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KOAJJKAKHMF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KOAJJKAKHMF FAGMGGJEEDO)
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
	public KOAJJKAKHMF Clone()
	{
		return new KOAJJKAKHMF(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KOAJJKAKHMF(KOAJJKAKHMF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<LONAPOBHLPB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOAJJKAKHMF);
	}

	[DebuggerNonUserCode]
	public bool Equals(KOAJJKAKHMF FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}
}
