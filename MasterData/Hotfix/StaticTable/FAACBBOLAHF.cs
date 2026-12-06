using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FAACBBOLAHF : global::LINLNMOMNGG<JDFPPHDJHCE>, IMessage<FAACBBOLAHF>, IMessage, IEquatable<FAACBBOLAHF>, IDeepCloneable<FAACBBOLAHF>
{
	private static readonly MessageParser<FAACBBOLAHF> MMNJJHHIGGP = new MessageParser<FAACBBOLAHF>(() => new FAACBBOLAHF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JDFPPHDJHCE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JDFPPHDJHCE.IDHIIDONIOL);

	private readonly RepeatedField<JDFPPHDJHCE> LOMMLHFDEBO = new RepeatedField<JDFPPHDJHCE>();

	[DebuggerNonUserCode]
	public static MessageParser<FAACBBOLAHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JDFPPHDJHCE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(FAACBBOLAHF FAGMGGJEEDO)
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

	public override RepeatedField<JDFPPHDJHCE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FAACBBOLAHF(FAACBBOLAHF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public FAACBBOLAHF Clone()
	{
		return new FAACBBOLAHF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FAACBBOLAHF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAACBBOLAHF);
	}

	[DebuggerNonUserCode]
	public FAACBBOLAHF()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
