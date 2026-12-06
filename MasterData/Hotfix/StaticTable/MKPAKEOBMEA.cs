using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MKPAKEOBMEA : global::LINLNMOMNGG<NMCFMHGJDAH>, IMessage<MKPAKEOBMEA>, IMessage, IEquatable<MKPAKEOBMEA>, IDeepCloneable<MKPAKEOBMEA>
{
	private static readonly MessageParser<MKPAKEOBMEA> MMNJJHHIGGP = new MessageParser<MKPAKEOBMEA>(() => new MKPAKEOBMEA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NMCFMHGJDAH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NMCFMHGJDAH.IDHIIDONIOL);

	private readonly RepeatedField<NMCFMHGJDAH> LOMMLHFDEBO = new RepeatedField<NMCFMHGJDAH>();

	[DebuggerNonUserCode]
	public static MessageParser<MKPAKEOBMEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioWeaponTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NMCFMHGJDAH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(MKPAKEOBMEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKPAKEOBMEA);
	}

	[DebuggerNonUserCode]
	public MKPAKEOBMEA Clone()
	{
		return new MKPAKEOBMEA(this);
	}

	[DebuggerNonUserCode]
	public MKPAKEOBMEA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<NMCFMHGJDAH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(MKPAKEOBMEA FAGMGGJEEDO)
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
	public MKPAKEOBMEA(MKPAKEOBMEA FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
