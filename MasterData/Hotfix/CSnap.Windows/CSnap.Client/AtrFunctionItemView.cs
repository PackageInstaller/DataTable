#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public class AtrFunctionItemView : AUISelectLoopCell
{
	private MonoAtrFunctionItem _monoData;

	private int _propId;

	public override void OnInitCell()
	{
		base.OnInitCell();
		_monoData = GetComponent<MonoAtrFunctionItem>();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		_propId = (int)dataList.get_Item(index);
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(_propId);
		if (gameConst == null || gameConst.IntArray == null || gameConst.IntArray.get_Item(0) == 0)
		{
			CSnapLogInstance.Error($"配置为空请查看  {_propId}");
			return;
		}
		_monoData.txtAtrName2.SetText((ulong)gameConst.IntArray.get_Item(3));
		_monoData.normalRoot.gameObject.SetActive(value: true);
		_monoData.isOnRoot.gameObject.SetActive(value: false);
		OnSelected(IsSelect);
	}

	public override void OnSelected(bool selected)
	{
		base.OnSelected(selected);
		_monoData.normalRoot.gameObject.SetActive(!selected);
		_monoData.isOnRoot.gameObject.SetActive(selected);
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(_propId);
		if (gameConst == null || gameConst.IntArray == null || gameConst.IntArray.get_Item(0) == 0)
		{
			CSnapLogInstance.Error($"配置为空请查看  {_propId}");
		}
		else if (selected)
		{
			UIUtils.SetImageAsync(gameConst.IntArray.get_Item(2), _monoData.imgAtrIcon1);
			UIUtils.SetImageAsync(gameConst.IntArray.get_Item(2), _monoData.imgAtrIcon2);
		}
		else
		{
			UIUtils.SetImageAsync(gameConst.IntArray.get_Item(1), _monoData.imgAtrIcon1);
			UIUtils.SetImageAsync(gameConst.IntArray.get_Item(1), _monoData.imgAtrIcon2);
		}
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
	}
}
