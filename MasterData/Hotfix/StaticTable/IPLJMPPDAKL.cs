using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPLJMPPDAKL : global::LINLNMOMNGG<HLNADPBABED>, IMessage<IPLJMPPDAKL>, IMessage, IEquatable<IPLJMPPDAKL>, IDeepCloneable<IPLJMPPDAKL>
{
	private static readonly MessageParser<IPLJMPPDAKL> MMNJJHHIGGP = new MessageParser<IPLJMPPDAKL>(() => new IPLJMPPDAKL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HLNADPBABED> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HLNADPBABED.IDHIIDONIOL);

	private readonly RepeatedField<HLNADPBABED> LOMMLHFDEBO = new RepeatedField<HLNADPBABED>();

	[DebuggerNonUserCode]
	public static MessageParser<IPLJMPPDAKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EnemyChildReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HLNADPBABED> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IPLJMPPDAKL(IPLJMPPDAKL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public IPLJMPPDAKL Clone()
	{
		return new IPLJMPPDAKL(this);
	}

	[DebuggerNonUserCode]
	public IPLJMPPDAKL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(IPLJMPPDAKL FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<HLNADPBABED> GHMPEKMPECH()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPLJMPPDAKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPLJMPPDAKL);
	}
}
