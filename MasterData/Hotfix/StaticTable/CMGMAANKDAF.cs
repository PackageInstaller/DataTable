using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CMGMAANKDAF : global::LINLNMOMNGG<DDCBKGMAOOF>, IMessage<CMGMAANKDAF>, IMessage, IEquatable<CMGMAANKDAF>, IDeepCloneable<CMGMAANKDAF>
{
	private static readonly MessageParser<CMGMAANKDAF> MMNJJHHIGGP = new MessageParser<CMGMAANKDAF>(() => new CMGMAANKDAF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DDCBKGMAOOF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DDCBKGMAOOF.IDHIIDONIOL);

	private readonly RepeatedField<DDCBKGMAOOF> LOMMLHFDEBO = new RepeatedField<DDCBKGMAOOF>();

	[DebuggerNonUserCode]
	public static MessageParser<CMGMAANKDAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRewardPoolReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DDCBKGMAOOF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMGMAANKDAF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CMGMAANKDAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CMGMAANKDAF FAGMGGJEEDO)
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
	public CMGMAANKDAF Clone()
	{
		return new CMGMAANKDAF(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CMGMAANKDAF()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public CMGMAANKDAF(CMGMAANKDAF FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<DDCBKGMAOOF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
