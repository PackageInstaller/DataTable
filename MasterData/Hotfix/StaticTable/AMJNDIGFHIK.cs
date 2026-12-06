using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AMJNDIGFHIK : global::LINLNMOMNGG<FJABCEONKFK>, IMessage<AMJNDIGFHIK>, IMessage, IEquatable<AMJNDIGFHIK>, IDeepCloneable<AMJNDIGFHIK>
{
	private static readonly MessageParser<AMJNDIGFHIK> MMNJJHHIGGP = new MessageParser<AMJNDIGFHIK>(() => new AMJNDIGFHIK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FJABCEONKFK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FJABCEONKFK.IDHIIDONIOL);

	private readonly RepeatedField<FJABCEONKFK> LOMMLHFDEBO = new RepeatedField<FJABCEONKFK>();

	[DebuggerNonUserCode]
	public static MessageParser<AMJNDIGFHIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MNgameBicycleSettingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FJABCEONKFK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMJNDIGFHIK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMJNDIGFHIK FAGMGGJEEDO)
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
	public AMJNDIGFHIK Clone()
	{
		return new AMJNDIGFHIK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(AMJNDIGFHIK FAGMGGJEEDO)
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
	public AMJNDIGFHIK()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AMJNDIGFHIK(AMJNDIGFHIK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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

	public override RepeatedField<FJABCEONKFK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
