using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DNGJACICKHO : global::LINLNMOMNGG<OJEPDEIPBPJ>, IMessage<DNGJACICKHO>, IMessage, IEquatable<DNGJACICKHO>, IDeepCloneable<DNGJACICKHO>
{
	private static readonly MessageParser<DNGJACICKHO> MMNJJHHIGGP = new MessageParser<DNGJACICKHO>(() => new DNGJACICKHO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OJEPDEIPBPJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OJEPDEIPBPJ.IDHIIDONIOL);

	private readonly RepeatedField<OJEPDEIPBPJ> LOMMLHFDEBO = new RepeatedField<OJEPDEIPBPJ>();

	[DebuggerNonUserCode]
	public static MessageParser<DNGJACICKHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SeasonColorReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OJEPDEIPBPJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DNGJACICKHO Clone()
	{
		return new DNGJACICKHO(this);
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
	public DNGJACICKHO()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNGJACICKHO);
	}

	[DebuggerNonUserCode]
	public bool Equals(DNGJACICKHO FAGMGGJEEDO)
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
	public DNGJACICKHO(DNGJACICKHO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DNGJACICKHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<OJEPDEIPBPJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
