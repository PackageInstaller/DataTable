using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AJMHAPPMJPH : global::LINLNMOMNGG<KKHJAKNHOIC>, IMessage<AJMHAPPMJPH>, IMessage, IEquatable<AJMHAPPMJPH>, IDeepCloneable<AJMHAPPMJPH>
{
	private static readonly MessageParser<AJMHAPPMJPH> MMNJJHHIGGP = new MessageParser<AJMHAPPMJPH>(() => new AJMHAPPMJPH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KKHJAKNHOIC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KKHJAKNHOIC.IDHIIDONIOL);

	private readonly RepeatedField<KKHJAKNHOIC> LOMMLHFDEBO = new RepeatedField<KKHJAKNHOIC>();

	[DebuggerNonUserCode]
	public static MessageParser<AJMHAPPMJPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaTypeListReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KKHJAKNHOIC> MDOEPDEILIN => LOMMLHFDEBO;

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
	public AJMHAPPMJPH Clone()
	{
		return new AJMHAPPMJPH(this);
	}

	[DebuggerNonUserCode]
	public AJMHAPPMJPH(AJMHAPPMJPH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(AJMHAPPMJPH FAGMGGJEEDO)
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
	public void MergeFrom(AJMHAPPMJPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public AJMHAPPMJPH()
	{
	}

	public override RepeatedField<KKHJAKNHOIC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJMHAPPMJPH);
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
}
