using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OMJADIGFKBP : global::LINLNMOMNGG<IMJJBPLLIOA>, IMessage<OMJADIGFKBP>, IMessage, IEquatable<OMJADIGFKBP>, IDeepCloneable<OMJADIGFKBP>
{
	private static readonly MessageParser<OMJADIGFKBP> MMNJJHHIGGP = new MessageParser<OMJADIGFKBP>(() => new OMJADIGFKBP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IMJJBPLLIOA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IMJJBPLLIOA.IDHIIDONIOL);

	private readonly RepeatedField<IMJJBPLLIOA> LOMMLHFDEBO = new RepeatedField<IMJJBPLLIOA>();

	[DebuggerNonUserCode]
	public static MessageParser<OMJADIGFKBP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyEventSectionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IMJJBPLLIOA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OMJADIGFKBP()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMJADIGFKBP);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OMJADIGFKBP(OMJADIGFKBP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<IMJJBPLLIOA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OMJADIGFKBP Clone()
	{
		return new OMJADIGFKBP(this);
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
	public void MergeFrom(OMJADIGFKBP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OMJADIGFKBP FAGMGGJEEDO)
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
}
