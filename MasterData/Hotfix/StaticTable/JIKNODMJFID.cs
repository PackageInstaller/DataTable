using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JIKNODMJFID : global::LINLNMOMNGG<BOMAOJKJEJK>, IMessage<JIKNODMJFID>, IMessage, IEquatable<JIKNODMJFID>, IDeepCloneable<JIKNODMJFID>
{
	private static readonly MessageParser<JIKNODMJFID> MMNJJHHIGGP = new MessageParser<JIKNODMJFID>(() => new JIKNODMJFID());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BOMAOJKJEJK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BOMAOJKJEJK.IDHIIDONIOL);

	private readonly RepeatedField<BOMAOJKJEJK> LOMMLHFDEBO = new RepeatedField<BOMAOJKJEJK>();

	[DebuggerNonUserCode]
	public static MessageParser<JIKNODMJFID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzCartpointDepotReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BOMAOJKJEJK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(JIKNODMJFID FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIKNODMJFID);
	}

	[DebuggerNonUserCode]
	public JIKNODMJFID Clone()
	{
		return new JIKNODMJFID(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(JIKNODMJFID FAGMGGJEEDO)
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
	public JIKNODMJFID(JIKNODMJFID FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public JIKNODMJFID()
	{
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

	public override RepeatedField<BOMAOJKJEJK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
