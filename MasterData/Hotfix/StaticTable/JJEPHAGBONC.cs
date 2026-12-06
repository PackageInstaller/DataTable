using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJEPHAGBONC : global::LINLNMOMNGG<KBCKLPHADDL>, IMessage<JJEPHAGBONC>, IMessage, IEquatable<JJEPHAGBONC>, IDeepCloneable<JJEPHAGBONC>
{
	private static readonly MessageParser<JJEPHAGBONC> MMNJJHHIGGP = new MessageParser<JJEPHAGBONC>(() => new JJEPHAGBONC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KBCKLPHADDL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KBCKLPHADDL.IDHIIDONIOL);

	private readonly RepeatedField<KBCKLPHADDL> LOMMLHFDEBO = new RepeatedField<KBCKLPHADDL>();

	[DebuggerNonUserCode]
	public static MessageParser<JJEPHAGBONC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModEffectTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KBCKLPHADDL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(JJEPHAGBONC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JJEPHAGBONC()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<KBCKLPHADDL> GHMPEKMPECH()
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
		return Equals(FAGMGGJEEDO as JJEPHAGBONC);
	}

	[DebuggerNonUserCode]
	public bool Equals(JJEPHAGBONC FAGMGGJEEDO)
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
	public JJEPHAGBONC Clone()
	{
		return new JJEPHAGBONC(this);
	}

	[DebuggerNonUserCode]
	public JJEPHAGBONC(JJEPHAGBONC FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}
}
