using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIButton_Filt : MonoBehaviour
{
	private static readonly string FILTER_TYPE_PREFIX = "UI_FilterType_";

	public GameObject uiObj_starNode;

	public GameObject uiObj_commonNode;

	public GameObject uiObj_seatNode;

	public GameObject uiObj_traitNode;

	public GameObject uiObj_suitNode;

	public UILabel uiLabel_text;

	public UI2DSprite[] arrSprite_stars = new UI2DSprite[GlobalConfig.ITEM_RARITY_MAX];

	public UI2DSprite[] arrSprite_seats = new UI2DSprite[GlobalConfig.SUIT_SEAT_MAX];

	public UILabel uiLabel_traitText;

	public UI2DSprite uiSprite_traitIcon;

	public UILabel uILabel_suitText;

	public UI2DSprite uiSprite_suitIcon;

	private int _uid;

	private UICtrl_FilterEntry _entry;

	public int UID => _uid;

	private void OnDestroy()
	{
		_entry = null;
	}

	public void CB_Click()
	{
		if (_entry != null)
		{
			_entry.SetSelect(_uid);
		}
	}

	public void InitData(UICtrl_FilterEntry entry, int uid)
	{
		_entry = entry;
		if (_entry == null || _entry.Pop == null)
		{
			return;
		}
		switch (entry.Type)
		{
		case FiltType.Star:
		{
			_uid = uid + (5 - _entry.Pop.StarCount + 1);
			GLMisc.SetActive(uiObj_starNode, in_enable: true);
			GLMisc.SetActive(uiObj_commonNode, in_enable: false);
			GLMisc.SetActive(uiObj_seatNode, in_enable: false);
			GLMisc.SetActive(uiObj_traitNode, in_enable: false);
			GLMisc.SetActive(uiObj_suitNode, in_enable: false);
			for (int j = 0; j < arrSprite_stars.Length; j++)
			{
				GLMisc.SetActive(arrSprite_stars[j].gameObject, j < _uid);
			}
			UIGrid componentInChildren = uiObj_starNode.GetComponentInChildren<UIGrid>();
			if (componentInChildren != null)
			{
				componentInChildren.Reposition();
			}
			break;
		}
		case FiltType.Seat:
		{
			_uid = uid + 1;
			if (_uid == 4 || _uid == 5)
			{
				_uid--;
			}
			else if (_uid == 3)
			{
				_uid = 5;
			}
			GLMisc.SetActive(uiObj_starNode, in_enable: false);
			GLMisc.SetActive(uiObj_commonNode, in_enable: false);
			GLMisc.SetActive(uiObj_seatNode, in_enable: true);
			GLMisc.SetActive(uiObj_traitNode, in_enable: false);
			GLMisc.SetActive(uiObj_suitNode, in_enable: false);
			for (int i = 0; i < arrSprite_seats.Length; i++)
			{
				GLMisc.SetActive(arrSprite_seats[i].gameObject, i + 1 == _uid);
			}
			break;
		}
		case FiltType.Suit:
		{
			GLMisc.SetActive(uiObj_starNode, in_enable: false);
			GLMisc.SetActive(uiObj_commonNode, in_enable: false);
			GLMisc.SetActive(uiObj_seatNode, in_enable: false);
			GLMisc.SetActive(uiObj_traitNode, in_enable: false);
			GLMisc.SetActive(uiObj_suitNode, in_enable: true);
			string str = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_OPEN_FILT_SUIT_GROUP);
			if (!string.IsNullOrEmpty(str))
			{
				string[] array = str.Split('|');
				if (uid < array.Length && int.TryParse(array[uid], out var result) && Singleton<DataHub>.Get().GetData<GameData_EquipSuitGroup>(result) != null)
				{
					_uid = result;
				}
				else
				{
					_uid = 0;
				}
			}
			GameData_EquipSuitGroup data = Singleton<DataHub>.Get().GetData<GameData_EquipSuitGroup>(_uid);
			if (data != null)
			{
				uiSprite_suitIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitGroup.GetSprite(data.icon + "_icon");
			}
			uILabel_suitText.text = GetLocalization();
			break;
		}
		case FiltType.Trait:
			_uid = uid + 1;
			GLMisc.SetActive(uiObj_starNode, in_enable: false);
			GLMisc.SetActive(uiObj_commonNode, in_enable: false);
			GLMisc.SetActive(uiObj_seatNode, in_enable: false);
			GLMisc.SetActive(uiObj_traitNode, in_enable: true);
			GLMisc.SetActive(uiObj_suitNode, in_enable: false);
			uiLabel_traitText.text = GetLocalization();
			uiSprite_traitIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Core.GetSprite(_entry.Type.ToString() + _uid);
			break;
		case FiltType.Element:
		case FiltType.ItemType:
		case FiltType.Attr:
			_uid = uid + 1;
			GLMisc.SetActive(uiObj_starNode, in_enable: false);
			GLMisc.SetActive(uiObj_commonNode, in_enable: true);
			GLMisc.SetActive(uiObj_seatNode, in_enable: false);
			GLMisc.SetActive(uiObj_traitNode, in_enable: false);
			GLMisc.SetActive(uiObj_suitNode, in_enable: false);
			uiLabel_text.text = GetLocalization();
			break;
		case FiltType.SuitGroupType:
			_uid = uid + 1;
			GLMisc.SetActive(uiObj_starNode, in_enable: false);
			GLMisc.SetActive(uiObj_commonNode, in_enable: true);
			GLMisc.SetActive(uiObj_seatNode, in_enable: false);
			GLMisc.SetActive(uiObj_traitNode, in_enable: false);
			GLMisc.SetActive(uiObj_suitNode, in_enable: false);
			uiLabel_text.text = GetLocalization();
			break;
		}
		RefreshSelect(select: false);
	}

	public string GetLocalization()
	{
		if (_entry.Type == FiltType.Suit && _uid > 0)
		{
			GameData_EquipSuitGroup data = Singleton<DataHub>.Get().GetData<GameData_EquipSuitGroup>(_uid);
			if (data != null)
			{
				return data.name;
			}
			return string.Empty;
		}
		return Localization.Get(FILTER_TYPE_PREFIX + _entry.Type.ToString() + _uid);
	}

	public void RefreshSelect(bool select)
	{
		if (GLMisc.GetActive(uiObj_starNode))
		{
			GLMisc.SetActive(uiObj_starNode.transform, "Select", select);
			GLMisc.SetActive(uiObj_starNode.transform, "Unselect", !select);
		}
		else if (GLMisc.GetActive(uiObj_commonNode))
		{
			GLMisc.SetActive(uiObj_commonNode.transform, "Select", select);
			GLMisc.SetActive(uiObj_commonNode.transform, "Unselect", !select);
		}
		else if (GLMisc.GetActive(uiObj_seatNode))
		{
			GLMisc.SetActive(uiObj_seatNode.transform, "Select", select);
			GLMisc.SetActive(uiObj_seatNode.transform, "Unselect", !select);
		}
		else if (GLMisc.GetActive(uiObj_traitNode))
		{
			GLMisc.SetActive(uiObj_traitNode.transform, "Select", select);
			GLMisc.SetActive(uiObj_traitNode.transform, "Unselect", !select);
			if (select)
			{
				GLMisc.SetColor(uiLabel_traitText, Color.black);
			}
			else
			{
				GLMisc.SetColor(uiLabel_traitText, Color.white);
			}
		}
		else if (GLMisc.GetActive(uiObj_suitNode))
		{
			GLMisc.SetActive(uiObj_suitNode.transform, "Select", select);
			GLMisc.SetActive(uiObj_suitNode.transform, "Unselect", !select);
			if (select)
			{
				GLMisc.SetColor(uILabel_suitText, Color.black);
			}
			else
			{
				GLMisc.SetColor(uILabel_suitText, Color.white);
			}
		}
	}
}
