using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KJKNJLLGHKB : global::LINLNMOMNGG<GLDLFMOLAHL>, IMessage<KJKNJLLGHKB>, IMessage, IEquatable<KJKNJLLGHKB>, IDeepCloneable<KJKNJLLGHKB>
{
	private static readonly MessageParser<KJKNJLLGHKB> MMNJJHHIGGP = new MessageParser<KJKNJLLGHKB>(() => new KJKNJLLGHKB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GLDLFMOLAHL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GLDLFMOLAHL.IDHIIDONIOL);

	private readonly RepeatedField<GLDLFMOLAHL> LOMMLHFDEBO = new RepeatedField<GLDLFMOLAHL>();

	[DebuggerNonUserCode]
	public static MessageParser<KJKNJLLGHKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2SettlementReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GLDLFMOLAHL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KJKNJLLGHKB()
	{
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
	public void MergeFrom(KJKNJLLGHKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KJKNJLLGHKB Clone()
	{
		return new KJKNJLLGHKB(this);
	}

	[DebuggerNonUserCode]
	public KJKNJLLGHKB(KJKNJLLGHKB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<GLDLFMOLAHL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(KJKNJLLGHKB FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJKNJLLGHKB);
	}
}
