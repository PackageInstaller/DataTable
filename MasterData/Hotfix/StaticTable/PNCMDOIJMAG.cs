using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PNCMDOIJMAG : global::LINLNMOMNGG<GKJIJCBHLCJ>, IMessage<PNCMDOIJMAG>, IMessage, IEquatable<PNCMDOIJMAG>, IDeepCloneable<PNCMDOIJMAG>
{
	private static readonly MessageParser<PNCMDOIJMAG> MMNJJHHIGGP = new MessageParser<PNCMDOIJMAG>(() => new PNCMDOIJMAG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GKJIJCBHLCJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GKJIJCBHLCJ.IDHIIDONIOL);

	private readonly RepeatedField<GKJIJCBHLCJ> LOMMLHFDEBO = new RepeatedField<GKJIJCBHLCJ>();

	[DebuggerNonUserCode]
	public static MessageParser<PNCMDOIJMAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemSouvenirReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GKJIJCBHLCJ> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<GKJIJCBHLCJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void MergeFrom(PNCMDOIJMAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PNCMDOIJMAG(PNCMDOIJMAG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PNCMDOIJMAG Clone()
	{
		return new PNCMDOIJMAG(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNCMDOIJMAG);
	}

	[DebuggerNonUserCode]
	public bool Equals(PNCMDOIJMAG FAGMGGJEEDO)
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
	public PNCMDOIJMAG()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
