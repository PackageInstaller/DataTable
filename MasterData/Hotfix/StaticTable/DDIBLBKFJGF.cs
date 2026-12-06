using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DDIBLBKFJGF : global::LINLNMOMNGG<DPPCEEFOKPG>, IMessage<DDIBLBKFJGF>, IMessage, IEquatable<DDIBLBKFJGF>, IDeepCloneable<DDIBLBKFJGF>
{
	private static readonly MessageParser<DDIBLBKFJGF> MMNJJHHIGGP = new MessageParser<DDIBLBKFJGF>(() => new DDIBLBKFJGF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DPPCEEFOKPG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DPPCEEFOKPG.IDHIIDONIOL);

	private readonly RepeatedField<DPPCEEFOKPG> LOMMLHFDEBO = new RepeatedField<DPPCEEFOKPG>();

	[DebuggerNonUserCode]
	public static MessageParser<DDIBLBKFJGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioBgmReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DPPCEEFOKPG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public DDIBLBKFJGF Clone()
	{
		return new DDIBLBKFJGF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DDIBLBKFJGF FAGMGGJEEDO)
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
	public DDIBLBKFJGF(DDIBLBKFJGF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDIBLBKFJGF);
	}

	[DebuggerNonUserCode]
	public DDIBLBKFJGF()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<DPPCEEFOKPG> GHMPEKMPECH()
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
	public void MergeFrom(DDIBLBKFJGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
