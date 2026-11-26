using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Tea.Utils;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellTopStatisticsSmall : UIModule
{
	public Color playerColor;

	public Color enemyColor;

	public Color colorP1;

	public Color colorP2;

	public Color colorP3;

	public LImage petIcon;

	public LImage img_sliderColor;

	public LImage color_slider;

	public new ModuleBattleStatisticsPet bind;

	public override void Created()
	{
		InitUIBinding();
	}

	public override void OnOpen()
	{
		string htmlString = "#fe5d5d";
		ColorUtility.TryParseHtmlString("#4d9bff", out var color);
		playerColor = color;
		ColorUtility.TryParseHtmlString(htmlString, out color);
		enemyColor = color;
		ColorUtility.TryParseHtmlString("#384ba0", out var color2);
		ColorUtility.TryParseHtmlString("#9b613f", out var color3);
		ColorUtility.TryParseHtmlString("#00735a", out var color4);
		colorP1 = color2;
		colorP2 = color3;
		colorP3 = color4;
	}

	public void Refresh(ModuleBattleStatisticsPet bind)
	{
		this.bind = bind;
		if (this.bind.isNest)
		{
			RefreshNestPetInfo(this.bind);
		}
		else if (this.bind.isPlayer)
		{
			SetPlayerData();
		}
		else
		{
			SetEnemyData();
		}
	}

	public void SetEnemyData()
	{
		string text = TDBaseTable<TDPetTable, TDPet, int>.GetData((int)bind.id).GetPetIcon();
		if (petIcon.spriteName != text)
		{
			petIcon.LoadSprite(text);
		}
		color_slider.color = enemyColor;
	}

	public void SetPlayerData()
	{
		RefreshPlayerPetInfo(bind);
		color_slider.color = playerColor;
	}

	public void RefreshSystemPetInfo(ModuleBattleStatisticsPet petInfo)
	{
		string text = TDBaseTable<TDPetTable, TDPet, int>.GetData(TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData((int)petInfo.id).trialPet).GetPetIcon();
		if (petIcon.spriteName != text)
		{
			petIcon.LoadSprite(text);
		}
	}

	public void RefreshPlayerPetInfo(ModuleBattleStatisticsPet petInfo)
	{
		ulong guid = petInfo.guid;
		PetData pet = StoreManager.GetStore<KiBoDuelStore>().GetPet(guid);
		if (pet != null)
		{
			string text = TDBaseTable<TDPetTable, TDPet, int>.GetData(pet.configId).GetPetIcon((int)pet.IsSpecialPet());
			if (petIcon.spriteName != text)
			{
				petIcon.LoadSprite(text);
			}
		}
	}

	public void RefreshNestPetInfo(ModuleBattleStatisticsPet petInfo)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petInfo.petConfigId);
		if (data != null)
		{
			string text = data.GetPetIcon(petInfo.special);
			if (petIcon.spriteName != text)
			{
				petIcon.LoadSprite(text);
			}
		}
		Color color = default;
		if (petInfo.nestPos == 1)
		{
			color = colorP1;
		}
		else if (petInfo.nestPos == 2)
		{
			color = colorP2;
		}
		else if (petInfo.nestPos == 3)
		{
			color = colorP3;
		}
		color_slider.color = color;
	}

	public void InitUIBinding()
	{
		Dictionary<string, UIBinding.BindConfig> label2BindConfigDic = uiBinding.GetLabel2BindConfigDic();
		petIcon = label2BindConfigDic.Get("petIcon").obj as LImage;
		img_sliderColor = label2BindConfigDic.Get("img_sliderColor").obj as LImage;
		color_slider = label2BindConfigDic.Get("color_slider").obj as LImage;
		color_slider.color = default;
	}
}
