using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGCPEPCNLIA : global::LINLNMOMNGG<MKMOGDHAEGO>, IMessage<NGCPEPCNLIA>, IMessage, IEquatable<NGCPEPCNLIA>, IDeepCloneable<NGCPEPCNLIA>
{
	private static readonly MessageParser<NGCPEPCNLIA> MMNJJHHIGGP = new MessageParser<NGCPEPCNLIA>(() => new NGCPEPCNLIA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MKMOGDHAEGO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MKMOGDHAEGO.IDHIIDONIOL);

	private readonly RepeatedField<MKMOGDHAEGO> LOMMLHFDEBO = new RepeatedField<MKMOGDHAEGO>();

	[DebuggerNonUserCode]
	public static MessageParser<NGCPEPCNLIA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponSkinReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MKMOGDHAEGO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(NGCPEPCNLIA FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NGCPEPCNLIA(NGCPEPCNLIA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGCPEPCNLIA);
	}

	[DebuggerNonUserCode]
	public NGCPEPCNLIA Clone()
	{
		return new NGCPEPCNLIA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NGCPEPCNLIA FAGMGGJEEDO)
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
	public NGCPEPCNLIA()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<MKMOGDHAEGO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
