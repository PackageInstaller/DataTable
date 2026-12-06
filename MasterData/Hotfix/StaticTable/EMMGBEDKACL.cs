using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EMMGBEDKACL : global::LINLNMOMNGG<AFBOOGAAHOB>, IMessage<EMMGBEDKACL>, IMessage, IEquatable<EMMGBEDKACL>, IDeepCloneable<EMMGBEDKACL>
{
	private static readonly MessageParser<EMMGBEDKACL> MMNJJHHIGGP = new MessageParser<EMMGBEDKACL>(() => new EMMGBEDKACL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AFBOOGAAHOB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AFBOOGAAHOB.IDHIIDONIOL);

	private readonly RepeatedField<AFBOOGAAHOB> LOMMLHFDEBO = new RepeatedField<AFBOOGAAHOB>();

	[DebuggerNonUserCode]
	public static MessageParser<EMMGBEDKACL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GlobalDarkovReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AFBOOGAAHOB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EMMGBEDKACL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMMGBEDKACL);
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
	public EMMGBEDKACL(EMMGBEDKACL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EMMGBEDKACL FAGMGGJEEDO)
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
	public EMMGBEDKACL Clone()
	{
		return new EMMGBEDKACL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EMMGBEDKACL FAGMGGJEEDO)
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

	public override RepeatedField<AFBOOGAAHOB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
