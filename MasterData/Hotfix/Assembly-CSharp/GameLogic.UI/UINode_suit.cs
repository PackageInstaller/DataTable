using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_suit : MonoBehaviour
{
	private static readonly float _STAR_OFSSET_X = 8f;

	public GameObject uiObj_wear;

	public GameObject uiObj_empty;

	public UI2DSprite uiSprite_rarity;

	public UI2DSprite uiSprite_rarityMask;

	public UI2DSprite uiSprite_suit;

	public UILabel uiLevel_level;

	public GameObject uiObj_select;

	public Transform uiTrans_stars;

	public UI2DSprite[] arrSprite_star = new UI2DSprite[GlobalConfig.ITEM_RARITY_MAX];

	public ParticleSystem ps_activeGroup;

	private CompSuitData _data;

	private int _seat;

	private UIPage_EquipSuit _page;

	private int _select = -1;

	public void CB_Click()
	{
		if (!(_page == null))
		{
			_page.ClickSlot(_seat);
		}
	}

	public void RefreshSuitSlot(CompSuitData suitsData, int seat, UIPage_EquipSuit page)
	{
		if (suitsData.Valid())
		{
			GLMisc.SetActive(uiObj_wear, in_enable: true);
			GLMisc.SetActive(uiObj_empty, in_enable: false);
			uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + suitsData.Rarity);
			uiSprite_suit.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(suitsData.Item.icon);
			if (suitsData.Level != null)
			{
				uiLevel_level.text = "+" + Mathf.Max(0, suitsData.Proto.level - 1);
			}
			for (int i = 0; i < arrSprite_star.Length; i++)
			{
				GLMisc.SetActive(arrSprite_star[i].gameObject, i < suitsData.Rarity);
			}
			Vector3 localPosition = uiTrans_stars.localPosition;
			localPosition.x = _STAR_OFSSET_X * (float)(GlobalConfig.ITEM_RARITY_MAX - suitsData.Rarity);
			uiTrans_stars.localPosition = localPosition;
		}
		else
		{
			GLMisc.SetActive(uiObj_wear, in_enable: false);
			GLMisc.SetActive(uiObj_empty, in_enable: true);
			uiSprite_rarity.sprite2D = null;
			uiSprite_suit.sprite2D = null;
		}
		_data = suitsData;
		_seat = seat;
		_page = page;
		RefreshSuitRed(seat);
		RefreshSelect(_select);
	}

	public void RefreshSelect(int seat)
	{
		_select = seat;
		if (_seat == _select)
		{
			if (_data.Valid())
			{
				uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG_SELECT + _data.Rarity);
				uiSprite_rarityMask.color = CommonColor.C_FFFFFF;
			}
			GLMisc.SetActive(uiObj_select, in_enable: true);
		}
		else
		{
			if (_data.Valid())
			{
				uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + _data.Rarity);
				uiSprite_rarityMask.color = CommonColor.GetRarity(_data.Rarity);
			}
			GLMisc.SetActive(uiObj_select, in_enable: false);
		}
	}

	public void ActiveGroup()
	{
		if (ps_activeGroup != null)
		{
			ps_activeGroup.Stop();
			ps_activeGroup.Play();
		}
	}

	public void RefreshSuitRed(int seat)
	{
		if (!(_page == null))
		{
			int item = MonoSingleton<Ctrl_Growup>.Get().GetCurrentBuddy().Item1;
			bool active = Singleton<RedManager>.Get().CheckCharacterSuitPosCanReplaceRed(item, seat);
			GLMisc.SetRedPoint(transform, active, 65, 65);
			_page.RefreshSuitRed();
		}
	}
}
