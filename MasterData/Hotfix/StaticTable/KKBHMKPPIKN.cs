using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KKBHMKPPIKN : global::LINLNMOMNGG<HBMDGCHCEHM>, IMessage<KKBHMKPPIKN>, IMessage, IEquatable<KKBHMKPPIKN>, IDeepCloneable<KKBHMKPPIKN>
{
	private static readonly MessageParser<KKBHMKPPIKN> MMNJJHHIGGP = new MessageParser<KKBHMKPPIKN>(() => new KKBHMKPPIKN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HBMDGCHCEHM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HBMDGCHCEHM.IDHIIDONIOL);

	private readonly RepeatedField<HBMDGCHCEHM> LOMMLHFDEBO = new RepeatedField<HBMDGCHCEHM>();

	[DebuggerNonUserCode]
	public static MessageParser<KKBHMKPPIKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportWeaponReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HBMDGCHCEHM> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKBHMKPPIKN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KKBHMKPPIKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KKBHMKPPIKN()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KKBHMKPPIKN Clone()
	{
		return new KKBHMKPPIKN(this);
	}

	[DebuggerNonUserCode]
	public KKBHMKPPIKN(KKBHMKPPIKN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(KKBHMKPPIKN FAGMGGJEEDO)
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

	public override RepeatedField<HBMDGCHCEHM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
