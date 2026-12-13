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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(BagType _1, int _1, int _1, bool _1)
	{
		m_skipToggle.SetActiveSafely(!_1);
		m_titleText.SetTextSafely(_1 ? StringTableId.StringTableId_BagFullTitle.GetString() : StringTableId.StringTableId_BagNearlyFullTitle.GetString());
		string text = StringTableId.StringTableId_BagFullTip.GetString();
		m_capacityText.text = $"{_1}/{_1}";
		switch (_1)
		{
		case BagType.BagType_Soul:
		{
			int num = GameStaticVar.gamePlayer._0024lhD<SoulItemInfo>().Count((SoulItemInfo soulItemInfo) => soulItemInfo.PreDiscard);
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
			m_confirmButtonStateController.SetToUIStateExtra("Wangding", false, false);
			break;
		default:
			m_confirmButtonStateController.SetToUIStateExtra("Chakan", false, false);
			break;
		}
		m_tipText.SetTextSafely(_1 ? text : StringTableId.StringTableId_BagNearlyFullTip.GetString());
		bool flag = !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulMerge, _1: false) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulRemakeFunc, _1: false) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Suhun, _1: false);
		m_duanHunButton.SetActiveSafely(flag);
	}

	private void OnSkipToggleValueChanged(bool _1)
	{
		MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.BagNearFullWarning, !_1);
	}
}
