using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LEEBAGAPOMJ : global::LINLNMOMNGG<KCDPLCECJLL>, IMessage<LEEBAGAPOMJ>, IMessage, IEquatable<LEEBAGAPOMJ>, IDeepCloneable<LEEBAGAPOMJ>
{
	private static readonly MessageParser<LEEBAGAPOMJ> MMNJJHHIGGP = new MessageParser<LEEBAGAPOMJ>(() => new LEEBAGAPOMJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KCDPLCECJLL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KCDPLCECJLL.IDHIIDONIOL);

	private readonly RepeatedField<KCDPLCECJLL> LOMMLHFDEBO = new RepeatedField<KCDPLCECJLL>();

	[DebuggerNonUserCode]
	public static MessageParser<LEEBAGAPOMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneWishCreateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KCDPLCECJLL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LEEBAGAPOMJ Clone()
	{
		return new LEEBAGAPOMJ(this);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEEBAGAPOMJ FAGMGGJEEDO)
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
	public LEEBAGAPOMJ(LEEBAGAPOMJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public LEEBAGAPOMJ()
	{
	}

	public override RepeatedField<KCDPLCECJLL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEEBAGAPOMJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(LEEBAGAPOMJ FAGMGGJEEDO)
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
}
