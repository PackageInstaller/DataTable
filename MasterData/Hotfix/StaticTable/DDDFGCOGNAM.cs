using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DDDFGCOGNAM : global::LINLNMOMNGG<GNODKDINKBN>, IMessage<DDDFGCOGNAM>, IMessage, IEquatable<DDDFGCOGNAM>, IDeepCloneable<DDDFGCOGNAM>
{
	private static readonly MessageParser<DDDFGCOGNAM> MMNJJHHIGGP = new MessageParser<DDDFGCOGNAM>(() => new DDDFGCOGNAM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GNODKDINKBN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GNODKDINKBN.IDHIIDONIOL);

	private readonly RepeatedField<GNODKDINKBN> LOMMLHFDEBO = new RepeatedField<GNODKDINKBN>();

	[DebuggerNonUserCode]
	public static MessageParser<DDDFGCOGNAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAisysSniperCommonReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GNODKDINKBN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DDDFGCOGNAM(DDDFGCOGNAM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DDDFGCOGNAM()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DDDFGCOGNAM Clone()
	{
		return new DDDFGCOGNAM(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDDFGCOGNAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDDFGCOGNAM);
	}

	[DebuggerNonUserCode]
	public bool Equals(DDDFGCOGNAM FAGMGGJEEDO)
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

	public override RepeatedField<GNODKDINKBN> GHMPEKMPECH()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
