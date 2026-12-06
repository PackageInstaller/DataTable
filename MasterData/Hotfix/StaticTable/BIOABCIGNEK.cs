using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BIOABCIGNEK : global::LINLNMOMNGG<AOGGPPOILCM>, IMessage<BIOABCIGNEK>, IMessage, IEquatable<BIOABCIGNEK>, IDeepCloneable<BIOABCIGNEK>
{
	private static readonly MessageParser<BIOABCIGNEK> MMNJJHHIGGP = new MessageParser<BIOABCIGNEK>(() => new BIOABCIGNEK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AOGGPPOILCM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AOGGPPOILCM.IDHIIDONIOL);

	private readonly RepeatedField<AOGGPPOILCM> LOMMLHFDEBO = new RepeatedField<AOGGPPOILCM>();

	[DebuggerNonUserCode]
	public static MessageParser<BIOABCIGNEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleShapeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AOGGPPOILCM> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(BIOABCIGNEK FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BIOABCIGNEK(BIOABCIGNEK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIOABCIGNEK);
	}

	[DebuggerNonUserCode]
	public BIOABCIGNEK Clone()
	{
		return new BIOABCIGNEK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BIOABCIGNEK FAGMGGJEEDO)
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
	public BIOABCIGNEK()
	{
	}

	public override RepeatedField<AOGGPPOILCM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
