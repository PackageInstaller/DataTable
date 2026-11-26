using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellBuffElement : UIModule
{
	protected class Const
	{
		public static string entryElement = "entryElement";

		public static string txt_num = "txt_num";

		public static string img_buff = "img_buff";

		public static string img_mask = "img_mask";

		public static string go_buff = "go_buff";

		public static string endTime = "endTime";

		public static string ani_name = "ani_name";

		public static string ani_flash_name = "ani_flash_name";

		public static string goAddNum = "goAddNum";

		public static string txt_addNum = "txt_addNum";

		public static string goContent = "goContent";

		public static string buffRoot = "buffRoot";

		public static string layoutCell = "layoutCell";

		public static string img_entry = "img_entry";
	}

	private Animation _addAnim;

	private LayoutElement _layoutCell;

	private BaseElement _element;

	private int _buffNum;

	private int _addNum = -1;

	private int _curLayer;

	private string _animFlashName = string.Empty;

	private int type;

	public override void Created()
	{
		_addAnim = bind.GetComponent<Animation>("addAni");
		_layoutCell = bind.GetComponent<LayoutElement>("layoutCell");
	}

	public void SetCellBuffElement(BaseElement element, int addNum = -1, bool isNew = false)
	{
		_buffNum = 0;
		_element = element;
		_addNum = addNum;
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementConfigId);
		type = data.type;
		bind.SetBool(Const.entryElement, type > 2);
		bind.SetBool(Const.buffRoot, type <= 2);
		if (_layoutCell != null)
		{
			_layoutCell.preferredWidth = ((type > 2) ? 47.1f : 37f);
		}
		if ((type <= 2) & isNew)
		{
			bind.SetString(Const.ani_name, (type == 1) ? "anim_battle_buffElement_buff_show" : "anim_battle_buffElement_debuff_show");
		}
		if (type <= 2)
		{
			RefreshLocalBuff();
			Refresh();
		}
		else if (data.unitId != null && data.unitId.Length != 0)
		{
			bind.SetString(Const.img_entry, data.unitId[0]);
		}
	}

	public bool RefreshLocalBuff()
	{
		if (type > 2)
		{
			return false;
		}
		if (_addNum > 0)
		{
			bind.SetBool(Const.goAddNum, val: true);
			bind.SetString(Const.txt_addNum, "+" + _addNum);
			bind.SetBool(Const.goContent, val: false);
			if (_buffNum != _addNum)
			{
				_buffNum = _addNum;
				_addAnim.Play("anim_battle_buff_addNum", PlayMode.StopAll);
			}
			return false;
		}
		if (_buffNum <= 0)
		{
			bind.SetBool(Const.goContent, val: true);
			bind.SetBool(Const.goAddNum, val: false);
		}
		else
		{
			_buffNum = 0;
		}
		if (_element == null || _element.free)
		{
			return false;
		}
		_curLayer = _element.numberLayers;
		if (_element.combineType == ECombineType.Overlying)
		{
			bind.SetString(Const.txt_num, _curLayer.ToString());
		}
		else
		{
			bind.SetString(Const.txt_num, string.Empty);
		}
		if (_element.forever)
		{
			bind.SetString(Const.endTime, string.Empty);
		}
		else
		{
			bind.SetString(Const.endTime, Mathf.Ceil(_element.endTime - TimeManager.localTime) + "s");
		}
		if (_element.endTime - TimeManager.localTime > 3f || _element.forever)
		{
			bind.SetString(Const.ani_flash_name, "anim_battle_buffElement_flash_init");
			_animFlashName = "anim_battle_buffElement_flash_init";
		}
		else if (!string.Equals(_animFlashName, "anim_battle_buffElement_flash"))
		{
			bind.SetString(Const.ani_flash_name, "anim_battle_buffElement_flash");
			_animFlashName = "anim_battle_buffElement_flash";
		}
		if (_element.endTime - TimeManager.localTime <= 0f)
		{
			return true;
		}
		return false;
	}

	private void Refresh()
	{
		if (_addNum > 0)
		{
			bind.SetBool(Const.goAddNum, val: true);
			bind.SetString(Const.txt_addNum, "+" + _addNum);
			if (_buffNum != _addNum)
			{
				_buffNum = _addNum;
				_addAnim.Play("anim_battle_buff_addNum", PlayMode.StopAll);
			}
			return;
		}
		if (_buffNum > 0)
		{
			_buffNum = 0;
		}
		if (_element != null && !_element.free)
		{
			_curLayer = _element.numberLayers;
			if (_element.combineType == ECombineType.Overlying)
			{
				bind.SetString(Const.txt_num, _curLayer.ToString());
			}
			else
			{
				bind.SetString(Const.txt_num, string.Empty);
			}
			TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(_element.elementConfigId);
			if (!(data == null) && data.unitId != null && data.unitId.Length != 0)
			{
				bind.SetBool(Const.go_buff, val: true);
				bind.SetString(Const.img_buff, data.unitId[0]);
				bind.SetString(Const.img_mask, data.unitId[0]);
			}
		}
	}
}
