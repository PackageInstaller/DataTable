using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IGGPOOMLKEK : global::LINLNMOMNGG<ADOHBPCLFNO>, IMessage<IGGPOOMLKEK>, IMessage, IEquatable<IGGPOOMLKEK>, IDeepCloneable<IGGPOOMLKEK>
{
	private static readonly MessageParser<IGGPOOMLKEK> MMNJJHHIGGP = new MessageParser<IGGPOOMLKEK>(() => new IGGPOOMLKEK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ADOHBPCLFNO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ADOHBPCLFNO.IDHIIDONIOL);

	private readonly RepeatedField<ADOHBPCLFNO> LOMMLHFDEBO = new RepeatedField<ADOHBPCLFNO>();

	[DebuggerNonUserCode]
	public static MessageParser<IGGPOOMLKEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTutorialAnchorReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ADOHBPCLFNO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IGGPOOMLKEK()
	{
	}

	[DebuggerNonUserCode]
	public IGGPOOMLKEK(IGGPOOMLKEK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IGGPOOMLKEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IGGPOOMLKEK Clone()
	{
		return new IGGPOOMLKEK(this);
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

	public override RepeatedField<ADOHBPCLFNO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGGPOOMLKEK);
	}

	[DebuggerNonUserCode]
	public bool Equals(IGGPOOMLKEK FAGMGGJEEDO)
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
}
