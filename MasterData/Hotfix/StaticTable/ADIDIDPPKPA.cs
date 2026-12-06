using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ADIDIDPPKPA : global::LINLNMOMNGG<CBBFCDJLLCI>, IMessage<ADIDIDPPKPA>, IMessage, IEquatable<ADIDIDPPKPA>, IDeepCloneable<ADIDIDPPKPA>
{
	private static readonly MessageParser<ADIDIDPPKPA> MMNJJHHIGGP = new MessageParser<ADIDIDPPKPA>(() => new ADIDIDPPKPA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CBBFCDJLLCI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CBBFCDJLLCI.IDHIIDONIOL);

	private readonly RepeatedField<CBBFCDJLLCI> LOMMLHFDEBO = new RepeatedField<CBBFCDJLLCI>();

	[DebuggerNonUserCode]
	public static MessageParser<ADIDIDPPKPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureAttributeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CBBFCDJLLCI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(ADIDIDPPKPA FAGMGGJEEDO)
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

	public override RepeatedField<CBBFCDJLLCI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ADIDIDPPKPA);
	}

	[DebuggerNonUserCode]
	public ADIDIDPPKPA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ADIDIDPPKPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public ADIDIDPPKPA(ADIDIDPPKPA FAGMGGJEEDO)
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
	public ADIDIDPPKPA Clone()
	{
		return new ADIDIDPPKPA(this);
	}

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
	public override string ToString()
	{
		return string.Empty;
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
}
