using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharacterStarCrystalCondenseLog
{
	[CompilerGenerated]
	private int _0024mdA;

	[CompilerGenerated]
	private int _0024MdA;

	[CompilerGenerated]
	private int _0024ndA;

	[CompilerGenerated]
	private int _0024NdA;

	[CompilerGenerated]
	private int _0024odA;

	[CompilerGenerated]
	private int _0024OdA;

	[CompilerGenerated]
	private int _0024pdA;

	[CompilerGenerated]
	private int _0024PdA;

	[CompilerGenerated]
	private int _0024qdA;

	[CompilerGenerated]
	private int _0024QdA;

	[CompilerGenerated]
	private int _0024rdA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024mdA;
		}
		[CompilerGenerated]
		set
		{
			_0024mdA = value;
		}
	}

	public int ConsumeItemId
	{
		[CompilerGenerated]
		get
		{
			return _0024MdA;
		}
		[CompilerGenerated]
		set
		{
			_0024MdA = value;
		}
	}

	public int OldStarCrystalId
	{
		[CompilerGenerated]
		get
		{
			return _0024ndA;
		}
		[CompilerGenerated]
		set
		{
			_0024ndA = value;
		}
	}

	public int OldLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024NdA;
		}
		[CompilerGenerated]
		set
		{
			_0024NdA = value;
		}
	}

	public int NewStarCrystalId
	{
		[CompilerGenerated]
		get
		{
			return _0024odA;
		}
		[CompilerGenerated]
		set
		{
			_0024odA = value;
		}
	}

	public int NewLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024OdA;
		}
		[CompilerGenerated]
		set
		{
			_0024OdA = value;
		}
	}

	public int NewStarCrystalIdAfterSparkle
	{
		[CompilerGenerated]
		get
		{
			return _0024pdA;
		}
		[CompilerGenerated]
		set
		{
			_0024pdA = value;
		}
	}

	public int NewLevelAfterSparkle
	{
		[CompilerGenerated]
		get
		{
			return _0024PdA;
		}
		[CompilerGenerated]
		set
		{
			_0024PdA = value;
		}
	}

	public int SlotType
	{
		[CompilerGenerated]
		get
		{
			return _0024qdA;
		}
		[CompilerGenerated]
		set
		{
			_0024qdA = value;
		}
	}

	public int SparkleStepOld
	{
		[CompilerGenerated]
		get
		{
			return _0024QdA;
		}
		[CompilerGenerated]
		set
		{
			_0024QdA = value;
		}
	}

	public int SparkleStepNew
	{
		[CompilerGenerated]
		get
		{
			return _0024rdA;
		}
		[CompilerGenerated]
		set
		{
			_0024rdA = value;
		}
	}

	public CharacterStarCrystalCondenseLog()
	{
		SlotId = 0;
		ConsumeItemId = 0;
		OldStarCrystalId = 0;
		OldLevel = 0;
		NewStarCrystalId = 0;
		NewLevel = 0;
		NewStarCrystalIdAfterSparkle = 0;
		NewLevelAfterSparkle = 0;
		SlotType = 0;
		SparkleStepOld = 0;
		SparkleStepNew = 0;
	}

	public CharacterStarCrystalCondenseLog(int p1, int p2, int p3, int p4, int p5, int p6, int p7, int p8, int p9, int p10, int p11)
	{
		SlotId = p1;
		ConsumeItemId = p2;
		OldStarCrystalId = p3;
		OldLevel = p4;
		NewStarCrystalId = p5;
		NewLevel = p6;
		NewStarCrystalIdAfterSparkle = p7;
		NewLevelAfterSparkle = p8;
		SlotType = p9;
		SparkleStepOld = p10;
		SparkleStepNew = p11;
	}

	public CharacterStarCrystalCondenseLog _0024hhb()
	{
		return new CharacterStarCrystalCondenseLog(SlotId, ConsumeItemId, OldStarCrystalId, OldLevel, NewStarCrystalId, NewLevel, NewStarCrystalIdAfterSparkle, NewLevelAfterSparkle, SlotType, SparkleStepOld, SparkleStepNew);
	}
}
