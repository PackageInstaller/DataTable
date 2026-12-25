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

	public void Show(ConfigDataCardPoolInfo p1, List<int> p2)
	{
		iMaxCount = p1.CustomCount;
		mCfg = p1;
		mWishChar.Clear();
		mWishChar.AddRange(p2);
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
			IEnumerable<int> orderedRecCombIds = RecCombineUITask.GetOrderedRecCombIds(p1.ID);
			m_btnRec.SetActiveSafely(orderedRecCombIds?.Any() ?? false);
		}
		else
		{
			if (string.IsNullOrEmpty(p1.WishPoolBGImg))
			{
				m_bgCharImg.SetActiveSafely(p2: false);
			}
			else
			{
				m_bgCharImg.SetActiveSafely(p2: true);
				Sprite sprite = AssetUtility.GetSprite(p1.WishPoolBGImg);
				m_bgCharImg.SetSpriteSafely(sprite);
			}
			m_stateCtrl.SetToUIStateExtra("Rule");
			if (m_stateBanner != null)
			{
				m_stateBanner.SetToUIStateExtra(mCfg.StateDesc, p2: true);
			}
		}
	}

	private ActorSign[] GetAllActorSign()
	{
		return (from p1 in mCfg.CustomCandidateCardIds.Select((int p1) =>
			{
				ConfigDataCardItemsInfo configDataCardItemsInfo = ConfigDataLoader.Instance.GetConfigDataCardItemsInfo(p1);
				if (configDataCardItemsInfo == null || configDataCardItemsInfo.CardItems.Count == 0)
				{
					return ActorSign.ActorSign_Unknow;
				}
				return (configDataCardItemsInfo.CardItems.get_Item(0).ItemType == ItemType.ItemType_Character) ? (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataCardItemsInfo.CardItems.get_Item(0).ItemId)?.ActorSign ?? ActorSign.ActorSign_Unknow) : ActorSign.ActorSign_Unknow;
			}).Distinct()
			where p1 != ActorSign.ActorSign_Unknow
			orderby p1
			select p1).ToArray();
	}

	public void OnSelectSign(ActorSign p1)
	{
		if (!m_allActorSigns.Contains(p1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WishSignNotInclude);
			return;
		}
		ValidToggleFlag = (int)p1;
		UpdateBtnState();
		UpdateList();
	}

	public void OnBack()
	{
		m_stateCtrl.SetToUIStateExtra("Rule");
		if (m_stateBanner != null)
		{
			m_stateBanner.SetToUIStateExtra(mCfg.StateDesc, p2: true);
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
		string p = mWishChar.Count.ToString();
		if (!IsConfirmWishButtonEnable(mCfg))
		{
			UIUtility.AddColorTag(p, Color.red);
			m_btnConfirm.GetComponent<CommonUIStateController>().SetToUIStateExtra("Grey");
		}
		else
		{
			m_btnConfirm.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal");
		}
		UpdateWishCountText(p);
	}

	public void OnConfirm()
	{
		if (!IsConfirmWishButtonEnable(mCfg))
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SelectCardWishWarning1), iMaxCount - mWishChar.Count));
		}
		else
		{
			if (OnConfirmAction == null)
			{
				return;
			}
			string p = "";
			string arg = "";
			string arg2 = "";
			for (int i = 0; i < mWishChar.Count; i++)
			{
				int p2 = WishBannerUICtrl.ConverCardItemToHeroID(mWishChar.get_Item(i));
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
				if (configDataCharacterInfo != null)
				{
					if (i != 0)
					{
						arg2 = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
						break;
					}
					arg = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
				}
			}
			if (!IsWishForCustomActivePool(mCfg))
			{
				p = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SelectCardWishSelect), arg, arg2);
			}
			else if (mWishChar.Count == 1)
			{
				p = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SelectCardWishSelectForCustomActivePool1), arg);
			}
			else if (mWishChar.Count == 2)
			{
				p = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SelectCardWishSelectForCustomActivePool2), arg, arg2);
			}
			MessageBox.Show(p, () =>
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
				string p;
				if (m_allActorSigns.Contains(value))
				{
					p = (flag ? "Select" : "Unselect");
				}
				else
				{
					p = "Gray";
				}
				component.SetToUIStateExtra(p, p2: true);
				actorSignBtn.Key.SetActiveSafely(p2: true);
			}
			else
			{
				component.SetToUIStateExtra(flag ? "Select" : "Unselect", p2: true);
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
				characterListItemUIController.EventOnHeroItemClick = (CharacterListItemUIController p2) =>
				{
					HeroIconClick(p2, carditemID);
				};
				characterListItemUIController.transform.SetParent(m_heroRoot);
				characterListItemUIController.SetSelect(mWishChar.Contains(carditemID));
			}
		}
	}

	public void HeroIconClick(CharacterListItemUIController p1, int p2)
	{
		if (mWishChar.Contains(p2))
		{
			SetChar(p1, p2, p3: false);
		}
		else if (mWishChar.Count < iMaxCount)
		{
			SetChar(p1, p2, p3: true);
		}
	}

	public void SetChar(CharacterListItemUIController p1, int p2, bool p3)
	{
		if (p3)
		{
			mWishChar.Add(p2);
			p1.SetSelect(p1: true);
		}
		else
		{
			mWishChar.Remove(p2);
			p1.SetSelect(p1: false);
		}
		string p4 = mWishChar.Count.ToString();
		if (!IsConfirmWishButtonEnable(mCfg))
		{
			p4 = UIUtility.AddColorTag(p4, Color.red);
			m_btnConfirm.GetComponent<CommonUIStateController>().SetToUIStateExtra("Grey");
		}
		else
		{
			m_btnConfirm.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal");
		}
		UpdateWishCountText(p4);
	}

	private void OnRecBtnClick()
	{
		RecCombineUITask.StartRecCombineUITask(mCfg.ID);
	}

	private bool IsConfirmWishButtonEnable(ConfigDataCardPoolInfo p1)
	{
		if (p1 == null || !p1.IsCustom)
		{
			return false;
		}
		if (p1.CustomActivePool.Count != 0)
		{
			if (mWishChar.Count == p1.CustomCount || mWishChar.Count == p1.CustomSelectCountForActivePool)
			{
				return true;
			}
		}
		else if (mWishChar.Count == p1.CustomCount)
		{
			return true;
		}
		return false;
	}

	private bool IsWishForCustomActivePool(ConfigDataCardPoolInfo p1)
	{
		if (p1 == null || p1.CustomActivePool.Count == 0)
		{
			return false;
		}
		return p1.CustomCount != p1.CustomSelectCountForActivePool;
	}

	private void UpdateWishCountText(string p1 = null)
	{
		string p2 = $"{p1 ?? mWishChar.Count.ToString()}/{iMaxCount}";
		m_txtCount.SetTextSafely(p2);
		if (IsWishForCustomActivePool(mCfg) && null != m_txtCountStateCtrl)
		{
			string p3;
			if (mWishChar.Count != 0)
			{
				p3 = ((mWishChar.Count == 1) ? "Count1" : "Count2");
			}
			else
			{
				p3 = "Count0";
			}
			m_txtCountStateCtrl.SetToUIStateExtra(p3);
		}
	}
}
