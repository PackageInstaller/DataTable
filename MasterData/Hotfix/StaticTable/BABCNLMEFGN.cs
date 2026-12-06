using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BABCNLMEFGN : global::LINLNMOMNGG<APGPNMKLKHB>, IMessage<BABCNLMEFGN>, IMessage, IEquatable<BABCNLMEFGN>, IDeepCloneable<BABCNLMEFGN>
{
	private static readonly MessageParser<BABCNLMEFGN> MMNJJHHIGGP = new MessageParser<BABCNLMEFGN>(() => new BABCNLMEFGN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<APGPNMKLKHB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, APGPNMKLKHB.IDHIIDONIOL);

	private readonly RepeatedField<APGPNMKLKHB> LOMMLHFDEBO = new RepeatedField<APGPNMKLKHB>();

	[DebuggerNonUserCode]
	public static MessageParser<BABCNLMEFGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CameraReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<APGPNMKLKHB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BABCNLMEFGN Clone()
	{
		return new BABCNLMEFGN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BABCNLMEFGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BABCNLMEFGN);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(BABCNLMEFGN FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BABCNLMEFGN(BABCNLMEFGN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public BABCNLMEFGN()
	{
	}

	public override RepeatedField<APGPNMKLKHB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
