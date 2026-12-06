using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ILOFPGFBIPI : global::LINLNMOMNGG<FHKJJFDJPMJ>, IMessage<ILOFPGFBIPI>, IMessage, IEquatable<ILOFPGFBIPI>, IDeepCloneable<ILOFPGFBIPI>
{
	private static readonly MessageParser<ILOFPGFBIPI> MMNJJHHIGGP = new MessageParser<ILOFPGFBIPI>(() => new ILOFPGFBIPI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FHKJJFDJPMJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FHKJJFDJPMJ.IDHIIDONIOL);

	private readonly RepeatedField<FHKJJFDJPMJ> LOMMLHFDEBO = new RepeatedField<FHKJJFDJPMJ>();

	[DebuggerNonUserCode]
	public static MessageParser<ILOFPGFBIPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FunctionUnlockSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FHKJJFDJPMJ> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<FHKJJFDJPMJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILOFPGFBIPI);
	}

	[DebuggerNonUserCode]
	public bool Equals(ILOFPGFBIPI FAGMGGJEEDO)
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
	public ILOFPGFBIPI()
	{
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILOFPGFBIPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ILOFPGFBIPI(ILOFPGFBIPI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public ILOFPGFBIPI Clone()
	{
		return new ILOFPGFBIPI(this);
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
}
