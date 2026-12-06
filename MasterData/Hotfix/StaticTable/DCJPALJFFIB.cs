using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DCJPALJFFIB : global::LINLNMOMNGG<HFIIHKEJJLB>, IMessage<DCJPALJFFIB>, IMessage, IEquatable<DCJPALJFFIB>, IDeepCloneable<DCJPALJFFIB>
{
	private static readonly MessageParser<DCJPALJFFIB> MMNJJHHIGGP = new MessageParser<DCJPALJFFIB>(() => new DCJPALJFFIB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HFIIHKEJJLB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HFIIHKEJJLB.IDHIIDONIOL);

	private readonly RepeatedField<HFIIHKEJJLB> LOMMLHFDEBO = new RepeatedField<HFIIHKEJJLB>();

	[DebuggerNonUserCode]
	public static MessageParser<DCJPALJFFIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeCoffeeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HFIIHKEJJLB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<HFIIHKEJJLB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCJPALJFFIB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DCJPALJFFIB FAGMGGJEEDO)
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
	public DCJPALJFFIB()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DCJPALJFFIB(DCJPALJFFIB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public DCJPALJFFIB Clone()
	{
		return new DCJPALJFFIB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DCJPALJFFIB FAGMGGJEEDO)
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
