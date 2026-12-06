using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MOKFOGICHPC : global::LINLNMOMNGG<MICCLEEJPPD>, IMessage<MOKFOGICHPC>, IMessage, IEquatable<MOKFOGICHPC>, IDeepCloneable<MOKFOGICHPC>
{
	private static readonly MessageParser<MOKFOGICHPC> MMNJJHHIGGP = new MessageParser<MOKFOGICHPC>(() => new MOKFOGICHPC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MICCLEEJPPD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MICCLEEJPPD.IDHIIDONIOL);

	private readonly RepeatedField<MICCLEEJPPD> LOMMLHFDEBO = new RepeatedField<MICCLEEJPPD>();

	[DebuggerNonUserCode]
	public static MessageParser<MOKFOGICHPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LangPackageTableEnusReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MICCLEEJPPD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MOKFOGICHPC);
	}

	[DebuggerNonUserCode]
	public bool Equals(MOKFOGICHPC FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MOKFOGICHPC FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public MOKFOGICHPC()
	{
	}

	public override RepeatedField<MICCLEEJPPD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MOKFOGICHPC Clone()
	{
		return new MOKFOGICHPC(this);
	}

	[DebuggerNonUserCode]
	public MOKFOGICHPC(MOKFOGICHPC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
