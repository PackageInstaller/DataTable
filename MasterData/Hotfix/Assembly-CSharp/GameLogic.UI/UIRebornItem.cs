using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIRebornItem : MonoBehaviour
{
	[Header("\ufffd\ufffdɫ\ufffd\ufffdϢ")]
	public UITexture uiTexture_portrait;

	public UILabel uiLabel_level;

	public UI2DSprite uiSprite_trait;

	public UI2DSprite uiSprite_element;

	public UIController uictrl_star;

	public GameObject node_select;

	private bool _alive;

	private bool _select;

	private int _characterId;

	public int CharacterId => _characterId;

	public void InitData(int characterId, int level, bool alive)
	{
		_characterId = characterId;
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(characterId);
		GameData_CharacterPlayer data2 = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(characterId);
		if (data != null)
		{
			RefreshPortrait(data.icon);
			RefreshAlive(alive);
			RefreshElementBg(data.element_type);
			RefreshLevel(level);
			RefreshTrait(data.attackType);
			RefreshRarity(data2.buddyStar);
			RefreshSelect(_select);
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

	public void RefreshAlive(bool alive)
	{
		_alive = alive;
		GLMisc.SetTextureGray(uiTexture_portrait, !_alive);
		GLMisc.SetSpriteGray(gameObject, !_alive);
		node_select.SetActive(_alive);
		RefreshScale();
	}

	public void RefreshElementBg(string element)
	{
		uiSprite_element.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Team.GetSprite(GlobalConfig.ELEMENT_BG + element);
		uiSprite_element.color = CommonColor.GetElementColor(GLMisc.ParseStringToInt(element));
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
		uictrl_star.Switch(rarity);
	}

	public void RefreshSelect(bool select)
	{
		_select = select;
		node_select.SetActive(select);
		RefreshScale();
	}

	public void RefreshScale()
	{
		transform.localScale = ((_alive || _select) ? Vector3.one : new Vector3(0.8f, 0.8f, 1f));
	}

	private void OnClick()
	{
		UI_RogueReborn uI = MonoSingleton<UIMgr>.Get().GetUI<UI_RogueReborn>(Name_UI.UI_RogueReborn);
		if (uI != null && !_select && !_alive)
		{
			GLMisc.PlayAnimation(transform, "UI_RogueReborn_Selected");
			uI.ChangeSelect(CharacterId);
		}
	}

	public void PlayRebornAnim()
	{
		GLMisc.PlayAnimation(transform, "UI_RogueReborn_RebornItem");
	}
}
