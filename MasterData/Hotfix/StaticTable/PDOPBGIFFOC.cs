using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PDOPBGIFFOC : global::LINLNMOMNGG<GALFFKMCEGB>, IMessage<PDOPBGIFFOC>, IMessage, IEquatable<PDOPBGIFFOC>, IDeepCloneable<PDOPBGIFFOC>
{
	private static readonly MessageParser<PDOPBGIFFOC> MMNJJHHIGGP = new MessageParser<PDOPBGIFFOC>(() => new PDOPBGIFFOC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GALFFKMCEGB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GALFFKMCEGB.IDHIIDONIOL);

	private readonly RepeatedField<GALFFKMCEGB> LOMMLHFDEBO = new RepeatedField<GALFFKMCEGB>();

	[DebuggerNonUserCode]
	public static MessageParser<PDOPBGIFFOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildFlagBgReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GALFFKMCEGB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PDOPBGIFFOC Clone()
	{
		return new PDOPBGIFFOC(this);
	}

	[DebuggerNonUserCode]
	public PDOPBGIFFOC(PDOPBGIFFOC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<GALFFKMCEGB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDOPBGIFFOC);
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
	public PDOPBGIFFOC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PDOPBGIFFOC FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public void MergeFrom(PDOPBGIFFOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
