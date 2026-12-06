using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class INOCBCBFPFM : global::LINLNMOMNGG<OBDMFLALOEH>, IMessage<INOCBCBFPFM>, IMessage, IEquatable<INOCBCBFPFM>, IDeepCloneable<INOCBCBFPFM>
{
	private static readonly MessageParser<INOCBCBFPFM> MMNJJHHIGGP = new MessageParser<INOCBCBFPFM>(() => new INOCBCBFPFM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OBDMFLALOEH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OBDMFLALOEH.IDHIIDONIOL);

	private readonly RepeatedField<OBDMFLALOEH> LOMMLHFDEBO = new RepeatedField<OBDMFLALOEH>();

	[DebuggerNonUserCode]
	public static MessageParser<INOCBCBFPFM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemTutorialGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OBDMFLALOEH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INOCBCBFPFM);
	}

	public override RepeatedField<OBDMFLALOEH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(INOCBCBFPFM FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public INOCBCBFPFM Clone()
	{
		return new INOCBCBFPFM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(INOCBCBFPFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public INOCBCBFPFM()
	{
	}

	[DebuggerNonUserCode]
	public INOCBCBFPFM(INOCBCBFPFM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
