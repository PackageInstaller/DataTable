using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HFNLCCDHEMK : global::LINLNMOMNGG<LKBAIMDPCLA>, IMessage<HFNLCCDHEMK>, IMessage, IEquatable<HFNLCCDHEMK>, IDeepCloneable<HFNLCCDHEMK>
{
	private static readonly MessageParser<HFNLCCDHEMK> MMNJJHHIGGP = new MessageParser<HFNLCCDHEMK>(() => new HFNLCCDHEMK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKBAIMDPCLA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKBAIMDPCLA.IDHIIDONIOL);

	private readonly RepeatedField<LKBAIMDPCLA> LOMMLHFDEBO = new RepeatedField<LKBAIMDPCLA>();

	[DebuggerNonUserCode]
	public static MessageParser<HFNLCCDHEMK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspBuffLayersReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKBAIMDPCLA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HFNLCCDHEMK()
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
	public HFNLCCDHEMK Clone()
	{
		return new HFNLCCDHEMK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HFNLCCDHEMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<LKBAIMDPCLA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFNLCCDHEMK);
	}

	[DebuggerNonUserCode]
	public HFNLCCDHEMK(HFNLCCDHEMK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HFNLCCDHEMK FAGMGGJEEDO)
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
