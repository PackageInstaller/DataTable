using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EJDPFIPFCCG : global::LINLNMOMNGG<IBCGDOGDNGM>, IMessage<EJDPFIPFCCG>, IMessage, IEquatable<EJDPFIPFCCG>, IDeepCloneable<EJDPFIPFCCG>
{
	private static readonly MessageParser<EJDPFIPFCCG> MMNJJHHIGGP = new MessageParser<EJDPFIPFCCG>(() => new EJDPFIPFCCG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IBCGDOGDNGM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IBCGDOGDNGM.IDHIIDONIOL);

	private readonly RepeatedField<IBCGDOGDNGM> LOMMLHFDEBO = new RepeatedField<IBCGDOGDNGM>();

	[DebuggerNonUserCode]
	public static MessageParser<EJDPFIPFCCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IBCGDOGDNGM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public bool Equals(EJDPFIPFCCG FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJDPFIPFCCG);
	}

	[DebuggerNonUserCode]
	public EJDPFIPFCCG Clone()
	{
		return new EJDPFIPFCCG(this);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EJDPFIPFCCG(EJDPFIPFCCG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public EJDPFIPFCCG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EJDPFIPFCCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<IBCGDOGDNGM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
