using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NLGNINPIHGM : global::LINLNMOMNGG<GCDKFAMOEHC>, IMessage<NLGNINPIHGM>, IMessage, IEquatable<NLGNINPIHGM>, IDeepCloneable<NLGNINPIHGM>
{
	private static readonly MessageParser<NLGNINPIHGM> MMNJJHHIGGP = new MessageParser<NLGNINPIHGM>(() => new NLGNINPIHGM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GCDKFAMOEHC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GCDKFAMOEHC.IDHIIDONIOL);

	private readonly RepeatedField<GCDKFAMOEHC> LOMMLHFDEBO = new RepeatedField<GCDKFAMOEHC>();

	[DebuggerNonUserCode]
	public static MessageParser<NLGNINPIHGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PolarityAffixDecomposeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GCDKFAMOEHC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLGNINPIHGM);
	}

	[DebuggerNonUserCode]
	public bool Equals(NLGNINPIHGM FAGMGGJEEDO)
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
	public NLGNINPIHGM(NLGNINPIHGM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<GCDKFAMOEHC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLGNINPIHGM FAGMGGJEEDO)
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
	public NLGNINPIHGM()
	{
	}

	[DebuggerNonUserCode]
	public NLGNINPIHGM Clone()
	{
		return new NLGNINPIHGM(this);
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
	public override string ToString()
	{
		return string.Empty;
	}
}
