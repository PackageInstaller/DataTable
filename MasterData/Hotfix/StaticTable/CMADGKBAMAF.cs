using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CMADGKBAMAF : global::LINLNMOMNGG<DKJANMJOBOO>, IMessage<CMADGKBAMAF>, IMessage, IEquatable<CMADGKBAMAF>, IDeepCloneable<CMADGKBAMAF>
{
	private static readonly MessageParser<CMADGKBAMAF> MMNJJHHIGGP = new MessageParser<CMADGKBAMAF>(() => new CMADGKBAMAF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DKJANMJOBOO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DKJANMJOBOO.IDHIIDONIOL);

	private readonly RepeatedField<DKJANMJOBOO> LOMMLHFDEBO = new RepeatedField<DKJANMJOBOO>();

	[DebuggerNonUserCode]
	public static MessageParser<CMADGKBAMAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungeClothesReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DKJANMJOBOO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<DKJANMJOBOO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public CMADGKBAMAF(CMADGKBAMAF FAGMGGJEEDO)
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
	public void MergeFrom(CMADGKBAMAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CMADGKBAMAF Clone()
	{
		return new CMADGKBAMAF(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMADGKBAMAF);
	}

	[DebuggerNonUserCode]
	public CMADGKBAMAF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CMADGKBAMAF FAGMGGJEEDO)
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
