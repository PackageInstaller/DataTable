using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJDNFBMDPLF : global::LINLNMOMNGG<BLKJMLMEPMM>, IMessage<JJDNFBMDPLF>, IMessage, IEquatable<JJDNFBMDPLF>, IDeepCloneable<JJDNFBMDPLF>
{
	private static readonly MessageParser<JJDNFBMDPLF> MMNJJHHIGGP = new MessageParser<JJDNFBMDPLF>(() => new JJDNFBMDPLF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BLKJMLMEPMM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BLKJMLMEPMM.IDHIIDONIOL);

	private readonly RepeatedField<BLKJMLMEPMM> LOMMLHFDEBO = new RepeatedField<BLKJMLMEPMM>();

	[DebuggerNonUserCode]
	public static MessageParser<JJDNFBMDPLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ReadmeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BLKJMLMEPMM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJDNFBMDPLF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JJDNFBMDPLF Clone()
	{
		return new JJDNFBMDPLF(this);
	}

	[DebuggerNonUserCode]
	public JJDNFBMDPLF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JJDNFBMDPLF FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JJDNFBMDPLF FAGMGGJEEDO)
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

	public override RepeatedField<BLKJMLMEPMM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JJDNFBMDPLF(JJDNFBMDPLF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
