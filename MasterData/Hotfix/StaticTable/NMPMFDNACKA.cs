using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMPMFDNACKA : global::LINLNMOMNGG<EGAJENCNBJL>, IMessage<NMPMFDNACKA>, IMessage, IEquatable<NMPMFDNACKA>, IDeepCloneable<NMPMFDNACKA>
{
	private static readonly MessageParser<NMPMFDNACKA> MMNJJHHIGGP = new MessageParser<NMPMFDNACKA>(() => new NMPMFDNACKA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EGAJENCNBJL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EGAJENCNBJL.IDHIIDONIOL);

	private readonly RepeatedField<EGAJENCNBJL> LOMMLHFDEBO = new RepeatedField<EGAJENCNBJL>();

	[DebuggerNonUserCode]
	public static MessageParser<NMPMFDNACKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipCoreChipReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EGAJENCNBJL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NMPMFDNACKA()
	{
	}

	[DebuggerNonUserCode]
	public NMPMFDNACKA Clone()
	{
		return new NMPMFDNACKA(this);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(NMPMFDNACKA FAGMGGJEEDO)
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
	public NMPMFDNACKA(NMPMFDNACKA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMPMFDNACKA FAGMGGJEEDO)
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

	public override RepeatedField<EGAJENCNBJL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMPMFDNACKA);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
