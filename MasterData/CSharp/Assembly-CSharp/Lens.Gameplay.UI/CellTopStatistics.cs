using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Tea.Utils;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellTopStatistics : UIModule
{
	public Color playerColor;

	public Color enemyColor;

	public Color colorP1;

	public Color colorP2;

	public Color colorP3;

	public new ModuleBattleStatisticsPet bind;

	public LImage petIcon;

	public LTextMeshProUGUI petName;

	public LTextMeshProUGUI valueText;

	public LSlider valueSlider;

	public LImage img_sliderColor;

	public LImage color_slider;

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
		if (this.bind.isPlayer)
		{
			color_slider.color = playerColor;
		}
		else
		{
			color_slider.color = enemyColor;
		}
		SetPlayerData();
		string text = AzurWorld.heroMgr.AddComma((long)math.floor(this.bind.value));
		valueText.text = text;
		if (this.bind.value == 0f)
		{
			valueSlider.value = 0f;
		}
		else
		{
			valueSlider.value = this.bind.value / this.bind.maxValue;
		}
	}

	public void SetEnemyData()
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData((int)bind.id);
		string text = data.GetPetIcon();
		if (petIcon.spriteName != text)
		{
			petIcon.LoadSprite(text);
		}
		petName.text = data.GetName();
	}

	public void SetPlayerData()
	{
		RefreshPlayerPetInfo(bind);
	}

	public void RefreshSystemPetInfo(ModuleBattleStatisticsPet petInfo)
	{
		string text = TDBaseTable<TDPetTable, TDPet, int>.GetData(TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData((int)petInfo.id).trialPet).GetPetIcon();
		if (petIcon.spriteName != text)
		{
			petIcon.LoadSprite(text);
		}
		petName.text = AzurWorld.KiboDuelSystemMgr.GetPetNameByGuid(petInfo.guid);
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
			petName.text = AzurWorld.KiboDuelSystemMgr.GetPetNameByGuid(petInfo.guid);
		}
		else
		{
			SetEnemyData();
		}
	}

	public void InitUIBinding()
	{
		Dictionary<string, UIBinding.BindConfig> label2BindConfigDic = uiBinding.GetLabel2BindConfigDic();
		petIcon = label2BindConfigDic.Get("petIcon").obj as LImage;
		petName = label2BindConfigDic.Get("petName").obj as LTextMeshProUGUI;
		valueText = label2BindConfigDic.Get("valueText").obj as LTextMeshProUGUI;
		valueSlider = label2BindConfigDic.Get("valueSlider").obj as LSlider;
		img_sliderColor = label2BindConfigDic.Get("img_sliderColor").obj as LImage;
		color_slider = label2BindConfigDic.Get("color_slider").obj as LImage;
		petName.text = "";
		valueText.text = "";
		valueSlider.value = 0f;
		color_slider.color = new Color(1f, 1f, 1f, 1f);
	}
}
