using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNNNAMFIFLH : global::LINLNMOMNGG<PBOAHFAGLBP>, IMessage<BNNNAMFIFLH>, IMessage, IEquatable<BNNNAMFIFLH>, IDeepCloneable<BNNNAMFIFLH>
{
	private static readonly MessageParser<BNNNAMFIFLH> MMNJJHHIGGP = new MessageParser<BNNNAMFIFLH>(() => new BNNNAMFIFLH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PBOAHFAGLBP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PBOAHFAGLBP.IDHIIDONIOL);

	private readonly RepeatedField<PBOAHFAGLBP> LOMMLHFDEBO = new RepeatedField<PBOAHFAGLBP>();

	[DebuggerNonUserCode]
	public static MessageParser<BNNNAMFIFLH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OutfitCollectionLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PBOAHFAGLBP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BNNNAMFIFLH Clone()
	{
		return new BNNNAMFIFLH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BNNNAMFIFLH FAGMGGJEEDO)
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
	public void MergeFrom(BNNNAMFIFLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNNNAMFIFLH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BNNNAMFIFLH(BNNNAMFIFLH FAGMGGJEEDO)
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
	public BNNNAMFIFLH()
	{
	}

	public override RepeatedField<PBOAHFAGLBP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
