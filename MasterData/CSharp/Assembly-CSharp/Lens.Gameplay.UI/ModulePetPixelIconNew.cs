using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePetPixelIconNew : UIModule
{
	private const string IMG_BASE = "img_base";

	private const string IMG_BASE_OUTLINE = "img_base_outline";

	private const string SELECT_ROOT = "selectRoot";

	private const string ACTIVE_BASE_SHADOW = "active_baseShadow";

	private const string TEXTURE_NAME_FRAME_IMAGE_BACK_PET_USE_ITEM_EFFECT = "textureName_frameImage_back_petUseItemEffect";

	private const string FRAME_COUNT_PER_ROW_FRAME_IMAGE_BACK_PET_USE_ITEM_EFFECT = "frameCountPerRow_frameImage_back_petUseItemEffect";

	private const string FRAME_COUNT_PER_COL_FRAME_IMAGE_BACK_PET_USE_ITEM_EFFECT = "frameCountPerCol_frameImage_back_petUseItemEffect";

	private const string FRAME_COUNT_FRAME_IMAGE_BACK_PET_USE_ITEM_EFFECT = "frameCount_frameImage_back_petUseItemEffect";

	private const string FRAME_ANIM_PARAMS_COMPLETE_FRAME_IMAGE_BACK_PET_USE_ITEM_EFFECT = "frameAnimParamsComplete_frameImage_back_petUseItemEffect";

	private const string TEXTURE_NAME_FRAME_IMAGE_FRONT_PET_USE_ITEM_EFFECT = "textureName_frameImage_front_petUseItemEffect";

	private const string FRAME_COUNT_PER_ROW_FRAME_IMAGE_FRONT_PET_USE_ITEM_EFFECT = "frameCountPerRow_frameImage_front_petUseItemEffect";

	private const string FRAME_COUNT_PER_COL_FRAME_IMAGE_FRONT_PET_USE_ITEM_EFFECT = "frameCountPerCol_frameImage_front_petUseItemEffect";

	private const string FRAME_COUNT_FRAME_IMAGE_FRONT_PET_USE_ITEM_EFFECT = "frameCount_frameImage_front_petUseItemEffect";

	private const string FRAME_ANIM_PARAMS_COMPLETE_FRAME_IMAGE_FRONT_PET_USE_ITEM_EFFECT = "frameAnimParamsComplete_frameImage_front_petUseItemEffect";

	private const string ACTIVE_FRAME_IMAGE_BACK_PET_USE_ITEM_EFFECT = "active_frameImage_back_petUseItemEffect";

	private const string ACTIVE_FRAME_IMAGE_FRONT_PET_USE_ITEM_EFFECT = "active_frameImage_front_petUseItemEffect";

	private const string ACTIVE_IMG_GLOW_PET_USE_ITEM_EFFECT = "active_img_glow_petUseItemEffect";

	private const string COLOR_BASE = "color_base";

	private const string IMG_TRANS_ACTIVE = "imgTransActive";

	private const string MODULE_PET_FRAME = "modulePetFrame";

	private const string MODULES_PET_FLASH_EFT = "modulesPetFlashEft";

	private const string TOGGLE_PET_FLASH_EFT = "togglePetFlashEft";

	private const string ACTIVE_ANNOY = "active_annoy";

	private LImageBinderWrap<string> m_imgBase;

	private LImageBinderWrap<string> m_imgBaseOutline;

	private GameObjectBinderWrapBool m_selectRoot;

	private GameObjectBinderWrapBool m_activeBaseShadow;

	private LFrameAnimImageBinderWrap<string> m_textureNameFrameImageBackPetUseItemEffect;

	private LFrameAnimImageBinderWrapInt m_frameCountPerRowFrameImageBackPetUseItemEffect;

	private LFrameAnimImageBinderWrapInt m_frameCountPerColFrameImageBackPetUseItemEffect;

	private LFrameAnimImageBinderWrapInt m_frameCountFrameImageBackPetUseItemEffect;

	private LFrameAnimImageBinderWrapBool m_frameAnimParamsCompleteFrameImageBackPetUseItemEffect;

	private LFrameAnimImageBinderWrap<string> m_textureNameFrameImageFrontPetUseItemEffect;

	private LFrameAnimImageBinderWrapInt m_frameCountPerRowFrameImageFrontPetUseItemEffect;

	private LFrameAnimImageBinderWrapInt m_frameCountPerColFrameImageFrontPetUseItemEffect;

	private LFrameAnimImageBinderWrapInt m_frameCountFrameImageFrontPetUseItemEffect;

	private LFrameAnimImageBinderWrapBool m_frameAnimParamsCompleteFrameImageFrontPetUseItemEffect;

	private GameObjectBinderWrapBool m_activeFrameImageBackPetUseItemEffect;

	private GameObjectBinderWrapBool m_activeFrameImageFrontPetUseItemEffect;

	private GameObjectBinderWrapBool m_activeImgGlowPetUseItemEffect;

	private LImageBinderWrapColor m_colorBase;

	private GameObjectBinderWrapBool m_imgTransActive;

	private UIBindingBinderWrap<ModulePetPixelPropertyFrameNew> m_modulePetFrame;

	private LDynamicModuleBinderWrap<string> m_togglePetFlashEft;

	private GameObjectBinderWrapBool m_activeAnnoy;

	private const string IMG_ICON = "img_icon";

	private const string RECT_IMG_ICON = "rect_img_icon";

	private const string RECT_ICON_OUTLINE = "rect_icon_outline";

	private const string IMG_ICON_OUTLINE = "img_icon_outline";

	private const string FRAME_IMAGE_FRONT_PET_USE_ITEM_EFFECT = "frameImage_front_petUseItemEffect";

	private const string IMG_GLOW_PET_USE_ITEM_EFFECT = "img_glow_petUseItemEffect";

	private LFrameAnimSpriteImage m_imgIcon;

	private RectTransform m_rectImgIcon;

	private RectTransform m_rectIconOutline;

	private LFrameAnimSpriteImage m_imgIconOutline;

	private LFrameAnimImage m_frameImageFrontPetUseItemEffect;

	private LFrameAnimSpriteImage m_imgGlowPetUseItemEffect;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = bind.GetComponent<LFrameAnimSpriteImage>("img_icon");
		m_rectImgIcon = bind.GetComponent<RectTransform>("rect_img_icon");
		m_rectIconOutline = bind.GetComponent<RectTransform>("rect_icon_outline");
		m_imgIconOutline = bind.GetComponent<LFrameAnimSpriteImage>("img_icon_outline");
		m_frameImageFrontPetUseItemEffect = bind.GetComponent<LFrameAnimImage>("frameImage_front_petUseItemEffect");
		m_imgGlowPetUseItemEffect = bind.GetComponent<LFrameAnimSpriteImage>("img_glow_petUseItemEffect");
		m_imgBase = new LImageBinderWrap<string>("img_base", bind);
		m_imgBaseOutline = new LImageBinderWrap<string>("img_base_outline", bind);
		m_selectRoot = new GameObjectBinderWrapBool("selectRoot", bind);
		m_activeBaseShadow = new GameObjectBinderWrapBool("active_baseShadow", bind);
		m_textureNameFrameImageBackPetUseItemEffect = new LFrameAnimImageBinderWrap<string>("textureName_frameImage_back_petUseItemEffect", bind);
		m_frameCountPerRowFrameImageBackPetUseItemEffect = new LFrameAnimImageBinderWrapInt("frameCountPerRow_frameImage_back_petUseItemEffect", bind);
		m_frameCountPerColFrameImageBackPetUseItemEffect = new LFrameAnimImageBinderWrapInt("frameCountPerCol_frameImage_back_petUseItemEffect", bind);
		m_frameCountFrameImageBackPetUseItemEffect = new LFrameAnimImageBinderWrapInt("frameCount_frameImage_back_petUseItemEffect", bind);
		m_frameAnimParamsCompleteFrameImageBackPetUseItemEffect = new LFrameAnimImageBinderWrapBool("frameAnimParamsComplete_frameImage_back_petUseItemEffect", bind);
		m_textureNameFrameImageFrontPetUseItemEffect = new LFrameAnimImageBinderWrap<string>("textureName_frameImage_front_petUseItemEffect", bind);
		m_frameCountPerRowFrameImageFrontPetUseItemEffect = new LFrameAnimImageBinderWrapInt("frameCountPerRow_frameImage_front_petUseItemEffect", bind);
		m_frameCountPerColFrameImageFrontPetUseItemEffect = new LFrameAnimImageBinderWrapInt("frameCountPerCol_frameImage_front_petUseItemEffect", bind);
		m_frameCountFrameImageFrontPetUseItemEffect = new LFrameAnimImageBinderWrapInt("frameCount_frameImage_front_petUseItemEffect", bind);
		m_frameAnimParamsCompleteFrameImageFrontPetUseItemEffect = new LFrameAnimImageBinderWrapBool("frameAnimParamsComplete_frameImage_front_petUseItemEffect", bind);
		m_activeFrameImageBackPetUseItemEffect = new GameObjectBinderWrapBool("active_frameImage_back_petUseItemEffect", bind);
		m_activeFrameImageFrontPetUseItemEffect = new GameObjectBinderWrapBool("active_frameImage_front_petUseItemEffect", bind);
		m_activeImgGlowPetUseItemEffect = new GameObjectBinderWrapBool("active_img_glow_petUseItemEffect", bind);
		m_colorBase = new LImageBinderWrapColor("color_base", bind);
		m_imgTransActive = new GameObjectBinderWrapBool("imgTransActive", bind);
		m_modulePetFrame = new UIBindingBinderWrap<ModulePetPixelPropertyFrameNew>("modulePetFrame", bind, this);
		m_togglePetFlashEft = new LDynamicModuleBinderWrap<string>("togglePetFlashEft", bind);
		m_activeAnnoy = new GameObjectBinderWrapBool("active_annoy", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_modulePetFrame.Dispose();
	}

	public override void Created()
	{
	}
}
