using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HONJCCLKCGF : global::LINLNMOMNGG<GFCBPIEBHMJ>, IMessage<HONJCCLKCGF>, IMessage, IEquatable<HONJCCLKCGF>, IDeepCloneable<HONJCCLKCGF>
{
	private static readonly MessageParser<HONJCCLKCGF> MMNJJHHIGGP = new MessageParser<HONJCCLKCGF>(() => new HONJCCLKCGF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GFCBPIEBHMJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GFCBPIEBHMJ.IDHIIDONIOL);

	private readonly RepeatedField<GFCBPIEBHMJ> LOMMLHFDEBO = new RepeatedField<GFCBPIEBHMJ>();

	[DebuggerNonUserCode]
	public static MessageParser<HONJCCLKCGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAttributePanelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GFCBPIEBHMJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HONJCCLKCGF()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HONJCCLKCGF(HONJCCLKCGF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HONJCCLKCGF Clone()
	{
		return new HONJCCLKCGF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HONJCCLKCGF FAGMGGJEEDO)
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

	public override RepeatedField<GFCBPIEBHMJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HONJCCLKCGF);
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
	public void MergeFrom(HONJCCLKCGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
