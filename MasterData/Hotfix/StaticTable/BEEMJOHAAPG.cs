using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEEMJOHAAPG : global::LINLNMOMNGG<ILOEGGMOEMD>, IMessage<BEEMJOHAAPG>, IMessage, IEquatable<BEEMJOHAAPG>, IDeepCloneable<BEEMJOHAAPG>
{
	private static readonly MessageParser<BEEMJOHAAPG> MMNJJHHIGGP = new MessageParser<BEEMJOHAAPG>(() => new BEEMJOHAAPG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ILOEGGMOEMD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ILOEGGMOEMD.IDHIIDONIOL);

	private readonly RepeatedField<ILOEGGMOEMD> LOMMLHFDEBO = new RepeatedField<ILOEGGMOEMD>();

	[DebuggerNonUserCode]
	public static MessageParser<BEEMJOHAAPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsGoodsShowDescReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ILOEGGMOEMD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		return Equals(FAGMGGJEEDO as BEEMJOHAAPG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BEEMJOHAAPG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BEEMJOHAAPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BEEMJOHAAPG(BEEMJOHAAPG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public BEEMJOHAAPG Clone()
	{
		return new BEEMJOHAAPG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BEEMJOHAAPG FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<ILOEGGMOEMD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
