using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NFJOPBDCIGH : global::LINLNMOMNGG<DKHEGGIMPPA>, IMessage<NFJOPBDCIGH>, IMessage, IEquatable<NFJOPBDCIGH>, IDeepCloneable<NFJOPBDCIGH>
{
	private static readonly MessageParser<NFJOPBDCIGH> MMNJJHHIGGP = new MessageParser<NFJOPBDCIGH>(() => new NFJOPBDCIGH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DKHEGGIMPPA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DKHEGGIMPPA.IDHIIDONIOL);

	private readonly RepeatedField<DKHEGGIMPPA> LOMMLHFDEBO = new RepeatedField<DKHEGGIMPPA>();

	[DebuggerNonUserCode]
	public static MessageParser<NFJOPBDCIGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantGunReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DKHEGGIMPPA> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public NFJOPBDCIGH(NFJOPBDCIGH FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NFJOPBDCIGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFJOPBDCIGH);
	}

	[DebuggerNonUserCode]
	public NFJOPBDCIGH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NFJOPBDCIGH FAGMGGJEEDO)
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

	public override RepeatedField<DKHEGGIMPPA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NFJOPBDCIGH Clone()
	{
		return new NFJOPBDCIGH(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
