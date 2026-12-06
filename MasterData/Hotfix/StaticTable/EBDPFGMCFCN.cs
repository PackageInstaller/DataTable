using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EBDPFGMCFCN : global::LINLNMOMNGG<GDAKNBEGIIL>, IMessage<EBDPFGMCFCN>, IMessage, IEquatable<EBDPFGMCFCN>, IDeepCloneable<EBDPFGMCFCN>
{
	private static readonly MessageParser<EBDPFGMCFCN> MMNJJHHIGGP = new MessageParser<EBDPFGMCFCN>(() => new EBDPFGMCFCN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GDAKNBEGIIL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GDAKNBEGIIL.IDHIIDONIOL);

	private readonly RepeatedField<GDAKNBEGIIL> LOMMLHFDEBO = new RepeatedField<GDAKNBEGIIL>();

	[DebuggerNonUserCode]
	public static MessageParser<EBDPFGMCFCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightPointReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GDAKNBEGIIL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EBDPFGMCFCN(EBDPFGMCFCN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBDPFGMCFCN FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public EBDPFGMCFCN()
	{
	}

	public override RepeatedField<GDAKNBEGIIL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public EBDPFGMCFCN Clone()
	{
		return new EBDPFGMCFCN(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(EBDPFGMCFCN FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as EBDPFGMCFCN);
	}
}
