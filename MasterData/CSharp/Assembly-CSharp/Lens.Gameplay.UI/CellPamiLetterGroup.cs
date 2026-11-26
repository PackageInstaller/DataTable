using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPamiLetterGroup : UIModule
{
	private const string TOGGLE_HERO_STORY = "toggle_hero_story";

	private const string BTN_CLICK = "btn_click";

	private const string IMG_HERO = "img_hero";

	private const string IMG_HERO_BG = "img_hero_bg";

	private const string TXT_HERO_NAME = "txt_heroName";

	private const string HERO_NEW = "heroNew";

	private const string HERO_LEVEL = "heroLevel";

	private const string TXT_HERO_LEVEL = "txt_heroLevel";

	private const string IMG_STORY = "img_story";

	private const string TXT_STORY_NAME = "txt_storyName";

	private const string STORY_NEW = "storyNew";

	protected LToggle p_toggleMail;

	protected LButton p_btn;

	protected LImage p_imgHero;

	protected LImage p_imgHeroBg;

	protected LTextMeshProUGUI p_heroName;

	protected RectTransform p_heroNew;

	protected RectTransform p_heroLevel;

	protected LTextMeshProUGUI p_textHeroLevel;

	protected LImage p_imgStory;

	protected LTextMeshProUGUI p_storyName;

	protected RectTransform p_storyNew;

	protected PamiLetterGroup p_letterGroup;

	private static readonly string[] s_heroBgPath = new string[3] { "UI/Atlas/PamiTalk/tex_pamiletter_dec_mailbox_07.png", "UI/Atlas/PamiTalk/tex_pamiletter_dec_mailbox_02.png", "UI/Atlas/PamiTalk/tex_pamiletter_dec_mailbox_06.png" };

	public override void Created()
	{
		p_toggleMail = bind.GetComponent<LToggle>("toggle_hero_story");
		p_btn = bind.GetComponent<LButton>("btn_click");
		p_btn.onClick.AddListener(OnClick);
		p_btn.interactable = true;
		p_imgHero = bind.GetComponent<LImage>("img_hero");
		p_imgHeroBg = bind.GetComponent<LImage>("img_hero_bg");
		p_heroName = bind.GetComponent<LTextMeshProUGUI>("txt_heroName");
		p_heroNew = bind.GetComponent<RectTransform>("heroNew");
		p_heroLevel = bind.GetComponent<RectTransform>("heroLevel");
		p_textHeroLevel = bind.GetComponent<LTextMeshProUGUI>("txt_heroLevel");
		p_imgStory = bind.GetComponent<LImage>("img_story");
		p_storyName = bind.GetComponent<LTextMeshProUGUI>("txt_storyName");
		p_storyNew = bind.GetComponent<RectTransform>("storyNew");
	}

	public override void Destroy()
	{
		p_btn.onClick.RemoveListener(OnClick);
		base.Destroy();
	}

	public void Refresh(PamiLetterGroup letterGroup, bool isFavorUnlocked)
	{
		TDPamiLetterGroup data = TDBaseTable<TDPamiLetterGroupTable, TDPamiLetterGroup, int>.GetData(letterGroup.groupId);
		p_toggleMail.isOn = data.categoryId != 3 || data.heroId != 0;
		p_letterGroup = letterGroup;
		p_heroLevel.gameObject.SetActive(value: false);
		p_textHeroLevel.text = string.Empty;
		bool redDot = letterGroup.redDot;
		if (data.heroId != 0)
		{
			int heroId = data.heroId;
			TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId);
			TDHeroClothing data3 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(heroId);
			if (data3 != null)
			{
				string[] avatarTexture = data3.avatarTexture;
				if (avatarTexture != null && avatarTexture.Length > 2)
				{
					string path = data3.avatarTexture[2];
					p_imgHero.LoadSprite(path);
					if (data2.rarity <= 3)
					{
						p_imgHeroBg.LoadSprite(s_heroBgPath[1]);
					}
					else
					{
						p_imgHeroBg.LoadSprite(s_heroBgPath[2]);
					}
					goto IL_0121;
				}
			}
			p_imgHero.LoadSprite(string.Empty);
			p_imgHeroBg.LoadSprite(string.Empty);
		}
		goto IL_0121;
		IL_0121:
		if (p_toggleMail.isOn)
		{
			p_heroName.text = data.name.value;
		}
		else
		{
			p_storyName.text = data.name.value;
		}
		switch (data.categoryId)
		{
		case 1:
		{
			int heroId2 = data.heroId;
			p_heroNew.gameObject.SetActive(redDot);
			RefreshHeroFavorability(heroId2, isFavorUnlocked);
			break;
		}
		case 2:
		{
			p_heroNew.gameObject.SetActive(redDot);
			LImage lImage2 = p_imgHero;
			string[] avatarTexture = data.icon;
			lImage2.LoadSprite((avatarTexture != null && avatarTexture.Length > 0) ? data.icon[0] : string.Empty);
			p_imgHeroBg.LoadSprite(s_heroBgPath[0]);
			p_heroLevel.gameObject.SetActive(value: false);
			break;
		}
		case 3:
		{
			p_storyNew.gameObject.SetActive(redDot);
			p_heroNew.gameObject.SetActive(redDot);
			LImage lImage = p_imgStory;
			string[] avatarTexture = data.icon;
			lImage.LoadSprite((avatarTexture != null && avatarTexture.Length > 0) ? data.icon[0] : string.Empty);
			if (data.heroId != 0)
			{
				RefreshHeroFavorability(data.heroId, isFavorUnlocked);
			}
			break;
		}
		}
	}

	private void RefreshHeroFavorability(int heroId, bool isFavorUnlocked)
	{
		p_heroLevel.gameObject.SetActive(isFavorUnlocked);
		HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(heroId);
		p_textHeroLevel.text = (heroByConfigId?.favorabilityLevel ?? 0).ToString("D2");
	}

	public void SetInteractable(bool isInteractable)
	{
		p_btn.interactable = isInteractable;
	}

	public void OnClick()
	{
		if (p_letterGroup != null)
		{
			CommonUIOptions<int> commonUIOptions = ClassManager.Get<CommonUIOptions<int>>();
			commonUIOptions.value = p_letterGroup.groupId;
			UIManager.Open<PagePamiMailView>(commonUIOptions);
		}
	}
}
