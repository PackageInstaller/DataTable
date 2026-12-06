using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JMODHEDJDBI : global::LINLNMOMNGG<FJEMOCKCGLC>, IMessage<JMODHEDJDBI>, IMessage, IEquatable<JMODHEDJDBI>, IDeepCloneable<JMODHEDJDBI>
{
	private static readonly MessageParser<JMODHEDJDBI> MMNJJHHIGGP = new MessageParser<JMODHEDJDBI>(() => new JMODHEDJDBI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FJEMOCKCGLC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FJEMOCKCGLC.IDHIIDONIOL);

	private readonly RepeatedField<FJEMOCKCGLC> LOMMLHFDEBO = new RepeatedField<FJEMOCKCGLC>();

	[DebuggerNonUserCode]
	public static MessageParser<JMODHEDJDBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSeasonMothlyscoreruleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FJEMOCKCGLC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JMODHEDJDBI(JMODHEDJDBI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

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
		return Equals(FAGMGGJEEDO as JMODHEDJDBI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JMODHEDJDBI FAGMGGJEEDO)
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
	public void MergeFrom(JMODHEDJDBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public JMODHEDJDBI()
	{
	}

	[DebuggerNonUserCode]
	public JMODHEDJDBI Clone()
	{
		return new JMODHEDJDBI(this);
	}

	public override RepeatedField<FJEMOCKCGLC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
