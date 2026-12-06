using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AJNFAFFAOCK : global::LINLNMOMNGG<JGBCBIELGPC>, IMessage<AJNFAFFAOCK>, IMessage, IEquatable<AJNFAFFAOCK>, IDeepCloneable<AJNFAFFAOCK>
{
	private static readonly MessageParser<AJNFAFFAOCK> MMNJJHHIGGP = new MessageParser<AJNFAFFAOCK>(() => new AJNFAFFAOCK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JGBCBIELGPC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JGBCBIELGPC.IDHIIDONIOL);

	private readonly RepeatedField<JGBCBIELGPC> LOMMLHFDEBO = new RepeatedField<JGBCBIELGPC>();

	[DebuggerNonUserCode]
	public static MessageParser<AJNFAFFAOCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JGBCBIELGPC> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<JGBCBIELGPC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void MergeFrom(AJNFAFFAOCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJNFAFFAOCK);
	}

	[DebuggerNonUserCode]
	public AJNFAFFAOCK()
	{
	}

	[DebuggerNonUserCode]
	public AJNFAFFAOCK Clone()
	{
		return new AJNFAFFAOCK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(AJNFAFFAOCK FAGMGGJEEDO)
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
	public AJNFAFFAOCK(AJNFAFFAOCK FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
