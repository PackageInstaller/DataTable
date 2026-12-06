using System;
using System.Collections.Generic;
using App.GameLogic.Controller;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

public class CardAnimDisplay : MonoBehaviour
{
	private Queue<GachaCardInfo> _qCardList = new Queue<GachaCardInfo>();

	public Animation _anim;

	public Transform trans_skip;

	[Header("五星")]
	public Animation _fiveStarAnim;

	public UI2DSprite sprite_career;

	[Header("角色")]
	public UITexture texture_character_name;

	public UITexture texture_character_nameBg;

	public UITexture texture_character_small;

	public UITexture texture_character_big;

	public Transform[] trans_starList = new Transform[5];

	public List<UITexture> texture_rarityBgList = new List<UITexture>();

	public GameObject[] trans_allPage = new GameObject[4];

	[Header("记忆")]
	public UITexture texture_equip;

	public UI2DSprite sprite_equip_rarity;

	public Transform trans_nodeEquip;

	public Transform trans_nodePlayerBig;

	public Transform trans_nodePlayerSmall;

	public Transform trans_nodeBlinds;

	public Transform[] trans_starList_core = new Transform[5];

	[Header("碎片")]
	public GameObject uiObj_piece;

	public GameObject uiObj_piece1;

	public UI2DSprite sprite_piece1;

	public UILabel label_piece1;

	public GameObject uiObj_piece2;

	public UI2DSprite sprite_piece2;

	public UILabel label_piece2;

	private GachaCardInfo _currShowCardInfo;

	private Ctrl_Gacha _ctrlGacha;

	private bool _isAnimEnd;

	public void InitData(List<GachaCardInfo> allCardInfo)
	{
		_ctrlGacha = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Gacha>();
		if (allCardInfo != null)
		{
			for (int i = 0; i < allCardInfo.Count; i++)
			{
				_qCardList.Enqueue(allCardInfo.get_Item(i));
			}
		}
		CardShow();
	}

	public void CardShow()
	{
		GameTimer.ClearOnce("PlayGachaCharacterVoice", ignoreAction: true);
		GLMisc.ClearAnimFinishEvent("Card_Show_Equip");
		GLMisc.ClearAnimFinishEvent("Card_Show_Role_Small");
		MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
		if (_qCardList == null || _qCardList.Count <= 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_AllCardDisplayEnd>()?.Invoke();
			return;
		}
		GLMisc.SetActive(trans_allPage, in_enable: false);
		GLMisc.SetActive(_fiveStarAnim.transform, in_enable: false);
		_currShowCardInfo = _qCardList.Dequeue();
		if (_currShowCardInfo.gameData_Item == null)
		{
			CardShow();
			return;
		}
		_ = _currShowCardInfo.rarity;
		if (_currShowCardInfo.rarity == CardRarity.SSR)
		{
			GLMisc.SetActive(_fiveStarAnim.transform, in_enable: true);
			GLMisc.SetActive(trans_skip, in_enable: false);
			GLMisc.SetActive(uiObj_piece, in_enable: false);
			GLMisc.PlayAnimation(_fiveStarAnim.transform, "UI_GachaInteractionAnim_Show", 1f, PlayShowAnim);
			SetCareer();
		}
		else
		{
			GLMisc.SetActive(trans_skip, in_enable: true);
			PlayShowAnim();
		}
	}

