using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LJEBJOBKCNA : global::LINLNMOMNGG<NBFHGAPMCPO>, IMessage<LJEBJOBKCNA>, IMessage, IEquatable<LJEBJOBKCNA>, IDeepCloneable<LJEBJOBKCNA>
{
	private static readonly MessageParser<LJEBJOBKCNA> MMNJJHHIGGP = new MessageParser<LJEBJOBKCNA>(() => new LJEBJOBKCNA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NBFHGAPMCPO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NBFHGAPMCPO.IDHIIDONIOL);

	private readonly RepeatedField<NBFHGAPMCPO> LOMMLHFDEBO = new RepeatedField<NBFHGAPMCPO>();

	[DebuggerNonUserCode]
	public static MessageParser<LJEBJOBKCNA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DaynightReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NBFHGAPMCPO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<NBFHGAPMCPO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public LJEBJOBKCNA Clone()
	{
		return new LJEBJOBKCNA(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJEBJOBKCNA FAGMGGJEEDO)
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
	public LJEBJOBKCNA()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJEBJOBKCNA);
	}

	[DebuggerNonUserCode]
	public LJEBJOBKCNA(LJEBJOBKCNA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(LJEBJOBKCNA FAGMGGJEEDO)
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
