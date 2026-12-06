using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NBBFFEIBLGM : global::LINLNMOMNGG<PHMKHIOJOEN>, IMessage<NBBFFEIBLGM>, IMessage, IEquatable<NBBFFEIBLGM>, IDeepCloneable<NBBFFEIBLGM>
{
	private static readonly MessageParser<NBBFFEIBLGM> MMNJJHHIGGP = new MessageParser<NBBFFEIBLGM>(() => new NBBFFEIBLGM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PHMKHIOJOEN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PHMKHIOJOEN.IDHIIDONIOL);

	private readonly RepeatedField<PHMKHIOJOEN> LOMMLHFDEBO = new RepeatedField<PHMKHIOJOEN>();

	[DebuggerNonUserCode]
	public static MessageParser<NBBFFEIBLGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Dz2SlgBuffConvertEnemyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PHMKHIOJOEN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NBBFFEIBLGM Clone()
	{
		return new NBBFFEIBLGM(this);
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

	public override RepeatedField<PHMKHIOJOEN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(NBBFFEIBLGM FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NBBFFEIBLGM()
	{
	}

	[DebuggerNonUserCode]
	public NBBFFEIBLGM(NBBFFEIBLGM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBBFFEIBLGM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NBBFFEIBLGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
