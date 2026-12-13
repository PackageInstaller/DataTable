using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class DunHuangMuralRegionInfo
{
	[CompilerGenerated]
	private int _0024seA;

	[CompilerGenerated]
	private int _0024SeA;

	[CompilerGenerated]
	private DunHuangPaintColorRGBInfo _0024teA;

	public int RegionId
	{
		[CompilerGenerated]
		get
		{
			return _0024seA;
		}
		[CompilerGenerated]
		set
		{
			_0024seA = value;
		}
	}

	public int SelectedColorId
	{
		[CompilerGenerated]
		get
		{
			return _0024SeA;
		}
		[CompilerGenerated]
		set
		{
			_0024SeA = value;
		}
	}

	public DunHuangPaintColorRGBInfo CurrentColor
	{
		[CompilerGenerated]
		get
		{
			return _0024teA;
		}
		[CompilerGenerated]
		set
		{
			_0024teA = value;
		}
	}

	public DunHuangMuralRegionInfo _0024tGb()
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
