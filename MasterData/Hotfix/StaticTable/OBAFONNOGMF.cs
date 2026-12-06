using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBAFONNOGMF : global::LINLNMOMNGG<KDJHIPKDKBJ>, IMessage<OBAFONNOGMF>, IMessage, IEquatable<OBAFONNOGMF>, IDeepCloneable<OBAFONNOGMF>
{
	private static readonly MessageParser<OBAFONNOGMF> MMNJJHHIGGP = new MessageParser<OBAFONNOGMF>(() => new OBAFONNOGMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KDJHIPKDKBJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KDJHIPKDKBJ.IDHIIDONIOL);

	private readonly RepeatedField<KDJHIPKDKBJ> LOMMLHFDEBO = new RepeatedField<KDJHIPKDKBJ>();

	[DebuggerNonUserCode]
	public static MessageParser<OBAFONNOGMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayerThemeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KDJHIPKDKBJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBAFONNOGMF);
	}

	[DebuggerNonUserCode]
	public OBAFONNOGMF Clone()
	{
		return new OBAFONNOGMF(this);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OBAFONNOGMF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBAFONNOGMF FAGMGGJEEDO)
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
	public OBAFONNOGMF(OBAFONNOGMF FAGMGGJEEDO)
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
	public bool Equals(OBAFONNOGMF FAGMGGJEEDO)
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

	public override RepeatedField<KDJHIPKDKBJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
