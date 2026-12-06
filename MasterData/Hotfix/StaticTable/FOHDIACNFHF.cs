using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FOHDIACNFHF : global::LINLNMOMNGG<PMEECNPJFAJ>, IMessage<FOHDIACNFHF>, IMessage, IEquatable<FOHDIACNFHF>, IDeepCloneable<FOHDIACNFHF>
{
	private static readonly MessageParser<FOHDIACNFHF> MMNJJHHIGGP = new MessageParser<FOHDIACNFHF>(() => new FOHDIACNFHF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PMEECNPJFAJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PMEECNPJFAJ.IDHIIDONIOL);

	private readonly RepeatedField<PMEECNPJFAJ> LOMMLHFDEBO = new RepeatedField<PMEECNPJFAJ>();

	[DebuggerNonUserCode]
	public static MessageParser<FOHDIACNFHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkTutorialTimingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PMEECNPJFAJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FOHDIACNFHF()
	{
	}

	public override RepeatedField<PMEECNPJFAJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FOHDIACNFHF(FOHDIACNFHF FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FOHDIACNFHF FAGMGGJEEDO)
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
	public void MergeFrom(FOHDIACNFHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FOHDIACNFHF Clone()
	{
		return new FOHDIACNFHF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOHDIACNFHF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
