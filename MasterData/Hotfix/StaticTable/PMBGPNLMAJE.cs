using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PMBGPNLMAJE : global::LINLNMOMNGG<HLCBAELCICB>, IMessage<PMBGPNLMAJE>, IMessage, IEquatable<PMBGPNLMAJE>, IDeepCloneable<PMBGPNLMAJE>
{
	private static readonly MessageParser<PMBGPNLMAJE> MMNJJHHIGGP = new MessageParser<PMBGPNLMAJE>(() => new PMBGPNLMAJE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HLCBAELCICB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HLCBAELCICB.IDHIIDONIOL);

	private readonly RepeatedField<HLCBAELCICB> LOMMLHFDEBO = new RepeatedField<HLCBAELCICB>();

	[DebuggerNonUserCode]
	public static MessageParser<PMBGPNLMAJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BpUnlockRewardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HLCBAELCICB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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

	public override RepeatedField<HLCBAELCICB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PMBGPNLMAJE(PMBGPNLMAJE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PMBGPNLMAJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PMBGPNLMAJE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMBGPNLMAJE);
	}

	[DebuggerNonUserCode]
	public PMBGPNLMAJE Clone()
	{
		return new PMBGPNLMAJE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PMBGPNLMAJE FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}
}
