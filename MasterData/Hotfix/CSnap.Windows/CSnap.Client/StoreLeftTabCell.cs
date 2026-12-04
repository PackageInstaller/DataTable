using System.Collections;
using System.IO;

namespace CSnap.Client;

public class StoreLeftTabCell : AUISelectLoopCell
{
	private MonoStoreLeftTabItem _monoData;

	private CommonTabData _tabData;

	private UIButton _btn;

	private const string selIconSuffix = "_Sel";

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStoreLeftTabItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_tabData = (CommonTabData)dataList.get_Item(index);
		RefreshTitle(LocalizationManager.Instance.GetLanguage(_tabData.titleTxt));
		if (_tabData.iconId > 0)
		{
			RefreshIcon(_tabData.iconId);
		}
		else if (!string.IsNullOrEmpty(_tabData.iconPath))
		{
			RefreshIcon(_tabData.iconPath);
		}
		if (string.IsNullOrEmpty(_tabData.redDot))
		{
			RefreshRedDot();
		}
		else
		{
			_monoData.reddotItem.BindRedDot(_tabData.redDot, _tabData.redParam);
		}
		OnSelected(IsSelect);
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		_monoData.reddotItem?.UnbindRedDot();
	}

	public override bool ClickCheck()
	{
		if (_tabData.checkClickFunc != null)
		{
			return _tabData.checkClickFunc();
		}
		return true;
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		RefreshTabSelectStatus();
		if (_tabData.clickCbFunc != null)
		{
			_tabData.clickCbFunc(_tabData.index, IsSelect);
		}
		if (string.IsNullOrEmpty(_tabData.redDot))
		{
			RefreshRedDot();
		}
	}

	public void RefreshTitle(string titleTxt)
	{
		_monoData.txtTitle.SetText(titleTxt);
		_monoData.txtSelTitle.SetText(titleTxt);
	}

	public void RefreshIcon(int iconId)
	{
		string imagePath = UIUtils.GetImagePath(iconId);
		RefreshIcon(imagePath);
	}

	public void RefreshIcon(string path)
	{
		if (!(path == string.Empty))
		{
			UIUtils.SetImageAsync(path, _monoData.imgIcon);
			UIUtils.SetImageAsync(AddSelToFileName(path), _monoData.imgSelicon);
		}
	}

	public void RefreshRedDot()
	{
		bool active = false;
		if (_tabData.refreshRedDotFunc != null)
		{
			active = _tabData.refreshRedDotFunc();
		}
		_monoData.reddotItem.gameObject.SetActive(active);
	}

	private void RefreshTabSelectStatus()
	{
		_btn.interactable = !IsSelect;
	}

	public static string AddSelToFileName(string path)
	{
		string directoryName = Path.GetDirectoryName(path);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
		string extension = Path.GetExtension(path);
		return Path.Combine(directoryName, fileNameWithoutExtension + "_Sel" + extension);
	}
}
