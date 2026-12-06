using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ICGNKIADHIF : global::LINLNMOMNGG<KFCJDDEJCNP>, IMessage<ICGNKIADHIF>, IMessage, IEquatable<ICGNKIADHIF>, IDeepCloneable<ICGNKIADHIF>
{
	private static readonly MessageParser<ICGNKIADHIF> MMNJJHHIGGP = new MessageParser<ICGNKIADHIF>(() => new ICGNKIADHIF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KFCJDDEJCNP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KFCJDDEJCNP.IDHIIDONIOL);

	private readonly RepeatedField<KFCJDDEJCNP> LOMMLHFDEBO = new RepeatedField<KFCJDDEJCNP>();

	[DebuggerNonUserCode]
	public static MessageParser<ICGNKIADHIF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRewardPoolChestReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KFCJDDEJCNP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ICGNKIADHIF Clone()
	{
		return new ICGNKIADHIF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ICGNKIADHIF FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICGNKIADHIF);
	}

	[DebuggerNonUserCode]
	public bool Equals(ICGNKIADHIF FAGMGGJEEDO)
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
	public ICGNKIADHIF()
	{
	}

	[DebuggerNonUserCode]
	public ICGNKIADHIF(ICGNKIADHIF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<KFCJDDEJCNP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
