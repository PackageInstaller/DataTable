using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class DunHuangMuralRegionInfo
{
	[CompilerGenerated]
	private int _0024nEA;

	[CompilerGenerated]
	private int _0024NEA;

	[CompilerGenerated]
	private DunHuangPaintColorRGBInfo _0024oEA;

	public int RegionId
	{
		[CompilerGenerated]
		get
		{
			return _0024nEA;
		}
		[CompilerGenerated]
		set
		{
			_0024nEA = value;
		}
	}

	public int SelectedColorId
	{
		[CompilerGenerated]
		get
		{
			return _0024NEA;
		}
		[CompilerGenerated]
		set
		{
			_0024NEA = value;
		}
	}

	public DunHuangPaintColorRGBInfo CurrentColor
	{
		[CompilerGenerated]
		get
		{
			return _0024oEA;
		}
		[CompilerGenerated]
		set
		{
			_0024oEA = value;
		}
	}

	public DunHuangMuralRegionInfo _0024BHb()
	{
		return new DunHuangMuralRegionInfo
		{
			RegionId = RegionId,
			SelectedColorId = SelectedColorId,
			CurrentColor = CurrentColor.Copy()
		};
	}

	public override string ToString()
	{
		return $"Region:{RegionId}, ColorId:{SelectedColorId}, Color:{CurrentColor.ToLog()}";
	}
}
