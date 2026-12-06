using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AKACPDIFKEP : global::LINLNMOMNGG<OAOJAPKLNJB>, IMessage<AKACPDIFKEP>, IMessage, IEquatable<AKACPDIFKEP>, IDeepCloneable<AKACPDIFKEP>
{
	private static readonly MessageParser<AKACPDIFKEP> MMNJJHHIGGP = new MessageParser<AKACPDIFKEP>(() => new AKACPDIFKEP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OAOJAPKLNJB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OAOJAPKLNJB.IDHIIDONIOL);

	private readonly RepeatedField<OAOJAPKLNJB> LOMMLHFDEBO = new RepeatedField<OAOJAPKLNJB>();

	[DebuggerNonUserCode]
	public static MessageParser<AKACPDIFKEP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanBuildingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OAOJAPKLNJB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AKACPDIFKEP Clone()
	{
		return new AKACPDIFKEP(this);
	}

	[DebuggerNonUserCode]
	public AKACPDIFKEP()
	{
	}

	[DebuggerNonUserCode]
	public AKACPDIFKEP(AKACPDIFKEP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AKACPDIFKEP FAGMGGJEEDO)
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

	public override RepeatedField<OAOJAPKLNJB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(AKACPDIFKEP FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKACPDIFKEP);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
