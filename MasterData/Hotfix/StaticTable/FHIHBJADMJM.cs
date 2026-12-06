using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FHIHBJADMJM : global::LINLNMOMNGG<IDHAOOPBNPL>, IMessage<FHIHBJADMJM>, IMessage, IEquatable<FHIHBJADMJM>, IDeepCloneable<FHIHBJADMJM>
{
	private static readonly MessageParser<FHIHBJADMJM> MMNJJHHIGGP = new MessageParser<FHIHBJADMJM>(() => new FHIHBJADMJM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IDHAOOPBNPL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IDHAOOPBNPL.IDHIIDONIOL);

	private readonly RepeatedField<IDHAOOPBNPL> LOMMLHFDEBO = new RepeatedField<IDHAOOPBNPL>();

	[DebuggerNonUserCode]
	public static MessageParser<FHIHBJADMJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventSigninRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IDHAOOPBNPL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FHIHBJADMJM(FHIHBJADMJM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHIHBJADMJM);
	}

	[DebuggerNonUserCode]
	public FHIHBJADMJM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FHIHBJADMJM FAGMGGJEEDO)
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

	public override RepeatedField<IDHAOOPBNPL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public FHIHBJADMJM Clone()
	{
		return new FHIHBJADMJM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FHIHBJADMJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
