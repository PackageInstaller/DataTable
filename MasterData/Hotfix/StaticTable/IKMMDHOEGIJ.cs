using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IKMMDHOEGIJ : global::LINLNMOMNGG<IPEDGPPILMM>, IMessage<IKMMDHOEGIJ>, IMessage, IEquatable<IKMMDHOEGIJ>, IDeepCloneable<IKMMDHOEGIJ>
{
	private static readonly MessageParser<IKMMDHOEGIJ> MMNJJHHIGGP = new MessageParser<IKMMDHOEGIJ>(() => new IKMMDHOEGIJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IPEDGPPILMM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IPEDGPPILMM.IDHIIDONIOL);

	private readonly RepeatedField<IPEDGPPILMM> LOMMLHFDEBO = new RepeatedField<IPEDGPPILMM>();

	[DebuggerNonUserCode]
	public static MessageParser<IKMMDHOEGIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovAttrConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IPEDGPPILMM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IKMMDHOEGIJ()
	{
	}

	[DebuggerNonUserCode]
	public IKMMDHOEGIJ(IKMMDHOEGIJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<IPEDGPPILMM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKMMDHOEGIJ);
	}

	[DebuggerNonUserCode]
	public IKMMDHOEGIJ Clone()
	{
		return new IKMMDHOEGIJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IKMMDHOEGIJ FAGMGGJEEDO)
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
	public void MergeFrom(IKMMDHOEGIJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
