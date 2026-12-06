using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KNNHFBFMJKG : global::LINLNMOMNGG<DDCNCOONGFM>, IMessage<KNNHFBFMJKG>, IMessage, IEquatable<KNNHFBFMJKG>, IDeepCloneable<KNNHFBFMJKG>
{
	private static readonly MessageParser<KNNHFBFMJKG> MMNJJHHIGGP = new MessageParser<KNNHFBFMJKG>(() => new KNNHFBFMJKG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DDCNCOONGFM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DDCNCOONGFM.IDHIIDONIOL);

	private readonly RepeatedField<DDCNCOONGFM> LOMMLHFDEBO = new RepeatedField<DDCNCOONGFM>();

	[DebuggerNonUserCode]
	public static MessageParser<KNNHFBFMJKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyDepotReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DDCNCOONGFM> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<DDCNCOONGFM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KNNHFBFMJKG()
	{
	}

	[DebuggerNonUserCode]
	public KNNHFBFMJKG Clone()
	{
		return new KNNHFBFMJKG(this);
	}

	[DebuggerNonUserCode]
	public KNNHFBFMJKG(KNNHFBFMJKG FAGMGGJEEDO)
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
	public void MergeFrom(KNNHFBFMJKG FAGMGGJEEDO)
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
	public bool Equals(KNNHFBFMJKG FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNNHFBFMJKG);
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
}
