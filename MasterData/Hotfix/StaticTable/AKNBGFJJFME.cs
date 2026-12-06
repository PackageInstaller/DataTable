using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AKNBGFJJFME : global::LINLNMOMNGG<OMCIIKFMDOM>, IMessage<AKNBGFJJFME>, IMessage, IEquatable<AKNBGFJJFME>, IDeepCloneable<AKNBGFJJFME>
{
	private static readonly MessageParser<AKNBGFJJFME> MMNJJHHIGGP = new MessageParser<AKNBGFJJFME>(() => new AKNBGFJJFME());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OMCIIKFMDOM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OMCIIKFMDOM.IDHIIDONIOL);

	private readonly RepeatedField<OMCIIKFMDOM> LOMMLHFDEBO = new RepeatedField<OMCIIKFMDOM>();

	[DebuggerNonUserCode]
	public static MessageParser<AKNBGFJJFME> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponModTypeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OMCIIKFMDOM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(AKNBGFJJFME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<OMCIIKFMDOM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public AKNBGFJJFME Clone()
	{
		return new AKNBGFJJFME(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(AKNBGFJJFME FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AKNBGFJJFME()
	{
	}

	[DebuggerNonUserCode]
	public AKNBGFJJFME(AKNBGFJJFME FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKNBGFJJFME);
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
}
