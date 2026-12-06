using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_FilterEntry : MonoBehaviour
{
	public UILabel uiLabel_title;

	public UILabel uiLabel_group;

	public UI2DSprite sprite_arrow;

	public Transform uiButton_all;

	public UIButton_Filt uiButton_inst;

	public Transform filtEntryGrid;

	private List<UIButton_Filt> _listFiltButton = new List<UIButton_Filt>();

	private FiltType _type;

	private UI_PopFilter _pop;

	public float Height => NGUIMath.CalculateRelativeWidgetBounds(transform).size.y;

	public FiltType Type => _type;

	public UI_PopFilter Pop => _pop;

	private void Awake()
	{
		_listFiltButton.Add(uiButton_inst);
	}

	private void OnDestroy()
	{
		_pop = null;
		_listFiltButton.Clear();
		_listFiltButton = null;
	}

	public void RefreshData(UI_PopFilter pop, FiltType type)
	{
		_pop = pop;
		_type = type;
		int num = 0;
		switch (_type)
		{
		case FiltType.Star:
			uiLabel_title.text = Localization.Get("UI_Filter_Star");
			num = _pop.StarCount;
			break;
		case FiltType.Seat:
			uiLabel_title.text = Localization.Get("UI_Filter_Seat");
			num = GlobalConfig.SUIT_SEAT_MAX;
			break;
		case FiltType.Suit:
		{
			uiLabel_title.text = Localization.Get("UI_Filter_Group");
			string str = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_OPEN_FILT_SUIT_GROUP);
			if (!string.IsNullOrEmpty(str))
			{
				num = str.Split('|').Length;
			}
			break;
		}
		case FiltType.Trait:
			uiLabel_title.text = Localization.Get("UI_Filter_Trait");
			num = GlobalConfig.CHARACTER_TRAIT_MAX;
			break;
		case FiltType.Element:
			uiLabel_title.text = Localization.Get("UI_Filter_Element");
			num = GlobalConfig.CHARACTER_ELEMENT_MAX;
			break;
		case FiltType.ItemType:
			uiLabel_title.text = Localization.Get("UI_Filter_ItemType");
			num = 3;
			break;
		case FiltType.SuitGroupType:
			uiLabel_title.text = Localization.Get("UI_Filter_SuitGroupType");
			num = 2;
			break;
		case FiltType.Attr:
			uiLabel_title.text = Localization.Get("UI_Filter_Attr");
			num = 7;
			break;
		}
		if (num <= _listFiltButton.Count)
		{
			for (int i = 0; i < _listFiltButton.Count; i++)
			{
				if (i < num)
				{
					_listFiltButton.get_Item(i).InitData(this, i);
					GLMisc.SetActive(_listFiltButton.get_Item(i).gameObject, in_enable: true);
				}
				else
				{
					GLMisc.SetActive(_listFiltButton.get_Item(i).gameObject, in_enable: false);
				}
			}
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				if (j < _listFiltButton.Count)
				{
					_listFiltButton.get_Item(j).InitData(this, j);
					GLMisc.SetActive(_listFiltButton.get_Item(j).gameObject, in_enable: true);
				}
				else
				{
					UIButton_Filt uIButton_Filt = Object.Instantiate(uiButton_inst.gameObject, filtEntryGrid).SafeAddComponent<UIButton_Filt>();
					uIButton_Filt.InitData(this, j);
					_listFiltButton.Add(uIButton_Filt);
				}
			}
		}
		filtEntryGrid.gameObject.SafeAddComponent<UIGrid>().Reposition();
	}

	public void OnClickArrow()
	{
		bool flag = sprite_arrow.flip != UIBasicSprite.Flip.Vertically;
		flag = !flag;
		sprite_arrow.flip = ((!flag) ? UIBasicSprite.Flip.Vertically : UIBasicSprite.Flip.Nothing);
		uiButton_all.gameObject.SetActive(flag);
		filtEntryGrid.gameObject.SetActive(flag);
		_pop.RefreshContentPosition();
	}

	public void OnClickAll()
	{
		_pop.SetFilterAll(_type);
	}

	public void SetSelect(int uid)
	{
		_pop.SetFilter(_type, uid);
	}

	public void RefreshSelect(List<int> listUid)
	{
		string text = "";
		if (listUid == null || listUid.Count == 0)
		{
			GLMisc.SetActive(uiButton_all, "Content/Common/Select", in_enable: true);
			GLMisc.SetActive(uiButton_all, "Content/Common/Unselect", in_enable: false);
			for (int i = 0; i < _listFiltButton.Count; i++)
			{
				_listFiltButton.get_Item(i).RefreshSelect(select: false);
			}
		}
		else
		{
			bool flag = false;
			for (int j = 0; j < _listFiltButton.Count; j++)
			{
				bool flag2 = listUid.Contains(_listFiltButton.get_Item(j).UID);
				_listFiltButton.get_Item(j).RefreshSelect(flag2);
				if (flag2)
				{
					text = ((_type != FiltType.Star) ? (text + " " + _listFiltButton.get_Item(j).GetLocalization()) : (text + " " + _listFiltButton.get_Item(j).UID + "*"));
				}
				flag |= flag2;
			}
			GLMisc.SetActive(uiButton_all, "Content/Common/Select", !flag);
			GLMisc.SetActive(uiButton_all, "Content/Common/Unselect", flag);
		}
		uiLabel_group.text = text;
	}
}
