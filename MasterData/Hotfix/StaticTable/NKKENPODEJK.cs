using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NKKENPODEJK : global::LINLNMOMNGG<ILGKLIAGPHP>, IMessage<NKKENPODEJK>, IMessage, IEquatable<NKKENPODEJK>, IDeepCloneable<NKKENPODEJK>
{
	private static readonly MessageParser<NKKENPODEJK> MMNJJHHIGGP = new MessageParser<NKKENPODEJK>(() => new NKKENPODEJK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ILGKLIAGPHP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ILGKLIAGPHP.IDHIIDONIOL);

	private readonly RepeatedField<ILGKLIAGPHP> LOMMLHFDEBO = new RepeatedField<ILGKLIAGPHP>();

	[DebuggerNonUserCode]
	public static MessageParser<NKKENPODEJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunWeaponTipsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ILGKLIAGPHP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(NKKENPODEJK FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public NKKENPODEJK Clone()
	{
		return new NKKENPODEJK(this);
	}

	[DebuggerNonUserCode]
	public NKKENPODEJK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NKKENPODEJK FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKKENPODEJK);
	}

	[DebuggerNonUserCode]
	public NKKENPODEJK(NKKENPODEJK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<ILGKLIAGPHP> GHMPEKMPECH()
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
}
