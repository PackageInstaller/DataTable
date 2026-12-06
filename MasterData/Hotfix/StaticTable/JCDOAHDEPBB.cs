using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JCDOAHDEPBB : global::LINLNMOMNGG<IPBKBCBBFKC>, IMessage<JCDOAHDEPBB>, IMessage, IEquatable<JCDOAHDEPBB>, IDeepCloneable<JCDOAHDEPBB>
{
	private static readonly MessageParser<JCDOAHDEPBB> MMNJJHHIGGP = new MessageParser<JCDOAHDEPBB>(() => new JCDOAHDEPBB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IPBKBCBBFKC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IPBKBCBBFKC.IDHIIDONIOL);

	private readonly RepeatedField<IPBKBCBBFKC> LOMMLHFDEBO = new RepeatedField<IPBKBCBBFKC>();

	[DebuggerNonUserCode]
	public static MessageParser<JCDOAHDEPBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTaskNodeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IPBKBCBBFKC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JCDOAHDEPBB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCDOAHDEPBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCDOAHDEPBB);
	}

	[DebuggerNonUserCode]
	public JCDOAHDEPBB(JCDOAHDEPBB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<IPBKBCBBFKC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JCDOAHDEPBB Clone()
	{
		return new JCDOAHDEPBB(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public bool Equals(JCDOAHDEPBB FAGMGGJEEDO)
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
}
