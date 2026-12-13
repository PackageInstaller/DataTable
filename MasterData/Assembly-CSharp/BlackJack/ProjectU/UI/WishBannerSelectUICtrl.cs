using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WishBannerSelectUICtrl : UIControllerBase
{
	public List<int> mWishChar = new List<int>();

	private ConfigDataCardPoolInfo mCfg;

	private int ValidToggleFlag;

	public int iMaxCount = 2;

	public Action<List<int>> OnConfirmAction;

	private Dictionary<ButtonEx, ActorSign> m_actorSignBtns;

	private ActorSign[] m_allActorSigns;

	private GameObjectPool<CharacterListItemUIController> m_heroCtrlPool;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./RulePanel", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateBanner;

	[AutoBind("./RulePanel/WishButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnWish;

	[AutoBind("./ChoosePanel/ConfirmWishButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnConfirm;

	[AutoBind("./ChoosePanel/ConfirmWishButton/CountGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCount;

	[AutoBind("./ChoosePanel/ConfirmWishButton/CountGroup", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_txtCountStateCtrl;

	[AutoBind("./ChoosePanel/HeroScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroRoot;

	[AutoBind("./ChoosePanel/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./ChoosePanel/SelectButtonGroup/FireButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnFire;

	[AutoBind("./ChoosePanel/SelectButtonGroup/IceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnIce;

	[AutoBind("./ChoosePanel/SelectButtonGroup/ElectrictyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnEle;

	[AutoBind("./ChoosePanel/SelectButtonGroup/LightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnLight;

	[AutoBind("./ChoosePanel/SelectButtonGroup/ShadowButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnShadow;

	[AutoBind("./ChoosePanel/SelectButtonGroup/UnseenButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDusk;

	[AutoBind("./ChoosePanel/SelectButtonGroup/GodButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_btnGod;

	[AutoBind("./ChoosePanel/SelectButtonGroup/MagicButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_btnDemon;

	[AutoBind("./ChoosePanel/RecommendButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_btnRec;

	[AutoBind("./ChoosePanel/BGImages/TitleImage", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_chooseTitleState;

	[AutoBind("./RulePanel/BGImages/Char", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_bgCharImg;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath);
		m_heroCtrlPool = new GameObjectPool<CharacterListItemUIController>();
		m_heroCtrlPool.Setup(asset, m_heroRoot.gameObject);
		m_actorSignBtns = new Dictionary<ButtonEx, ActorSign>
		{
			{
				m_btnFire,
				ActorSign.ActorSign_Fire
			},
			{
				m_btnIce,
				ActorSign.ActorSign_Ice
			},
			{
				m_btnEle,
				ActorSign.ActorSign_Electricity
			},
			{
				m_btnLight,
				ActorSign.ActorSign_Light
			},
			{
				m_btnShadow,
				ActorSign.ActorSign_Shadow
			},
			{
				m_btnDusk,
				ActorSign.ActorSign_Dusk
			}
		};
		if (m_btnGod != null)
		{
			m_actorSignBtns.Add(m_btnGod, ActorSign.ActorSign_God);
		}
		if (m_btnDemon != null)
		{
			m_actorSignBtns.Add(m_btnDemon, ActorSign.ActorSign_Demon);
		}
		foreach (KeyValuePair<ButtonEx, ActorSign> actorSignBtn in m_actorSignBtns)
		{
			ActorSign actorSign = actorSignBtn.Value;
			actorSignBtn.Key.AddClickListener(() =>
			{
				OnSelectSign(actorSign);
			});
		}
		m_btnBack.AddClickListener(OnBack);
		m_btnWish.AddClickListener(OnWish);
		m_btnConfirm.AddClickListener(OnConfirm);
		if (m_btnRec != null)
		{
			m_btnRec.AddClickListener(OnRecBtnClick);
		}
	}

	public void Show(ConfigDataCardPoolInfo _1, List<int> _1)
	{
		iMaxCount = _1.CustomCount;
		mCfg = _1;
		mWishChar.Clear();
		mWishChar.AddRange(_1);
		m_allActorSigns = GetAllActorSign();
		if (IsConfirmWishButtonEnable(mCfg))
		{
			m_stateCtrl.SetToUIStateExtra("Choose");
			if (null != m_chooseTitleState && !string.IsNullOrEmpty(mCfg.ChooseTitleState))
			{
				m_chooseTitleState.SetToUIStateExtra(mCfg.ChooseTitleState);
			}
			OnSelectSign(m_allActorSigns.FirstOrDefault());
			UpdateWishCountText();
			m_btnConfirm.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal");
			IEnumerable<int> orderedRecCombIds = RecCombineUITask.GetOrderedRecCombIds(_1.ID);
			m_btnRec.SetActiveSafely(orderedRecCombIds?.Any() ?? false);
		}
		else
		{
			if (string.IsNullOrEmpty(_1.WishPoolBGImg))
			{
				m_bgCharImg.SetActiveSafely(_1: false);
			}
			else
			{
				m_bgCharImg.SetActiveSafely(_1: true);
				Sprite sprite = AssetUtility.GetSprite(_1.WishPoolBGImg);
				m_bgCharImg.SetSpriteSafely(sprite);
			}
			m_stateCtrl.SetToUIStateExtra("Rule");
			if (m_stateBanner != null)
			{
				m_stateBanner.SetToUIStateExtra(mCfg.StateDesc, true);
			}
		}
	}

	private ActorSign[] GetAllActorSign()
	{
		return (from result in mCfg.CustomCandidateCardIds.Select((int num) =>
			{
				ConfigDataCardItemsInfo configDataCardItemsInfo = ConfigDataLoader.Instance.GetConfigDataCardItemsInfo(num);
				if (configDataCardItemsInfo == null || configDataCardItemsInfo.CardItems.Count == 0)
				{
					return ActorSign.ActorSign_Unknow;
				}
				return (configDataCardItemsInfo.CardItems.get_Item(0).ItemType == ItemType.ItemType_Character) ? (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataCardItemsInfo.CardItems.get_Item(0).ItemId)?.ActorSign ?? ActorSign.ActorSign_Unknow) : ActorSign.ActorSign_Unknow;
			}).Distinct()
			where result != ActorSign.ActorSign_Unknow
			orderby result
			select result).ToArray();
	}

	public void OnSelectSign(ActorSign _1)
	{
		if (!m_allActorSigns.Contains(_1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WishSignNotInclude);
			return;
		}
		ValidToggleFlag = (int)_1;
		UpdateBtnState();
		UpdateList();
	}

	public void OnBack()
	{
		m_stateCtrl.SetToUIStateExtra("Rule");
		if (m_stateBanner != null)
		{
			m_stateBanner.SetToUIStateExtra(mCfg.StateDesc, true);
		}
	}

	public void OnWish()
	{
		m_stateCtrl.SetToUIStateExtra("Choose");
		if (null != m_chooseTitleState && !string.IsNullOrEmpty(mCfg.ChooseTitleState))
		{
			m_chooseTitleState.SetToUIStateExtra(mCfg.ChooseTitleState);
		}
		OnSelectSign(m_allActorSigns.FirstOrDefault());
		string text = mWishChar.Count.ToString();
		if (!IsConfirmWishButtonEnable(mCfg))
		{
			UIUtility.AddColorTag(text, Color.red);
			m_btnConfirm.GetComponent<CommonUIStateController>().SetToUIStateExtra("Grey");
		}
		else
		{
			m_btnConfirm.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal");
		}
		UpdateWishCountText(text);
	}

	public void OnConfirm()
	{
		if (!IsConfirmWishButtonEnable(mCfg))
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SelectCardWishWarning1), iMaxCount - mWishChar.Count));
		}
		else
		{
			if (OnConfirmAction == null)
			{
				return;
			}
			string text = "";
			string arg = "";
			string arg2 = "";
			for (int i = 0; i < mWishChar.Count; i++)
			{
				int num = WishBannerUICtrl.ConverCardItemToHeroID(mWishChar.get_Item(i));
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
				if (configDataCharacterInfo != null)
				{
					if (i != 0)
					{
						arg2 = ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey);
						break;
					}
					arg = ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey);
				}
			}
			if (!IsWishForCustomActivePool(mCfg))
			{
				text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SelectCardWishSelect), arg, arg2);
			}
			else if (mWishChar.Count == 1)
			{
				text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SelectCardWishSelectForCustomActivePool1), arg);
			}
			else if (mWishChar.Count == 2)
			{
				text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SelectCardWishSelectForCustomActivePool2), arg, arg2);
			}
			MessageBox.Show(text, () =>
			{
				OnConfirmAction(mWishChar);
			}, () =>
			{
			});
		}
	}

	private void UpdateBtnState()
	{
		foreach (KeyValuePair<ButtonEx, ActorSign> actorSignBtn in m_actorSignBtns)
		{
			ActorSign value = actorSignBtn.Value;
			bool flag = ((uint)ValidToggleFlag & (uint)value) != 0;
			CommonUIStateController component = actorSignBtn.Key.GetComponent<CommonUIStateController>();
			if (component.GetUIStateDescByName("Gray") != null)
			{
				string text;
				if (m_allActorSigns.Contains(value))
				{
					text = (flag ? "Select" : "Unselect");
				}
				else
				{
					text = "Gray";
				}
				component.SetToUIStateExtra(text, true);
				actorSignBtn.Key.SetActiveSafely(_1: true);
			}
			else
			{
				component.SetToUIStateExtra(flag ? "Select" : "Unselect", true);
				actorSignBtn.Key.SetActiveSafely(m_allActorSigns.Contains(value));
			}
		}
	}

	public void UpdateList()
	{
		List<int> list = mCfg.CustomCandidateCardIds.ToList();
		m_heroCtrlPool.Deactive();
		for (int i = 0; i < list.Count; i++)
		{
			int carditemID = list.get_Item(i);
			ConfigDataCardItemsInfo configDataCardItemsInfo = ConfigDataLoader.Instance.GetConfigDataCardItemsInfo(carditemID);
			if (configDataCardItemsInfo == null || configDataCardItemsInfo.CardItems.Count == 0 || configDataCardItemsInfo.CardItems.get_Item(0).ItemType != ItemType.ItemType_Character)
			{
				continue;
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataCardItemsInfo.CardItems.get_Item(0).ItemId);
			if (configDataCharacterInfo == null || ((uint)configDataCharacterInfo.ActorSign & (uint)ValidToggleFlag) == 0)
			{
				continue;
			}
			CharacterListItemUIController characterListItemUIController = m_heroCtrlPool.Allocate(out var _);
			if (characterListItemUIController != null)
			{
				characterListItemUIController.Initialize(new CharacterShowInfo
				{
					m_confInfo = configDataCharacterInfo,
					m_growInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(configDataCharacterInfo.ID)
				}, i, CharacterListItemUIController.CharacterListItemType.Cfg);
				characterListItemUIController.EventOnHeroItemClick = (CharacterListItemUIController characterListItemUIController2) =>
				{
					HeroIconClick(characterListItemUIController2, carditemID);
				};
				characterListItemUIController.transform.SetParent(m_heroRoot);
				characterListItemUIController.SetSelect(mWishChar.Contains(carditemID));
			}
		}
	}

	public void HeroIconClick(CharacterListItemUIController _1, int _1)
	{
		if (mWishChar.Contains(_1))
		{
			SetChar(_1, _1, _1: false);
		}
		else if (mWishChar.Count < iMaxCount)
		{
			SetChar(_1, _1, _1: true);
		}
	}

	public void SetChar(CharacterListItemUIController _1, int _1, bool _1)
	{
		if (_1)
		{
			mWishChar.Add(_1);
			_1.SetSelect(_1: true);
		}
		else
		{
			mWishChar.Remove(_1);
			_1.SetSelect(_1: false);
		}
		string text = mWishChar.Count.ToString();
		if (!IsConfirmWishButtonEnable(mCfg))
		{
			text = UIUtility.AddColorTag(text, Color.red);
			m_btnConfirm.GetComponent<CommonUIStateController>().SetToUIStateExtra("Grey");
		}
		else
		{
			m_btnConfirm.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal");
		}
		UpdateWishCountText(text);
	}

	private void OnRecBtnClick()
	{
		RecCombineUITask.StartRecCombineUITask(mCfg.ID);
	}

	private bool IsConfirmWishButtonEnable(ConfigDataCardPoolInfo _1)
	{
		if (_1 == null || !_1.IsCustom)
		{
			return false;
		}
		if (_1.CustomActivePool.Count != 0)
		{
			if (mWishChar.Count == _1.CustomCount || mWishChar.Count == _1.CustomSelectCountForActivePool)
			{
				return true;
			}
		}
		else if (mWishChar.Count == _1.CustomCount)
		{
			return true;
		}
		return false;
	}

	private bool IsWishForCustomActivePool(ConfigDataCardPoolInfo _1)
	{
		if (_1 == null || _1.CustomActivePool.Count == 0)
		{
			return false;
		}
		return _1.CustomCount != _1.CustomSelectCountForActivePool;
	}

	private void UpdateWishCountText(string _1 = null)
	{
		string text = $"{_1 ?? mWishChar.Count.ToString()}/{iMaxCount}";
		m_txtCount.SetTextSafely(text);
		if (IsWishForCustomActivePool(mCfg) && null != m_txtCountStateCtrl)
		{
			string text2;
			if (mWishChar.Count != 0)
			{
				text2 = ((mWishChar.Count == 1) ? "Count1" : "Count2");
			}
			else
			{
				text2 = "Count0";
			}
			m_txtCountStateCtrl.SetToUIStateExtra(text2);
		}
	}
}
