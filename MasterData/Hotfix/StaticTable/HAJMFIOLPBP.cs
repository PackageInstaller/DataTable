using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HAJMFIOLPBP : global::LINLNMOMNGG<LBPAJLIDKAB>, IMessage<HAJMFIOLPBP>, IMessage, IEquatable<HAJMFIOLPBP>, IDeepCloneable<HAJMFIOLPBP>
{
	private static readonly MessageParser<HAJMFIOLPBP> MMNJJHHIGGP = new MessageParser<HAJMFIOLPBP>(() => new HAJMFIOLPBP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LBPAJLIDKAB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LBPAJLIDKAB.IDHIIDONIOL);

	private readonly RepeatedField<LBPAJLIDKAB> LOMMLHFDEBO = new RepeatedField<LBPAJLIDKAB>();

	[DebuggerNonUserCode]
	public static MessageParser<HAJMFIOLPBP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandAudioReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LBPAJLIDKAB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HAJMFIOLPBP);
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
	public HAJMFIOLPBP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HAJMFIOLPBP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HAJMFIOLPBP FAGMGGJEEDO)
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
	public HAJMFIOLPBP Clone()
	{
		return new HAJMFIOLPBP(this);
	}

	public override RepeatedField<LBPAJLIDKAB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HAJMFIOLPBP(HAJMFIOLPBP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
