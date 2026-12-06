using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KECLHICCJLO : global::LINLNMOMNGG<KBLBDECKKFN>, IMessage<KECLHICCJLO>, IMessage, IEquatable<KECLHICCJLO>, IDeepCloneable<KECLHICCJLO>
{
	private static readonly MessageParser<KECLHICCJLO> MMNJJHHIGGP = new MessageParser<KECLHICCJLO>(() => new KECLHICCJLO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KBLBDECKKFN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KBLBDECKKFN.IDHIIDONIOL);

	private readonly RepeatedField<KBLBDECKKFN> LOMMLHFDEBO = new RepeatedField<KBLBDECKKFN>();

	[DebuggerNonUserCode]
	public static MessageParser<KECLHICCJLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalTaskParameterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KBLBDECKKFN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KECLHICCJLO Clone()
	{
		return new KECLHICCJLO(this);
	}

	public override RepeatedField<KBLBDECKKFN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KECLHICCJLO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KECLHICCJLO);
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
	public KECLHICCJLO(KECLHICCJLO FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(KECLHICCJLO FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KECLHICCJLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
