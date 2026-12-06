using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MPDODHNGKHE : global::LINLNMOMNGG<CKHHAGIJBNH>, IMessage<MPDODHNGKHE>, IMessage, IEquatable<MPDODHNGKHE>, IDeepCloneable<MPDODHNGKHE>
{
	private static readonly MessageParser<MPDODHNGKHE> MMNJJHHIGGP = new MessageParser<MPDODHNGKHE>(() => new MPDODHNGKHE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CKHHAGIJBNH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CKHHAGIJBNH.IDHIIDONIOL);

	private readonly RepeatedField<CKHHAGIJBNH> LOMMLHFDEBO = new RepeatedField<CKHHAGIJBNH>();

	[DebuggerNonUserCode]
	public static MessageParser<MPDODHNGKHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModelParentConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CKHHAGIJBNH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MPDODHNGKHE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MPDODHNGKHE FAGMGGJEEDO)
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
	public void MergeFrom(MPDODHNGKHE FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPDODHNGKHE);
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

	public override RepeatedField<CKHHAGIJBNH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MPDODHNGKHE(MPDODHNGKHE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MPDODHNGKHE Clone()
	{
		return new MPDODHNGKHE(this);
	}
}
