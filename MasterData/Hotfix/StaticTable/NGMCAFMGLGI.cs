using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGMCAFMGLGI : global::LINLNMOMNGG<BLNPHPCMAHO>, IMessage<NGMCAFMGLGI>, IMessage, IEquatable<NGMCAFMGLGI>, IDeepCloneable<NGMCAFMGLGI>
{
	private static readonly MessageParser<NGMCAFMGLGI> MMNJJHHIGGP = new MessageParser<NGMCAFMGLGI>(() => new NGMCAFMGLGI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BLNPHPCMAHO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BLNPHPCMAHO.IDHIIDONIOL);

	private readonly RepeatedField<BLNPHPCMAHO> LOMMLHFDEBO = new RepeatedField<BLNPHPCMAHO>();

	[DebuggerNonUserCode]
	public static MessageParser<NGMCAFMGLGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessStageTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BLNPHPCMAHO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NGMCAFMGLGI Clone()
	{
		return new NGMCAFMGLGI(this);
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

	[DebuggerNonUserCode]
	public bool Equals(NGMCAFMGLGI FAGMGGJEEDO)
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
	public void MergeFrom(NGMCAFMGLGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public NGMCAFMGLGI()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NGMCAFMGLGI(NGMCAFMGLGI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGMCAFMGLGI);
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

	public override RepeatedField<BLNPHPCMAHO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
