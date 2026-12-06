using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EGJJALFAMGF : global::LINLNMOMNGG<ODNFEKDPAEE>, IMessage<EGJJALFAMGF>, IMessage, IEquatable<EGJJALFAMGF>, IDeepCloneable<EGJJALFAMGF>
{
	private static readonly MessageParser<EGJJALFAMGF> MMNJJHHIGGP = new MessageParser<EGJJALFAMGF>(() => new EGJJALFAMGF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ODNFEKDPAEE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ODNFEKDPAEE.IDHIIDONIOL);

	private readonly RepeatedField<ODNFEKDPAEE> LOMMLHFDEBO = new RepeatedField<ODNFEKDPAEE>();

	[DebuggerNonUserCode]
	public static MessageParser<EGJJALFAMGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EnemyBattleTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ODNFEKDPAEE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EGJJALFAMGF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGJJALFAMGF);
	}

	[DebuggerNonUserCode]
	public EGJJALFAMGF(EGJJALFAMGF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(EGJJALFAMGF FAGMGGJEEDO)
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

	public override RepeatedField<ODNFEKDPAEE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EGJJALFAMGF FAGMGGJEEDO)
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
	public EGJJALFAMGF Clone()
	{
		return new EGJJALFAMGF(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
}
