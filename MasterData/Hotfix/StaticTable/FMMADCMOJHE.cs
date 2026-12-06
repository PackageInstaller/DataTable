using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMMADCMOJHE : global::LINLNMOMNGG<FLLIADNDDIK>, IMessage<FMMADCMOJHE>, IMessage, IEquatable<FMMADCMOJHE>, IDeepCloneable<FMMADCMOJHE>
{
	private static readonly MessageParser<FMMADCMOJHE> MMNJJHHIGGP = new MessageParser<FMMADCMOJHE>(() => new FMMADCMOJHE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FLLIADNDDIK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FLLIADNDDIK.IDHIIDONIOL);

	private readonly RepeatedField<FLLIADNDDIK> LOMMLHFDEBO = new RepeatedField<FLLIADNDDIK>();

	[DebuggerNonUserCode]
	public static MessageParser<FMMADCMOJHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleGunGradeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FLLIADNDDIK> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<FLLIADNDDIK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FMMADCMOJHE Clone()
	{
		return new FMMADCMOJHE(this);
	}

	[DebuggerNonUserCode]
	public FMMADCMOJHE(FMMADCMOJHE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMMADCMOJHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMMADCMOJHE);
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
	public bool Equals(FMMADCMOJHE FAGMGGJEEDO)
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
	public FMMADCMOJHE()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
