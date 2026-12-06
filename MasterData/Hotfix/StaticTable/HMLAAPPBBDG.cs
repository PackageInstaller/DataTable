using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMLAAPPBBDG : global::LINLNMOMNGG<JJPCJOHEOHD>, IMessage<HMLAAPPBBDG>, IMessage, IEquatable<HMLAAPPBBDG>, IDeepCloneable<HMLAAPPBBDG>
{
	private static readonly MessageParser<HMLAAPPBBDG> MMNJJHHIGGP = new MessageParser<HMLAAPPBBDG>(() => new HMLAAPPBBDG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JJPCJOHEOHD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JJPCJOHEOHD.IDHIIDONIOL);

	private readonly RepeatedField<JJPCJOHEOHD> LOMMLHFDEBO = new RepeatedField<JJPCJOHEOHD>();

	[DebuggerNonUserCode]
	public static MessageParser<HMLAAPPBBDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DeeplinkReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JJPCJOHEOHD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HMLAAPPBBDG()
	{
	}

	[DebuggerNonUserCode]
	public HMLAAPPBBDG Clone()
	{
		return new HMLAAPPBBDG(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public void MergeFrom(HMLAAPPBBDG FAGMGGJEEDO)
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

	public override RepeatedField<JJPCJOHEOHD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(HMLAAPPBBDG FAGMGGJEEDO)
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
	public HMLAAPPBBDG(HMLAAPPBBDG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMLAAPPBBDG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
