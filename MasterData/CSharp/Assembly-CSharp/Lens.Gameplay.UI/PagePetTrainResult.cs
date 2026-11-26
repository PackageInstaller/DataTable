using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PagePetTrainResult")]
public class PagePetTrainResult : Page, IEscSystem, IUISystem
{
	protected const string BTN_MASK = "btn_mask";

	protected const string GO_SUCCESS = "go_success";

	protected LButtonBinderWrap<UnityAction> m_btnMask;

	protected GameObjectBinderWrapBool m_goSuccess;

	protected const string IMG_PET01 = "img_pet01";

	protected const string IMG_PET02 = "img_pet02";

	protected const string IMG_PET03 = "img_pet03";

	protected const string MODULE_ATTR_INFO_RT = "moduleAttrInfoRT";

	protected const string ANIMATOR = "animator";

	protected const string MODULE_RESULT_ATTR_RT = "moduleResultAttrRT";

	protected LFrameAnimSpriteImage m_imgPet01;

	protected LFrameAnimSpriteImage m_imgPet02;

	protected LFrameAnimSpriteImage m_imgPet03;

	protected RectTransform m_moduleAttrInfoRT;

	protected Animator m_animator;

	protected RectTransform m_moduleResultAttrRT;

	private const int PetFrameCount = 8;

	private const float FastTriggerMaxElapsedSeconds = 5f;

	private const string PetFirstFrameSuffix = "_1.png";

	private const string PetFramePathSuffix = "_{0}.png";

	private static readonly int FadeInState = Animator.StringToHash("FadeIn");

	private static readonly int FastState = Animator.StringToHash("anim_PagePetTrainResult_Fast");

	private static readonly int FastTrigger = Animator.StringToHash("Fast");

	private ModulePetBoxAttrInfo m_attrInfo;

	private CellPetTrainResultAttr m_resultAttr;

	private Tweener m_tweenTipsSlide;

	private Tweener m_tweenPartnerMove;

	private Tweener m_tweenPartnerFade;

	private Tweener m_tweenTrainMove;

	private Tween m_tweenAutoClose;

	private float m_tipsOriginX;

	private float m_trainOriginX;

	private float m_partnerOriginX;

	private int m_currentFinalValue;

	private bool m_isSuccess;

	private uint m_deltaAttrId;

	private int m_deltaValue;

	private Rewards m_reward;

	private ulong m_trainPetGuid;

