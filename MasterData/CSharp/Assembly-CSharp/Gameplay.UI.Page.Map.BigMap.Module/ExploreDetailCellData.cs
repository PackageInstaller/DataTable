using Azur.Gameplay.Table;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public sealed class ExploreDetailCellData
{
	public int id;

	public bool toggle_finish;

	public string txt_detailOn = string.Empty;

	public string txt_numOn = string.Empty;

	public string txt_detailOff = string.Empty;

	public string txt_numOff = string.Empty;

	public TDExplore data;
}
