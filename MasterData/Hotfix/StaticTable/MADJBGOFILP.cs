using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MADJBGOFILP : global::LINLNMOMNGG<LFDFIFBFDOJ>, IMessage<MADJBGOFILP>, IMessage, IEquatable<MADJBGOFILP>, IDeepCloneable<MADJBGOFILP>
{
	private static readonly MessageParser<MADJBGOFILP> MMNJJHHIGGP = new MessageParser<MADJBGOFILP>(() => new MADJBGOFILP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LFDFIFBFDOJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LFDFIFBFDOJ.IDHIIDONIOL);

	private readonly RepeatedField<LFDFIFBFDOJ> LOMMLHFDEBO = new RepeatedField<LFDFIFBFDOJ>();

	[DebuggerNonUserCode]
	public static MessageParser<MADJBGOFILP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSettingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LFDFIFBFDOJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MADJBGOFILP(MADJBGOFILP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MADJBGOFILP FAGMGGJEEDO)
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
	public bool Equals(MADJBGOFILP FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MADJBGOFILP);
	}

	public override RepeatedField<LFDFIFBFDOJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MADJBGOFILP Clone()
	{
		return new MADJBGOFILP(this);
	}

	[DebuggerNonUserCode]
	public MADJBGOFILP()
	{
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
