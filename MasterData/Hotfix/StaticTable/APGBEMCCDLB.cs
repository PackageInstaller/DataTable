using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APGBEMCCDLB : global::LINLNMOMNGG<PLOGHCLGFAN>, IMessage<APGBEMCCDLB>, IMessage, IEquatable<APGBEMCCDLB>, IDeepCloneable<APGBEMCCDLB>
{
	private static readonly MessageParser<APGBEMCCDLB> MMNJJHHIGGP = new MessageParser<APGBEMCCDLB>(() => new APGBEMCCDLB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PLOGHCLGFAN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PLOGHCLGFAN.IDHIIDONIOL);

	private readonly RepeatedField<PLOGHCLGFAN> LOMMLHFDEBO = new RepeatedField<PLOGHCLGFAN>();

	[DebuggerNonUserCode]
	public static MessageParser<APGBEMCCDLB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponRecoverReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PLOGHCLGFAN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public APGBEMCCDLB Clone()
	{
		return new APGBEMCCDLB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(APGBEMCCDLB FAGMGGJEEDO)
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
	public void MergeFrom(APGBEMCCDLB FAGMGGJEEDO)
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
	public APGBEMCCDLB()
	{
	}

	public override RepeatedField<PLOGHCLGFAN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public APGBEMCCDLB(APGBEMCCDLB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APGBEMCCDLB);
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
}
