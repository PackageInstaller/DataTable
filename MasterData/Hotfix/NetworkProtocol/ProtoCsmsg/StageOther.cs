using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class StageOther : IMessage<StageOther>, IMessage, IEquatable<StageOther>, IDeepCloneable<StageOther>, IBufferMessage
{
	public enum OtherOneofCase
	{
		None,
		Mythic,
		Weekly,
		Cash,
		Monopoly,
		Unite,
		ControlFight,
		Score,
		SandBox,
		Pazzle,
		Guild,
		Dungeon,
		Together,
		Rouge,
		HeroChapter,
		MythicHard,
		WorldBoss,
		RougeV2,
		GuildwarSearch,
		GuildwarBossrush,
		EndlessTower
	}

	private static readonly MessageParser<StageOther> _parser = new MessageParser<StageOther>(() => new StageOther());

	private UnknownFieldSet _unknownFields;

	public const int MythicFieldNumber = 1;

	public const int WeeklyFieldNumber = 2;

	public const int CashFieldNumber = 3;

	public const int MonopolyFieldNumber = 4;

	public const int UniteFieldNumber = 5;

	public const int ControlFightFieldNumber = 6;

	public const int ScoreFieldNumber = 7;

	public const int SandBoxFieldNumber = 8;

	public const int PazzleFieldNumber = 9;

	public const int GuildFieldNumber = 10;

	public const int DungeonFieldNumber = 11;

	public const int TogetherFieldNumber = 12;

	public const int RougeFieldNumber = 13;

	public const int HeroChapterFieldNumber = 14;

	public const int MythicHardFieldNumber = 15;

	public const int WorldBossFieldNumber = 16;

	public const int RougeV2FieldNumber = 17;

	public const int GuildwarSearchFieldNumber = 18;

	public const int GuildwarBossrushFieldNumber = 19;

	public const int EndlessTowerFieldNumber = 20;

	private object other_;

	private OtherOneofCase otherCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<StageOther> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => StageReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NGKCJKBBLLA Mythic
	{
		get
		{
			if (otherCase_ != OtherOneofCase.Mythic)
			{
				return null;
			}
			return (NGKCJKBBLLA)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.Mythic : OtherOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HNIHFNKKCHA Weekly
	{
		get
		{
			if (otherCase_ != OtherOneofCase.Weekly)
			{
				return null;
			}
			return (HNIHFNKKCHA)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.Weekly : OtherOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CHKGAMECKJM Cash
	{
		get
		{
			if (otherCase_ != OtherOneofCase.Cash)
			{
				return null;
			}
			return (CHKGAMECKJM)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.Cash : OtherOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCJIDBMFMDN Monopoly
	{
		get
		{
			if (otherCase_ != OtherOneofCase.Monopoly)
			{
				return null;
			}
			return (LCJIDBMFMDN)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.Monopoly : OtherOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCEHGLAJLGP Unite
	{
		get
		{
			if (otherCase_ != OtherOneofCase.Unite)
			{
				return null;
			}
			return (GCEHGLAJLGP)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.Unite : OtherOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCDPPDDNNMK ControlFight
	{
		get
		{
			if (otherCase_ != OtherOneofCase.ControlFight)
			{
				return null;
			}
			return (LCDPPDDNNMK)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.ControlFight : OtherOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FIDKAFHNDBM Score
	{
		get
		{
			if (otherCase_ != OtherOneofCase.Score)
			{
				return null;
			}
			return (FIDKAFHNDBM)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.Score : OtherOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLBOGJJIGBB SandBox
	{
		get
		{
			if (otherCase_ != OtherOneofCase.SandBox)
			{
				return null;
			}
			return (CLBOGJJIGBB)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.SandBox : OtherOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GLCGFPICOKO Pazzle
	{
		get
		{
			if (otherCase_ != OtherOneofCase.Pazzle)
			{
				return null;
			}
			return (GLCGFPICOKO)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.Pazzle : OtherOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENPIKKCGFPP Guild
	{
		get
		{
			if (otherCase_ != OtherOneofCase.Guild)
			{
				return null;
			}
			return (ENPIKKCGFPP)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.Guild : OtherOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBIFNGFDLKI Dungeon
	{
		get
		{
			if (otherCase_ != OtherOneofCase.Dungeon)
			{
				return null;
			}
			return (LBIFNGFDLKI)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.Dungeon : OtherOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKCLGDJAINA Together
	{
		get
		{
			if (otherCase_ != OtherOneofCase.Together)
			{
				return null;
			}
			return (AKCLGDJAINA)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.Together : OtherOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGLLMKIEDFI Rouge
	{
		get
		{
			if (otherCase_ != OtherOneofCase.Rouge)
			{
				return null;
			}
			return (JGLLMKIEDFI)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.Rouge : OtherOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNFFBFNENGG HeroChapter
	{
		get
		{
			if (otherCase_ != OtherOneofCase.HeroChapter)
			{
				return null;
			}
			return (GNFFBFNENGG)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.HeroChapter : OtherOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMEJAOKABPF MythicHard
	{
		get
		{
			if (otherCase_ != OtherOneofCase.MythicHard)
			{
				return null;
			}
			return (LMEJAOKABPF)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.MythicHard : OtherOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENLEFDLDMPJ WorldBoss
	{
		get
		{
			if (otherCase_ != OtherOneofCase.WorldBoss)
			{
				return null;
			}
			return (ENLEFDLDMPJ)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.WorldBoss : OtherOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FKFKDJLOKDK RougeV2
	{
		get
		{
			if (otherCase_ != OtherOneofCase.RougeV2)
			{
				return null;
			}
			return (FKFKDJLOKDK)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.RougeV2 : OtherOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAHGBHLIDEN GuildwarSearch
	{
		get
		{
			if (otherCase_ != OtherOneofCase.GuildwarSearch)
			{
				return null;
			}
			return (NAHGBHLIDEN)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.GuildwarSearch : OtherOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IGONAOMGKDB GuildwarBossrush
	{
		get
		{
			if (otherCase_ != OtherOneofCase.GuildwarBossrush)
			{
				return null;
			}
			return (IGONAOMGKDB)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.GuildwarBossrush : OtherOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EINNGOPADBF EndlessTower
	{
		get
		{
			if (otherCase_ != OtherOneofCase.EndlessTower)
			{
				return null;
			}
			return (EINNGOPADBF)other_;
		}
		set
		{
			other_ = value;
			otherCase_ = ((value != null) ? OtherOneofCase.EndlessTower : OtherOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OtherOneofCase OtherCase => otherCase_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public StageOther()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageOther(StageOther other)
		: this()
	{
		switch (other.OtherCase)
		{
		case OtherOneofCase.Mythic:
			Mythic = other.Mythic.Clone();
			break;
		case OtherOneofCase.Weekly:
			Weekly = other.Weekly.Clone();
			break;
		case OtherOneofCase.Cash:
			Cash = other.Cash.Clone();
			break;
		case OtherOneofCase.Monopoly:
			Monopoly = other.Monopoly.Clone();
			break;
		case OtherOneofCase.Unite:
			Unite = other.Unite.Clone();
			break;
		case OtherOneofCase.ControlFight:
			ControlFight = other.ControlFight.Clone();
			break;
		case OtherOneofCase.Score:
			Score = other.Score.Clone();
			break;
		case OtherOneofCase.SandBox:
			SandBox = other.SandBox.Clone();
			break;
		case OtherOneofCase.Pazzle:
			Pazzle = other.Pazzle.Clone();
			break;
		case OtherOneofCase.Guild:
			Guild = other.Guild.Clone();
			break;
		case OtherOneofCase.Dungeon:
			Dungeon = other.Dungeon.Clone();
			break;
		case OtherOneofCase.Together:
			Together = other.Together.Clone();
			break;
		case OtherOneofCase.Rouge:
			Rouge = other.Rouge.Clone();
			break;
		case OtherOneofCase.HeroChapter:
			HeroChapter = other.HeroChapter.Clone();
			break;
		case OtherOneofCase.MythicHard:
			MythicHard = other.MythicHard.Clone();
			break;
		case OtherOneofCase.WorldBoss:
			WorldBoss = other.WorldBoss.Clone();
			break;
		case OtherOneofCase.RougeV2:
			RougeV2 = other.RougeV2.Clone();
			break;
		case OtherOneofCase.GuildwarSearch:
			GuildwarSearch = other.GuildwarSearch.Clone();
			break;
		case OtherOneofCase.GuildwarBossrush:
			GuildwarBossrush = other.GuildwarBossrush.Clone();
			break;
		case OtherOneofCase.EndlessTower:
			EndlessTower = other.EndlessTower.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageOther Clone()
	{
		return new StageOther(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearOther()
	{
		otherCase_ = OtherOneofCase.None;
		other_ = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as StageOther);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(StageOther other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Mythic, other.Mythic))
		{
			return false;
		}
		if (!object.Equals(Weekly, other.Weekly))
		{
			return false;
		}
		if (!object.Equals(Cash, other.Cash))
		{
			return false;
		}
		if (!object.Equals(Monopoly, other.Monopoly))
		{
			return false;
		}
		if (!object.Equals(Unite, other.Unite))
		{
			return false;
		}
		if (!object.Equals(ControlFight, other.ControlFight))
		{
			return false;
		}
		if (!object.Equals(Score, other.Score))
		{
			return false;
		}
		if (!object.Equals(SandBox, other.SandBox))
		{
			return false;
		}
		if (!object.Equals(Pazzle, other.Pazzle))
		{
			return false;
		}
		if (!object.Equals(Guild, other.Guild))
		{
			return false;
		}
		if (!object.Equals(Dungeon, other.Dungeon))
		{
			return false;
		}
		if (!object.Equals(Together, other.Together))
		{
			return false;
		}
		if (!object.Equals(Rouge, other.Rouge))
		{
			return false;
		}
		if (!object.Equals(HeroChapter, other.HeroChapter))
		{
			return false;
		}
		if (!object.Equals(MythicHard, other.MythicHard))
		{
			return false;
		}
		if (!object.Equals(WorldBoss, other.WorldBoss))
		{
			return false;
		}
		if (!object.Equals(RougeV2, other.RougeV2))
		{
			return false;
		}
		if (!object.Equals(GuildwarSearch, other.GuildwarSearch))
		{
			return false;
		}
		if (!object.Equals(GuildwarBossrush, other.GuildwarBossrush))
		{
			return false;
		}
		if (!object.Equals(EndlessTower, other.EndlessTower))
		{
			return false;
		}
		if (OtherCase != other.OtherCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (otherCase_ == OtherOneofCase.Mythic)
		{
			num ^= Mythic.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.Weekly)
		{
			num ^= Weekly.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.Cash)
		{
			num ^= Cash.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.Monopoly)
		{
			num ^= Monopoly.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.Unite)
		{
			num ^= Unite.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.ControlFight)
		{
			num ^= ControlFight.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.Score)
		{
			num ^= Score.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.SandBox)
		{
			num ^= SandBox.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.Pazzle)
		{
			num ^= Pazzle.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.Guild)
		{
			num ^= Guild.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.Dungeon)
		{
			num ^= Dungeon.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.Together)
		{
			num ^= Together.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.Rouge)
		{
			num ^= Rouge.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.HeroChapter)
		{
			num ^= HeroChapter.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.MythicHard)
		{
			num ^= MythicHard.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.WorldBoss)
		{
			num ^= WorldBoss.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.RougeV2)
		{
			num ^= RougeV2.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.GuildwarSearch)
		{
			num ^= GuildwarSearch.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.GuildwarBossrush)
		{
			num ^= GuildwarBossrush.GetHashCode();
		}
		if (otherCase_ == OtherOneofCase.EndlessTower)
		{
			num ^= EndlessTower.GetHashCode();
		}
		num ^= (int)otherCase_;
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (otherCase_ == OtherOneofCase.Mythic)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Mythic);
		}
		if (otherCase_ == OtherOneofCase.Weekly)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Weekly);
		}
		if (otherCase_ == OtherOneofCase.Cash)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Cash);
		}
		if (otherCase_ == OtherOneofCase.Monopoly)
		{
			output.WriteRawTag(34);
			output.WriteMessage(Monopoly);
		}
		if (otherCase_ == OtherOneofCase.Unite)
		{
			output.WriteRawTag(42);
			output.WriteMessage(Unite);
		}
		if (otherCase_ == OtherOneofCase.ControlFight)
		{
			output.WriteRawTag(50);
			output.WriteMessage(ControlFight);
		}
		if (otherCase_ == OtherOneofCase.Score)
		{
			output.WriteRawTag(58);
			output.WriteMessage(Score);
		}
		if (otherCase_ == OtherOneofCase.SandBox)
		{
			output.WriteRawTag(66);
			output.WriteMessage(SandBox);
		}
		if (otherCase_ == OtherOneofCase.Pazzle)
		{
			output.WriteRawTag(74);
			output.WriteMessage(Pazzle);
		}
		if (otherCase_ == OtherOneofCase.Guild)
		{
			output.WriteRawTag(82);
			output.WriteMessage(Guild);
		}
		if (otherCase_ == OtherOneofCase.Dungeon)
		{
			output.WriteRawTag(90);
			output.WriteMessage(Dungeon);
		}
		if (otherCase_ == OtherOneofCase.Together)
		{
			output.WriteRawTag(98);
			output.WriteMessage(Together);
		}
		if (otherCase_ == OtherOneofCase.Rouge)
		{
			output.WriteRawTag(106);
			output.WriteMessage(Rouge);
		}
		if (otherCase_ == OtherOneofCase.HeroChapter)
		{
			output.WriteRawTag(114);
			output.WriteMessage(HeroChapter);
		}
		if (otherCase_ == OtherOneofCase.MythicHard)
		{
			output.WriteRawTag(122);
			output.WriteMessage(MythicHard);
		}
		if (otherCase_ == OtherOneofCase.WorldBoss)
		{
			output.WriteRawTag(130, 1);
			output.WriteMessage(WorldBoss);
		}
		if (otherCase_ == OtherOneofCase.RougeV2)
		{
			output.WriteRawTag(138, 1);
			output.WriteMessage(RougeV2);
		}
		if (otherCase_ == OtherOneofCase.GuildwarSearch)
		{
			output.WriteRawTag(146, 1);
			output.WriteMessage(GuildwarSearch);
		}
		if (otherCase_ == OtherOneofCase.GuildwarBossrush)
		{
			output.WriteRawTag(154, 1);
			output.WriteMessage(GuildwarBossrush);
		}
		if (otherCase_ == OtherOneofCase.EndlessTower)
		{
			output.WriteRawTag(162, 1);
			output.WriteMessage(EndlessTower);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (otherCase_ == OtherOneofCase.Mythic)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Mythic);
		}
		if (otherCase_ == OtherOneofCase.Weekly)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Weekly);
		}
		if (otherCase_ == OtherOneofCase.Cash)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Cash);
		}
		if (otherCase_ == OtherOneofCase.Monopoly)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Monopoly);
		}
		if (otherCase_ == OtherOneofCase.Unite)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Unite);
		}
		if (otherCase_ == OtherOneofCase.ControlFight)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ControlFight);
		}
		if (otherCase_ == OtherOneofCase.Score)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Score);
		}
		if (otherCase_ == OtherOneofCase.SandBox)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SandBox);
		}
		if (otherCase_ == OtherOneofCase.Pazzle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pazzle);
		}
		if (otherCase_ == OtherOneofCase.Guild)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Guild);
		}
		if (otherCase_ == OtherOneofCase.Dungeon)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Dungeon);
		}
		if (otherCase_ == OtherOneofCase.Together)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Together);
		}
		if (otherCase_ == OtherOneofCase.Rouge)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Rouge);
		}
		if (otherCase_ == OtherOneofCase.HeroChapter)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HeroChapter);
		}
		if (otherCase_ == OtherOneofCase.MythicHard)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MythicHard);
		}
		if (otherCase_ == OtherOneofCase.WorldBoss)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(WorldBoss);
		}
		if (otherCase_ == OtherOneofCase.RougeV2)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(RougeV2);
		}
		if (otherCase_ == OtherOneofCase.GuildwarSearch)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GuildwarSearch);
		}
		if (otherCase_ == OtherOneofCase.GuildwarBossrush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GuildwarBossrush);
		}
		if (otherCase_ == OtherOneofCase.EndlessTower)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EndlessTower);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(StageOther other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.OtherCase)
		{
		case OtherOneofCase.Mythic:
			if (Mythic == null)
			{
				Mythic = new NGKCJKBBLLA();
			}
			Mythic.MergeFrom(other.Mythic);
			break;
		case OtherOneofCase.Weekly:
			if (Weekly == null)
			{
				Weekly = new HNIHFNKKCHA();
			}
			Weekly.MergeFrom(other.Weekly);
			break;
		case OtherOneofCase.Cash:
			if (Cash == null)
			{
				Cash = new CHKGAMECKJM();
			}
			Cash.MergeFrom(other.Cash);
			break;
		case OtherOneofCase.Monopoly:
			if (Monopoly == null)
			{
				Monopoly = new LCJIDBMFMDN();
			}
			Monopoly.MergeFrom(other.Monopoly);
			break;
		case OtherOneofCase.Unite:
			if (Unite == null)
			{
				Unite = new GCEHGLAJLGP();
			}
			Unite.MergeFrom(other.Unite);
			break;
		case OtherOneofCase.ControlFight:
			if (ControlFight == null)
			{
				ControlFight = new LCDPPDDNNMK();
			}
			ControlFight.MergeFrom(other.ControlFight);
			break;
		case OtherOneofCase.Score:
			if (Score == null)
			{
				Score = new FIDKAFHNDBM();
			}
			Score.MergeFrom(other.Score);
			break;
		case OtherOneofCase.SandBox:
			if (SandBox == null)
			{
				SandBox = new CLBOGJJIGBB();
			}
			SandBox.MergeFrom(other.SandBox);
			break;
		case OtherOneofCase.Pazzle:
			if (Pazzle == null)
			{
				Pazzle = new GLCGFPICOKO();
			}
			Pazzle.MergeFrom(other.Pazzle);
			break;
		case OtherOneofCase.Guild:
			if (Guild == null)
			{
				Guild = new ENPIKKCGFPP();
			}
			Guild.MergeFrom(other.Guild);
			break;
		case OtherOneofCase.Dungeon:
			if (Dungeon == null)
			{
				Dungeon = new LBIFNGFDLKI();
			}
			Dungeon.MergeFrom(other.Dungeon);
			break;
		case OtherOneofCase.Together:
			if (Together == null)
			{
				Together = new AKCLGDJAINA();
			}
			Together.MergeFrom(other.Together);
			break;
		case OtherOneofCase.Rouge:
			if (Rouge == null)
			{
				Rouge = new JGLLMKIEDFI();
			}
			Rouge.MergeFrom(other.Rouge);
			break;
		case OtherOneofCase.HeroChapter:
			if (HeroChapter == null)
			{
				HeroChapter = new GNFFBFNENGG();
			}
			HeroChapter.MergeFrom(other.HeroChapter);
			break;
		case OtherOneofCase.MythicHard:
			if (MythicHard == null)
			{
				MythicHard = new LMEJAOKABPF();
			}
			MythicHard.MergeFrom(other.MythicHard);
			break;
		case OtherOneofCase.WorldBoss:
			if (WorldBoss == null)
			{
				WorldBoss = new ENLEFDLDMPJ();
			}
			WorldBoss.MergeFrom(other.WorldBoss);
			break;
		case OtherOneofCase.RougeV2:
			if (RougeV2 == null)
			{
				RougeV2 = new FKFKDJLOKDK();
			}
			RougeV2.MergeFrom(other.RougeV2);
			break;
		case OtherOneofCase.GuildwarSearch:
			if (GuildwarSearch == null)
			{
				GuildwarSearch = new NAHGBHLIDEN();
			}
			GuildwarSearch.MergeFrom(other.GuildwarSearch);
			break;
		case OtherOneofCase.GuildwarBossrush:
			if (GuildwarBossrush == null)
			{
				GuildwarBossrush = new IGONAOMGKDB();
			}
			GuildwarBossrush.MergeFrom(other.GuildwarBossrush);
			break;
		case OtherOneofCase.EndlessTower:
			if (EndlessTower == null)
			{
				EndlessTower = new EINNGOPADBF();
			}
			EndlessTower.MergeFrom(other.EndlessTower);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
			{
				NGKCJKBBLLA nGKCJKBBLLA = new NGKCJKBBLLA();
				if (otherCase_ == OtherOneofCase.Mythic)
				{
					nGKCJKBBLLA.MergeFrom(Mythic);
				}
				input.ReadMessage(nGKCJKBBLLA);
				Mythic = nGKCJKBBLLA;
				break;
			}
			case 18u:
			{
				HNIHFNKKCHA hNIHFNKKCHA = new HNIHFNKKCHA();
				if (otherCase_ == OtherOneofCase.Weekly)
				{
					hNIHFNKKCHA.MergeFrom(Weekly);
				}
				input.ReadMessage(hNIHFNKKCHA);
				Weekly = hNIHFNKKCHA;
				break;
			}
			case 26u:
			{
				CHKGAMECKJM cHKGAMECKJM = new CHKGAMECKJM();
				if (otherCase_ == OtherOneofCase.Cash)
				{
					cHKGAMECKJM.MergeFrom(Cash);
				}
				input.ReadMessage(cHKGAMECKJM);
				Cash = cHKGAMECKJM;
				break;
			}
			case 34u:
			{
				LCJIDBMFMDN lCJIDBMFMDN = new LCJIDBMFMDN();
				if (otherCase_ == OtherOneofCase.Monopoly)
				{
					lCJIDBMFMDN.MergeFrom(Monopoly);
				}
				input.ReadMessage(lCJIDBMFMDN);
				Monopoly = lCJIDBMFMDN;
				break;
			}
			case 42u:
			{
				GCEHGLAJLGP gCEHGLAJLGP = new GCEHGLAJLGP();
				if (otherCase_ == OtherOneofCase.Unite)
				{
					gCEHGLAJLGP.MergeFrom(Unite);
				}
				input.ReadMessage(gCEHGLAJLGP);
				Unite = gCEHGLAJLGP;
				break;
			}
			case 50u:
			{
				LCDPPDDNNMK lCDPPDDNNMK = new LCDPPDDNNMK();
				if (otherCase_ == OtherOneofCase.ControlFight)
				{
					lCDPPDDNNMK.MergeFrom(ControlFight);
				}
				input.ReadMessage(lCDPPDDNNMK);
				ControlFight = lCDPPDDNNMK;
				break;
			}
			case 58u:
			{
				FIDKAFHNDBM fIDKAFHNDBM = new FIDKAFHNDBM();
				if (otherCase_ == OtherOneofCase.Score)
				{
					fIDKAFHNDBM.MergeFrom(Score);
				}
				input.ReadMessage(fIDKAFHNDBM);
				Score = fIDKAFHNDBM;
				break;
			}
			case 66u:
			{
				CLBOGJJIGBB cLBOGJJIGBB = new CLBOGJJIGBB();
				if (otherCase_ == OtherOneofCase.SandBox)
				{
					cLBOGJJIGBB.MergeFrom(SandBox);
				}
				input.ReadMessage(cLBOGJJIGBB);
				SandBox = cLBOGJJIGBB;
				break;
			}
			case 74u:
			{
				GLCGFPICOKO gLCGFPICOKO = new GLCGFPICOKO();
				if (otherCase_ == OtherOneofCase.Pazzle)
				{
					gLCGFPICOKO.MergeFrom(Pazzle);
				}
				input.ReadMessage(gLCGFPICOKO);
				Pazzle = gLCGFPICOKO;
				break;
			}
			case 82u:
			{
				ENPIKKCGFPP eNPIKKCGFPP = new ENPIKKCGFPP();
				if (otherCase_ == OtherOneofCase.Guild)
				{
					eNPIKKCGFPP.MergeFrom(Guild);
				}
				input.ReadMessage(eNPIKKCGFPP);
				Guild = eNPIKKCGFPP;
				break;
			}
			case 90u:
			{
				LBIFNGFDLKI lBIFNGFDLKI = new LBIFNGFDLKI();
				if (otherCase_ == OtherOneofCase.Dungeon)
				{
					lBIFNGFDLKI.MergeFrom(Dungeon);
				}
				input.ReadMessage(lBIFNGFDLKI);
				Dungeon = lBIFNGFDLKI;
				break;
			}
			case 98u:
			{
				AKCLGDJAINA aKCLGDJAINA = new AKCLGDJAINA();
				if (otherCase_ == OtherOneofCase.Together)
				{
					aKCLGDJAINA.MergeFrom(Together);
				}
				input.ReadMessage(aKCLGDJAINA);
				Together = aKCLGDJAINA;
				break;
			}
			case 106u:
			{
				JGLLMKIEDFI jGLLMKIEDFI = new JGLLMKIEDFI();
				if (otherCase_ == OtherOneofCase.Rouge)
				{
					jGLLMKIEDFI.MergeFrom(Rouge);
				}
				input.ReadMessage(jGLLMKIEDFI);
				Rouge = jGLLMKIEDFI;
				break;
			}
			case 114u:
			{
				GNFFBFNENGG gNFFBFNENGG = new GNFFBFNENGG();
				if (otherCase_ == OtherOneofCase.HeroChapter)
				{
					gNFFBFNENGG.MergeFrom(HeroChapter);
				}
				input.ReadMessage(gNFFBFNENGG);
				HeroChapter = gNFFBFNENGG;
				break;
			}
			case 122u:
			{
				LMEJAOKABPF lMEJAOKABPF = new LMEJAOKABPF();
				if (otherCase_ == OtherOneofCase.MythicHard)
				{
					lMEJAOKABPF.MergeFrom(MythicHard);
				}
				input.ReadMessage(lMEJAOKABPF);
				MythicHard = lMEJAOKABPF;
				break;
			}
			case 130u:
			{
				ENLEFDLDMPJ eNLEFDLDMPJ = new ENLEFDLDMPJ();
				if (otherCase_ == OtherOneofCase.WorldBoss)
				{
					eNLEFDLDMPJ.MergeFrom(WorldBoss);
				}
				input.ReadMessage(eNLEFDLDMPJ);
				WorldBoss = eNLEFDLDMPJ;
				break;
			}
			case 138u:
			{
				FKFKDJLOKDK fKFKDJLOKDK = new FKFKDJLOKDK();
				if (otherCase_ == OtherOneofCase.RougeV2)
				{
					fKFKDJLOKDK.MergeFrom(RougeV2);
				}
				input.ReadMessage(fKFKDJLOKDK);
				RougeV2 = fKFKDJLOKDK;
				break;
			}
			case 146u:
			{
				NAHGBHLIDEN nAHGBHLIDEN = new NAHGBHLIDEN();
				if (otherCase_ == OtherOneofCase.GuildwarSearch)
				{
					nAHGBHLIDEN.MergeFrom(GuildwarSearch);
				}
				input.ReadMessage(nAHGBHLIDEN);
				GuildwarSearch = nAHGBHLIDEN;
				break;
			}
			case 154u:
			{
				IGONAOMGKDB iGONAOMGKDB = new IGONAOMGKDB();
				if (otherCase_ == OtherOneofCase.GuildwarBossrush)
				{
					iGONAOMGKDB.MergeFrom(GuildwarBossrush);
				}
				input.ReadMessage(iGONAOMGKDB);
				GuildwarBossrush = iGONAOMGKDB;
				break;
			}
			case 162u:
			{
				EINNGOPADBF eINNGOPADBF = new EINNGOPADBF();
				if (otherCase_ == OtherOneofCase.EndlessTower)
				{
					eINNGOPADBF.MergeFrom(EndlessTower);
				}
				input.ReadMessage(eINNGOPADBF);
				EndlessTower = eINNGOPADBF;
				break;
			}
			}
		}
	}
}
