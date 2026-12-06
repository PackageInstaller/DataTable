using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JFHLFAMOJEC : global::LINLNMOMNGG<NIBDDEKOMCL>, IMessage<JFHLFAMOJEC>, IMessage, IEquatable<JFHLFAMOJEC>, IDeepCloneable<JFHLFAMOJEC>
{
	private static readonly MessageParser<JFHLFAMOJEC> MMNJJHHIGGP = new MessageParser<JFHLFAMOJEC>(() => new JFHLFAMOJEC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NIBDDEKOMCL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NIBDDEKOMCL.IDHIIDONIOL);

	private readonly RepeatedField<NIBDDEKOMCL> LOMMLHFDEBO = new RepeatedField<NIBDDEKOMCL>();

	[DebuggerNonUserCode]
	public static MessageParser<JFHLFAMOJEC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityEscortExchangeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NIBDDEKOMCL> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public bool Equals(JFHLFAMOJEC FAGMGGJEEDO)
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

	public override RepeatedField<NIBDDEKOMCL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
		return Equals(FAGMGGJEEDO as JFHLFAMOJEC);
	}

	[DebuggerNonUserCode]
	public JFHLFAMOJEC()
	{
	}

	[DebuggerNonUserCode]
	public JFHLFAMOJEC(JFHLFAMOJEC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public JFHLFAMOJEC Clone()
	{
		return new JFHLFAMOJEC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JFHLFAMOJEC FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}
}
