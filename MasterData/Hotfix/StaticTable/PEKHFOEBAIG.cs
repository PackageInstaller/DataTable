using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PEKHFOEBAIG : global::LINLNMOMNGG<ENBCCNNONCK>, IMessage<PEKHFOEBAIG>, IMessage, IEquatable<PEKHFOEBAIG>, IDeepCloneable<PEKHFOEBAIG>
{
	private static readonly MessageParser<PEKHFOEBAIG> MMNJJHHIGGP = new MessageParser<PEKHFOEBAIG>(() => new PEKHFOEBAIG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ENBCCNNONCK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ENBCCNNONCK.IDHIIDONIOL);

	private readonly RepeatedField<ENBCCNNONCK> LOMMLHFDEBO = new RepeatedField<ENBCCNNONCK>();

	[DebuggerNonUserCode]
	public static MessageParser<PEKHFOEBAIG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspDanmuReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ENBCCNNONCK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PEKHFOEBAIG()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<ENBCCNNONCK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public PEKHFOEBAIG Clone()
	{
		return new PEKHFOEBAIG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEKHFOEBAIG);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PEKHFOEBAIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PEKHFOEBAIG(PEKHFOEBAIG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(PEKHFOEBAIG FAGMGGJEEDO)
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
}
