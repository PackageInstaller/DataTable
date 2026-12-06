using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LIBKJOEPMMF : global::LINLNMOMNGG<OFBELCONCFI>, IMessage<LIBKJOEPMMF>, IMessage, IEquatable<LIBKJOEPMMF>, IDeepCloneable<LIBKJOEPMMF>
{
	private static readonly MessageParser<LIBKJOEPMMF> MMNJJHHIGGP = new MessageParser<LIBKJOEPMMF>(() => new LIBKJOEPMMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OFBELCONCFI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OFBELCONCFI.IDHIIDONIOL);

	private readonly RepeatedField<OFBELCONCFI> LOMMLHFDEBO = new RepeatedField<OFBELCONCFI>();

	[DebuggerNonUserCode]
	public static MessageParser<LIBKJOEPMMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TimeConditionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OFBELCONCFI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LIBKJOEPMMF()
	{
	}

	[DebuggerNonUserCode]
	public LIBKJOEPMMF Clone()
	{
		return new LIBKJOEPMMF(this);
	}

	[DebuggerNonUserCode]
	public LIBKJOEPMMF(LIBKJOEPMMF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LIBKJOEPMMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LIBKJOEPMMF FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<OFBELCONCFI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIBKJOEPMMF);
	}
}
