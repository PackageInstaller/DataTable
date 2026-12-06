using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_teammate : MonoBehaviour
{
	[Header("角色面板")]
	public UIWidget uiWidget_mate;

	public UIWidget uiWidget_empty;

	public GameObject uiObj_forbid;

	public GameObject uiObj_valid;

	[Header("角色信息")]
	public UITexture uiTexture_portrait;

	public UITexture uiTexture_portraitBg;

	public UILabel uiLabel_level;

	public UI2DSprite uiSprite_trait;

	public UI2DSprite uiSprite_element;

	public UI2DSprite[] arrSprite_star = new UI2DSprite[GlobalConfig.ITEM_RARITY_MAX];

	[Header("角色状态")]
	public GameObject uiObj_assign;

	public GameObject uiObj_option;

	[Header("元素克制")]
	public GameObject uiObj_adapt;

	public GameObject[] arrObj_weak = new GameObject[4];

	public GameObject[] arrObj_weakAdd = new GameObject[4];

	public Animation uiAnim_adapt;

	private bool _adapted;

	private Buddy _buddy;

	public bool IsLocked
	{
		get
		{
			if (!GLMisc.GetActive(uiObj_assign))
			{
				return GLMisc.GetActive(uiObj_forbid);
			}
			return true;
		}
	}

	public Buddy Buddy => _buddy;

	public void RefreshData(CompTeammateData data, bool adapted)
	{
		_adapted = adapted;
		if (data.Valid())
		{
			_buddy = data.buddy;
			RefreshPortrait(data.portrait);
			RefreshElementBg(data.buddy.ElementType);
			RefreshLevel(data.buddy.Level);
			RefreshTrait(data.buddy.Trait);
			RefreshRarity(data.buddy.Stars);
			RefreshBg(data.buddy.Stars);
			uiWidget_empty.alpha = 0f;
			uiWidget_mate.alpha = 1f;
			GLMisc.SetActive(uiObj_assign, data.state == TeammateState.Special || data.state == TeammateState.Static);
			GLMisc.SetActive(uiObj_forbid, data.state == TeammateState.Lock);
			GLMisc.SetActive(uiObj_valid, data.state == TeammateState.Common);
			GLMisc.SetActive(uiObj_option, _buddy.IsVirtual && !GLMisc.GetActive(uiObj_assign));
		}
		else
		{
			_buddy = null;
			RefreshPortrait(null);
			uiWidget_empty.alpha = 1f;
			uiWidget_mate.alpha = 0f;
			GLMisc.SetActive(uiObj_forbid, data.state == TeammateState.Lock);
			GLMisc.SetActive(uiObj_valid, data.state == TeammateState.Common);
			GLMisc.SetActive(uiObj_assign, in_enable: false);
			GLMisc.SetActive(uiObj_option, in_enable: false);
		}
	}

	public void RefreshPortrait(string portrait)
	{
		if (portrait != null)
		{
			uiTexture_portrait.mainTexture = GLMisc.LoadUITexture(portrait, "Team");
		}
		else
		{
			uiTexture_portrait.mainTexture = null;
		}
	}

	public void RefreshElementBg(string element)
	{
		int num = GLMisc.ParseStringToInt(element);
		uiSprite_element.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Team.GetSprite(GlobalConfig.ELEMENT_BG + element);
		uiSprite_element.color = CommonColor.GetElementColor(num);
		int num2 = num - 1;
		for (int i = 0; i < arrObj_weak.Length; i++)
		{
			GLMisc.SetActive(arrObj_weak[i], i == num2);
			GLMisc.SetActive(arrObj_weakAdd[i], i == num2);
		}
	}

	public void RefreshLevel(int level)
	{
		if (!(uiLabel_level == null))
		{
			uiLabel_level.text = level.ToString();
		}
	}

	public void RefreshTrait(int trait)
	{
		if (!(uiSprite_trait == null))
		{
			uiSprite_trait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Team.GetSprite(GlobalConfig.CHARACTER_SMALL_SOUL_ICON + trait);
		}
	}

	public void RefreshRarity(int rarity)
	{
		for (int i = 0; i < arrSprite_star.Length; i++)
		{
			GLMisc.SetActive(arrSprite_star[i].gameObject, i < rarity);
		}
	}

	public void RefreshBg(int rarity)
	{
		GLMisc.SetUITexture(uiTexture_portraitBg, GLMisc.LoadUITexture("RarityBg" + rarity, "Team"));
	}

	public void RefreshAdapt()
	{
		GLMisc.SetActive(uiObj_adapt, in_enable: false);
		GLMisc.SetActive(uiSprite_element.gameObject, in_enable: true);
	}
}
