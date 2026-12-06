using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BFBJDPFAKNH : global::LINLNMOMNGG<EJACPDCIOIE>, IMessage<BFBJDPFAKNH>, IMessage, IEquatable<BFBJDPFAKNH>, IDeepCloneable<BFBJDPFAKNH>
{
	private static readonly MessageParser<BFBJDPFAKNH> MMNJJHHIGGP = new MessageParser<BFBJDPFAKNH>(() => new BFBJDPFAKNH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EJACPDCIOIE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EJACPDCIOIE.IDHIIDONIOL);

	private readonly RepeatedField<EJACPDCIOIE> LOMMLHFDEBO = new RepeatedField<EJACPDCIOIE>();

	[DebuggerNonUserCode]
	public static MessageParser<BFBJDPFAKNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyDepotV1Reflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EJACPDCIOIE> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<EJACPDCIOIE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BFBJDPFAKNH Clone()
	{
		return new BFBJDPFAKNH(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFBJDPFAKNH);
	}

	[DebuggerNonUserCode]
	public BFBJDPFAKNH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BFBJDPFAKNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BFBJDPFAKNH FAGMGGJEEDO)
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
	public BFBJDPFAKNH(BFBJDPFAKNH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
