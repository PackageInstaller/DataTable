using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OMJCNOMBHGM : global::LINLNMOMNGG<IMGGJKFFJEB>, IMessage<OMJCNOMBHGM>, IMessage, IEquatable<OMJCNOMBHGM>, IDeepCloneable<OMJCNOMBHGM>
{
	private static readonly MessageParser<OMJCNOMBHGM> MMNJJHHIGGP = new MessageParser<OMJCNOMBHGM>(() => new OMJCNOMBHGM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IMGGJKFFJEB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IMGGJKFFJEB.IDHIIDONIOL);

	private readonly RepeatedField<IMGGJKFFJEB> LOMMLHFDEBO = new RepeatedField<IMGGJKFFJEB>();

	[DebuggerNonUserCode]
	public static MessageParser<OMJCNOMBHGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEndlessReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IMGGJKFFJEB> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void MergeFrom(OMJCNOMBHGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OMJCNOMBHGM FAGMGGJEEDO)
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
	public OMJCNOMBHGM(OMJCNOMBHGM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public OMJCNOMBHGM()
	{
	}

	[DebuggerNonUserCode]
	public OMJCNOMBHGM Clone()
	{
		return new OMJCNOMBHGM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMJCNOMBHGM);
	}

	public override RepeatedField<IMGGJKFFJEB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
