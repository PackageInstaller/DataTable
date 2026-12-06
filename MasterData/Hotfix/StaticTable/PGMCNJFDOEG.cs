using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PGMCNJFDOEG : global::LINLNMOMNGG<KIKJDCOFFCL>, IMessage<PGMCNJFDOEG>, IMessage, IEquatable<PGMCNJFDOEG>, IDeepCloneable<PGMCNJFDOEG>
{
	private static readonly MessageParser<PGMCNJFDOEG> MMNJJHHIGGP = new MessageParser<PGMCNJFDOEG>(() => new PGMCNJFDOEG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KIKJDCOFFCL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KIKJDCOFFCL.IDHIIDONIOL);

	private readonly RepeatedField<KIKJDCOFFCL> LOMMLHFDEBO = new RepeatedField<KIKJDCOFFCL>();

	[DebuggerNonUserCode]
	public static MessageParser<PGMCNJFDOEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCafeLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KIKJDCOFFCL> MDOEPDEILIN => LOMMLHFDEBO;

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
	public PGMCNJFDOEG()
	{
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGMCNJFDOEG);
	}

	[DebuggerNonUserCode]
	public PGMCNJFDOEG(PGMCNJFDOEG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGMCNJFDOEG FAGMGGJEEDO)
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
	public bool Equals(PGMCNJFDOEG FAGMGGJEEDO)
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
	public PGMCNJFDOEG Clone()
	{
		return new PGMCNJFDOEG(this);
	}

	public override RepeatedField<KIKJDCOFFCL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
