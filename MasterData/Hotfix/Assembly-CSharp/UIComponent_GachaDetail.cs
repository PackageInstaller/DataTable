using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_GachaDetail : UIComponentBase
{
	[Header("抽卡类型")]
	public GameObject uiObj_character;

	public GameObject uiObj_weapon;

	public UI2DSprite uiSprite_pieceIcon;

	public UI2DSprite uiSprite_pieceBg;

	[Header("稀有度")]
	public UILabel uilabel_charRarity;

	public UILabel uilabel_weaponRarity;

	[Header("战斗类型")]
	public Transform[] trans_charTypeList;

	public Transform[] trans_weaponTypeList;

	[Header("图标")]
	public UI2DSprite uiSprite_chaIcon;

	public UI2DSprite uiSprite_weaponIcon;

	public override void Reset()
	{
	}

	public void InitData(int dataIndex, bool isCharacter)
	{
		if (isCharacter)
		{
			GLMisc.SetActive(uiObj_character, in_enable: true);
			GLMisc.SetActive(uiObj_weapon, in_enable: false);
			SetCharacter(dataIndex);
		}
		else
		{
			GLMisc.SetActive(uiObj_character, in_enable: false);
			GLMisc.SetActive(uiObj_weapon, in_enable: true);
			SetWeapon(dataIndex);
		}
	}

	private void SetCharacter(int index)
	{
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(index);
		if (data != null)
		{
			int attackType = data.attackType;
			for (int i = 0; i < trans_charTypeList.Length; i++)
			{
				GLMisc.SetActive(trans_charTypeList[i], i == attackType - 1);
			}
		}
		GameData_ModelAvatar modelAvatarData = DataMisc.GetModelAvatarData(index);
		if (modelAvatarData != null)
		{
			string icon = modelAvatarData.icon;
			GLMisc.SetUI2DSprite_CompPortrait(uiSprite_chaIcon, icon);
		}
		GameData_CharacterPlayer data2 = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(index);
		if (data2 != null)
		{
			GLMisc.SetText(uilabel_charRarity, GLMisc.GetRarityText(data2.buddyStar));
			GLMisc.SetColor(uiSprite_pieceBg, CommonColor.GetRarity(data2.buddyStar));
		}
		if (Singleton<CharacterManager>.Get().GetCharactersByID(index).Count != 0)
		{
			GLMisc.PlayAnimation(uiObj_character.transform, "PieceChange");
		}
	}

	private void SetWeapon(int index)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(index);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(uiSprite_weaponIcon, MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(data.icon));
			GLMisc.SetText(uilabel_weaponRarity, GLMisc.GetRarityText(data.rare));
		}
		GameData_Equip data2 = Singleton<DataHub>.Get().GetData<GameData_Equip>(index);
		if (data2 != null)
		{
			int charType = data2.charType;
			for (int i = 0; i < trans_weaponTypeList.Length; i++)
			{
				GLMisc.SetActive(trans_weaponTypeList[i], charType - 1 == i);
			}
		}
	}

	private Color GetRarityBgColor(int rarity)
	{
		Color result = new Color(173f / 255f, 173f / 255f, 173f / 255f, 8f / 15f);
		switch (rarity)
		{
		case 2:
			result = new Color(67f / 255f, 171f / 255f, 82f / 255f, 8f / 15f);
			break;
		case 3:
			result = new Color(0.2f, 113f / 255f, 185f / 255f, 8f / 15f);
			break;
		case 4:
			result = new Color(128f / 255f, 91f / 255f, 182f / 255f, 8f / 15f);
			break;
		case 5:
			result = new Color(14f / 15f, 189f / 255f, 70f / 255f, 8f / 15f);
			break;
		}
		return result;
	}
}
