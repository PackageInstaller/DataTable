using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WishBannerUICtrl : BaseBannerUICtrl
{
	private ConfigDataCardPoolInfo m_Cfg;

	public Action ActionOnWishStateUpdate;

	public Action<int> ActionOnCardPoolShouldRefresh;

	public WishBannerSelectPanelUICtrl mWishSelectCtrl;

	public GameObject mNameObjPrefab1;

	public GameObject mNameObjPrefab2;

	private Sprite m_initTitleSprite;

	private float m_orginalScale = 1f;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_wishBannerState;

	[AutoBind("./ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnResetWish;

	[AutoBind("./TimeImage/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTime;

	[AutoBind("./CharDummy1/Mask/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap1;

	[AutoBind("./CharDummy1/Mask", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroMask1;

	[AutoBind("./CharDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroWrapRoot1;

	[AutoBind("./CharDummy1/Mask/Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticheroWrap1;

	[AutoBind("./CharNameGroup1/NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_goName1;

	[AutoBind("./CharDummy2/Mask/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap2;

	[AutoBind("./CharDummy2/Mask", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroMask2;

	[AutoBind("./CharDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroWrapRoot2;

	[AutoBind("./CharDummy2/Mask/Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticheroWrap2;

	[AutoBind("./CharNameGroup2/NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_goName2;

	[AutoBind("./CharNameGroup1/JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgJobBk1;

	[AutoBind("./CharNameGroup1/JobImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgJob1;

	[AutoBind("./CharNameGroup2/JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgJobBk2;

	[AutoBind("./CharNameGroup2/JobImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgJob2;

	[AutoBind("./MiddleImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_wishTitleOrigin;

	[AutoBind("./MiddleImageFire", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_wishTitleReplace;

	[AutoBind("./DescGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtWishDesc;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnResetWish.AddClickListener(OnResetWish);
		m_orginalScale = Mathf.Abs(m_heroWrap1.transform.localScale.x);
		m_heroWrap1.Init(m_staticheroWrap1);
		m_heroWrap2.Init(m_staticheroWrap2);
		m_initTitleSprite = m_wishTitleOrigin.sprite;
	}

	public void Show(ConfigDataCardPoolInfo _1)
	{
		if (m_txtTime != null)
		{
			ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
			DateTime dateTime = playerContext.GamePlayer._0024zWD(_1.ID);
			DateTime dateTime2 = playerContext.GamePlayer._0024YWD(_1.ID);
			if (dateTime != DateTime.MinValue && dateTime2 != DateTime.MinValue && dateTime != DateTime.MaxValue && dateTime2 != DateTime.MaxValue)
			{
				m_txtTime.text = $"{UIUtility.DateTimeToStringNoYear(dateTime2)}-{UIUtility.DateTimeToStringNoYear(dateTime)}";
			}
			else
			{
				m_txtTime.text = "";
			}
		}
		m_Cfg = _1;
		UpdateUIState();
	}

	public static int ConverCardItemToHeroID(int _1)
	{
		ConfigDataCardItemsInfo configDataCardItemsInfo = ConfigDataLoader.Instance.GetConfigDataCardItemsInfo(_1);
		if (configDataCardItemsInfo == null || configDataCardItemsInfo.CardItems.Count == 0)
		{
			return -1;
		}
		if (configDataCardItemsInfo.CardItems.get_Item(0).ItemType != ItemType.ItemType_Character)
		{
			return -1;
		}
		return configDataCardItemsInfo.CardItems.get_Item(0).ItemId;
	}

	public void UpdateUIState()
	{
		List<int> list = new List<int>();
		CardPoolInfo cardPoolInfo = PlayerContext.GamePlayer._0024axD(m_Cfg.ID);
		if (cardPoolInfo == null)
		{
			Debug.LogError("cardpoolinfo is null: " + m_Cfg.ID);
			return;
		}
		list.AddRange(cardPoolInfo._0024QKb());
		if (list.Count == m_Cfg.CustomCount)
		{
			mWishSelectCtrl.Show(_1: false);
			m_wishTitleReplace.SetActiveSafely(_1: false);
			Sprite sprite = (string.IsNullOrEmpty(cardPoolInfo.Config.WishPoolTitle) ? m_initTitleSprite : AssetUtility.GetSprite(cardPoolInfo.Config.WishPoolTitle));
			Vector3 vector = ((sprite != null) ? sprite.bounds.size : Vector3.one);
			m_wishTitleOrigin.SetSpriteSafely(sprite);
			if (m_wishTitleOrigin != null)
			{
				RectTransform component = m_wishTitleOrigin.GetComponent<RectTransform>();
				Vector2 sizeDelta = component.sizeDelta;
				sizeDelta.x = sizeDelta.y * vector.x / vector.y;
				component.sizeDelta = sizeDelta;
			}
			m_uiStateCtrl.SetToUIStateExtra("Show");
			if (list.Count > 0)
			{
				ConfigDataCharacterShowInfo characterShowInfo = ShowCharacter(ConverCardItemToHeroID(list.get_Item(0)), m_imgJobBk1, m_imgJob1, m_heroWrap1, m_goName1, ref mNameObjPrefab1).GetCharacterShowInfo();
				if (characterShowInfo != null)
				{
					m_heroWrap1.transform.localScale = new Vector3(m_orginalScale * (float)(-characterShowInfo.WishCardSpineScale) / 100f, m_orginalScale * (float)characterShowInfo.WishCardSpineScale / 100f, 1f);
					m_heroWrap1.transform.localPosition = new Vector3(-1f * m_heroMask1.transform.localPosition.x + characterShowInfo.WishCardSpineBiasX, -1f * m_heroMask1.transform.localPosition.y + characterShowInfo.WishCardSpineBiasY, 0f);
				}
				else
				{
					m_heroWrap1.transform.localScale = new Vector3(-1f, 1f, 1f);
					m_heroWrap1.transform.localPosition = Vector3.zero;
				}
			}
			if (list.Count > 1)
			{
				ConfigDataCharacterShowInfo characterShowInfo2 = ShowCharacter(ConverCardItemToHeroID(list.get_Item(1)), m_imgJobBk2, m_imgJob2, m_heroWrap2, m_goName2, ref mNameObjPrefab2).GetCharacterShowInfo();
				if (characterShowInfo2 != null)
				{
					m_heroWrap2.transform.localScale = new Vector3(m_orginalScale * (float)characterShowInfo2.WishCardSpineScale / 100f, m_orginalScale * (float)characterShowInfo2.WishCardSpineScale / 100f, 1f);
					m_heroWrap2.transform.localPosition = new Vector3(-1f * m_heroMask2.transform.localPosition.x + characterShowInfo2.WishCardSpineBiasX, -1f * m_heroMask2.transform.localPosition.y + characterShowInfo2.WishCardSpineBiasY, 0f);
				}
				else
				{
					m_heroWrap2.transform.localScale = Vector3.one;
					m_heroWrap2.transform.localPosition = Vector3.zero;
				}
			}
			UpdateWishDescText(list);
			m_btnResetWish.SetActiveSafely((m_Cfg.CustomResetTimes >= 0 && cardPoolInfo._0024tKb() < m_Cfg.CustomResetTimes) || m_Cfg.CustomResetTimes < 0);
			if (m_wishBannerState != null)
			{
				m_wishBannerState.SetToUIStateExtra((!string.IsNullOrEmpty(m_Cfg.StateDesc)) ? m_Cfg.StateDesc.Trim() : "Wish_Normal");
			}
		}
		else
		{
			gameObject.SetActiveSafely(_1: false);
			mWishSelectCtrl.Show(m_Cfg, list);
		}
		ActionOnWishStateUpdate?.Invoke();
	}

	private void UpdateWishDescText(List<int> _1)
	{
		if (m_txtWishDesc == null || _1.Count == 0)
		{
			return;
		}
		string detailDesc = m_Cfg.DetailDesc;
		if (!string.IsNullOrEmpty(detailDesc))
		{
			int num = ConverCardItemToHeroID(_1.get_Item(0));
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
			if (configDataCharacterInfo != null)
			{
				string arg = ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey);
				m_txtWishDesc.text = string.Format(detailDesc, arg);
			}
		}
	}

	public static ConfigDataCharacterInfo ShowCharacter(int _1, Image _1, Image _1, FlatActorWrap _1, Transform _1, ref GameObject _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			_1.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(CommonUtility.GetPropertyPath(configDataCharacterInfo.ActorSign, configDataCharacterInfo.ID)));
			ColorWeaknessComp component = _1.GetComponent<ColorWeaknessComp>();
			if (component != null)
			{
				component.ChangeSprite();
			}
			_1.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(CommonUtility.GetCareerPath(configDataCharacterInfo.Career)));
			_1.SetActor(configDataCharacterInfo.ID, EFlatActorRootType.None);
			if (!string.IsNullOrEmpty(configDataCharacterInfo.GetCharacterNameImgPath()))
			{
				if (_1 != null)
				{
					UnityEngine.Object.DestroyImmediate(_1);
				}
				GameObject asset = AssetUtility.GetAsset<GameObject>(configDataCharacterInfo.GetCharacterNameImgPath());
				if ((bool)asset)
				{
					_1 = GameObjectInstanteUtil.Instantiate(asset);
					_1.transform.SetParent(_1.transform, worldPositionStays: false);
				}
			}
		}
		return configDataCharacterInfo;
	}

	public void OnPreview()
	{
		OnPreviewChr(0);
	}

	public override void EnableWatch(bool _1)
	{
	}

	public void SetWishSelCtrl(WishBannerSelectPanelUICtrl _1)
	{
		mWishSelectCtrl = _1;
		mWishSelectCtrl.OnConfirmAction = OnSelectConfirm;
	}

	public void OnSelectConfirm(List<int> _1)
	{
		int _2 = 0;
		if (!PlayerContext.GamePlayer._0024wWD(m_Cfg.ID, _1, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		SelectCardSetWishNetTask selectCardSetWishNetTask = new SelectCardSetWishNetTask(m_Cfg.ID, _1);
		selectCardSetWishNetTask.EventOnStop += (Task task) =>
		{
			if (task is SelectCardSetWishNetTask { IsNetworkError: false } selectCardSetWishNetTask2)
			{
				if (selectCardSetWishNetTask2.Result == 0)
				{
					RepeatedField<int> customActivePool = m_Cfg.CustomActivePool;
					if (customActivePool != null && customActivePool.Count > 0 && m_Cfg.CustomSelectCountForActivePool == _1.Count)
					{
						ActionOnCardPoolShouldRefresh?.Invoke(m_Cfg.CustomActivePool.get_Item(0));
					}
					else
					{
						UpdateUIState();
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(selectCardSetWishNetTask2.Result);
				}
			}
		};
		selectCardSetWishNetTask.Start();
	}

	public void OnResetWish()
	{
		int num = 0;
		CardPoolInfo cardPoolInfo = PlayerContext.GamePlayer._0024axD(m_Cfg.ID);
		if (cardPoolInfo != null)
		{
			num = cardPoolInfo._0024tKb();
		}
		if (m_Cfg.CustomResetTimes >= 0 && num >= m_Cfg.CustomResetTimes)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SelectCardWishResetTimeMax);
			return;
		}
		int  = 0;
		if (!PlayerContext.GamePlayer._0024WWD(m_Cfg.ID, out ))
		{
			TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
		}
		else if (m_Cfg.CustomResetTimes >= 0)
		{
			MessageBox.Show(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SelectCardWishReset), num, m_Cfg.CustomResetTimes), () =>
			{
				ResetReq();
			}, () =>
			{
			});
		}
		else
		{
			ResetReq();
		}
	}

	public void ResetReq()
	{
		SelectCardResetWishNetTask selectCardResetWishNetTask = new SelectCardResetWishNetTask(m_Cfg.ID);
		selectCardResetWishNetTask.EventOnStop += (Task task) =>
		{
			if (task is SelectCardResetWishNetTask { IsNetworkError: false } selectCardResetWishNetTask2)
			{
				if (selectCardResetWishNetTask2.Result == 0)
				{
					gameObject.SetActiveSafely(_1: false);
					CardPoolInfo cardPoolInfo = PlayerContext.GamePlayer._0024axD(m_Cfg.ID);
					if (cardPoolInfo == null)
					{
						mWishSelectCtrl.Show(m_Cfg, new List<int>());
					}
					else
					{
						mWishSelectCtrl.Show(m_Cfg, cardPoolInfo.CustomCardIds);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(selectCardResetWishNetTask2.Result);
				}
			}
		};
		selectCardResetWishNetTask.Start();
	}
}
