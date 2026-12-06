using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CGDKAHFFLEH : global::LINLNMOMNGG<JIOFPMCDBFC>, IMessage<CGDKAHFFLEH>, IMessage, IEquatable<CGDKAHFFLEH>, IDeepCloneable<CGDKAHFFLEH>
{
	private static readonly MessageParser<CGDKAHFFLEH> MMNJJHHIGGP = new MessageParser<CGDKAHFFLEH>(() => new CGDKAHFFLEH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JIOFPMCDBFC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JIOFPMCDBFC.IDHIIDONIOL);

	private readonly RepeatedField<JIOFPMCDBFC> LOMMLHFDEBO = new RepeatedField<JIOFPMCDBFC>();

	[DebuggerNonUserCode]
	public static MessageParser<CGDKAHFFLEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterAvgCsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JIOFPMCDBFC> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<JIOFPMCDBFC> GHMPEKMPECH()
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
	public CGDKAHFFLEH(CGDKAHFFLEH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public CGDKAHFFLEH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGDKAHFFLEH);
	}

	[DebuggerNonUserCode]
	public CGDKAHFFLEH Clone()
	{
		return new CGDKAHFFLEH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(CGDKAHFFLEH FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CGDKAHFFLEH FAGMGGJEEDO)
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
}
