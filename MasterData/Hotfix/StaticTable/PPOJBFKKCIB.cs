using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PPOJBFKKCIB : global::LINLNMOMNGG<LNMKPLPEMGN>, IMessage<PPOJBFKKCIB>, IMessage, IEquatable<PPOJBFKKCIB>, IDeepCloneable<PPOJBFKKCIB>
{
	private static readonly MessageParser<PPOJBFKKCIB> MMNJJHHIGGP = new MessageParser<PPOJBFKKCIB>(() => new PPOJBFKKCIB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LNMKPLPEMGN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LNMKPLPEMGN.IDHIIDONIOL);

	private readonly RepeatedField<LNMKPLPEMGN> LOMMLHFDEBO = new RepeatedField<LNMKPLPEMGN>();

	[DebuggerNonUserCode]
	public static MessageParser<PPOJBFKKCIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovAttachmentAttributeGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LNMKPLPEMGN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(PPOJBFKKCIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPOJBFKKCIB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PPOJBFKKCIB()
	{
	}

	[DebuggerNonUserCode]
	public PPOJBFKKCIB Clone()
	{
		return new PPOJBFKKCIB(this);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PPOJBFKKCIB(PPOJBFKKCIB FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(PPOJBFKKCIB FAGMGGJEEDO)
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

	public override RepeatedField<LNMKPLPEMGN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
