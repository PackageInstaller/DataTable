using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPENBPOEFJA : global::LINLNMOMNGG<AEBEOICEDBL>, IMessage<IPENBPOEFJA>, IMessage, IEquatable<IPENBPOEFJA>, IDeepCloneable<IPENBPOEFJA>
{
	private static readonly MessageParser<IPENBPOEFJA> MMNJJHHIGGP = new MessageParser<IPENBPOEFJA>(() => new IPENBPOEFJA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AEBEOICEDBL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AEBEOICEDBL.IDHIIDONIOL);

	private readonly RepeatedField<AEBEOICEDBL> LOMMLHFDEBO = new RepeatedField<AEBEOICEDBL>();

	[DebuggerNonUserCode]
	public static MessageParser<IPENBPOEFJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponSkinReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AEBEOICEDBL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPENBPOEFJA);
	}

	[DebuggerNonUserCode]
	public IPENBPOEFJA()
	{
	}

	[DebuggerNonUserCode]
	public IPENBPOEFJA Clone()
	{
		return new IPENBPOEFJA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IPENBPOEFJA(IPENBPOEFJA FAGMGGJEEDO)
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
	public bool Equals(IPENBPOEFJA FAGMGGJEEDO)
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
	public void MergeFrom(IPENBPOEFJA FAGMGGJEEDO)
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

	public override RepeatedField<AEBEOICEDBL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
