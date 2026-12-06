using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OHGFENCABJP : global::LINLNMOMNGG<AFGHFJBCMNJ>, IMessage<OHGFENCABJP>, IMessage, IEquatable<OHGFENCABJP>, IDeepCloneable<OHGFENCABJP>
{
	private static readonly MessageParser<OHGFENCABJP> MMNJJHHIGGP = new MessageParser<OHGFENCABJP>(() => new OHGFENCABJP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AFGHFJBCMNJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AFGHFJBCMNJ.IDHIIDONIOL);

	private readonly RepeatedField<AFGHFJBCMNJ> LOMMLHFDEBO = new RepeatedField<AFGHFJBCMNJ>();

	[DebuggerNonUserCode]
	public static MessageParser<OHGFENCABJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEquipDurReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AFGHFJBCMNJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(OHGFENCABJP FAGMGGJEEDO)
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
	public OHGFENCABJP(OHGFENCABJP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public OHGFENCABJP()
	{
	}

	[DebuggerNonUserCode]
	public OHGFENCABJP Clone()
	{
		return new OHGFENCABJP(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHGFENCABJP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OHGFENCABJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<AFGHFJBCMNJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
}
