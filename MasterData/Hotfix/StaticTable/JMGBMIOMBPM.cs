using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JMGBMIOMBPM : global::LINLNMOMNGG<FBHPLDDAAHO>, IMessage<JMGBMIOMBPM>, IMessage, IEquatable<JMGBMIOMBPM>, IDeepCloneable<JMGBMIOMBPM>
{
	private static readonly MessageParser<JMGBMIOMBPM> MMNJJHHIGGP = new MessageParser<JMGBMIOMBPM>(() => new JMGBMIOMBPM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FBHPLDDAAHO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FBHPLDDAAHO.IDHIIDONIOL);

	private readonly RepeatedField<FBHPLDDAAHO> LOMMLHFDEBO = new RepeatedField<FBHPLDDAAHO>();

	[DebuggerNonUserCode]
	public static MessageParser<JMGBMIOMBPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HideMapReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FBHPLDDAAHO> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMGBMIOMBPM);
	}

	[DebuggerNonUserCode]
	public JMGBMIOMBPM Clone()
	{
		return new JMGBMIOMBPM(this);
	}

	[DebuggerNonUserCode]
	public JMGBMIOMBPM(JMGBMIOMBPM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<FBHPLDDAAHO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JMGBMIOMBPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JMGBMIOMBPM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JMGBMIOMBPM FAGMGGJEEDO)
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
}
