using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BagFullTipUIController : UIControllerBase
{
	public const string m_confirmButtonCheckBagState = "Chakan";

	public const string m_confirmButtonGotoSmeltState = "Wangding";

	public const string m_confirmButtonGotoZhengLiState = "ZhengLi";

	public const string m_confirmButtonGotoRongLianState = "RongLian";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmButtonStateController;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/ButtonGroup/CoveredButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_coveredButton;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton (1)", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_duanHunButton;

	[AutoBind("./Detail/TextGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_capacityText;

	[AutoBind("./Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipText;

	[AutoBind("./Detail/TextGroup/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_skipToggle;

	public int GoToType { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skipToggle.onValueChanged.AddListener(OnSkipToggleValueChanged);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(BagType p1, int p2, int p3, bool p4)
	{
		m_skipToggle.SetActiveSafely(!p4);
		m_titleText.SetTextSafely(p4 ? StringTableId.StringTableId_BagFullTitle.GetString() : StringTableId.StringTableId_BagNearlyFullTitle.GetString());
		string text = StringTableId.StringTableId_BagFullTip.GetString();
		m_capacityText.text = $"{p3}/{p2}";
		switch (p1)
		{
		case BagType.BagType_Soul:
		{
			int num = GameStaticVar.gamePlayer._0024niD<SoulItemInfo>().Count((SoulItemInfo soulItemInfo) => soulItemInfo.PreDiscard);
			if (num > 0)
			{
				GoToType = 1;
				text = string.Format(StringTableId.StringTableId_BagSoulFullTipWithUnusedSoul.GetString(), num);
				m_confirmButtonStateController.SetToUIStateExtra("RongLian");
			}
			else
			{
				GoToType = 2;
				text = StringTableId.StringTableId_BagSoulFullTip.GetString();
				m_confirmButtonStateController.SetToUIStateExtra("ZhengLi");
			}
			break;
		}
		case BagType.BagType_EnchantmentScroll:
			m_confirmButtonStateController.SetToUIStateExtra("Wangding", p2: false, p3: false);
			break;
		default:
			m_confirmButtonStateController.SetToUIStateExtra("Chakan", p2: false, p3: false);
			break;
		}
		m_tipText.SetTextSafely(p4 ? text : StringTableId.StringTableId_BagNearlyFullTip.GetString());
		bool p5 = !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulMerge, p2: false) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulRemakeFunc, p2: false) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Suhun, p2: false);
		m_duanHunButton.SetActiveSafely(p5);
	}

	private void OnSkipToggleValueChanged(bool p1)
	{
		MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.BagNearFullWarning, !p1);
	}
}
