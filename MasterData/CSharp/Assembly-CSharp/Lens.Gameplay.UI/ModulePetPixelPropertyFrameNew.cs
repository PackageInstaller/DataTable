using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class ModulePetPixelPropertyFrameNew : UIModule
{
	private const string ACTIVE_FRAME_IMAGE_PET_USE_ITEM_EFFECT = "active_frameImage_petUseItemEffect";

	private const string TEXTURE_NAME_FRAME_IMAGE_PET_USE_ITEM_EFFECT = "textureName_frameImage_petUseItemEffect";

	private const string FRAME_COUNT_PER_ROW_FRAME_IMAGE_PET_USE_ITEM_EFFECT = "frameCountPerRow_frameImage_petUseItemEffect";

	private const string FRAME_COUNT_PER_COL_FRAME_IMAGE_PET_USE_ITEM_EFFECT = "frameCountPerCol_frameImage_petUseItemEffect";

	private const string FRAME_COUNT_FRAME_IMAGE_PET_USE_ITEM_EFFECT = "frameCount_frameImage_petUseItemEffect";

	private const string FRAME_ANIM_PARAMS_COMPLETE_FRAME_IMAGE_PET_USE_ITEM_EFFECT = "frameAnimParamsComplete_frameImage_petUseItemEffect";

	private const string LIST_FRAME_IMAGE = "list_frameImage";

	private GameObjectBinderWrapBool m_activeFrameImagePetUseItemEffect;

	private LFrameAnimImageBinderWrap<string> m_textureNameFrameImagePetUseItemEffect;

	private LFrameAnimImageBinderWrapInt m_frameCountPerRowFrameImagePetUseItemEffect;

	private LFrameAnimImageBinderWrapInt m_frameCountPerColFrameImagePetUseItemEffect;

	private LFrameAnimImageBinderWrapInt m_frameCountFrameImagePetUseItemEffect;

	private LFrameAnimImageBinderWrapBool m_frameAnimParamsCompleteFrameImagePetUseItemEffect;

	private LListBinderModuleWrap<CellFrameImagePetUseItemEffect> m_listFrameImage;

	private const string FRAME_IMAGE_PET_USE_ITEM_EFFECT = "frameImage_petUseItemEffect";

	private LFrameAnimImage m_frameImagePetUseItemEffect;

	public override void BindComponent()
	{
		base.BindComponent();
		m_frameImagePetUseItemEffect = bind.GetComponent<LFrameAnimImage>("frameImage_petUseItemEffect");
		m_activeFrameImagePetUseItemEffect = new GameObjectBinderWrapBool("active_frameImage_petUseItemEffect", bind);
		m_textureNameFrameImagePetUseItemEffect = new LFrameAnimImageBinderWrap<string>("textureName_frameImage_petUseItemEffect", bind);
		m_frameCountPerRowFrameImagePetUseItemEffect = new LFrameAnimImageBinderWrapInt("frameCountPerRow_frameImage_petUseItemEffect", bind);
		m_frameCountPerColFrameImagePetUseItemEffect = new LFrameAnimImageBinderWrapInt("frameCountPerCol_frameImage_petUseItemEffect", bind);
		m_frameCountFrameImagePetUseItemEffect = new LFrameAnimImageBinderWrapInt("frameCount_frameImage_petUseItemEffect", bind);
		m_frameAnimParamsCompleteFrameImagePetUseItemEffect = new LFrameAnimImageBinderWrapBool("frameAnimParamsComplete_frameImage_petUseItemEffect", bind);
		m_listFrameImage = new LListBinderModuleWrap<CellFrameImagePetUseItemEffect>("list_frameImage", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listFrameImage.Dispose();
	}

	public override void Created()
	{
	}
}
