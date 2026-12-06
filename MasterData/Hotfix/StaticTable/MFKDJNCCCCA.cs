using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MFKDJNCCCCA : global::LINLNMOMNGG<CBDNONLEOFL>, IMessage<MFKDJNCCCCA>, IMessage, IEquatable<MFKDJNCCCCA>, IDeepCloneable<MFKDJNCCCCA>
{
	private static readonly MessageParser<MFKDJNCCCCA> MMNJJHHIGGP = new MessageParser<MFKDJNCCCCA>(() => new MFKDJNCCCCA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CBDNONLEOFL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CBDNONLEOFL.IDHIIDONIOL);

	private readonly RepeatedField<CBDNONLEOFL> LOMMLHFDEBO = new RepeatedField<CBDNONLEOFL>();

	[DebuggerNonUserCode]
	public static MessageParser<MFKDJNCCCCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEquipCountReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CBDNONLEOFL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MFKDJNCCCCA(MFKDJNCCCCA FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MFKDJNCCCCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(MFKDJNCCCCA FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFKDJNCCCCA);
	}

	public override RepeatedField<CBDNONLEOFL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MFKDJNCCCCA Clone()
	{
		return new MFKDJNCCCCA(this);
	}

	[DebuggerNonUserCode]
	public MFKDJNCCCCA()
	{
	}
}
