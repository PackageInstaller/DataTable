using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ICOLCECOGIK : global::LINLNMOMNGG<FEMPDCCKEPA>, IMessage<ICOLCECOGIK>, IMessage, IEquatable<ICOLCECOGIK>, IDeepCloneable<ICOLCECOGIK>
{
	private static readonly MessageParser<ICOLCECOGIK> MMNJJHHIGGP = new MessageParser<ICOLCECOGIK>(() => new ICOLCECOGIK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FEMPDCCKEPA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FEMPDCCKEPA.IDHIIDONIOL);

	private readonly RepeatedField<FEMPDCCKEPA> LOMMLHFDEBO = new RepeatedField<FEMPDCCKEPA>();

	[DebuggerNonUserCode]
	public static MessageParser<ICOLCECOGIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunClassReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FEMPDCCKEPA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(ICOLCECOGIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ICOLCECOGIK FAGMGGJEEDO)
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

	public override RepeatedField<FEMPDCCKEPA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
		return Equals(FAGMGGJEEDO as ICOLCECOGIK);
	}

	[DebuggerNonUserCode]
	public ICOLCECOGIK(ICOLCECOGIK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public ICOLCECOGIK()
	{
	}

	[DebuggerNonUserCode]
	public ICOLCECOGIK Clone()
	{
		return new ICOLCECOGIK(this);
	}
}
