using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HPPDPFMLPAA : global::LINLNMOMNGG<LJDMKEIMDCM>, IMessage<HPPDPFMLPAA>, IMessage, IEquatable<HPPDPFMLPAA>, IDeepCloneable<HPPDPFMLPAA>
{
	private static readonly MessageParser<HPPDPFMLPAA> MMNJJHHIGGP = new MessageParser<HPPDPFMLPAA>(() => new HPPDPFMLPAA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LJDMKEIMDCM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LJDMKEIMDCM.IDHIIDONIOL);

	private readonly RepeatedField<LJDMKEIMDCM> LOMMLHFDEBO = new RepeatedField<LJDMKEIMDCM>();

	[DebuggerNonUserCode]
	public static MessageParser<HPPDPFMLPAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageCellTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LJDMKEIMDCM> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LJDMKEIMDCM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HPPDPFMLPAA FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HPPDPFMLPAA Clone()
	{
		return new HPPDPFMLPAA(this);
	}

	[DebuggerNonUserCode]
	public HPPDPFMLPAA(HPPDPFMLPAA FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(HPPDPFMLPAA FAGMGGJEEDO)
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
	public HPPDPFMLPAA()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPPDPFMLPAA);
	}
}
