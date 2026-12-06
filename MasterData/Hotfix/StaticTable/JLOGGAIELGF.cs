using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JLOGGAIELGF : global::LINLNMOMNGG<MKBFNLJLDMB>, IMessage<JLOGGAIELGF>, IMessage, IEquatable<JLOGGAIELGF>, IDeepCloneable<JLOGGAIELGF>
{
	private static readonly MessageParser<JLOGGAIELGF> MMNJJHHIGGP = new MessageParser<JLOGGAIELGF>(() => new JLOGGAIELGF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MKBFNLJLDMB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MKBFNLJLDMB.IDHIIDONIOL);

	private readonly RepeatedField<MKBFNLJLDMB> LOMMLHFDEBO = new RepeatedField<MKBFNLJLDMB>();

	[DebuggerNonUserCode]
	public static MessageParser<JLOGGAIELGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SeasonRepositoryPriceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MKBFNLJLDMB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<MKBFNLJLDMB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(JLOGGAIELGF FAGMGGJEEDO)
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
	public JLOGGAIELGF()
	{
	}

	[DebuggerNonUserCode]
	public JLOGGAIELGF(JLOGGAIELGF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLOGGAIELGF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JLOGGAIELGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JLOGGAIELGF Clone()
	{
		return new JLOGGAIELGF(this);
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
}
