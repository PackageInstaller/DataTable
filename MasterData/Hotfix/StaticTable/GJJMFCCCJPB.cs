using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GJJMFCCCJPB : global::LINLNMOMNGG<EFIPACGJHDK>, IMessage<GJJMFCCCJPB>, IMessage, IEquatable<GJJMFCCCJPB>, IDeepCloneable<GJJMFCCCJPB>
{
	private static readonly MessageParser<GJJMFCCCJPB> MMNJJHHIGGP = new MessageParser<GJJMFCCCJPB>(() => new GJJMFCCCJPB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EFIPACGJHDK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EFIPACGJHDK.IDHIIDONIOL);

	private readonly RepeatedField<EFIPACGJHDK> LOMMLHFDEBO = new RepeatedField<EFIPACGJHDK>();

	[DebuggerNonUserCode]
	public static MessageParser<GJJMFCCCJPB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsGoodsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EFIPACGJHDK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GJJMFCCCJPB(GJJMFCCCJPB FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GJJMFCCCJPB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJJMFCCCJPB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJJMFCCCJPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(GJJMFCCCJPB FAGMGGJEEDO)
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
	public GJJMFCCCJPB Clone()
	{
		return new GJJMFCCCJPB(this);
	}

	public override RepeatedField<EFIPACGJHDK> GHMPEKMPECH()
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
}
