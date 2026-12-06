using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ENBCEGHDLJL : global::LINLNMOMNGG<GGJFNNLNFCH>, IMessage<ENBCEGHDLJL>, IMessage, IEquatable<ENBCEGHDLJL>, IDeepCloneable<ENBCEGHDLJL>
{
	private static readonly MessageParser<ENBCEGHDLJL> MMNJJHHIGGP = new MessageParser<ENBCEGHDLJL>(() => new ENBCEGHDLJL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GGJFNNLNFCH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GGJFNNLNFCH.IDHIIDONIOL);

	private readonly RepeatedField<GGJFNNLNFCH> LOMMLHFDEBO = new RepeatedField<GGJFNNLNFCH>();

	[DebuggerNonUserCode]
	public static MessageParser<ENBCEGHDLJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventRankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GGJFNNLNFCH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENBCEGHDLJL);
	}

	public override RepeatedField<GGJFNNLNFCH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public ENBCEGHDLJL Clone()
	{
		return new ENBCEGHDLJL(this);
	}

	[DebuggerNonUserCode]
	public ENBCEGHDLJL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ENBCEGHDLJL FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ENBCEGHDLJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public ENBCEGHDLJL(ENBCEGHDLJL FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
