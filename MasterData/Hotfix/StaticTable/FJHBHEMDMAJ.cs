using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FJHBHEMDMAJ : global::LINLNMOMNGG<FDJLKHIIJFG>, IMessage<FJHBHEMDMAJ>, IMessage, IEquatable<FJHBHEMDMAJ>, IDeepCloneable<FJHBHEMDMAJ>
{
	private static readonly MessageParser<FJHBHEMDMAJ> MMNJJHHIGGP = new MessageParser<FJHBHEMDMAJ>(() => new FJHBHEMDMAJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FDJLKHIIJFG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FDJLKHIIJFG.IDHIIDONIOL);

	private readonly RepeatedField<FDJLKHIIJFG> LOMMLHFDEBO = new RepeatedField<FDJLKHIIJFG>();

	[DebuggerNonUserCode]
	public static MessageParser<FJHBHEMDMAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2BuildSkillReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FDJLKHIIJFG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJHBHEMDMAJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FJHBHEMDMAJ Clone()
	{
		return new FJHBHEMDMAJ(this);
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
	public void MergeFrom(FJHBHEMDMAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<FDJLKHIIJFG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(FJHBHEMDMAJ FAGMGGJEEDO)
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
	public FJHBHEMDMAJ()
	{
	}

	[DebuggerNonUserCode]
	public FJHBHEMDMAJ(FJHBHEMDMAJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
