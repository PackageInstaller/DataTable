using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CFICDOLKBAA : global::LINLNMOMNGG<FFHENHFDOKM>, IMessage<CFICDOLKBAA>, IMessage, IEquatable<CFICDOLKBAA>, IDeepCloneable<CFICDOLKBAA>
{
	private static readonly MessageParser<CFICDOLKBAA> MMNJJHHIGGP = new MessageParser<CFICDOLKBAA>(() => new CFICDOLKBAA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FFHENHFDOKM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FFHENHFDOKM.IDHIIDONIOL);

	private readonly RepeatedField<FFHENHFDOKM> LOMMLHFDEBO = new RepeatedField<FFHENHFDOKM>();

	[DebuggerNonUserCode]
	public static MessageParser<CFICDOLKBAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => JigsawPicReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FFHENHFDOKM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CFICDOLKBAA(CFICDOLKBAA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CFICDOLKBAA FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFICDOLKBAA);
	}

	[DebuggerNonUserCode]
	public bool Equals(CFICDOLKBAA FAGMGGJEEDO)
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
	public CFICDOLKBAA Clone()
	{
		return new CFICDOLKBAA(this);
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
	public CFICDOLKBAA()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<FFHENHFDOKM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
