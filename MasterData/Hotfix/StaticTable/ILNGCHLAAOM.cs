using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ILNGCHLAAOM : global::LINLNMOMNGG<HLJKCLIIKPF>, IMessage<ILNGCHLAAOM>, IMessage, IEquatable<ILNGCHLAAOM>, IDeepCloneable<ILNGCHLAAOM>
{
	private static readonly MessageParser<ILNGCHLAAOM> MMNJJHHIGGP = new MessageParser<ILNGCHLAAOM>(() => new ILNGCHLAAOM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HLJKCLIIKPF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HLJKCLIIKPF.IDHIIDONIOL);

	private readonly RepeatedField<HLJKCLIIKPF> LOMMLHFDEBO = new RepeatedField<HLJKCLIIKPF>();

	[DebuggerNonUserCode]
	public static MessageParser<ILNGCHLAAOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSettingReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HLJKCLIIKPF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILNGCHLAAOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<HLJKCLIIKPF> GHMPEKMPECH()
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
	public bool Equals(ILNGCHLAAOM FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ILNGCHLAAOM Clone()
	{
		return new ILNGCHLAAOM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILNGCHLAAOM);
	}

	[DebuggerNonUserCode]
	public ILNGCHLAAOM()
	{
	}

	[DebuggerNonUserCode]
	public ILNGCHLAAOM(ILNGCHLAAOM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
