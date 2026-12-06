using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GDDMOGMHFCC : global::LINLNMOMNGG<KCNOJELENCL>, IMessage<GDDMOGMHFCC>, IMessage, IEquatable<GDDMOGMHFCC>, IDeepCloneable<GDDMOGMHFCC>
{
	private static readonly MessageParser<GDDMOGMHFCC> MMNJJHHIGGP = new MessageParser<GDDMOGMHFCC>(() => new GDDMOGMHFCC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KCNOJELENCL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KCNOJELENCL.IDHIIDONIOL);

	private readonly RepeatedField<KCNOJELENCL> LOMMLHFDEBO = new RepeatedField<KCNOJELENCL>();

	[DebuggerNonUserCode]
	public static MessageParser<GDDMOGMHFCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemTutorialPageReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KCNOJELENCL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GDDMOGMHFCC(GDDMOGMHFCC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<KCNOJELENCL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GDDMOGMHFCC Clone()
	{
		return new GDDMOGMHFCC(this);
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
	public void MergeFrom(GDDMOGMHFCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public GDDMOGMHFCC()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDDMOGMHFCC);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDDMOGMHFCC FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
}
