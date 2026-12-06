using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NPACLCDKPCI : global::LINLNMOMNGG<EBNFBCFCGLE>, IMessage<NPACLCDKPCI>, IMessage, IEquatable<NPACLCDKPCI>, IDeepCloneable<NPACLCDKPCI>
{
	private static readonly MessageParser<NPACLCDKPCI> MMNJJHHIGGP = new MessageParser<NPACLCDKPCI>(() => new NPACLCDKPCI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EBNFBCFCGLE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EBNFBCFCGLE.IDHIIDONIOL);

	private readonly RepeatedField<EBNFBCFCGLE> LOMMLHFDEBO = new RepeatedField<EBNFBCFCGLE>();

	[DebuggerNonUserCode]
	public static MessageParser<NPACLCDKPCI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsRefreshPriceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EBNFBCFCGLE> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<EBNFBCFCGLE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NPACLCDKPCI Clone()
	{
		return new NPACLCDKPCI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NPACLCDKPCI FAGMGGJEEDO)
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
	public NPACLCDKPCI()
	{
	}

	[DebuggerNonUserCode]
	public NPACLCDKPCI(NPACLCDKPCI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPACLCDKPCI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPACLCDKPCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
