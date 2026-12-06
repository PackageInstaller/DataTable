using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IENEGMMIPBH : global::LINLNMOMNGG<FHAMLNOEOPC>, IMessage<IENEGMMIPBH>, IMessage, IEquatable<IENEGMMIPBH>, IDeepCloneable<IENEGMMIPBH>
{
	private static readonly MessageParser<IENEGMMIPBH> MMNJJHHIGGP = new MessageParser<IENEGMMIPBH>(() => new IENEGMMIPBH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FHAMLNOEOPC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FHAMLNOEOPC.IDHIIDONIOL);

	private readonly RepeatedField<FHAMLNOEOPC> LOMMLHFDEBO = new RepeatedField<FHAMLNOEOPC>();

	[DebuggerNonUserCode]
	public static MessageParser<IENEGMMIPBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentEffectResetReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FHAMLNOEOPC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IENEGMMIPBH()
	{
	}

	[DebuggerNonUserCode]
	public IENEGMMIPBH Clone()
	{
		return new IENEGMMIPBH(this);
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

	[DebuggerNonUserCode]
	public void MergeFrom(IENEGMMIPBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IENEGMMIPBH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<FHAMLNOEOPC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(IENEGMMIPBH FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IENEGMMIPBH(IENEGMMIPBH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
