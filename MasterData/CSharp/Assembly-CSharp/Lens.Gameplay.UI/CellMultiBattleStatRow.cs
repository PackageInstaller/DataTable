using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellMultiBattleStatRow : UIModule
{
	private LImage m_ImgHeroHead;

	private Texture2D m_HeroTexture;

	private LTextMeshProUGUI m_TxtHeroName;

	private LTextMeshProUGUI m_TxtHeroLevel;

	private LTextMeshProUGUI m_TxtHeroDamage;

	private LTextMeshProUGUI m_TxtHeroShield;

	private LTextMeshProUGUI m_TxtHeroHeal;

	private LSlider m_SliderHeroDamage;

	private LSlider m_SliderHeroShield;

	private LSlider m_SliderHeroHeal;

	private LImage m_ImgHeroElementMain;

	private RectTransform m_GoHeroElementSub;

	private LImage m_ImgHeroElementSub;

	private LImage m_ImgHeroElementSingle;

	private GameObject m_GoKiboSection;

	private GameObject m_GoKiboEmpty;

	private LImage m_ImgKiboHead;

	private LTextMeshProUGUI m_TxtKiboName;

	private LTextMeshProUGUI m_TxtKiboLevel;

	private LTextMeshProUGUI m_TxtKiboDamage;

	private LTextMeshProUGUI m_TxtKiboShield;

	private LTextMeshProUGUI m_TxtKiboHeal;

	private LSlider m_SliderKiboDamage;

	private LSlider m_SliderKiboShield;

	private LSlider m_SliderKiboHeal;

	private LImage m_ImgKiboElementMain;

	private RectTransform m_GoKiboElementSub;

	private LImage m_ImgKiboElementSub;

	private LImage m_ImgKiboElementSingle;

	public override void Created()
	{
		InitStaticUI();
		EnsureLayoutElement();
	}

	public override void Destroy()
	{
		ReleaseHeroTexture();
		ClearStaticUI();
		base.Destroy();
	}

	public void SetData(BattleStatHeroData data, ulong playerId, float totalHeroDamage, float totalHeroShield, float totalHeroHeal, float totalKiboDamage, float totalKiboShield, float totalKiboHeal)
	{
		if (data == null)
		{
			return;
		}
		SetHeroHead(data.HeroId, playerId, data.HeroGuid);
		if (m_TxtHeroName != null)
		{
			m_TxtHeroName.text = data.HeroName ?? string.Empty;
		}
		if (m_TxtHeroLevel != null)
		{
			m_TxtHeroLevel.text = "Lv." + data.HeroLevel;
		}
		SetSingleValue(m_TxtHeroDamage, m_SliderHeroDamage, data.HeroDamage, totalHeroDamage);
		SetSingleValue(m_TxtHeroShield, m_SliderHeroShield, data.HeroShield, totalHeroShield);
		SetSingleValue(m_TxtHeroHeal, m_SliderHeroHeal, data.HeroHeal, totalHeroHeal);
		_ = data.HeroId;
		TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.HeroId);
		if (data2 == null)
		{
			TDHeroInterim data3 = TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetData(data.HeroId);
			if (data3 != null)
			{
				data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data3.GetHeroId());
			}
		}
		int mainElementId = ((data2 != null) ? data2.element : 0);
		int subElementId = ((data2 != null) ? data2.subElement : 0);
		ApplyElement(m_ImgHeroElementMain, m_GoHeroElementSub, m_ImgHeroElementSub, m_ImgHeroElementSingle, mainElementId, subElementId);
		bool hasKibo = data.HasKibo;
		m_GoKiboSection?.SetActive(hasKibo);
		m_GoKiboEmpty?.SetActive(!hasKibo);
		if (hasKibo)
		{
			SetKiboHead(data.KiboId, data.KiboIcon);
			if (m_TxtKiboName != null)
			{
				m_TxtKiboName.text = data.KiboName ?? string.Empty;
			}
			if (m_TxtKiboLevel != null)
			{
				m_TxtKiboLevel.text = "Lv." + data.KiboLevel;
			}
			SetSingleValue(m_TxtKiboDamage, m_SliderKiboDamage, data.KiboDamage, totalKiboDamage);
			SetSingleValue(m_TxtKiboShield, m_SliderKiboShield, data.KiboShield, totalKiboShield);
			SetSingleValue(m_TxtKiboHeal, m_SliderKiboHeal, data.KiboHeal, totalKiboHeal);
			TDPet data4 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.KiboId);
			int mainElementId2 = ((data4 != null && data4.element != null && data4.element.Count > 0) ? data4.element.get_Item(0) : 0);
			int subElementId2 = ((data4 != null && data4.element != null && data4.element.Count > 1) ? data4.element.get_Item(1) : 0);
			ApplyElement(m_ImgKiboElementMain, m_GoKiboElementSub, m_ImgKiboElementSub, m_ImgKiboElementSingle, mainElementId2, subElementId2);
		}
	}

	public void SetHeroHead(int heroId, ulong playerId, ulong heroGuid)
	{
		if (m_ImgHeroHead == null)
		{
			return;
		}
		int intVal = TDGameTable.GetData("AVATAR_HERO_ID").intVal;
		int intVal2 = TDGameTable.GetData("AVATAR_HERO_ID_MALE").intVal;
		if (heroId == intVal || heroId == intVal2)
		{
			m_ImgHeroHead.gameObject.SetActive(value: false);
			StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon(playerId, 5, SetHeroImg, heroId);
			return;
		}
		m_ImgHeroHead.gameObject.SetActive(value: true);
		TDHeroClothing clothingData = GameUtil.GetClothingData(heroGuid, heroId);
		if (clothingData.avatarTexture != null && clothingData.avatarTexture.Length > 2)
		{
			string text = clothingData.avatarTexture[0];
			if (!string.IsNullOrEmpty(text))
			{
				m_ImgHeroHead.LoadSprite(text, isAtlas: false);
			}
		}
	}

	public void ResetValueText()
	{
		if (m_TxtHeroDamage != null)
		{
			m_TxtHeroDamage.text = "0";
		}
		if (m_TxtHeroShield != null)
		{
			m_TxtHeroShield.text = "0";
		}
		if (m_TxtHeroHeal != null)
		{
			m_TxtHeroHeal.text = "0";
		}
		if (m_TxtKiboDamage != null)
		{
			m_TxtKiboDamage.text = "0";
		}
		if (m_TxtKiboShield != null)
		{
			m_TxtKiboShield.text = "0";
		}
		if (m_TxtKiboHeal != null)
		{
			m_TxtKiboHeal.text = "0";
		}
	}

	public void SetKiboHead(int kiboId, string iconPath)
	{
		if (!(m_ImgKiboHead == null) && kiboId > 0 && !string.IsNullOrEmpty(iconPath))
		{
			m_ImgKiboHead.LoadSprite(iconPath);
		}
	}

	private void SetHeroImg(Texture2D texture)
	{
		if (!(texture == null))
		{
			if (m_ImgHeroHead == null)
			{
				PhotoManager.ReleaseTexture(texture);
				return;
			}
			ReleaseHeroTexture();
			Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
			m_ImgHeroHead.SetSprite(sprite);
			m_HeroTexture = texture;
			m_ImgHeroHead.gameObject.SetActive(value: true);
		}
	}

	private void ReleaseHeroTexture()
	{
		if (m_HeroTexture != null)
		{
			PhotoManager.ReleaseTexture(m_HeroTexture);
			m_HeroTexture = null;
		}
	}

	private void EnsureLayoutElement()
	{
		if (gameObject.GetComponent<LayoutElement>() == null)
		{
			gameObject.AddComponent<LayoutElement>();
		}
	}

	private void SetSingleValue(LTextMeshProUGUI txt, LSlider slider, float value, float total)
	{
		if (txt != null)
		{
			txt.text = ((value == 0f) ? "0" : BattleStatFormatter.Format(value));
		}
		if (slider != null)
		{
			slider.interactable = false;
			slider.maxValue = 1f;
			slider.minValue = 0f;
			slider.value = ((total > 0f) ? (value / total) : 0f);
		}
	}

	private void ApplyElement(LImage imgMain, RectTransform goSub, LImage imgSub, LImage imgSingle, int mainElementId, int subElementId)
	{
		bool flag = subElementId > 0;
		TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(mainElementId);
		string iconPath = GetIconPath(data, flag ? elementIconType.main : elementIconType.single);
		imgSingle.gameObject.SetActive(!flag && !string.IsNullOrEmpty(iconPath));
		imgMain.gameObject.SetActive(flag && !string.IsNullOrEmpty(iconPath));
		if (!string.IsNullOrEmpty(iconPath))
		{
			(flag ? imgMain : imgSingle).LoadSprite(iconPath);
		}
		string text = (flag ? GetIconPath(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(subElementId), elementIconType.sub) : null);
		goSub.gameObject.SetActive(!string.IsNullOrEmpty(text));
		if (!string.IsNullOrEmpty(text))
		{
			imgSub.LoadSprite(text);
		}
	}

	private string GetIconPath(TDElementType elementData, elementIconType iconType)
	{
		if (elementData.elementIcon == null || elementData.elementIcon.Length < (int)iconType)
		{
			return null;
		}
		return elementData.elementIcon[(int)(iconType - 1)];
	}

	private void InitStaticUI()
	{
		m_ImgHeroHead = bind.GetComponent<LImage>("img_heroHead");
		m_TxtHeroName = bind.GetComponent<LTextMeshProUGUI>("txt_heroName");
		m_TxtHeroLevel = bind.GetComponent<LTextMeshProUGUI>("txt_heroLevel");
		m_TxtHeroDamage = bind.GetComponent<LTextMeshProUGUI>("txt_heroDamage");
		m_TxtHeroShield = bind.GetComponent<LTextMeshProUGUI>("txt_heroShield");
		m_TxtHeroHeal = bind.GetComponent<LTextMeshProUGUI>("txt_heroHeal");
		m_SliderHeroDamage = bind.GetComponent<LSlider>("slider_heroDamage");
		m_SliderHeroShield = bind.GetComponent<LSlider>("slider_heroShield");
		m_SliderHeroHeal = bind.GetComponent<LSlider>("slider_heroHeal");
		m_ImgHeroElementMain = bind.GetComponent<LImage>("img_heroElementMain");
		m_GoHeroElementSub = bind.GetComponent<RectTransform>("go_heroElementSub");
		m_ImgHeroElementSub = bind.GetComponent<LImage>("img_heroElementSub");
		m_ImgHeroElementSingle = bind.GetComponent<LImage>("img_heroElementSingle");
		m_GoKiboSection = bind.GetComponent<RectTransform>("go_kiboSection")?.gameObject;
		m_GoKiboEmpty = bind.GetComponent<RectTransform>("go_kiboEmpty")?.gameObject;
		m_ImgKiboHead = bind.GetComponent<LImage>("img_kiboHead");
		m_TxtKiboName = bind.GetComponent<LTextMeshProUGUI>("txt_kiboName");
		m_TxtKiboLevel = bind.GetComponent<LTextMeshProUGUI>("txt_kiboLevel");
		m_TxtKiboDamage = bind.GetComponent<LTextMeshProUGUI>("txt_kiboDamage");
		m_TxtKiboShield = bind.GetComponent<LTextMeshProUGUI>("txt_kiboShield");
		m_TxtKiboHeal = bind.GetComponent<LTextMeshProUGUI>("txt_kiboHeal");
		m_SliderKiboDamage = bind.GetComponent<LSlider>("slider_kiboDamage");
		m_SliderKiboShield = bind.GetComponent<LSlider>("slider_kiboShield");
		m_SliderKiboHeal = bind.GetComponent<LSlider>("slider_kiboHeal");
		m_ImgKiboElementMain = bind.GetComponent<LImage>("img_kiboElementMain");
		m_GoKiboElementSub = bind.GetComponent<RectTransform>("go_kiboElementSub");
		m_ImgKiboElementSub = bind.GetComponent<LImage>("img_kiboElementSub");
		m_ImgKiboElementSingle = bind.GetComponent<LImage>("img_kiboElementSingle");
		if (m_TxtHeroName == null)
		{
			MJLog.LogError("CellMultiBattleStatRow miss txt_heroName {0}", gameObject.name);
		}
		if (m_TxtHeroDamage == null)
		{
			MJLog.LogError("CellMultiBattleStatRow miss txt_heroDamage {0}", gameObject.name);
		}
	}

	private void ClearStaticUI()
	{
		m_ImgHeroHead = null;
		m_TxtHeroName = null;
		m_TxtHeroLevel = null;
		m_TxtHeroDamage = null;
		m_TxtHeroShield = null;
		m_TxtHeroHeal = null;
		m_SliderHeroDamage = null;
		m_SliderHeroShield = null;
		m_SliderHeroHeal = null;
		m_ImgHeroElementMain = null;
		m_GoHeroElementSub = null;
		m_ImgHeroElementSub = null;
		m_ImgHeroElementSingle = null;
		m_GoKiboSection = null;
		m_GoKiboEmpty = null;
		m_ImgKiboHead = null;
		m_TxtKiboName = null;
		m_TxtKiboLevel = null;
		m_TxtKiboDamage = null;
		m_TxtKiboShield = null;
		m_TxtKiboHeal = null;
		m_SliderKiboDamage = null;
		m_SliderKiboShield = null;
		m_SliderKiboHeal = null;
		m_ImgKiboElementMain = null;
		m_GoKiboElementSub = null;
		m_ImgKiboElementSub = null;
		m_ImgKiboElementSingle = null;
	}
}
