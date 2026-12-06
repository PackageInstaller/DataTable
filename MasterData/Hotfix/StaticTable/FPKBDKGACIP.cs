using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FPKBDKGACIP : global::LINLNMOMNGG<AJIBGCKPDAN>, IMessage<FPKBDKGACIP>, IMessage, IEquatable<FPKBDKGACIP>, IDeepCloneable<FPKBDKGACIP>
{
	private static readonly MessageParser<FPKBDKGACIP> MMNJJHHIGGP = new MessageParser<FPKBDKGACIP>(() => new FPKBDKGACIP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AJIBGCKPDAN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AJIBGCKPDAN.IDHIIDONIOL);

	private readonly RepeatedField<AJIBGCKPDAN> LOMMLHFDEBO = new RepeatedField<AJIBGCKPDAN>();

	[DebuggerNonUserCode]
	public static MessageParser<FPKBDKGACIP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkTutorialPageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AJIBGCKPDAN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FPKBDKGACIP Clone()
	{
		return new FPKBDKGACIP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FPKBDKGACIP FAGMGGJEEDO)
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
	public FPKBDKGACIP(FPKBDKGACIP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPKBDKGACIP);
	}

	[DebuggerNonUserCode]
	public FPKBDKGACIP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FPKBDKGACIP FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<AJIBGCKPDAN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
