using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBDKFECIFMB : global::LINLNMOMNGG<HKCMNHKMODH>, IMessage<JBDKFECIFMB>, IMessage, IEquatable<JBDKFECIFMB>, IDeepCloneable<JBDKFECIFMB>
{
	private static readonly MessageParser<JBDKFECIFMB> MMNJJHHIGGP = new MessageParser<JBDKFECIFMB>(() => new JBDKFECIFMB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HKCMNHKMODH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HKCMNHKMODH.IDHIIDONIOL);

	private readonly RepeatedField<HKCMNHKMODH> LOMMLHFDEBO = new RepeatedField<HKCMNHKMODH>();

	[DebuggerNonUserCode]
	public static MessageParser<JBDKFECIFMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterAvgReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HKCMNHKMODH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(JBDKFECIFMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<HKCMNHKMODH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JBDKFECIFMB Clone()
	{
		return new JBDKFECIFMB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JBDKFECIFMB FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JBDKFECIFMB(JBDKFECIFMB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBDKFECIFMB);
	}

	[DebuggerNonUserCode]
	public JBDKFECIFMB()
	{
	}
}
