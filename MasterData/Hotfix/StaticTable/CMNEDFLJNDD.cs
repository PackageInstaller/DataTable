using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CMNEDFLJNDD : global::LINLNMOMNGG<FAMGANGLKCF>, IMessage<CMNEDFLJNDD>, IMessage, IEquatable<CMNEDFLJNDD>, IDeepCloneable<CMNEDFLJNDD>
{
	private static readonly MessageParser<CMNEDFLJNDD> MMNJJHHIGGP = new MessageParser<CMNEDFLJNDD>(() => new CMNEDFLJNDD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FAMGANGLKCF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FAMGANGLKCF.IDHIIDONIOL);

	private readonly RepeatedField<FAMGANGLKCF> LOMMLHFDEBO = new RepeatedField<FAMGANGLKCF>();

	[DebuggerNonUserCode]
	public static MessageParser<CMNEDFLJNDD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzBuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FAMGANGLKCF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CMNEDFLJNDD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CMNEDFLJNDD FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<FAMGANGLKCF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CMNEDFLJNDD FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMNEDFLJNDD);
	}

	[DebuggerNonUserCode]
	public CMNEDFLJNDD(CMNEDFLJNDD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public CMNEDFLJNDD Clone()
	{
		return new CMNEDFLJNDD(this);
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
