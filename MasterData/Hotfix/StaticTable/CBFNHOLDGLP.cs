using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CBFNHOLDGLP : global::LINLNMOMNGG<CMEANPILAEG>, IMessage<CBFNHOLDGLP>, IMessage, IEquatable<CBFNHOLDGLP>, IDeepCloneable<CBFNHOLDGLP>
{
	private static readonly MessageParser<CBFNHOLDGLP> MMNJJHHIGGP = new MessageParser<CBFNHOLDGLP>(() => new CBFNHOLDGLP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CMEANPILAEG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CMEANPILAEG.IDHIIDONIOL);

	private readonly RepeatedField<CMEANPILAEG> LOMMLHFDEBO = new RepeatedField<CMEANPILAEG>();

	[DebuggerNonUserCode]
	public static MessageParser<CBFNHOLDGLP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsItemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CMEANPILAEG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CBFNHOLDGLP()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public void MergeFrom(CBFNHOLDGLP FAGMGGJEEDO)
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
	public CBFNHOLDGLP(CBFNHOLDGLP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(CBFNHOLDGLP FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as CBFNHOLDGLP);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<CMEANPILAEG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CBFNHOLDGLP Clone()
	{
		return new CBFNHOLDGLP(this);
	}
}
