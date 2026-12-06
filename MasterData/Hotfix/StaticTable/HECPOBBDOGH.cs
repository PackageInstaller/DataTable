using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HECPOBBDOGH : global::LINLNMOMNGG<PJDFOIGDLKE>, IMessage<HECPOBBDOGH>, IMessage, IEquatable<HECPOBBDOGH>, IDeepCloneable<HECPOBBDOGH>
{
	private static readonly MessageParser<HECPOBBDOGH> MMNJJHHIGGP = new MessageParser<HECPOBBDOGH>(() => new HECPOBBDOGH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PJDFOIGDLKE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PJDFOIGDLKE.IDHIIDONIOL);

	private readonly RepeatedField<PJDFOIGDLKE> LOMMLHFDEBO = new RepeatedField<PJDFOIGDLKE>();

	[DebuggerNonUserCode]
	public static MessageParser<HECPOBBDOGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpCycleRewardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PJDFOIGDLKE> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<PJDFOIGDLKE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(HECPOBBDOGH FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HECPOBBDOGH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HECPOBBDOGH FAGMGGJEEDO)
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
	public HECPOBBDOGH()
	{
	}

	[DebuggerNonUserCode]
	public HECPOBBDOGH Clone()
	{
		return new HECPOBBDOGH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HECPOBBDOGH(HECPOBBDOGH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
