using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OPKEEAPOIGO : global::LINLNMOMNGG<OKEHCODINGJ>, IMessage<OPKEEAPOIGO>, IMessage, IEquatable<OPKEEAPOIGO>, IDeepCloneable<OPKEEAPOIGO>
{
	private static readonly MessageParser<OPKEEAPOIGO> MMNJJHHIGGP = new MessageParser<OPKEEAPOIGO>(() => new OPKEEAPOIGO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OKEHCODINGJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OKEHCODINGJ.IDHIIDONIOL);

	private readonly RepeatedField<OKEHCODINGJ> LOMMLHFDEBO = new RepeatedField<OKEHCODINGJ>();

	[DebuggerNonUserCode]
	public static MessageParser<OPKEEAPOIGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ArtsresourceDownloadReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OKEHCODINGJ> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<OKEHCODINGJ> GHMPEKMPECH()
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
	public OPKEEAPOIGO Clone()
	{
		return new OPKEEAPOIGO(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public bool Equals(OPKEEAPOIGO FAGMGGJEEDO)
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
	public OPKEEAPOIGO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OPKEEAPOIGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OPKEEAPOIGO);
	}

	[DebuggerNonUserCode]
	public OPKEEAPOIGO(OPKEEAPOIGO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
