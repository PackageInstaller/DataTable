using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DAJKOFKPBFJ : global::LINLNMOMNGG<FPKAMGADBMA>, IMessage<DAJKOFKPBFJ>, IMessage, IEquatable<DAJKOFKPBFJ>, IDeepCloneable<DAJKOFKPBFJ>
{
	private static readonly MessageParser<DAJKOFKPBFJ> MMNJJHHIGGP = new MessageParser<DAJKOFKPBFJ>(() => new DAJKOFKPBFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FPKAMGADBMA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FPKAMGADBMA.IDHIIDONIOL);

	private readonly RepeatedField<FPKAMGADBMA> LOMMLHFDEBO = new RepeatedField<FPKAMGADBMA>();

	[DebuggerNonUserCode]
	public static MessageParser<DAJKOFKPBFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildChatConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FPKAMGADBMA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DAJKOFKPBFJ);
	}

	[DebuggerNonUserCode]
	public DAJKOFKPBFJ(DAJKOFKPBFJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<FPKAMGADBMA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DAJKOFKPBFJ Clone()
	{
		return new DAJKOFKPBFJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DAJKOFKPBFJ FAGMGGJEEDO)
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
	public bool Equals(DAJKOFKPBFJ FAGMGGJEEDO)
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
	public DAJKOFKPBFJ()
	{
	}
}
