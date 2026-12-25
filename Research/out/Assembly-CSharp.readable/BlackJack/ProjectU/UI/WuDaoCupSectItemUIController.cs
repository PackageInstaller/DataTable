using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupSectItemUIController : UIControllerBase
{
	private WuDaoCupSectItemData m_itemData;

	private readonly List<Image> m_banJobImageList = new List<Image>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_button;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./HeadState", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./JinYongLeiZhuState", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_championStateCtrl;

	[AutoBind("./TextBG/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameText;

	[AutoBind("./HeadGroup", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_heroSetBtn;

	[AutoBind("./HeadGroup/Level/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_levelText;

	[AutoBind("./HeadGroup/HeadImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_headImage;

	[AutoBind("./HeadGroup/JobImage", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_jobDummy;

	[AutoBind("./HeadGroup/BattleAsssit", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_battleAssist;

	[AutoBind("./Light", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_light;

	[AutoBind("./JinYong/JobGroup/JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_banJobImage;

	public event Action<WuDaoCupSectItemData> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.OnClick.RemoveListener(OnButtonClick);
		m_button.OnClick.AddListener(OnButtonClick);
		m_heroSetBtn.OnClick.RemoveListener(OnButtonClick);
		m_heroSetBtn.OnClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(WuDaoCupSectItemData p1)
	{
		m_itemData = p1;
		if (p1 == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		m_nameText.SetTextSafely(p1.SectConfig.Name);
		m_icon.SetSpriteSafely(AssetUtility.GetSprite(p1.SectConfig.Icon));
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra(GetHeadState(p1));
		}
		if (m_championStateCtrl != null)
		{
			m_championStateCtrl.SetToUIStateExtra(IsShowChampionTag(p1) ? "LeiZhu" : "JinYong");
		}
		UpdateBanJobIcons(m_itemData.SectConfig.BannedCareers);
		UpdateChampionInfo(p1.ChampionCharId);
	}

	public void PlayLevelUpEffect(bool p1)
	{
		m_light.SetActiveSafely(!p1);
	}

	private void UpdateChampionInfo(int p1)
	{
		if (p1 <= 0)
		{
			return;
		}
		m_headImage.SetSpriteSafely(UIUtility.GetHeadIconWithSkin(p1));
		if (GameStaticVar.gamePlayer._0024snD(p1) is StaticActor staticActor)
		{
			m_levelText.SetTextSafely(staticActor._0024WgC());
			ActorSignCareerCtrl.SetInfo(staticActor, m_jobDummy);
			List<int> list = staticActor._0024TKC();
			if (!list.IsNullOrEmpty())
			{
				ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(list.get_Item(0));
				m_battleAssist.SetSpriteSafely(AssetUtility.GetSprite(configDataBattleAssistInfo.Icon));
				m_battleAssist.SetActiveSafely(p2: true);
			}
			else
			{
				m_battleAssist.SetActiveSafely(p2: false);
			}
		}
	}

	private void UpdateBanJobIcons(IList<int> p1)
	{
		int num = p1?.Count ?? 0;
		EnsureBanJobItemCount(num);
		for (int i = 0; i < m_banJobImageList.Count; i++)
		{
			Image image = m_banJobImageList.get_Item(i);
			if (image == null)
			{
				continue;
			}
			bool flag = i < num;
			image.transform.parent.gameObject.SetActiveSafely(flag);
			if (flag)
			{
				ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo((CareerType)p1.get_Item(i));
				flag = careerShowInfo != null;
				image.transform.parent.gameObject.SetActiveSafely(flag);
				if (flag)
				{
					image.SetSpriteSafely(AssetUtility.GetSprite(careerShowInfo.CareerSmallImg));
				}
			}
		}
	}

	private void EnsureBanJobItemCount(int p1)
	{
		if (m_banJobImage == null)
		{
			return;
		}
		if (m_banJobImageList.Count == 0)
		{
			m_banJobImageList.Add(m_banJobImage);
		}
		Transform parent = m_banJobImage.transform.parent;
		if (parent == null || parent.parent == null)
		{
			return;
		}
		while (m_banJobImageList.Count < p1)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(parent.gameObject, parent.parent);
			gameObject.name = $"{parent.name}_{m_banJobImageList.Count}";
			gameObject.transform.SetSiblingIndex(parent.GetSiblingIndex() + m_banJobImageList.Count);
			Transform transform = gameObject.transform.Find(m_banJobImage.name);
			Image image = ((transform != null) ? transform.GetComponent<Image>() : null);
			if (image == null)
			{
				gameObject.SetActiveSafely(p2: false);
			}
			m_banJobImageList.Add(image);
		}
	}

	private string GetHeadState(WuDaoCupSectItemData p1)
	{
		if (p1 == null)
		{
			return "None";
		}
		return p1.Status switch
		{
			WuDaoCupSectStatus.ChampionSet => "HeadGroup", 
			WuDaoCupSectStatus.Finished => "Empty", 
			_ => "None", 
		};
	}

	private bool IsShowChampionTag(WuDaoCupSectItemData p1)
	{
		if (p1 != null)
		{
			if (p1.Status != WuDaoCupSectStatus.ChampionSet)
			{
				return p1.Status == WuDaoCupSectStatus.Finished;
			}
			return true;
		}
		return false;
	}

	private void OnButtonClick()
	{
		if (m_itemData != null && EventOnClick != null)
		{
			EventOnClick(m_itemData);
		}
	}

	public override void Clear()
	{
		if (m_button != null)
		{
			m_button.OnClick.RemoveListener(OnButtonClick);
		}
		EventOnClick = null;
		base.Clear();
	}
}
