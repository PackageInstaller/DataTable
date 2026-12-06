using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ALCFIMMOONF : global::LINLNMOMNGG<HMJHIDBDFAK>, IMessage<ALCFIMMOONF>, IMessage, IEquatable<ALCFIMMOONF>, IDeepCloneable<ALCFIMMOONF>
{
	private static readonly MessageParser<ALCFIMMOONF> MMNJJHHIGGP = new MessageParser<ALCFIMMOONF>(() => new ALCFIMMOONF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HMJHIDBDFAK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HMJHIDBDFAK.IDHIIDONIOL);

	private readonly RepeatedField<HMJHIDBDFAK> LOMMLHFDEBO = new RepeatedField<HMJHIDBDFAK>();

	[DebuggerNonUserCode]
	public static MessageParser<ALCFIMMOONF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTargetEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HMJHIDBDFAK> MDOEPDEILIN => LOMMLHFDEBO;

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
	public ALCFIMMOONF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ALCFIMMOONF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALCFIMMOONF);
	}

	public override RepeatedField<HMJHIDBDFAK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public ALCFIMMOONF Clone()
	{
		return new ALCFIMMOONF(this);
	}

	[DebuggerNonUserCode]
	public ALCFIMMOONF(ALCFIMMOONF FAGMGGJEEDO)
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
	public bool Equals(ALCFIMMOONF FAGMGGJEEDO)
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
