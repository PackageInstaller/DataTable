using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFJEGBOACJC : global::LINLNMOMNGG<GAMOHNPMNCD>, IMessage<DFJEGBOACJC>, IMessage, IEquatable<DFJEGBOACJC>, IDeepCloneable<DFJEGBOACJC>
{
	private static readonly MessageParser<DFJEGBOACJC> MMNJJHHIGGP = new MessageParser<DFJEGBOACJC>(() => new DFJEGBOACJC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GAMOHNPMNCD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GAMOHNPMNCD.IDHIIDONIOL);

	private readonly RepeatedField<GAMOHNPMNCD> LOMMLHFDEBO = new RepeatedField<GAMOHNPMNCD>();

	[DebuggerNonUserCode]
	public static MessageParser<DFJEGBOACJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DifficultyStoryReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GAMOHNPMNCD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(DFJEGBOACJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public bool Equals(DFJEGBOACJC FAGMGGJEEDO)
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
	public DFJEGBOACJC Clone()
	{
		return new DFJEGBOACJC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFJEGBOACJC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DFJEGBOACJC()
	{
	}

	[DebuggerNonUserCode]
	public DFJEGBOACJC(DFJEGBOACJC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<GAMOHNPMNCD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
