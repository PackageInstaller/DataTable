using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FCEHKOEFDCG : global::LINLNMOMNGG<IBDGOEMFJAM>, IMessage<FCEHKOEFDCG>, IMessage, IEquatable<FCEHKOEFDCG>, IDeepCloneable<FCEHKOEFDCG>
{
	private static readonly MessageParser<FCEHKOEFDCG> MMNJJHHIGGP = new MessageParser<FCEHKOEFDCG>(() => new FCEHKOEFDCG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IBDGOEMFJAM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IBDGOEMFJAM.IDHIIDONIOL);

	private readonly RepeatedField<IBDGOEMFJAM> LOMMLHFDEBO = new RepeatedField<IBDGOEMFJAM>();

	[DebuggerNonUserCode]
	public static MessageParser<FCEHKOEFDCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungeConsoleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IBDGOEMFJAM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FCEHKOEFDCG()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FCEHKOEFDCG(FCEHKOEFDCG FAGMGGJEEDO)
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
	public void MergeFrom(FCEHKOEFDCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<IBDGOEMFJAM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCEHKOEFDCG);
	}

	[DebuggerNonUserCode]
	public FCEHKOEFDCG Clone()
	{
		return new FCEHKOEFDCG(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(FCEHKOEFDCG FAGMGGJEEDO)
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
