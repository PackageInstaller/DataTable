using System;
using App.GameLogic.Controller;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using Unity.Mathematics;
using UnityEngine;

public class UIComponent_Gacha : UIComponentBase
{
	[Header("角色")]
	public GameObject uiObj_character;

	public UITexture texture_character;

	[Header("武器")]
	public GameObject uiObj_weapon;

	public UITexture texture_weapon;

	public UI2DSprite sprite_weapon;

	[Header("碎片")]
	public GameObject uiObj_piece;

	public UI2DSprite sprite_peice;

	public UILabel label_peiceNum;

	public DEffect_Letter effect_peice;

	[Header("货币")]
	public GameObject uiObj_coin;

	public UI2DSprite sprite_coin;

	public UILabel label_coin;

	public DEffect_Letter effect_coin;

	[Header("稀有度")]
	public UI2DSprite sprite_rarity;

	[Header("是否新卡")]
	public GameObject uiObj_new;

	[Header("动画")]
	public Transform trans_glow;

	public UITexture sprite_glow;

	public Transform trans_ssr;

	public Animation _anim;

	public Transform trans_sr;

	private GachaCardInfo _gachaCardInfo;

	private int _coinNum;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		if (_gachaCardInfo != null && _gachaCardInfo.protoData != null && _gachaCardInfo.gameData_Item != null)
		{
			if (_gachaCardInfo.gameData_Item.itemType == 14)
			{
				CommonUI.ShowCatalogCharacterView(_gachaCardInfo.characterId);
			}
			else
			{
				CommonUI.ShowCommonItemTips(_gachaCardInfo.gameData_Item);
			}
		}
	}

	public void InitData(GachaCardInfo gachaCardInfo)
	{
		if (gachaCardInfo != null && gachaCardInfo.protoData != null && gachaCardInfo.gameData_Item != null)
		{
			_gachaCardInfo = gachaCardInfo;
			if (gachaCardInfo.gameData_Item.itemType == 14)
			{
				GLMisc.SetActive(uiObj_character, in_enable: true);
				GLMisc.SetActive(uiObj_weapon, in_enable: false);
				SetCharacter(gachaCardInfo.characterId, gachaCardInfo.pieceId, gachaCardInfo.pieceNum);
			}
			else
			{
				GLMisc.SetActive(uiObj_character, in_enable: false);
				GLMisc.SetActive(uiObj_weapon, in_enable: true);
				SetWeapon(gachaCardInfo.gameData_Item.ID);
			}
			SetNewTag(gachaCardInfo.isNew);
			SetRarityBg((int)gachaCardInfo.rarity);
			SetCoin();
			GLMisc.SetActive(trans_ssr, in_enable: false);
			GLMisc.SetActive(trans_glow, in_enable: false);
			GLMisc.SetActive(trans_sr, in_enable: false);
		}
	}

	private void SetCharacter(int characterId, int itemId = -1, int itemNum = 0)
	{
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(characterId);
		if (data != null)
		{
			GLMisc.SetUITexture(texture_character, GLMisc.LoadUITexture(data.icon, "GachaItemIcon/Character"));
		}
		SetPiece(itemId, itemNum);
	}

	private void SetPiece(int itemId, int itemNum)
	{
		GLMisc.SetActive(uiObj_piece, in_enable: false);
		if (itemNum <= 0)
		{
			return;
		}
		GLMisc.PlayAnimation(uiObj_character.transform, "PieceChange");
		if (itemNum > 0)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemId);
			if (data != null)
			{
				GLMisc.SetActive(uiObj_piece, in_enable: true);
				GLMisc.SetUI2DSprite(sprite_peice, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon));
				GLMisc.SetText(label_peiceNum, itemNum.ToString());
			}
		}
	}

	private void SetWeapon(int index)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(index);
		if (data != null)
		{
			GLMisc.SetUITexture(texture_weapon, GLMisc.LoadUITexture(data.icon, "GachaItemIcon/Weapon"));
			GLMisc.SetUI2DSprite_WeaponIcon(sprite_weapon, data.icon);
		}
	}

	private void SetRarityBg(int rarity)
	{
		GLMisc.SetColor(sprite_rarity, CommonColor.GetRarity(rarity));
	}

	private void SetNewTag(bool isShow)
	{
		GLMisc.SetActive(uiObj_new, isShow);
	}

	private void SetCoin()
	{
		GLMisc.SetActive(uiObj_coin, in_enable: false);
		if (_gachaCardInfo == null || _gachaCardInfo.protoData == null || _gachaCardInfo.protoData.subItem == null)
		{
			return;
		}
		int cItemId = _gachaCardInfo.protoData.subItem.cItemId;
		_coinNum = _gachaCardInfo.protoData.subItem.itemNum;
		if (_coinNum > 0)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
			if (data != null)
			{
				GLMisc.SetActive(uiObj_coin, in_enable: true);
				GLMisc.SetUI2DSprite_Item(sprite_coin, data.icon);
				GLMisc.SetText(label_coin, _coinNum.ToString());
			}
		}
	}

	public void PlayRarityAnim()
	{
		if (_gachaCardInfo != null)
		{
			switch ((int)_gachaCardInfo.rarity)
			{
			case 3:
				GLMisc.SetActive(trans_ssr, in_enable: false);
				GLMisc.SetActive(trans_sr, in_enable: false);
				break;
			case 4:
				GLMisc.SetActive(trans_ssr, in_enable: false);
				GLMisc.SetActive(trans_sr, in_enable: true);
				break;
			case 5:
				GLMisc.SetActive(trans_ssr, in_enable: true);
				GLMisc.SetActive(trans_sr, in_enable: false);
				break;
			}
		}
	}

	public void PlayPieceAnim()
	{
		if (_gachaCardInfo != null && _gachaCardInfo.coinNum > 0)
		{
			effect_peice.Begin((float)_gachaCardInfo.pieceNum, (float)math.max(_gachaCardInfo.pieceNum - _gachaCardInfo.pieceChangeNum, 0), 1f, 0.04f, (Action<float>)null, (Action)null);
			effect_coin.Begin((float)_coinNum, (float)(_coinNum + _gachaCardInfo.pieceChangeNum * _gachaCardInfo.coinRateValue), 1f, 0.04f, (Action<float>)null, (Action)null);
		}
	}

	public void OnClick()
	{
		if (_gachaCardInfo.gameData_Item.itemType == 14)
		{
			CommonUI.ShowCatalogCharacterView(_gachaCardInfo.characterId);
		}
	}
}
