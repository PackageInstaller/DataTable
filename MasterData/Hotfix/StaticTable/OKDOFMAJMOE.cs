using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKDOFMAJMOE : global::LINLNMOMNGG<FDCHPMPNOCK>, IMessage<OKDOFMAJMOE>, IMessage, IEquatable<OKDOFMAJMOE>, IDeepCloneable<OKDOFMAJMOE>
{
	private static readonly MessageParser<OKDOFMAJMOE> MMNJJHHIGGP = new MessageParser<OKDOFMAJMOE>(() => new OKDOFMAJMOE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FDCHPMPNOCK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FDCHPMPNOCK.IDHIIDONIOL);

	private readonly RepeatedField<FDCHPMPNOCK> LOMMLHFDEBO = new RepeatedField<FDCHPMPNOCK>();

	[DebuggerNonUserCode]
	public static MessageParser<OKDOFMAJMOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FDCHPMPNOCK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<FDCHPMPNOCK> GHMPEKMPECH()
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKDOFMAJMOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OKDOFMAJMOE(OKDOFMAJMOE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKDOFMAJMOE);
	}

	[DebuggerNonUserCode]
	public OKDOFMAJMOE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OKDOFMAJMOE FAGMGGJEEDO)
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
	public OKDOFMAJMOE Clone()
	{
		return new OKDOFMAJMOE(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
