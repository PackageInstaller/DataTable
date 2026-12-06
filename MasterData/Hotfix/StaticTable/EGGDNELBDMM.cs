using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EGGDNELBDMM : global::LINLNMOMNGG<FNPOJOAHKIE>, IMessage<EGGDNELBDMM>, IMessage, IEquatable<EGGDNELBDMM>, IDeepCloneable<EGGDNELBDMM>
{
	private static readonly MessageParser<EGGDNELBDMM> MMNJJHHIGGP = new MessageParser<EGGDNELBDMM>(() => new EGGDNELBDMM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FNPOJOAHKIE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FNPOJOAHKIE.IDHIIDONIOL);

	private readonly RepeatedField<FNPOJOAHKIE> LOMMLHFDEBO = new RepeatedField<FNPOJOAHKIE>();

	[DebuggerNonUserCode]
	public static MessageParser<EGGDNELBDMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRewardPlanReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FNPOJOAHKIE> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGGDNELBDMM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EGGDNELBDMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EGGDNELBDMM FAGMGGJEEDO)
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
	public EGGDNELBDMM Clone()
	{
		return new EGGDNELBDMM(this);
	}

	[DebuggerNonUserCode]
	public EGGDNELBDMM(EGGDNELBDMM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<FNPOJOAHKIE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EGGDNELBDMM()
	{
	}
}
