using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LCHBFFKFBJG : global::LINLNMOMNGG<JPODAEMLIHE>, IMessage<LCHBFFKFBJG>, IMessage, IEquatable<LCHBFFKFBJG>, IDeepCloneable<LCHBFFKFBJG>
{
	private static readonly MessageParser<LCHBFFKFBJG> MMNJJHHIGGP = new MessageParser<LCHBFFKFBJG>(() => new LCHBFFKFBJG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JPODAEMLIHE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JPODAEMLIHE.IDHIIDONIOL);

	private readonly RepeatedField<JPODAEMLIHE> LOMMLHFDEBO = new RepeatedField<JPODAEMLIHE>();

	[DebuggerNonUserCode]
	public static MessageParser<LCHBFFKFBJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspMonsterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JPODAEMLIHE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCHBFFKFBJG);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LCHBFFKFBJG FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public LCHBFFKFBJG(LCHBFFKFBJG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<JPODAEMLIHE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(LCHBFFKFBJG FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LCHBFFKFBJG Clone()
	{
		return new LCHBFFKFBJG(this);
	}

	[DebuggerNonUserCode]
	public LCHBFFKFBJG()
	{
	}
}
