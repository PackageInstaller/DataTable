using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KPOFKLCCENF : global::LINLNMOMNGG<JPEDMKBNIDD>, IMessage<KPOFKLCCENF>, IMessage, IEquatable<KPOFKLCCENF>, IDeepCloneable<KPOFKLCCENF>
{
	private static readonly MessageParser<KPOFKLCCENF> MMNJJHHIGGP = new MessageParser<KPOFKLCCENF>(() => new KPOFKLCCENF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JPEDMKBNIDD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JPEDMKBNIDD.IDHIIDONIOL);

	private readonly RepeatedField<JPEDMKBNIDD> LOMMLHFDEBO = new RepeatedField<JPEDMKBNIDD>();

	[DebuggerNonUserCode]
	public static MessageParser<KPOFKLCCENF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleIndexReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JPEDMKBNIDD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KPOFKLCCENF Clone()
	{
		return new KPOFKLCCENF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KPOFKLCCENF(KPOFKLCCENF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<JPEDMKBNIDD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPOFKLCCENF);
	}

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
	public KPOFKLCCENF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KPOFKLCCENF FAGMGGJEEDO)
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
	public void MergeFrom(KPOFKLCCENF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
