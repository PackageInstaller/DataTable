using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganSurgeryDetailUIController : UIControllerBase
{
	[AutoBind("./Detail/IconGroup/StudiedState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_studyStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonStateCtrl;

	[AutoBind("./Detail/IconGroup/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Detail/IconGroup/ImageIcon/ImageIconlight2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image2;

	[AutoBind("./Detail/Part3/Enery/Enery/ImagePen", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_costImage;

	[AutoBind("./Detail/Part2/Scroll/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectText;

	[AutoBind("./Detail/Part2/Scroll (1)/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_getPathText;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton;

	[AutoBind("./Detail/Part3/Enery/StudyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_learnButton;

	[AutoBind("./Detail/Part3/Enery/StudyButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_learnButtonStateCtrl;

	[AutoBind("./Detail/Part3/Enery/Enery/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costText;

	[AutoBind("./Detail/Title/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/Part3/Enery/Enery", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_costItemButton;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBackButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1)
	{
		SBSectOrganSurgeryState sBSectOrganSurgeryState = GameStaticVar.gamePlayer._0024Ide(_1);
		bool flag = sBSectOrganSurgeryState == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Lock;
		bool flag2 = sBSectOrganSurgeryState == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp;
		bool flag3 = sBSectOrganSurgeryState == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Confidential;
		bool flag4 = sBSectOrganSurgeryState == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock;
		m_studyStateCtrl.SetToUIStateExtra(flag2 ? "Studied" : "Normal");
		CommonUIStateController buttonStateCtrl = m_buttonStateCtrl;
		string text;
		if (flag | flag3)
		{
			text = "Lock";
		}
		else
		{
			text = (flag2 ? "Learn" : "Normal");
		}
		buttonStateCtrl.SetToUIStateExtra(text);
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(_1);
		m_image.sprite = AssetUtility.GetSprite(flag3 ? SBSectMechanismUIUtil.GetSecretOrganSurgeryIconPath : configDataSelfBuildSectOrganSurgeryInfo.IconPath);
		m_image2.sprite = m_image.sprite;
		m_nameText.text = ConfigDataUtils._0024MGb(flag3 ? configDataSelfBuildSectOrganSurgeryInfo.SecretNameStrKey : configDataSelfBuildSectOrganSurgeryInfo.NameStrKey);
		m_effectText.text = ConfigDataUtils._0024MGb(configDataSelfBuildSectOrganSurgeryInfo.EffectDescStrKey);
		m_getPathText.text = ConfigDataUtils._0024MGb(configDataSelfBuildSectOrganSurgeryInfo.GetPathDescStrKey);
		if (flag4)
		{
			ItemInfo itemInfo = ((configDataSelfBuildSectOrganSurgeryInfo.StudyCost.Count > 0) ? configDataSelfBuildSectOrganSurgeryInfo.StudyCost.get_Item(0) : null);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo?.ItemId ?? 0);
			if (configDataItemInfo == null)
			{
				Debug.LogErrorFormat("Invalid StudyCost OrganSurgeryId : {0}", _1);
				return;
			}
			m_costImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			long num = ((itemInfo.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024ajD((CurrencyType)itemInfo.ItemId) : GameStaticVar.gamePlayer._0024Qtd(itemInfo.ItemId, itemInfo.ItemType));
			string format = ((num < itemInfo.Count) ? "<color=#FD4C4CFF><size=40>{0}</size></color>/{1}" : "<size=40>{0}</size>/{1}");
			m_costText.text = string.Format(format, num, itemInfo.Count);
			int _2 = 0;
			m_learnButtonStateCtrl.SetToUIStateExtra(GameStaticVar.gamePlayer._0024Fde(_1, out _2) ? "Normal" : "Gray");
		}
	}

	public UIProcess GetStudyUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_studyStateCtrl, "StudyAni", false, true));
	}
}
