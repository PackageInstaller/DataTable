using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI;

public class ModuleGachaBgSoulessenceChoose : ModuleGachaBg
{
	protected const string GO_CARD = "go_card";

	protected const string GO_IMG = "go_img";

	protected const string MODULE_SOUL_ESSENCE_CARD_VARIANT1 = "moduleSoulEssenceCardVariant1";

	protected const string IMG_ROLE1 = "img_Role1";

	protected const string IMG_ROLE2 = "img_Role2";

	protected const string IMG_ROLE3 = "img_Role3";

	protected const string IMG_ROLE4 = "img_Role4";

	protected const string IMG_ROLE5 = "img_Role5";

	protected const string IMG_ROLE6 = "img_Role6";

	protected const string IMG_ROLE7 = "img_Role7";

	protected GameObjectBinderWrapBool m_goCard;

	protected GameObjectBinderWrapBool m_goImg;

	protected UIBindingBinderWrap<ModuleSoulEssenceCard> m_moduleSoulEssenceCardVariant1;

	protected LImageBinderWrap<string> m_imgRole1;

	protected LImageBinderWrap<string> m_imgRole2;

	protected LImageBinderWrap<string> m_imgRole3;

	protected LImageBinderWrap<string> m_imgRole4;

	protected LImageBinderWrap<string> m_imgRole5;

	protected LImageBinderWrap<string> m_imgRole6;

	protected LImageBinderWrap<string> m_imgRole7;

	private static readonly int[] s_soulIds = new int[7] { 10037, 10147, 10083, 10154, 10146, 10076, 10071 };

	private const int DEFAULT_SOUL_ID = 10032;

	private const string SOUL_IMG_PATH = "Assets/ResourcesAssets/UI/Texture/GachaBg/GachaComSpiriton/tex_gacha_soulessense_soul{0}{1}.png";

	public override void BindComponent()
	{
		base.BindComponent();
		m_goCard = new GameObjectBinderWrapBool("go_card", bind);
		m_goImg = new GameObjectBinderWrapBool("go_img", bind);
		m_moduleSoulEssenceCardVariant1 = new UIBindingBinderWrap<ModuleSoulEssenceCard>("moduleSoulEssenceCardVariant1", bind, this);
		m_imgRole1 = new LImageBinderWrap<string>("img_Role1", bind);
		m_imgRole2 = new LImageBinderWrap<string>("img_Role2", bind);
		m_imgRole3 = new LImageBinderWrap<string>("img_Role3", bind);
		m_imgRole4 = new LImageBinderWrap<string>("img_Role4", bind);
		m_imgRole5 = new LImageBinderWrap<string>("img_Role5", bind);
		m_imgRole6 = new LImageBinderWrap<string>("img_Role6", bind);
		m_imgRole7 = new LImageBinderWrap<string>("img_Role7", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleSoulEssenceCardVariant1.Dispose();
	}

	public override void SetData(GachaPoolItem gachaPoolItem)
	{
		int gachaId = gachaPoolItem.tDGacha.gachaId;
		int gachaType = gachaPoolItem.tDGacha.gachaType;
		base.SetData(gachaId);
		TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetData(gachaId);
		int num = 0;
		if (gachaType == 10 && gachaPoolItem.pooInfo != null && gachaPoolItem.pooInfo.gachaPool != null)
		{
			int num2 = (int)((gachaPoolItem.pooInfo.gachaPool.aimedItemIds != null && gachaPoolItem.pooInfo.gachaPool.aimedItemIds.Length != 0) ? gachaPoolItem.pooInfo.gachaPool.aimedItemIds[0] : 0);
			if (num2 != 0)
			{
				num = num2;
			}
		}
		m_moduleSoulEssenceCardVariant1.Value.InitModule((num != 0) ? num : 10032, isCanRotate: false, ModuleSoulEssenceCardType.None);
		RefreshRoleImages(num);
	}

	private void RefreshRoleImages(int selectedId)
	{
		LImageBinderWrap<string>[] array = new LImageBinderWrap<string>[7] { m_imgRole1, m_imgRole2, m_imgRole3, m_imgRole4, m_imgRole5, m_imgRole6, m_imgRole7 };
		for (int i = 0; i < array.Length; i++)
		{
			string arg = ((selectedId != 0 && s_soulIds[i] == selectedId) ? "_default" : "");
			array[i].Value = $"Assets/ResourcesAssets/UI/Texture/GachaBg/GachaComSpiriton/tex_gacha_soulessense_soul{i + 1}{arg}.png";
		}
	}
}
