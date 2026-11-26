using System;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageDressUpObtain")]
public class PageDressUpObtain : Page
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_TAG = "txt_tag";

	protected const string TXT_TAG_HERO = "txt_tag_hero";

	protected const string IMG_FASHION = "img_fashion";

	protected const string IMG_FASHION_PET = "img_fashion_pet";

	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected const string ON_CLICK_SHARE = "onClick_share";

	protected const string ON_CLICK_WEAR = "onClick_wear";

	protected const string ACTIVE_SHARE = "active_share";

	protected const string ACTIVE_GO = "active_go";

	protected const string GO_WEAR_GARY = "goWear_gary";

	protected const string TXT_GARY_WEAR = "txt_garyWear";

	protected const string IMG_FULL = "img_full";

	protected const string GO_HERO = "go_hero";

	protected const string GO_KIBO = "go_kibo";

	protected const string GO_DORM = "go_Dorm";

	protected const string M_TAG_ICON = "m_tagIcon";

	protected const string GO_TAG = "go_tag";

	protected const string GO_TAG_HERO = "go_tag_hero";

	protected const string TXT_WEAR = "txt_wear";

	protected const string DESC_COLOR = "descColor";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTagHero;

	protected LImageBinderWrap<string> m_imgFashion;

	protected LImageBinderWrap<string> m_imgFashion_pet;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LButtonBinderWrap<UnityAction> m_onClickShare;

	protected LButtonBinderWrap<UnityAction> m_onClickWear;

	protected GameObjectBinderWrapBool m_activeShare;

	protected GameObjectBinderWrapBool m_activeGo;

	protected GameObjectBinderWrapBool m_goWearGary;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGaryWear;

	protected LImageBinderWrap<string> m_imgFull;

	protected GameObjectBinderWrapBool m_goHero;

	protected GameObjectBinderWrapBool m_goKibo;

	protected GameObjectBinderWrapBool m_goDorm;

	protected LImageBinderWrap<string> m_mTagIcon;

	protected GameObjectBinderWrapBool m_goTag;

	protected GameObjectBinderWrapBool m_goTag_hero;

	protected LTextMeshProUGUIBinderWrap<string> m_txtWear;

	protected LImageBinderWrapColor m_descColor;

	protected const string MIDDLE_ROOT = "middleRoot";

	protected const string M_ANIMATION = "m_animation";

	protected RectTransform m_middleRoot;

	protected Animation m_animation;

	private const string AnimHeroIn = "anim_upobtain_hero";

	private const string AnimHeroOut = "anim_upobtain_hero_out";

	private const string AnimKiboIn = "anim_upobtain_kibo";

	private const string AnimKiboOut = "anim_upobtain_kibo_out";

	private const string AnimDormIn = "anim_upobtain_dorm";

	private const string AnimDormOut = "anim_upobtain_dorm_out";

	private const string TimerCloseOut = "PageDressUpObtain_CloseOut";

	private static readonly Color DescColorHeroKibo = new Color32(51, 52, 55, byte.MaxValue);

	private PageDressUpObtainOptions m_pageOptions;

	private GameObject m_dynamicPortraitGo;

	private uint m_dynamicPortraitLoadId;

	private TimerComponent m_timer;

	private bool m_isClosing;

	public override void BindComponent()
	{
		base.BindComponent();
		m_middleRoot = bind.GetComponent<RectTransform>("middleRoot");
		m_animation = bind.GetComponent<Animation>("m_animation");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtTag = new LTextMeshProUGUIBinderWrap<string>("txt_tag", bind);
		m_txtTagHero = new LTextMeshProUGUIBinderWrap<string>("txt_tag_hero", bind);
		m_imgFashion = new LImageBinderWrap<string>("img_fashion", bind);
		m_imgFashion_pet = new LImageBinderWrap<string>("img_fashion_pet", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_onClickShare = new LButtonBinderWrap<UnityAction>("onClick_share", bind);
		m_onClickWear = new LButtonBinderWrap<UnityAction>("onClick_wear", bind);
		m_activeShare = new GameObjectBinderWrapBool("active_share", bind);
		m_activeGo = new GameObjectBinderWrapBool("active_go", bind);
		m_goWearGary = new GameObjectBinderWrapBool("goWear_gary", bind);
		m_txtGaryWear = new LTextMeshProUGUIBinderWrap<string>("txt_garyWear", bind);
		m_imgFull = new LImageBinderWrap<string>("img_full", bind);
		m_goHero = new GameObjectBinderWrapBool("go_hero", bind);
		m_goKibo = new GameObjectBinderWrapBool("go_kibo", bind);
		m_goDorm = new GameObjectBinderWrapBool("go_Dorm", bind);
		m_mTagIcon = new LImageBinderWrap<string>("m_tagIcon", bind);
		m_goTag = new GameObjectBinderWrapBool("go_tag", bind);
		m_goTag_hero = new GameObjectBinderWrapBool("go_tag_hero", bind);
		m_txtWear = new LTextMeshProUGUIBinderWrap<string>("txt_wear", bind);
		m_descColor = new LImageBinderWrapColor("descColor", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClickClose.Add = OnClickClose;
		m_onClickShare.Add = OnClickShare;
		m_onClickWear.Add = OnClickGo;
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		m_pageOptions = options as PageDressUpObtainOptions;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshPage();
		PlayObtainAnimation(GetObtainAnimName(isOut: false));
		if (m_pageOptions.useFullImage)
		{
			AudioManager.Play("Play_SFX_System_UI_DormShop_Buy");
		}
		else
		{
			AudioManager.Play("Play_SFX_System_UI_Store_Skin_Buy");
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_pageOptions != null)
		{
			EventAdapter<EGuideEvents>.instance.Dispatch(EGuideEvents.OpenDressUpObtain, VarList.Get() < (int)m_pageOptions.resType < m_pageOptions.itemId);
		}
	}

	public override void OnClose()
	{
		m_timer?.RemoveTimer("PageDressUpObtain_CloseOut");
		m_isClosing = false;
		ReleaseDynamicPortrait();
		m_pageOptions?.onClose?.Invoke();
		m_pageOptions = null;
		base.OnClose();
	}

	private void RefreshPage()
	{
		if (m_pageOptions == null)
		{
			UIManager.Close(name);
			return;
		}
		m_txtName.Value = m_pageOptions.itemName;
		if (m_pageOptions.resType == DataConst.ResType.cloth)
		{
			m_txtTagHero.Value = m_pageOptions.tagText;
		}
		else
		{
			m_txtTag.Value = m_pageOptions.tagText;
		}
		RefreshImage();
		m_activeShare.Value = m_pageOptions.showShare;
		string.IsNullOrEmpty(m_pageOptions.tagText);
		bool flag = !string.IsNullOrEmpty(m_pageOptions.wearGrayText);
		m_txtGaryWear.Value = m_pageOptions.wearGrayText;
		m_goWearGary.Value = m_pageOptions.showGo & flag;
		m_activeGo.Value = m_pageOptions.showGo && !flag && m_pageOptions.canGo;
		if (m_pageOptions.resType == DataConst.ResType.vehicle)
		{
			m_txtWear.Value = TDWordsTable.GetValue("Vehicle_Get_Set_Btn");
		}
		else
		{
			m_txtWear.Value = TDWordsTable.GetValue("Clothes_Get_Set_Btn");
		}
	}

	private void RefreshImage()
	{
		ReleaseDynamicPortrait();
		if (m_pageOptions.isDynamicPortrait)
		{
			m_goDorm.Value = false;
			m_goHero.Value = true;
			m_goKibo.Value = false;
			m_descColor.Value = DescColorHeroKibo;
			m_imgFashion.Value = string.Empty;
			LoadDynamicPortrait(m_pageOptions.imagePath);
			RefreshTag();
			return;
		}
		m_goDorm.Value = m_pageOptions.useFullImage;
		m_goHero.Value = !m_pageOptions.useFullImage;
		if (m_pageOptions.useFullImage)
		{
			m_goDorm.Value = true;
			m_goHero.Value = false;
			m_goKibo.Value = false;
			m_descColor.Value = Color.white;
			m_imgFull.Value = m_pageOptions.imagePath;
			RefreshTag();
		}
		else if (m_pageOptions.resType == DataConst.ResType.heroCloth || m_pageOptions.resType == DataConst.ResType.cloth)
		{
			m_goDorm.Value = false;
			m_goHero.Value = true;
			m_goKibo.Value = false;
			m_descColor.Value = DescColorHeroKibo;
			m_imgFashion.Value = m_pageOptions.imagePath;
			RefreshTag();
		}
		else if (m_pageOptions.resType == DataConst.ResType.petSkin || m_pageOptions.resType == DataConst.ResType.vehicle)
		{
			m_goDorm.Value = false;
			m_goHero.Value = false;
			m_goKibo.Value = true;
			m_descColor.Value = DescColorHeroKibo;
			m_imgFashion_pet.Value = m_pageOptions.imagePath;
			RefreshTag();
		}
	}

	private void RefreshTag()
	{
		if (m_pageOptions.useFullImage)
		{
			m_goTag.Value = false;
			m_goTag_hero.Value = false;
		}
		else if (m_pageOptions.resType == DataConst.ResType.heroCloth)
		{
			m_goTag.Value = true;
			m_goTag_hero.Value = false;
			(m_mTagIcon.bindData.obj as LImage)?.LoadSprite("UI/Atlas/HomeProduct/tex_homecommontip_icon_hero.png");
		}
		else if (m_pageOptions.resType == DataConst.ResType.cloth)
		{
			m_goTag.Value = false;
			m_goTag_hero.Value = true;
		}
		else if (m_pageOptions.resType == DataConst.ResType.petSkin)
		{
			m_goTag.Value = true;
			m_goTag_hero.Value = false;
			(m_mTagIcon.bindData.obj as LImage)?.LoadSprite("UI/Atlas/HomeProduct/tex_homecommontip_icon_kibo.png");
		}
		else if (m_pageOptions.resType == DataConst.ResType.vehicle)
		{
			m_goTag.Value = true;
			m_goTag_hero.Value = false;
			TDVehicle data = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(m_pageOptions.itemId);
			(m_mTagIcon.bindData.obj as LImage)?.LoadSprite(data.vehicleShopIcon[0]);
		}
		else
		{
			m_goTag.Value = false;
			m_goTag_hero.Value = false;
		}
	}

	private void LoadDynamicPortrait(string prefabPath)
	{
		if (string.IsNullOrEmpty(prefabPath) || m_middleRoot == null)
		{
			return;
		}
		m_dynamicPortraitLoadId = UIManager.uiLoader.SpawnAsync(prefabPath, (uint uid, GameObject go) =>
		{
			if (!(go == null))
			{
				if (m_dynamicPortraitLoadId != uid)
				{
					PrefabManager.Instance.RecycleByLoader(uid);
				}
				else
				{
					m_dynamicPortraitGo = go;
					RectTransform rectTransform = go.transform as RectTransform;
					if (rectTransform != null)
					{
						rectTransform.anchoredPosition3D = Vector3.zero;
					}
				}
			}
		}, m_middleRoot, defaultActive: true, EAssetOperationModule.UI, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
	}

	private void ReleaseDynamicPortrait()
	{
		if (m_dynamicPortraitGo != null)
		{
			BoundGameObject.Destroy(m_dynamicPortraitGo);
			m_dynamicPortraitGo = null;
		}
		if (m_dynamicPortraitLoadId != 0)
		{
			PrefabManager.Instance.RecycleByLoader(m_dynamicPortraitLoadId);
			m_dynamicPortraitLoadId = 0u;
		}
	}

	private void OnClickClose()
	{
		PlayCloseAnimation(() =>
		{
			UIManager.Close(name);
		});
	}

	private void PlayCloseAnimation(Action closeAction)
	{
		if (closeAction == null || m_isClosing)
		{
			return;
		}
		string obtainAnimName = GetObtainAnimName(isOut: true);
		if (string.IsNullOrEmpty(obtainAnimName) || !PlayObtainAnimation(obtainAnimName))
		{
			closeAction?.Invoke();
			return;
		}
		m_isClosing = true;
		AnimationClip clip = m_animation.GetClip(obtainAnimName);
		float interval = ((clip != null) ? clip.length : 0f);
		if (m_timer == null)
		{
			closeAction?.Invoke();
			return;
		}
		m_timer?.RemoveTimer("PageDressUpObtain_CloseOut");
		m_timer?.AddTimerOnce("PageDressUpObtain_CloseOut", (float _) =>
		{
			closeAction?.Invoke();
		}, interval);
	}

	private string GetObtainAnimName(bool isOut)
	{
		if (m_pageOptions == null)
		{
			return string.Empty;
		}
		if (m_pageOptions.useFullImage)
		{
			if (!isOut)
			{
				return "anim_upobtain_dorm";
			}
			return "anim_upobtain_dorm_out";
		}
		if (m_pageOptions.resType == DataConst.ResType.petSkin || m_pageOptions.resType == DataConst.ResType.vehicle)
		{
			if (!isOut)
			{
				return "anim_upobtain_kibo";
			}
			return "anim_upobtain_kibo_out";
		}
		if (!isOut)
		{
			return "anim_upobtain_hero";
		}
		return "anim_upobtain_hero_out";
	}

	private bool PlayObtainAnimation(string animName)
	{
		if (m_animation == null || string.IsNullOrEmpty(animName))
		{
			return false;
		}
		if (m_animation.GetClip(animName) == null)
		{
			return false;
		}
		m_animation.Stop();
		m_animation.Rewind(animName);
		return m_animation.Play(animName);
	}

	private void OnClickShare()
	{
		m_pageOptions?.onClickShare?.Invoke();
	}

	private void OnClickGo()
	{
		if (m_pageOptions != null && m_pageOptions.canGo && m_pageOptions.onClickGo != null)
		{
			PlayCloseAnimation(m_pageOptions.onClickGo);
		}
	}
}
