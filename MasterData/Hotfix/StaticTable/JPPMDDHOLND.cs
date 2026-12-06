using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JPPMDDHOLND : global::LINLNMOMNGG<HGMHLHPCBHH>, IMessage<JPPMDDHOLND>, IMessage, IEquatable<JPPMDDHOLND>, IDeepCloneable<JPPMDDHOLND>
{
	private static readonly MessageParser<JPPMDDHOLND> MMNJJHHIGGP = new MessageParser<JPPMDDHOLND>(() => new JPPMDDHOLND());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HGMHLHPCBHH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HGMHLHPCBHH.IDHIIDONIOL);

	private readonly RepeatedField<HGMHLHPCBHH> LOMMLHFDEBO = new RepeatedField<HGMHLHPCBHH>();

	[DebuggerNonUserCode]
	public static MessageParser<JPPMDDHOLND> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsDropGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HGMHLHPCBHH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<HGMHLHPCBHH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JPPMDDHOLND FAGMGGJEEDO)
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
	public void MergeFrom(JPPMDDHOLND FAGMGGJEEDO)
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
	public JPPMDDHOLND Clone()
	{
		return new JPPMDDHOLND(this);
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPPMDDHOLND);
	}

	[DebuggerNonUserCode]
	public JPPMDDHOLND()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JPPMDDHOLND(JPPMDDHOLND FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
