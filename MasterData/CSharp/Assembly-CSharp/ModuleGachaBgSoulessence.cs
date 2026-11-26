using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI;

public class ModuleGachaBgSoulessence : ModuleGachaBg
{
	protected const string MODULE_SOUL_ESSENCE_CARD = "module_soulEssenceCard";

	protected const string GO_CARD = "go_card";

	protected const string GO_IMG = "go_img";

	protected UIBindingBinderWrap<ModuleSoulEssenceCard> m_moduleSoulEssenceCard;

	protected GameObjectBinderWrapBool m_goCard;

	protected GameObjectBinderWrapBool m_goImg;

	protected const string IMG_UP_ICON_EFF = "img_upIconEff";

	protected const string IMG_DECO_LEFT = "img_DecoLeft";

	protected LRawImage m_imgUpIconEff;

	protected LImage m_imgDecoLeft;

	private const string DEFAULT_DECO_LEFT = "Assets/ResourcesAssets/UI/Texture/GachaBg/tex_gacha_bg_left.png";

	private const string POOL_2002_DECO_LEFT = "Assets/ResourcesAssets/UI/Texture/GachaBg/GachaComFrame/tex_gacha_bg_2002_left.png";

	private const string WHITE_SPRITE = "Assets/ResourcesAssets/UI/Texture/GachaBg/GachaComMaskWhite/tex_gacha_bg_2001_right01__z81.png";

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgUpIconEff = bind.GetComponent<LRawImage>("img_upIconEff");
		m_imgDecoLeft = bind.GetComponent<LImage>("img_DecoLeft");
		m_moduleSoulEssenceCard = new UIBindingBinderWrap<ModuleSoulEssenceCard>("module_soulEssenceCard", bind, this);
		m_goCard = new GameObjectBinderWrapBool("go_card", bind);
		m_goImg = new GameObjectBinderWrapBool("go_img", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleSoulEssenceCard.Dispose();
	}

	protected override string GetWhiteSpritePath(int poolId)
	{
		return "Assets/ResourcesAssets/UI/Texture/GachaBg/GachaComMaskWhite/tex_gacha_bg_2001_right01__z81.png";
	}

	public override void SetData(GachaPoolItem gachaPoolItem)
	{
		int gachaId = gachaPoolItem.tDGacha.gachaId;
		_ = gachaPoolItem.tDGacha.gachaType;
		base.SetData(gachaId);
		m_imgDecoLeft.LoadSprite((gachaId == 2002) ? "Assets/ResourcesAssets/UI/Texture/GachaBg/GachaComFrame/tex_gacha_bg_2002_left.png" : "Assets/ResourcesAssets/UI/Texture/GachaBg/tex_gacha_bg_left.png", isAtlas: false);
		TDGachaPool data = TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetData(gachaId);
		string texturePath = "Assets/ResourcesAssets/UI/Texture/GachaBg/" + $"GachaComBg/tex_gacha_bg_{gachaId}__z81.png";
		m_imgUpIconEff.LoadTexture(texturePath);
		int num = 0;
		if (data != null && data.uP_soulessence_SSR != null && data.uP_soulessence_SSR.Count > 0)
		{
			num = data.uP_soulessence_SSR.get_Item(0).get_Item(1);
		}
		bool flag = num != 0;
		if (flag)
		{
			m_moduleSoulEssenceCard.Value.InitModule(num, isCanRotate: false, ModuleSoulEssenceCardType.None);
		}
		m_goCard.Value = flag;
		m_goImg.Value = !flag;
	}
}