	private PagePetTrainResultOptions m_options;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgPet01 = bind.GetComponent<LFrameAnimSpriteImage>("img_pet01");
		m_imgPet02 = bind.GetComponent<LFrameAnimSpriteImage>("img_pet02");
		m_imgPet03 = bind.GetComponent<LFrameAnimSpriteImage>("img_pet03");
		m_moduleAttrInfoRT = bind.GetComponent<RectTransform>("moduleAttrInfoRT");
		m_animator = bind.GetComponent<Animator>("animator");
		m_moduleResultAttrRT = bind.GetComponent<RectTransform>("moduleResultAttrRT");
		m_btnMask = new LButtonBinderWrap<UnityAction>("btn_mask", bind);
		m_goSuccess = new GameObjectBinderWrapBool("go_success", bind);
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		m_options = options as PagePetTrainResultOptions;
	}

	public override void Created()
	{
		m_attrInfo = AddModule<ModulePetBoxAttrInfo, GameObject>(this, m_moduleAttrInfoRT.gameObject);
		m_resultAttr = AddModule<CellPetTrainResultAttr, GameObject>(this, m_moduleResultAttrRT.gameObject);
		m_btnMask.Add = OnBtnMaskClick;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (m_options != null)
		{
			Show(m_options);
		}
	}

	public override void OnClose()
	{
		KillTweens();
		base.OnClose();
	}

	public override void Destroy()
	{
		KillTweens();
		base.Destroy();
	}

	private void SetTrainPetGuid(ulong guid)
	{
		m_trainPetGuid = guid;
	}

	private void SetPartnerPet(PagePetTrainResultOptions options)
	{
		StoreManager.GetStore<PetStore>().GetPet(options.PartnerPetGuid);
	}

	private void Show(PagePetTrainResultOptions options)
	{
		KillTweens();
		SetTrainPetGuid(options.TrainPetGuid);
		m_isSuccess = options.IsSuccess;
		m_deltaAttrId = options.DeltaAttrId;
		m_deltaValue = options.DeltaValue;
		m_reward = options.Reward;
		m_goSuccess.Value = m_isSuccess;
		RefreshPetFrameSprites(options);
		if (m_isSuccess)
		{
			m_attrInfo.SetGuid(m_trainPetGuid);
			m_attrInfo.SetTrainResultPreview(m_deltaAttrId, m_deltaValue, m_options.PreviousLevel, m_options.CurrentLevel);
			RefreshAttrDelta();
		}
		m_animator.ResetTrigger(FastTrigger);
		m_animator.Play(FadeInState, 0, 0f);
	}

	private void RefreshPetFrameSprites(PagePetTrainResultOptions options)
	{
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(options.TrainPetGuid);
		int specialColorParam = pet.GetSpecialColorParam();
		SetPetFrameSprites(m_imgPet01, pet.configId, specialColorParam);
		SetPetFrameSprites(m_imgPet02, options.PartnerConfigId, options.PartnerSpecialColor);
		SetPetFrameSprites(m_imgPet03, pet.configId, specialColorParam);
	}

	private static void SetPetFrameSprites(LFrameAnimSpriteImage image, int petConfigId, int specialColor)
	{
		string pathFormat = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId).GetPetPixelIcon(specialColor).Replace("_1.png", "_{0}.png");
		image.SetSprites(pathFormat, 8);
		image.Play();
	}

	private void ResetVisualState()
	{
	}

	private void RefreshAttrDelta()
	{
		if (m_deltaValue > 0)
		{
			m_currentFinalValue = m_attrInfo.GetAttributeFinalValue(m_deltaAttrId);
			m_resultAttr.SetData(m_deltaAttrId, m_currentFinalValue, m_deltaValue, m_options.PreviousLevel, m_options.CurrentLevel);
		}
	}

	private void PlayTipsSlideAnim()
	{
	}

	private void PlayMergeAnim()
	{
	}

	private void KillTweens()
	{
		if (m_tweenTipsSlide != null)
		{
			m_tweenTipsSlide.Kill();
			m_tweenTipsSlide = null;
		}
		if (m_tweenPartnerMove != null)
		{
			m_tweenPartnerMove.Kill();
			m_tweenPartnerMove = null;
		}
		if (m_tweenPartnerFade != null)
		{
			m_tweenPartnerFade.Kill();
			m_tweenPartnerFade = null;
		}
		if (m_tweenTrainMove != null)
		{
			m_tweenTrainMove.Kill();
			m_tweenTrainMove = null;
		}
		if (m_tweenAutoClose != null)
		{
			m_tweenAutoClose.Kill();
			m_tweenAutoClose = null;
		}
	}

	private void CloseAndShowReward()
	{
		UIManager.Close(name);
		if (m_reward != null)
		{
			WorldHelper.GetRewardData(m_reward, DataConst.tempDropRewardList);
			WorldAdapter.showRewards(DataConst.tempDropRewardList, isFly: false, TDWordsTable.GetValue("notice_soulessenceStore"));
		}
	}

	private void OnBtnMaskClick()
	{
		if (m_animator.IsInTransition(0))
		{
			return;
		}
		UnityEngine.AnimatorStateInfo currentAnimatorStateInfo = m_animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.shortNameHash == FadeInState && currentAnimatorStateInfo.normalizedTime < 1f)
		{
			if (currentAnimatorStateInfo.normalizedTime * currentAnimatorStateInfo.length < 5f)
			{
				m_animator.SetTrigger(FastTrigger);
			}
		}
		else if (currentAnimatorStateInfo.shortNameHash != FastState || !(currentAnimatorStateInfo.normalizedTime < 1f))
		{
			CloseAndShowReward();
		}
	}

	public void OnEsc()
	{
		CloseAndShowReward();
	}
}
