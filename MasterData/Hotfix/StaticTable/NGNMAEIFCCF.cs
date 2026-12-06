using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGNMAEIFCCF : global::LINLNMOMNGG<AMCLFFAAJHO>, IMessage<NGNMAEIFCCF>, IMessage, IEquatable<NGNMAEIFCCF>, IDeepCloneable<NGNMAEIFCCF>
{
	private static readonly MessageParser<NGNMAEIFCCF> MMNJJHHIGGP = new MessageParser<NGNMAEIFCCF>(() => new NGNMAEIFCCF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AMCLFFAAJHO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AMCLFFAAJHO.IDHIIDONIOL);

	private readonly RepeatedField<AMCLFFAAJHO> LOMMLHFDEBO = new RepeatedField<AMCLFFAAJHO>();

	[DebuggerNonUserCode]
	public static MessageParser<NGNMAEIFCCF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsDifficultyUnlockReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AMCLFFAAJHO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<AMCLFFAAJHO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NGNMAEIFCCF Clone()
	{
		return new NGNMAEIFCCF(this);
	}

	[DebuggerNonUserCode]
	public NGNMAEIFCCF(NGNMAEIFCCF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGNMAEIFCCF);
	}

	[DebuggerNonUserCode]
	public bool Equals(NGNMAEIFCCF FAGMGGJEEDO)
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
	public void MergeFrom(NGNMAEIFCCF FAGMGGJEEDO)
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
	public NGNMAEIFCCF()
	{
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
}
