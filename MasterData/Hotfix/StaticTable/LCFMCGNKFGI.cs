using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LCFMCGNKFGI : global::LINLNMOMNGG<NIMFIAEKFGM>, IMessage<LCFMCGNKFGI>, IMessage, IEquatable<LCFMCGNKFGI>, IDeepCloneable<LCFMCGNKFGI>
{
	private static readonly MessageParser<LCFMCGNKFGI> MMNJJHHIGGP = new MessageParser<LCFMCGNKFGI>(() => new LCFMCGNKFGI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NIMFIAEKFGM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NIMFIAEKFGM.IDHIIDONIOL);

	private readonly RepeatedField<NIMFIAEKFGM> LOMMLHFDEBO = new RepeatedField<NIMFIAEKFGM>();

	[DebuggerNonUserCode]
	public static MessageParser<LCFMCGNKFGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackTaskGroupV3Reflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NIMFIAEKFGM> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<NIMFIAEKFGM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCFMCGNKFGI);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LCFMCGNKFGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LCFMCGNKFGI Clone()
	{
		return new LCFMCGNKFGI(this);
	}

	[DebuggerNonUserCode]
	public LCFMCGNKFGI(LCFMCGNKFGI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LCFMCGNKFGI FAGMGGJEEDO)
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
	public LCFMCGNKFGI()
	{
	}
}
