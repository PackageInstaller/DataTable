using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECCDGBJNELN : global::LINLNMOMNGG<DCPHHIKGJKC>, IMessage<ECCDGBJNELN>, IMessage, IEquatable<ECCDGBJNELN>, IDeepCloneable<ECCDGBJNELN>
{
	private static readonly MessageParser<ECCDGBJNELN> MMNJJHHIGGP = new MessageParser<ECCDGBJNELN>(() => new ECCDGBJNELN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DCPHHIKGJKC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DCPHHIKGJKC.IDHIIDONIOL);

	private readonly RepeatedField<DCPHHIKGJKC> LOMMLHFDEBO = new RepeatedField<DCPHHIKGJKC>();

	[DebuggerNonUserCode]
	public static MessageParser<ECCDGBJNELN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeOpeningSelectionpoolReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DCPHHIKGJKC> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<DCPHHIKGJKC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECCDGBJNELN);
	}

	[DebuggerNonUserCode]
	public bool Equals(ECCDGBJNELN FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECCDGBJNELN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public ECCDGBJNELN(ECCDGBJNELN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public ECCDGBJNELN Clone()
	{
		return new ECCDGBJNELN(this);
	}

	[DebuggerNonUserCode]
	public ECCDGBJNELN()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