	private void PlayShowAnim()
	{
		CardRarity rarity = _currShowCardInfo.rarity;
		GLMisc.SetActive(uiObj_piece, in_enable: true);
		SetCardInfo(rarity);
		SetTexturePainting(_currShowCardInfo.gameData_Item);
		SetPiece();
		GLMisc.SetActive(_fiveStarAnim.transform, in_enable: false);
		if (_currShowCardInfo.gameData_Item.itemType == 14)
		{
			CharacterDisplay();
		}
		else
		{
			EquipDisplay();
		}
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Sound_UI/UI_Card_Tran");
		}
	}

	private void SetCardInfo(CardRarity rarity)
	{
		Color cardColor = GetCardColor(rarity);
		for (int i = 0; i < texture_rarityBgList.Count; i++)
		{
			if (!(texture_rarityBgList.get_Item(i) == null))
			{
				texture_rarityBgList.get_Item(i).color = cardColor;
			}
		}
		for (int j = 0; j < trans_starList.Length; j++)
		{
			GLMisc.SetActive(trans_starList[j], (int)rarity > j);
			GLMisc.SetActive(trans_starList_core[j], (int)rarity > j);
		}
	}

	private void SetTexturePainting(GameData_Item item)
	{
		if (item.itemType == 14)
		{
			int value = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(item.ID).value;
			GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(value);
			if (data == null)
			{
				return;
			}
			string icon = data.icon;
			GLMisc.SetUITexture(texture_character_name, GLMisc.LoadUITexture(icon, "Gacha/CharacterName"));
			texture_character_name.MakePixelPerfect();
			texture_character_nameBg.width = texture_character_name.width + 156;
			int id = value * 1000 + 100001;
			GameData_Model data2 = Singleton<DataHub>.Get().GetData<GameData_Model>(id);
			if (data2 != null)
			{
				if (!string.IsNullOrEmpty(data2.modelGachaSettingSmall))
				{
					string[] array = data2.modelGachaSettingSmall.Split("|");
					if (array.Length > 1)
					{
						string[] array2 = array[0].Split(";");
						texture_character_small.transform.localPosition = new Vector3(Convert.ToInt32(array2[0]) - 10000, Convert.ToInt32(array2[1]), Convert.ToInt32(array2[2]));
						string[] array3 = array[1].Split(";");
						texture_character_small.width = Convert.ToInt32(array3[0]);
						texture_character_small.height = Convert.ToInt32(array3[1]);
					}
				}
				if (!string.IsNullOrEmpty(data2.modelGachaSettingBig))
				{
					string[] array4 = data2.modelGachaSettingBig.Split("|");
					if (array4.Length > 1)
					{
						string[] array5 = array4[0].Split(";");
						texture_character_big.transform.localPosition = new Vector3(Convert.ToInt32(array5[0]) - 10000, Convert.ToInt32(array5[1]), Convert.ToInt32(array5[2]));
						string[] array6 = array4[1].Split(";");
						texture_character_big.width = Convert.ToInt32(array6[0]);
						texture_character_big.height = Convert.ToInt32(array6[1]);
					}
				}
			}
			GLMisc.SetUITexture(texture_character_small, GLMisc.LoadUITexture(icon, "GachaPainting"));
			GLMisc.SetUITexture(texture_character_big, GLMisc.LoadUITexture(icon, "GachaPainting"));
		}
		else
		{
			GLMisc.SetUITexture(texture_equip, GLMisc.LoadUITexture(item.icon, "WeaponCard"));
		}
	}

	private void SetCareer()
	{
		if (_currShowCardInfo.gameData_Item.itemType == 14)
		{
			GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(_currShowCardInfo.characterId);
			if (data != null)
			{
				GLMisc.SetUI2DSprite(sprite_career, GLMisc.GetTraitSprite(data.attackType));
			}
		}
		else
		{
			GameData_Equip equipDataOfItemCsvId = DataMisc.GetEquipDataOfItemCsvId(_currShowCardInfo.gameData_Item.ID);
			if (equipDataOfItemCsvId != null)
			{
				GLMisc.SetUI2DSprite(sprite_career, GLMisc.GetTraitSprite(equipDataOfItemCsvId.charType));
			}
		}
	}

	private void SetPiece()
	{
		GLMisc.SetActive(uiObj_piece1, in_enable: false);
		GLMisc.SetActive(uiObj_piece2, in_enable: false);
		if (_currShowCardInfo == null)
		{
			return;
		}
		if (_currShowCardInfo.pieceNum > 0)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(_currShowCardInfo.pieceId);
			if (data != null)
			{
				GLMisc.SetActive(uiObj_piece1, in_enable: true);
				GLMisc.SetUI2DSprite_Item(sprite_piece1, data.icon);
				GLMisc.SetText(label_piece1, _currShowCardInfo.pieceNum.ToString());
			}
		}
		if (_currShowCardInfo.protoData != null && _currShowCardInfo.protoData.subItem != null)
		{
			ProtoData_Item subItem = _currShowCardInfo.protoData.subItem;
			if (subItem.Csv != null)
			{
				GLMisc.SetActive(uiObj_piece2, in_enable: true);
				GLMisc.SetUI2DSprite_Item(sprite_piece2, subItem.Csv.icon);
				GLMisc.SetText(label_piece2, subItem.itemNum.ToString());
			}
		}
	}

	public void CharacterDisplay()
	{
		GLMisc.PlayAnimations(_anim.transform, new List<string> { "Card_Show_Blinds", "Card_Show_Role_Big", "Card_Show_Role_Small" }, CallBack_CardDisplayEnd);
		GameTimer.CreateOnce("PlayGachaCharacterVoice", 1f, null, () =>
		{
			if (_currShowCardInfo != null)
			{
				GLMisc.PlayCharacterVoice(_currShowCardInfo.characterId, CharacterVoiceType.GachaFirstGet);
			}
		});
	}

	public void EquipDisplay()
	{
		GLMisc.PlayAnimations(_anim.transform, new List<string> { "Card_Show_Blinds", "Card_Show_Equip" }, CallBack_CardDisplayEnd);
	}

	public void CallBack_ShowGetEquipAnim()
	{
		if (_currShowCardInfo.rarity == CardRarity.SSR)
		{
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Sound_UI/UI_Card_01_G_Get");
			}
		}
		else if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Sound_UI/UI_Card_01_Get");
		}
	}

	public void CallBack_ShowCharacterStarAnim()
	{
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Sound_UI/UI_Card_Star");
		}
	}

	public void CallBack_ShowFiveStarAnim()
	{
		if (_currShowCardInfo.rarity == CardRarity.SSR && MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Sound_UI/UI_Card_Star");
		}
	}

	public void SkipCardDisplay()
	{
		_anim.Stop();
		Queue<GachaCardInfo> val = new Queue<GachaCardInfo>();
		GachaCardInfo[] array = _qCardList.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].rarity == CardRarity.SSR)
			{
				val.Enqueue(array[i]);
			}
		}
		_qCardList = val;
		if (_qCardList.Count > 0)
		{
			CardShow();
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_AllCardDisplayEnd>()?.Invoke();
		}
	}

	public void CallBack_SkipCurrCardDisplay()
	{
		if (_currShowCardInfo != null && (_currShowCardInfo.rarity != CardRarity.SSR || _isAnimEnd))
		{
			_isAnimEnd = false;
			_anim.Stop();
			CardShow();
		}
	}

	public void CallBack_CardDisplayEnd()
	{
		_isAnimEnd = true;
	}

	private Color GetCardColor(CardRarity rarity)
	{
		return rarity switch
		{
			CardRarity.R => CommonColor.C_Card_R, 
			CardRarity.SR => CommonColor.C_Card_SR, 
			CardRarity.SSR => CommonColor.C_Card_SSR, 
			CardRarity.UR => CommonColor.C_Card_UR, 
			_ => Color.white, 
		};
	}
}
