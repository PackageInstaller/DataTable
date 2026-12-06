using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OJJLJAFGNBF : global::LINLNMOMNGG<LMHCFAKKJLJ>, IMessage<OJJLJAFGNBF>, IMessage, IEquatable<OJJLJAFGNBF>, IDeepCloneable<OJJLJAFGNBF>
{
	private static readonly MessageParser<OJJLJAFGNBF> MMNJJHHIGGP = new MessageParser<OJJLJAFGNBF>(() => new OJJLJAFGNBF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LMHCFAKKJLJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LMHCFAKKJLJ.IDHIIDONIOL);

	private readonly RepeatedField<LMHCFAKKJLJ> LOMMLHFDEBO = new RepeatedField<LMHCFAKKJLJ>();

	[DebuggerNonUserCode]
	public static MessageParser<OJJLJAFGNBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveGiftSpecialReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LMHCFAKKJLJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OJJLJAFGNBF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OJJLJAFGNBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJJLJAFGNBF);
	}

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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<LMHCFAKKJLJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OJJLJAFGNBF(OJJLJAFGNBF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OJJLJAFGNBF FAGMGGJEEDO)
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
	public OJJLJAFGNBF Clone()
	{
		return new OJJLJAFGNBF(this);
	}
}
