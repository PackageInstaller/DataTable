using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI;

[CSPage("pageSoulEssencePreview")]
public class pageSoulEssencePreview : Page
{
	protected const string MODULE_HERO_SOUL_ESSENE_CARD = "moduleHeroSoulEsseneCard";

	protected const string MODULE_SOUL_ESSENCE_BASIC_INFO = "moduleSoulEssenceBasicInfo";

	protected const string IMG_BG = "img_bg";

	protected UIBindingBinderWrap<ModuleSoulEssenceCard> m_moduleHeroSoulEsseneCard;

	protected UIBindingBinderWrap<ModuleSoulEssenceInfo> m_moduleSoulEssenceBasicInfo;

	protected LImageBinderWrap<string> m_imgBg;

	private int m_soulEssenceGuid;

	private pageSoulEssencePreviewOptions Option => options as pageSoulEssencePreviewOptions;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleHeroSoulEsseneCard = new UIBindingBinderWrap<ModuleSoulEssenceCard>("moduleHeroSoulEsseneCard", bind, this);
		m_moduleSoulEssenceBasicInfo = new UIBindingBinderWrap<ModuleSoulEssenceInfo>("moduleSoulEssenceBasicInfo", bind, this);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleHeroSoulEsseneCard.Dispose();
		m_moduleSoulEssenceBasicInfo.Dispose();
	}

	public override void Created()
	{
		pageSoulEssencePreviewOptions option = Option;
		if (option != null)
		{
			m_soulEssenceGuid = option.soulEssenceGuid;
		}
		else if (options is LuaUIOptions { table: not null } luaUIOptions && luaUIOptions.table.ContainsKey("soulEssenceGuid"))
		{
			m_soulEssenceGuid = luaUIOptions.Get<int>("soulEssenceGuid");
		}
	}

	public override void OnPreOpen()
	{
	}

	public override void OnOpen()
	{
		m_imgBg.Value = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_soulEssenceGuid).textureBg[0];
		ModuleSoulEssenceBasicInfoOptions moduleSoulEssenceBasicInfoOptions = ClassManager.Get<ModuleSoulEssenceBasicInfoOptions>();
		moduleSoulEssenceBasicInfoOptions.soulEssenceConfigId = m_soulEssenceGuid;
		moduleSoulEssenceBasicInfoOptions.soulEssenceGuid = 0;
		moduleSoulEssenceBasicInfoOptions.isPreview = true;
		moduleSoulEssenceBasicInfoOptions.isMaxPreview = false;
		m_moduleSoulEssenceBasicInfo.Value.InitModule(moduleSoulEssenceBasicInfoOptions);
		m_moduleHeroSoulEsseneCard.Value.InitModule(m_soulEssenceGuid, isCanRotate: true, ModuleSoulEssenceCardType.SoulEssencePreview);
		AudioManager.Play("Play_SFX_System_UI_General_Frame_Open");
		UIManager.pushPopUIRTStack(bcubism: false);
	}

	public override void OnClose()
	{
		UIManager.popUIRTStack();
		OnCloseCallback();
	}
}
