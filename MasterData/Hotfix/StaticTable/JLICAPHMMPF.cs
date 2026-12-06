using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JLICAPHMMPF : global::LINLNMOMNGG<MDIKHLFAAKO>, IMessage<JLICAPHMMPF>, IMessage, IEquatable<JLICAPHMMPF>, IDeepCloneable<JLICAPHMMPF>
{
	private static readonly MessageParser<JLICAPHMMPF> MMNJJHHIGGP = new MessageParser<JLICAPHMMPF>(() => new JLICAPHMMPF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MDIKHLFAAKO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MDIKHLFAAKO.IDHIIDONIOL);

	private readonly RepeatedField<MDIKHLFAAKO> LOMMLHFDEBO = new RepeatedField<MDIKHLFAAKO>();

	[DebuggerNonUserCode]
	public static MessageParser<JLICAPHMMPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2BuildSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MDIKHLFAAKO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JLICAPHMMPF()
	{
	}

	[DebuggerNonUserCode]
	public JLICAPHMMPF Clone()
	{
		return new JLICAPHMMPF(this);
	}

	[DebuggerNonUserCode]
	public JLICAPHMMPF(JLICAPHMMPF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<MDIKHLFAAKO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JLICAPHMMPF FAGMGGJEEDO)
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
	public void MergeFrom(JLICAPHMMPF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLICAPHMMPF);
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
}
