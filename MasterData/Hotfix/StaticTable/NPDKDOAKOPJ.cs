using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NPDKDOAKOPJ : global::LINLNMOMNGG<ONBANJHMGNC>, IMessage<NPDKDOAKOPJ>, IMessage, IEquatable<NPDKDOAKOPJ>, IDeepCloneable<NPDKDOAKOPJ>
{
	private static readonly MessageParser<NPDKDOAKOPJ> MMNJJHHIGGP = new MessageParser<NPDKDOAKOPJ>(() => new NPDKDOAKOPJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ONBANJHMGNC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ONBANJHMGNC.IDHIIDONIOL);

	private readonly RepeatedField<ONBANJHMGNC> LOMMLHFDEBO = new RepeatedField<ONBANJHMGNC>();

	[DebuggerNonUserCode]
	public static MessageParser<NPDKDOAKOPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueShopPlanReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ONBANJHMGNC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NPDKDOAKOPJ Clone()
	{
		return new NPDKDOAKOPJ(this);
	}

	[DebuggerNonUserCode]
	public NPDKDOAKOPJ(NPDKDOAKOPJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<ONBANJHMGNC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPDKDOAKOPJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(NPDKDOAKOPJ FAGMGGJEEDO)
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
	public NPDKDOAKOPJ()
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPDKDOAKOPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
