using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HNBJBANDPGO : global::LINLNMOMNGG<CGCODLLDIPF>, IMessage<HNBJBANDPGO>, IMessage, IEquatable<HNBJBANDPGO>, IDeepCloneable<HNBJBANDPGO>
{
	private static readonly MessageParser<HNBJBANDPGO> MMNJJHHIGGP = new MessageParser<HNBJBANDPGO>(() => new HNBJBANDPGO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CGCODLLDIPF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CGCODLLDIPF.IDHIIDONIOL);

	private readonly RepeatedField<CGCODLLDIPF> LOMMLHFDEBO = new RepeatedField<CGCODLLDIPF>();

	[DebuggerNonUserCode]
	public static MessageParser<HNBJBANDPGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LangPackageTableThthReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CGCODLLDIPF> MDOEPDEILIN => LOMMLHFDEBO;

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
	public HNBJBANDPGO(HNBJBANDPGO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HNBJBANDPGO Clone()
	{
		return new HNBJBANDPGO(this);
	}

	[DebuggerNonUserCode]
	public HNBJBANDPGO()
	{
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
	public bool Equals(HNBJBANDPGO FAGMGGJEEDO)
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
	public void MergeFrom(HNBJBANDPGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNBJBANDPGO);
	}

	public override RepeatedField<CGCODLLDIPF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
