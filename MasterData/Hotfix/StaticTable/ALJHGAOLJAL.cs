using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ALJHGAOLJAL : global::LINLNMOMNGG<GCFGAIMOOPD>, IMessage<ALJHGAOLJAL>, IMessage, IEquatable<ALJHGAOLJAL>, IDeepCloneable<ALJHGAOLJAL>
{
	private static readonly MessageParser<ALJHGAOLJAL> MMNJJHHIGGP = new MessageParser<ALJHGAOLJAL>(() => new ALJHGAOLJAL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GCFGAIMOOPD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GCFGAIMOOPD.IDHIIDONIOL);

	private readonly RepeatedField<GCFGAIMOOPD> LOMMLHFDEBO = new RepeatedField<GCFGAIMOOPD>();

	[DebuggerNonUserCode]
	public static MessageParser<ALJHGAOLJAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMapStructureV2Reflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GCFGAIMOOPD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(ALJHGAOLJAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALJHGAOLJAL);
	}

	[DebuggerNonUserCode]
	public ALJHGAOLJAL(ALJHGAOLJAL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<GCFGAIMOOPD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public ALJHGAOLJAL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ALJHGAOLJAL FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ALJHGAOLJAL Clone()
	{
		return new ALJHGAOLJAL(this);
	}
}
