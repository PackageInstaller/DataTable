using System.Collections;
using System.Collections.Generic;

namespace CSnap.Client;

public class SettingWindowSelectCell : AUISelectLoopCell
{
	private MonoCommonToggleItem mono;

	private static Dictionary<int, string> settingCellImagePath = new Dictionary<int, string>
	{
		{ 0, "Assets/GameRes/UI/Common/Atlas/home/com_icon_23.png" },
		{ 1, "Assets/GameRes/UI/Common/Atlas/home/com_icon_24.png" },
		{ 2, "Assets/GameRes/UI/Common/Atlas/home/com_icon_25.png" },
		{ 3, "Assets/GameRes/UI/Common/Atlas/home/com_icon_26.png" },
		{ 4, "Assets/GameRes/UI/Common/Atlas/home/com_icon_13.png" }
	};

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (mono == null)
		{
			mono = gameObject.GetComponent<MonoCommonToggleItem>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList != null && dataList.Count > index)
		{
			bool flag = false;
			if (_selectHandler != null)
			{
				flag = _selectHandler.CheckIsSelect(index);
			}
			_ = (SettingWindowPageData)dataList.get_Item(index);
			mono.imgiconselect.sprite = AssetFacadeAdapter.LoadSprite(settingCellImagePath.get_Item(index));
			mono.imgiconunselected.sprite = AssetFacadeAdapter.LoadSprite(settingCellImagePath.get_Item(index));
			UIUtils.SetActive(mono.gounselected, !flag);
			UIUtils.SetActive(mono.goselect, flag);
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		UIUtils.SetActive(mono.gounselected, !isSelect);
		UIUtils.SetActive(mono.goselect, isSelect);
	}
}
