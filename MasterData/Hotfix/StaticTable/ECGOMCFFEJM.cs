using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECGOMCFFEJM : global::LINLNMOMNGG<HOKCAPFLJLH>, IMessage<ECGOMCFFEJM>, IMessage, IEquatable<ECGOMCFFEJM>, IDeepCloneable<ECGOMCFFEJM>
{
	private static readonly MessageParser<ECGOMCFFEJM> MMNJJHHIGGP = new MessageParser<ECGOMCFFEJM>(() => new ECGOMCFFEJM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HOKCAPFLJLH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HOKCAPFLJLH.IDHIIDONIOL);

	private readonly RepeatedField<HOKCAPFLJLH> LOMMLHFDEBO = new RepeatedField<HOKCAPFLJLH>();

	[DebuggerNonUserCode]
	public static MessageParser<ECGOMCFFEJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityPlatformMapReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HOKCAPFLJLH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECGOMCFFEJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECGOMCFFEJM);
	}

	[DebuggerNonUserCode]
	public bool Equals(ECGOMCFFEJM FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ECGOMCFFEJM Clone()
	{
		return new ECGOMCFFEJM(this);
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
	public ECGOMCFFEJM()
	{
	}

	[DebuggerNonUserCode]
	public ECGOMCFFEJM(ECGOMCFFEJM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<HOKCAPFLJLH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
