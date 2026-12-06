using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LBJDKKEMHLC : global::LINLNMOMNGG<OGIKAMFKNII>, IMessage<LBJDKKEMHLC>, IMessage, IEquatable<LBJDKKEMHLC>, IDeepCloneable<LBJDKKEMHLC>
{
	private static readonly MessageParser<LBJDKKEMHLC> MMNJJHHIGGP = new MessageParser<LBJDKKEMHLC>(() => new LBJDKKEMHLC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OGIKAMFKNII> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OGIKAMFKNII.IDHIIDONIOL);

	private readonly RepeatedField<OGIKAMFKNII> LOMMLHFDEBO = new RepeatedField<OGIKAMFKNII>();

	[DebuggerNonUserCode]
	public static MessageParser<LBJDKKEMHLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleWeaponReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OGIKAMFKNII> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(LBJDKKEMHLC FAGMGGJEEDO)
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

	public override RepeatedField<OGIKAMFKNII> GHMPEKMPECH()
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
	public LBJDKKEMHLC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LBJDKKEMHLC(LBJDKKEMHLC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBJDKKEMHLC);
	}

	[DebuggerNonUserCode]
	public LBJDKKEMHLC Clone()
	{
		return new LBJDKKEMHLC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LBJDKKEMHLC FAGMGGJEEDO)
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
