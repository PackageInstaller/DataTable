using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NOBJFDLFHEO : global::LINLNMOMNGG<GDPLHEOOICG>, IMessage<NOBJFDLFHEO>, IMessage, IEquatable<NOBJFDLFHEO>, IDeepCloneable<NOBJFDLFHEO>
{
	private static readonly MessageParser<NOBJFDLFHEO> MMNJJHHIGGP = new MessageParser<NOBJFDLFHEO>(() => new NOBJFDLFHEO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GDPLHEOOICG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GDPLHEOOICG.IDHIIDONIOL);

	private readonly RepeatedField<GDPLHEOOICG> LOMMLHFDEBO = new RepeatedField<GDPLHEOOICG>();

	[DebuggerNonUserCode]
	public static MessageParser<NOBJFDLFHEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventGroupRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GDPLHEOOICG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NOBJFDLFHEO(NOBJFDLFHEO FAGMGGJEEDO)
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
	public void MergeFrom(NOBJFDLFHEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NOBJFDLFHEO);
	}

	[DebuggerNonUserCode]
	public bool Equals(NOBJFDLFHEO FAGMGGJEEDO)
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
	public NOBJFDLFHEO()
	{
	}

	public override RepeatedField<GDPLHEOOICG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NOBJFDLFHEO Clone()
	{
		return new NOBJFDLFHEO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
