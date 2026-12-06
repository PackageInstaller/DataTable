using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDHBPCAALKC : global::LINLNMOMNGG<IKHHNPDEFHG>, IMessage<KDHBPCAALKC>, IMessage, IEquatable<KDHBPCAALKC>, IDeepCloneable<KDHBPCAALKC>
{
	private static readonly MessageParser<KDHBPCAALKC> MMNJJHHIGGP = new MessageParser<KDHBPCAALKC>(() => new KDHBPCAALKC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IKHHNPDEFHG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IKHHNPDEFHG.IDHIIDONIOL);

	private readonly RepeatedField<IKHHNPDEFHG> LOMMLHFDEBO = new RepeatedField<IKHHNPDEFHG>();

	[DebuggerNonUserCode]
	public static MessageParser<KDHBPCAALKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => JigsawFragReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IKHHNPDEFHG> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IKHHNPDEFHG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KDHBPCAALKC(KDHBPCAALKC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(KDHBPCAALKC FAGMGGJEEDO)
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
	public KDHBPCAALKC()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KDHBPCAALKC Clone()
	{
		return new KDHBPCAALKC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDHBPCAALKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDHBPCAALKC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
