using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GBDHPNBBKPJ : global::LINLNMOMNGG<AJACDABMNED>, IMessage<GBDHPNBBKPJ>, IMessage, IEquatable<GBDHPNBBKPJ>, IDeepCloneable<GBDHPNBBKPJ>
{
	private static readonly MessageParser<GBDHPNBBKPJ> MMNJJHHIGGP = new MessageParser<GBDHPNBBKPJ>(() => new GBDHPNBBKPJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AJACDABMNED> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AJACDABMNED.IDHIIDONIOL);

	private readonly RepeatedField<AJACDABMNED> LOMMLHFDEBO = new RepeatedField<AJACDABMNED>();

	[DebuggerNonUserCode]
	public static MessageParser<GBDHPNBBKPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyEventIllustratedbookReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AJACDABMNED> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GBDHPNBBKPJ()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GBDHPNBBKPJ(GBDHPNBBKPJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBDHPNBBKPJ);
	}

	[DebuggerNonUserCode]
	public GBDHPNBBKPJ Clone()
	{
		return new GBDHPNBBKPJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBDHPNBBKPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GBDHPNBBKPJ FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<AJACDABMNED> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
