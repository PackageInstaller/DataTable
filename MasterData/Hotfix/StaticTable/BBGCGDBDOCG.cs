using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BBGCGDBDOCG : global::LINLNMOMNGG<MJNKNGIKHML>, IMessage<BBGCGDBDOCG>, IMessage, IEquatable<BBGCGDBDOCG>, IDeepCloneable<BBGCGDBDOCG>
{
	private static readonly MessageParser<BBGCGDBDOCG> MMNJJHHIGGP = new MessageParser<BBGCGDBDOCG>(() => new BBGCGDBDOCG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MJNKNGIKHML> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MJNKNGIKHML.IDHIIDONIOL);

	private readonly RepeatedField<MJNKNGIKHML> LOMMLHFDEBO = new RepeatedField<MJNKNGIKHML>();

	[DebuggerNonUserCode]
	public static MessageParser<BBGCGDBDOCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossVoucherRewardsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MJNKNGIKHML> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BBGCGDBDOCG(BBGCGDBDOCG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<MJNKNGIKHML> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public BBGCGDBDOCG()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(BBGCGDBDOCG FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BBGCGDBDOCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BBGCGDBDOCG Clone()
	{
		return new BBGCGDBDOCG(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBGCGDBDOCG);
	}
}
