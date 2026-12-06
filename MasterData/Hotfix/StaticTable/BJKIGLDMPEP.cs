using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BJKIGLDMPEP : global::LINLNMOMNGG<EBOCGIHFLLI>, IMessage<BJKIGLDMPEP>, IMessage, IEquatable<BJKIGLDMPEP>, IDeepCloneable<BJKIGLDMPEP>
{
	private static readonly MessageParser<BJKIGLDMPEP> MMNJJHHIGGP = new MessageParser<BJKIGLDMPEP>(() => new BJKIGLDMPEP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EBOCGIHFLLI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EBOCGIHFLLI.IDHIIDONIOL);

	private readonly RepeatedField<EBOCGIHFLLI> LOMMLHFDEBO = new RepeatedField<EBOCGIHFLLI>();

	[DebuggerNonUserCode]
	public static MessageParser<BJKIGLDMPEP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovPoiTemplateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EBOCGIHFLLI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BJKIGLDMPEP()
	{
	}

	[DebuggerNonUserCode]
	public BJKIGLDMPEP(BJKIGLDMPEP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BJKIGLDMPEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public BJKIGLDMPEP Clone()
	{
		return new BJKIGLDMPEP(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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

	public override RepeatedField<EBOCGIHFLLI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJKIGLDMPEP);
	}

	[DebuggerNonUserCode]
	public bool Equals(BJKIGLDMPEP FAGMGGJEEDO)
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
