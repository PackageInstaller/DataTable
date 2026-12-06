using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AFNIFLLDHHL : global::LINLNMOMNGG<FHCOGMKFCOD>, IMessage<AFNIFLLDHHL>, IMessage, IEquatable<AFNIFLLDHHL>, IDeepCloneable<AFNIFLLDHHL>
{
	private static readonly MessageParser<AFNIFLLDHHL> MMNJJHHIGGP = new MessageParser<AFNIFLLDHHL>(() => new AFNIFLLDHHL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FHCOGMKFCOD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FHCOGMKFCOD.IDHIIDONIOL);

	private readonly RepeatedField<FHCOGMKFCOD> LOMMLHFDEBO = new RepeatedField<FHCOGMKFCOD>();

	[DebuggerNonUserCode]
	public static MessageParser<AFNIFLLDHHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FHCOGMKFCOD> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<FHCOGMKFCOD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AFNIFLLDHHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFNIFLLDHHL);
	}

	[DebuggerNonUserCode]
	public bool Equals(AFNIFLLDHHL FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AFNIFLLDHHL()
	{
	}

	[DebuggerNonUserCode]
	public AFNIFLLDHHL Clone()
	{
		return new AFNIFLLDHHL(this);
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
	public AFNIFLLDHHL(AFNIFLLDHHL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
