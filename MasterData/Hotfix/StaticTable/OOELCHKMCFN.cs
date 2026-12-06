using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OOELCHKMCFN : global::LINLNMOMNGG<FKCIOIHBONG>, IMessage<OOELCHKMCFN>, IMessage, IEquatable<OOELCHKMCFN>, IDeepCloneable<OOELCHKMCFN>
{
	private static readonly MessageParser<OOELCHKMCFN> MMNJJHHIGGP = new MessageParser<OOELCHKMCFN>(() => new OOELCHKMCFN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FKCIOIHBONG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FKCIOIHBONG.IDHIIDONIOL);

	private readonly RepeatedField<FKCIOIHBONG> LOMMLHFDEBO = new RepeatedField<FKCIOIHBONG>();

	[DebuggerNonUserCode]
	public static MessageParser<OOELCHKMCFN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneContractReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FKCIOIHBONG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OOELCHKMCFN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OOELCHKMCFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(OOELCHKMCFN FAGMGGJEEDO)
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

	public override RepeatedField<FKCIOIHBONG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OOELCHKMCFN Clone()
	{
		return new OOELCHKMCFN(this);
	}

	[DebuggerNonUserCode]
	public OOELCHKMCFN(OOELCHKMCFN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOELCHKMCFN);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
