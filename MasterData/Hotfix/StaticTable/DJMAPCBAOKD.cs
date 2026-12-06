using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DJMAPCBAOKD : global::LINLNMOMNGG<JJPOIMFEJPD>, IMessage<DJMAPCBAOKD>, IMessage, IEquatable<DJMAPCBAOKD>, IDeepCloneable<DJMAPCBAOKD>
{
	private static readonly MessageParser<DJMAPCBAOKD> MMNJJHHIGGP = new MessageParser<DJMAPCBAOKD>(() => new DJMAPCBAOKD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JJPOIMFEJPD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JJPOIMFEJPD.IDHIIDONIOL);

	private readonly RepeatedField<JJPOIMFEJPD> LOMMLHFDEBO = new RepeatedField<JJPOIMFEJPD>();

	[DebuggerNonUserCode]
	public static MessageParser<DJMAPCBAOKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarSinglequestReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JJPOIMFEJPD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(DJMAPCBAOKD FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DJMAPCBAOKD Clone()
	{
		return new DJMAPCBAOKD(this);
	}

	public override RepeatedField<JJPOIMFEJPD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DJMAPCBAOKD FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJMAPCBAOKD);
	}

	[DebuggerNonUserCode]
	public DJMAPCBAOKD()
	{
	}

	[DebuggerNonUserCode]
	public DJMAPCBAOKD(DJMAPCBAOKD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
