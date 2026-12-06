using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KKCFJDMPMMG : global::LINLNMOMNGG<OKMEMFFONGB>, IMessage<KKCFJDMPMMG>, IMessage, IEquatable<KKCFJDMPMMG>, IDeepCloneable<KKCFJDMPMMG>
{
	private static readonly MessageParser<KKCFJDMPMMG> MMNJJHHIGGP = new MessageParser<KKCFJDMPMMG>(() => new KKCFJDMPMMG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OKMEMFFONGB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OKMEMFFONGB.IDHIIDONIOL);

	private readonly RepeatedField<OKMEMFFONGB> LOMMLHFDEBO = new RepeatedField<OKMEMFFONGB>();

	[DebuggerNonUserCode]
	public static MessageParser<KKCFJDMPMMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonBuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OKMEMFFONGB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KKCFJDMPMMG Clone()
	{
		return new KKCFJDMPMMG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KKCFJDMPMMG FAGMGGJEEDO)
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

	public override RepeatedField<OKMEMFFONGB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KKCFJDMPMMG(KKCFJDMPMMG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KKCFJDMPMMG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KKCFJDMPMMG FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKCFJDMPMMG);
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
}
