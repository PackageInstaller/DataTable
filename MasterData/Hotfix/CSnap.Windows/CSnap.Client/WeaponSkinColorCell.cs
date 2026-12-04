using System.Collections;

namespace CSnap.Client;

public class WeaponSkinColorCell : AUILoopCell
{
	public SkinColorLargeItem _monoData;

	private WeaponVariantData data;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = gameObject.transform.GetChild(0).GetComponent<SkinColorLargeItem>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		data = (WeaponVariantData)dataList.get_Item(index);
		_monoData.RefreshItem(data, index);
	}
}
