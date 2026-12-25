using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganSurgeryItemUIController : UIControllerBase
{
	private int m_id;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	public event Action<int> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int p1)
	{
		m_id = p1;
		SBSectOrganSurgeryState sBSectOrganSurgeryState = GameStaticVar.gamePlayer._0024ree(m_id);
		bool flag = sBSectOrganSurgeryState == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Confidential;
		bool flag2 = sBSectOrganSurgeryState == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Lock;
		bool flag3 = sBSectOrganSurgeryState == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp;
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string p2;
		if (flag2)
		{
			p2 = "Lock";
		}
		else if (flag)
		{
			p2 = "Serect";
		}
		else
		{
			p2 = (flag3 ? "Learned" : "Normal");
		}
		mainStateCtrl.SetToUIStateExtra(p2);
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(m_id);
		m_image.sprite = AssetUtility.GetSprite(flag ? SBSectMechanismUIUtil.GetSecretOrganSurgeryIconPath : configDataSelfBuildSectOrganSurgeryInfo.IconPath);
		m_nameText.text = ConfigDataUtils._0024Shb(flag ? configDataSelfBuildSectOrganSurgeryInfo.SecretNameStrKey : configDataSelfBuildSectOrganSurgeryInfo.NameStrKey);
		m_rarityImage.sprite = AssetUtility.GetSprite(ConstDefine.StoreItemRarityBg[(int)(configDataSelfBuildSectOrganSurgeryInfo.Rarity - 1)]);
		RedPointComponent component = gameObject.GetComponent<RedPointComponent>();
		if (component != null)
		{
			if (component.mDynamicParams == null)
			{
				component.mDynamicParams = new List<string>();
			}
			if (component.mDynamicParams.Count > 0)
			{
				component.mDynamicParams.Clear();
			}
			component.mDynamicParams.Add(m_id.ToString());
			component._0024nPb();
		}
	}

	private void OnButtonClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_id);
		}
	}
}
