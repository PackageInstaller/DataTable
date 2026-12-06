using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ENDKMCHNFMF : global::LINLNMOMNGG<JALFMKGLNFK>, IMessage<ENDKMCHNFMF>, IMessage, IEquatable<ENDKMCHNFMF>, IDeepCloneable<ENDKMCHNFMF>
{
	private static readonly MessageParser<ENDKMCHNFMF> MMNJJHHIGGP = new MessageParser<ENDKMCHNFMF>(() => new ENDKMCHNFMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JALFMKGLNFK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JALFMKGLNFK.IDHIIDONIOL);

	private readonly RepeatedField<JALFMKGLNFK> LOMMLHFDEBO = new RepeatedField<JALFMKGLNFK>();

	[DebuggerNonUserCode]
	public static MessageParser<ENDKMCHNFMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxMapReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JALFMKGLNFK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ENDKMCHNFMF(ENDKMCHNFMF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public ENDKMCHNFMF Clone()
	{
		return new ENDKMCHNFMF(this);
	}

	public override RepeatedField<JALFMKGLNFK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public ENDKMCHNFMF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ENDKMCHNFMF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENDKMCHNFMF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(ENDKMCHNFMF FAGMGGJEEDO)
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
}
