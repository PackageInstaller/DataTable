using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LEKEJFOKNMN : global::LINLNMOMNGG<BMIKGPLHIFO>, IMessage<LEKEJFOKNMN>, IMessage, IEquatable<LEKEJFOKNMN>, IDeepCloneable<LEKEJFOKNMN>
{
	private static readonly MessageParser<LEKEJFOKNMN> MMNJJHHIGGP = new MessageParser<LEKEJFOKNMN>(() => new LEKEJFOKNMN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BMIKGPLHIFO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BMIKGPLHIFO.IDHIIDONIOL);

	private readonly RepeatedField<BMIKGPLHIFO> LOMMLHFDEBO = new RepeatedField<BMIKGPLHIFO>();

	[DebuggerNonUserCode]
	public static MessageParser<LEKEJFOKNMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventFreeSkinSpecialHintReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BMIKGPLHIFO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LEKEJFOKNMN(LEKEJFOKNMN FAGMGGJEEDO)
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
	public void MergeFrom(LEKEJFOKNMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LEKEJFOKNMN()
	{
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEKEJFOKNMN);
	}

	[DebuggerNonUserCode]
	public LEKEJFOKNMN Clone()
	{
		return new LEKEJFOKNMN(this);
	}

	public override RepeatedField<BMIKGPLHIFO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LEKEJFOKNMN FAGMGGJEEDO)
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
