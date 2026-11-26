using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class moduleTopContent : UIModule
{
	public class moduleTopContentOptions : UIOptions
	{
		public string img_foodBuff;

		public string img_eggAffix;

		public string txt_eggAffix;

		public string img_rarity;

		public int elementEffect;

		public ulong guid;

		public int itemId;

		public double deadTime;

		public bool isExtraGot;

		public override void OnReset()
		{
			base.OnReset();
			img_foodBuff = "";
			img_eggAffix = "";
			txt_eggAffix = "";
			img_rarity = "";
			elementEffect = 0;
			guid = 0uL;
			itemId = 0;
			deadTime = 0.0;
			isExtraGot = false;
		}
	}

	protected const string IMG_FOOD_BUFF = "img_foodBuff";

	protected const string ACTIVE_RARITY = "active_rarity";

	protected const string IMG_RARITY = "img_rarity";

	protected const string ACTIVE_ELEMENT_EFFECT = "active_elementEffect";

	protected const string IMG_ELEMENT_EFFECT = "img_elementEffect";

	protected const string GO_LIMIT = "go_limit";

	protected const string MODULE_LIMIT_TIME = "module_limitTime";

	protected const string IMG_EGG_AFFIX = "img_EggAffix";

	protected const string ACTIVE_EGG_AFFIX = "active_eggAffix";

	protected const string ACTIVE_FOOD_BUFF = "active_foodBuff";

	protected const string TXT_EGG_AFFIX = "txt_EggAffix";

	protected const string ACTIVE_EXT_HARVEST = "active_extHarvest";

	protected LImageBinderWrap<string> m_imgFoodBuff;

	protected GameObjectBinderWrapBool m_activeRarity;

	protected LImageBinderWrap<string> m_imgRarity;

	protected GameObjectBinderWrapBool m_activeElementEffect;

	protected LImageBinderWrap<string> m_imgElementEffect;

	protected GameObjectBinderWrapBool m_goLimit;

	protected UIBindingBinderWrap<moduleLimitTime> m_moduleLimitTime;

	protected LImageBinderWrap<string> m_imgEggAffix;

	protected GameObjectBinderWrapBool m_activeEggAffix;

	protected GameObjectBinderWrapBool m_activeFoodBuff;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEggAffix;

	protected GameObjectBinderWrapBool m_activeExtHarvest;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgFoodBuff = new LImageBinderWrap<string>("img_foodBuff", bind);
		m_activeRarity = new GameObjectBinderWrapBool("active_rarity", bind);
		m_imgRarity = new LImageBinderWrap<string>("img_rarity", bind);
		m_activeElementEffect = new GameObjectBinderWrapBool("active_elementEffect", bind);
		m_imgElementEffect = new LImageBinderWrap<string>("img_elementEffect", bind);
		m_goLimit = new GameObjectBinderWrapBool("go_limit", bind);
		m_moduleLimitTime = new UIBindingBinderWrap<moduleLimitTime>("module_limitTime", bind, this);
		m_imgEggAffix = new LImageBinderWrap<string>("img_EggAffix", bind);
		m_activeEggAffix = new GameObjectBinderWrapBool("active_eggAffix", bind);
		m_activeFoodBuff = new GameObjectBinderWrapBool("active_foodBuff", bind);
		m_txtEggAffix = new LTextMeshProUGUIBinderWrap<string>("txt_EggAffix", bind);
		m_activeExtHarvest = new GameObjectBinderWrapBool("active_extHarvest", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleLimitTime.Dispose();
	}

	public override void Created()
	{
	}

	public void refreshView(moduleTopContentOptions data)
	{
		m_activeFoodBuff.Value = !string.IsNullOrEmpty(data.img_foodBuff);
		m_imgFoodBuff.Value = data.img_foodBuff ?? string.Empty;
		m_activeEggAffix.Value = !string.IsNullOrEmpty(data.img_eggAffix) || !string.IsNullOrEmpty(data.txt_eggAffix);
		m_activeRarity.Value = !string.IsNullOrEmpty(data.img_rarity);
		m_imgRarity.Value = data.img_rarity;
		refreshEleEffect(data.elementEffect);
		if (data.deadTime > 0.0)
		{
			m_goLimit.Value = true;
			moduleLimitTimeOptions moduleLimitTimeOptions2 = ClassManager.Get<moduleLimitTimeOptions>();
			moduleLimitTimeOptions2.deadTime = data.deadTime;
			moduleLimitTimeOptions2.bShowLimitTxt = true;
			moduleLimitTimeOptions2.guid = data.guid;
			moduleLimitTimeOptions2.itemId = data.itemId;
			m_moduleLimitTime.Value.refreshView(moduleLimitTimeOptions2);
		}
		else
		{
			m_goLimit.Value = false;
		}
		m_activeExtHarvest.Value = data.isExtraGot;
	}

	public void refreshEleEffect(int elementEffect)
	{
		m_activeElementEffect.Value = elementEffect > 0;
		switch (elementEffect)
		{
		case 1:
			m_imgElementEffect.Value = "UI/Page/Common/CommonArt/tex_common_icon_tisheng";
			break;
		case 2:
			m_imgElementEffect.Value = "UI/Page/Common/CommonArt/tex_common_icon_xiajiang";
			break;
		}
	}
}
