using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FDODJNNOLGD : global::LINLNMOMNGG<AKDKJKAILNF>, IMessage<FDODJNNOLGD>, IMessage, IEquatable<FDODJNNOLGD>, IDeepCloneable<FDODJNNOLGD>
{
	private static readonly MessageParser<FDODJNNOLGD> MMNJJHHIGGP = new MessageParser<FDODJNNOLGD>(() => new FDODJNNOLGD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AKDKJKAILNF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AKDKJKAILNF.IDHIIDONIOL);

	private readonly RepeatedField<AKDKJKAILNF> LOMMLHFDEBO = new RepeatedField<AKDKJKAILNF>();

	[DebuggerNonUserCode]
	public static MessageParser<FDODJNNOLGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoryBystageidReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AKDKJKAILNF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FDODJNNOLGD()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDODJNNOLGD);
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
	public FDODJNNOLGD(FDODJNNOLGD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public FDODJNNOLGD Clone()
	{
		return new FDODJNNOLGD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FDODJNNOLGD FAGMGGJEEDO)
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

	public override RepeatedField<AKDKJKAILNF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FDODJNNOLGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
