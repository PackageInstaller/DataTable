using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LNIJJOBHODH : global::LINLNMOMNGG<LNNBKNKBKBL>, IMessage<LNIJJOBHODH>, IMessage, IEquatable<LNIJJOBHODH>, IDeepCloneable<LNIJJOBHODH>
{
	private static readonly MessageParser<LNIJJOBHODH> MMNJJHHIGGP = new MessageParser<LNIJJOBHODH>(() => new LNIJJOBHODH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LNNBKNKBKBL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LNNBKNKBKBL.IDHIIDONIOL);

	private readonly RepeatedField<LNNBKNKBKBL> LOMMLHFDEBO = new RepeatedField<LNNBKNKBKBL>();

	[DebuggerNonUserCode]
	public static MessageParser<LNIJJOBHODH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PropertyDescReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LNNBKNKBKBL> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LNNBKNKBKBL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LNIJJOBHODH()
	{
	}

	[DebuggerNonUserCode]
	public LNIJJOBHODH(LNIJJOBHODH FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as LNIJJOBHODH);
	}

	[DebuggerNonUserCode]
	public bool Equals(LNIJJOBHODH FAGMGGJEEDO)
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
	public void MergeFrom(LNIJJOBHODH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LNIJJOBHODH Clone()
	{
		return new LNIJJOBHODH(this);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
