using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PCDPLHLCMHB : global::LINLNMOMNGG<IHDMGCPOKLN>, IMessage<PCDPLHLCMHB>, IMessage, IEquatable<PCDPLHLCMHB>, IDeepCloneable<PCDPLHLCMHB>
{
	private static readonly MessageParser<PCDPLHLCMHB> MMNJJHHIGGP = new MessageParser<PCDPLHLCMHB>(() => new PCDPLHLCMHB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IHDMGCPOKLN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IHDMGCPOKLN.IDHIIDONIOL);

	private readonly RepeatedField<IHDMGCPOKLN> LOMMLHFDEBO = new RepeatedField<IHDMGCPOKLN>();

	[DebuggerNonUserCode]
	public static MessageParser<PCDPLHLCMHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitComboReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IHDMGCPOKLN> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IHDMGCPOKLN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(PCDPLHLCMHB FAGMGGJEEDO)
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
	public PCDPLHLCMHB(PCDPLHLCMHB FAGMGGJEEDO)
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
	public PCDPLHLCMHB Clone()
	{
		return new PCDPLHLCMHB(this);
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

	[DebuggerNonUserCode]
	public void MergeFrom(PCDPLHLCMHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCDPLHLCMHB);
	}

	[DebuggerNonUserCode]
	public PCDPLHLCMHB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
