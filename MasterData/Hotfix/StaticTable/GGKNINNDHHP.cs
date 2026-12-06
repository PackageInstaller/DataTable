using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGKNINNDHHP : global::LINLNMOMNGG<KDDEOAMEKBJ>, IMessage<GGKNINNDHHP>, IMessage, IEquatable<GGKNINNDHHP>, IDeepCloneable<GGKNINNDHHP>
{
	private static readonly MessageParser<GGKNINNDHHP> MMNJJHHIGGP = new MessageParser<GGKNINNDHHP>(() => new GGKNINNDHHP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KDDEOAMEKBJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KDDEOAMEKBJ.IDHIIDONIOL);

	private readonly RepeatedField<KDDEOAMEKBJ> LOMMLHFDEBO = new RepeatedField<KDDEOAMEKBJ>();

	[DebuggerNonUserCode]
	public static MessageParser<GGKNINNDHHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HolidayReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KDDEOAMEKBJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(GGKNINNDHHP FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGKNINNDHHP);
	}

	public override RepeatedField<KDDEOAMEKBJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GGKNINNDHHP(GGKNINNDHHP FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GGKNINNDHHP Clone()
	{
		return new GGKNINNDHHP(this);
	}

	[DebuggerNonUserCode]
	public GGKNINNDHHP()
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
	public void MergeFrom(GGKNINNDHHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
