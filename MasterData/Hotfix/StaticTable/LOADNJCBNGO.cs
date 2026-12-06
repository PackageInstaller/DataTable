using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LOADNJCBNGO : global::LINLNMOMNGG<LOBOHHCJIFM>, IMessage<LOADNJCBNGO>, IMessage, IEquatable<LOADNJCBNGO>, IDeepCloneable<LOADNJCBNGO>
{
	private static readonly MessageParser<LOADNJCBNGO> MMNJJHHIGGP = new MessageParser<LOADNJCBNGO>(() => new LOADNJCBNGO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LOBOHHCJIFM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LOBOHHCJIFM.IDHIIDONIOL);

	private readonly RepeatedField<LOBOHHCJIFM> LOMMLHFDEBO = new RepeatedField<LOBOHHCJIFM>();

	[DebuggerNonUserCode]
	public static MessageParser<LOADNJCBNGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemSouvenirListReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LOBOHHCJIFM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(LOADNJCBNGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LOADNJCBNGO FAGMGGJEEDO)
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
	public LOADNJCBNGO Clone()
	{
		return new LOADNJCBNGO(this);
	}

	[DebuggerNonUserCode]
	public LOADNJCBNGO()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LOADNJCBNGO(LOADNJCBNGO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOADNJCBNGO);
	}

	public override RepeatedField<LOBOHHCJIFM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
