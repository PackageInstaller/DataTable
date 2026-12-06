using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PDPOJMOAGBG : global::LINLNMOMNGG<KICLMHEJIFL>, IMessage<PDPOJMOAGBG>, IMessage, IEquatable<PDPOJMOAGBG>, IDeepCloneable<PDPOJMOAGBG>
{
	private static readonly MessageParser<PDPOJMOAGBG> MMNJJHHIGGP = new MessageParser<PDPOJMOAGBG>(() => new PDPOJMOAGBG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KICLMHEJIFL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KICLMHEJIFL.IDHIIDONIOL);

	private readonly RepeatedField<KICLMHEJIFL> LOMMLHFDEBO = new RepeatedField<KICLMHEJIFL>();

	[DebuggerNonUserCode]
	public static MessageParser<PDPOJMOAGBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomExpOfferReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KICLMHEJIFL> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<KICLMHEJIFL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PDPOJMOAGBG()
	{
	}

	[DebuggerNonUserCode]
	public PDPOJMOAGBG Clone()
	{
		return new PDPOJMOAGBG(this);
	}

	[DebuggerNonUserCode]
	public PDPOJMOAGBG(PDPOJMOAGBG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PDPOJMOAGBG FAGMGGJEEDO)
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
	public bool Equals(PDPOJMOAGBG FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDPOJMOAGBG);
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
