using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HKHMCCDOKCD : global::LINLNMOMNGG<BDFHLHEJMNG>, IMessage<HKHMCCDOKCD>, IMessage, IEquatable<HKHMCCDOKCD>, IDeepCloneable<HKHMCCDOKCD>
{
	private static readonly MessageParser<HKHMCCDOKCD> MMNJJHHIGGP = new MessageParser<HKHMCCDOKCD>(() => new HKHMCCDOKCD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BDFHLHEJMNG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BDFHLHEJMNG.IDHIIDONIOL);

	private readonly RepeatedField<BDFHLHEJMNG> LOMMLHFDEBO = new RepeatedField<BDFHLHEJMNG>();

	[DebuggerNonUserCode]
	public static MessageParser<HKHMCCDOKCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BarrackEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BDFHLHEJMNG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HKHMCCDOKCD(HKHMCCDOKCD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public HKHMCCDOKCD()
	{
	}

	[DebuggerNonUserCode]
	public HKHMCCDOKCD Clone()
	{
		return new HKHMCCDOKCD(this);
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

	public override RepeatedField<BDFHLHEJMNG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKHMCCDOKCD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HKHMCCDOKCD FAGMGGJEEDO)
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
	public void MergeFrom(HKHMCCDOKCD FAGMGGJEEDO)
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
