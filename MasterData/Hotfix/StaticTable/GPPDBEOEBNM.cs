using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GPPDBEOEBNM : global::LINLNMOMNGG<CHFHICGOMJD>, IMessage<GPPDBEOEBNM>, IMessage, IEquatable<GPPDBEOEBNM>, IDeepCloneable<GPPDBEOEBNM>
{
	private static readonly MessageParser<GPPDBEOEBNM> MMNJJHHIGGP = new MessageParser<GPPDBEOEBNM>(() => new GPPDBEOEBNM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CHFHICGOMJD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CHFHICGOMJD.IDHIIDONIOL);

	private readonly RepeatedField<CHFHICGOMJD> LOMMLHFDEBO = new RepeatedField<CHFHICGOMJD>();

	[DebuggerNonUserCode]
	public static MessageParser<GPPDBEOEBNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspProjectileReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CHFHICGOMJD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GPPDBEOEBNM Clone()
	{
		return new GPPDBEOEBNM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GPPDBEOEBNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public GPPDBEOEBNM(GPPDBEOEBNM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<CHFHICGOMJD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GPPDBEOEBNM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPPDBEOEBNM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(GPPDBEOEBNM FAGMGGJEEDO)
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
}
