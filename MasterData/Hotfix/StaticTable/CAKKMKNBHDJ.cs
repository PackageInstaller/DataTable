using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CAKKMKNBHDJ : global::LINLNMOMNGG<OOJPMOMPHLG>, IMessage<CAKKMKNBHDJ>, IMessage, IEquatable<CAKKMKNBHDJ>, IDeepCloneable<CAKKMKNBHDJ>
{
	private static readonly MessageParser<CAKKMKNBHDJ> MMNJJHHIGGP = new MessageParser<CAKKMKNBHDJ>(() => new CAKKMKNBHDJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OOJPMOMPHLG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OOJPMOMPHLG.IDHIIDONIOL);

	private readonly RepeatedField<OOJPMOMPHLG> LOMMLHFDEBO = new RepeatedField<OOJPMOMPHLG>();

	[DebuggerNonUserCode]
	public static MessageParser<CAKKMKNBHDJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RebateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OOJPMOMPHLG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CAKKMKNBHDJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CAKKMKNBHDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CAKKMKNBHDJ(CAKKMKNBHDJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(CAKKMKNBHDJ FAGMGGJEEDO)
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
	public CAKKMKNBHDJ Clone()
	{
		return new CAKKMKNBHDJ(this);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<OOJPMOMPHLG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAKKMKNBHDJ);
	}
}
