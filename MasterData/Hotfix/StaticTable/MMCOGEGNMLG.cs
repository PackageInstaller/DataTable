using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MMCOGEGNMLG : global::LINLNMOMNGG<POBJPAIOJPP>, IMessage<MMCOGEGNMLG>, IMessage, IEquatable<MMCOGEGNMLG>, IDeepCloneable<MMCOGEGNMLG>
{
	private static readonly MessageParser<MMCOGEGNMLG> MMNJJHHIGGP = new MessageParser<MMCOGEGNMLG>(() => new MMCOGEGNMLG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<POBJPAIOJPP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, POBJPAIOJPP.IDHIIDONIOL);

	private readonly RepeatedField<POBJPAIOJPP> LOMMLHFDEBO = new RepeatedField<POBJPAIOJPP>();

	[DebuggerNonUserCode]
	public static MessageParser<MMCOGEGNMLG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzStageTriggerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<POBJPAIOJPP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MMCOGEGNMLG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MMCOGEGNMLG FAGMGGJEEDO)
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
	public void MergeFrom(MMCOGEGNMLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MMCOGEGNMLG Clone()
	{
		return new MMCOGEGNMLG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMCOGEGNMLG);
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

	public override RepeatedField<POBJPAIOJPP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MMCOGEGNMLG(MMCOGEGNMLG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
