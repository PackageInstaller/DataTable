using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DAFMHFFGMPM : global::LINLNMOMNGG<NFEFFNDIAAF>, IMessage<DAFMHFFGMPM>, IMessage, IEquatable<DAFMHFFGMPM>, IDeepCloneable<DAFMHFFGMPM>
{
	private static readonly MessageParser<DAFMHFFGMPM> MMNJJHHIGGP = new MessageParser<DAFMHFFGMPM>(() => new DAFMHFFGMPM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NFEFFNDIAAF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NFEFFNDIAAF.IDHIIDONIOL);

	private readonly RepeatedField<NFEFFNDIAAF> LOMMLHFDEBO = new RepeatedField<NFEFFNDIAAF>();

	[DebuggerNonUserCode]
	public static MessageParser<DAFMHFFGMPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMapRegionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NFEFFNDIAAF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DAFMHFFGMPM(DAFMHFFGMPM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DAFMHFFGMPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DAFMHFFGMPM);
	}

	[DebuggerNonUserCode]
	public DAFMHFFGMPM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DAFMHFFGMPM FAGMGGJEEDO)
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

	public override RepeatedField<NFEFFNDIAAF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public DAFMHFFGMPM Clone()
	{
		return new DAFMHFFGMPM(this);
	}
}
