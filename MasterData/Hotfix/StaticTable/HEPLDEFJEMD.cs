using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HEPLDEFJEMD : global::LINLNMOMNGG<CCMKOLKFCPP>, IMessage<HEPLDEFJEMD>, IMessage, IEquatable<HEPLDEFJEMD>, IDeepCloneable<HEPLDEFJEMD>
{
	private static readonly MessageParser<HEPLDEFJEMD> MMNJJHHIGGP = new MessageParser<HEPLDEFJEMD>(() => new HEPLDEFJEMD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CCMKOLKFCPP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CCMKOLKFCPP.IDHIIDONIOL);

	private readonly RepeatedField<CCMKOLKFCPP> LOMMLHFDEBO = new RepeatedField<CCMKOLKFCPP>();

	[DebuggerNonUserCode]
	public static MessageParser<HEPLDEFJEMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimRecipeMaterialReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CCMKOLKFCPP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEPLDEFJEMD);
	}

	[DebuggerNonUserCode]
	public HEPLDEFJEMD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HEPLDEFJEMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public bool Equals(HEPLDEFJEMD FAGMGGJEEDO)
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
	public HEPLDEFJEMD(HEPLDEFJEMD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HEPLDEFJEMD Clone()
	{
		return new HEPLDEFJEMD(this);
	}

	public override RepeatedField<CCMKOLKFCPP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
