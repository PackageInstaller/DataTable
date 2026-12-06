using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LFGPDIHJJJC : global::LINLNMOMNGG<IPBLKOIOJKI>, IMessage<LFGPDIHJJJC>, IMessage, IEquatable<LFGPDIHJJJC>, IDeepCloneable<LFGPDIHJJJC>
{
	private static readonly MessageParser<LFGPDIHJJJC> MMNJJHHIGGP = new MessageParser<LFGPDIHJJJC>(() => new LFGPDIHJJJC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IPBLKOIOJKI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IPBLKOIOJKI.IDHIIDONIOL);

	private readonly RepeatedField<IPBLKOIOJKI> LOMMLHFDEBO = new RepeatedField<IPBLKOIOJKI>();

	[DebuggerNonUserCode]
	public static MessageParser<LFGPDIHJJJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleObstacleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IPBLKOIOJKI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LFGPDIHJJJC Clone()
	{
		return new LFGPDIHJJJC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LFGPDIHJJJC FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as LFGPDIHJJJC);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LFGPDIHJJJC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LFGPDIHJJJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LFGPDIHJJJC(LFGPDIHJJJC FAGMGGJEEDO)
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

	public override RepeatedField<IPBLKOIOJKI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
