using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JEEMLNMILDL : global::LINLNMOMNGG<KBEGBLOHJBI>, IMessage<JEEMLNMILDL>, IMessage, IEquatable<JEEMLNMILDL>, IDeepCloneable<JEEMLNMILDL>
{
	private static readonly MessageParser<JEEMLNMILDL> MMNJJHHIGGP = new MessageParser<JEEMLNMILDL>(() => new JEEMLNMILDL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KBEGBLOHJBI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KBEGBLOHJBI.IDHIIDONIOL);

	private readonly RepeatedField<KBEGBLOHJBI> LOMMLHFDEBO = new RepeatedField<KBEGBLOHJBI>();

	[DebuggerNonUserCode]
	public static MessageParser<JEEMLNMILDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougePointSellReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KBEGBLOHJBI> MDOEPDEILIN => LOMMLHFDEBO;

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
	public JEEMLNMILDL(JEEMLNMILDL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEEMLNMILDL);
	}

	public override RepeatedField<KBEGBLOHJBI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEEMLNMILDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JEEMLNMILDL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JEEMLNMILDL FAGMGGJEEDO)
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
	public JEEMLNMILDL Clone()
	{
		return new JEEMLNMILDL(this);
	}
}
