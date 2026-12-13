using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class DunHuangMuralRegionInfo
{
	[CompilerGenerated]
	private int _0024veA;

	[CompilerGenerated]
	private int _0024VeA;

	[CompilerGenerated]
	private DunHuangPaintColorRGBInfo _0024weA;

	public int RegionId
	{
		[CompilerGenerated]
		get
		{
			return _0024veA;
		}
		[CompilerGenerated]
		set
		{
			_0024veA = value;
		}
	}

	public int SelectedColorId
	{
		[CompilerGenerated]
		get
		{
			return _0024VeA;
		}
		[CompilerGenerated]
		set
		{
			_0024VeA = value;
		}
	}

	public DunHuangPaintColorRGBInfo CurrentColor
	{
		[CompilerGenerated]
		get
		{
			return _0024weA;
		}
		[CompilerGenerated]
		set
		{
			_0024weA = value;
		}
	}

	public DunHuangMuralRegionInfo _0024VGb()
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
