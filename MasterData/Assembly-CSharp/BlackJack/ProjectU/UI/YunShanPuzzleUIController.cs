using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanPuzzleUIController : UIControllerBase
{
	private ConfigDataYunShanPuzzleInfo m_puzzleInfo;

	private readonly GameObjectPool<YunShanPuzzleItemUIController> m_optionItemPool = new GameObjectPool<YunShanPuzzleItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/HeroDummy/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_actorWrap;

	[AutoBind("./Root/Dialogue/TextScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Root/OptionGroup/Option1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_optionItemTemplate;

	public event Action<bool> EventOnChooseOption;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_optionItemPool.Setup(m_optionItemTemplate, m_optionItemTemplate.transform.parent.gameObject);
	}

	public void UpdateView(ConfigDataYunShanPuzzleInfo p1)
	{
		m_puzzleInfo = p1;
		m_actorWrap.SetActor(m_puzzleInfo.CharId, EFlatActorRootType.YunShanPuzzle, EFlatActorResourceType.Picture);
		m_titleText.text = m_puzzleInfo.PuzzleWords;
		m_optionItemPool.Deactive();
		foreach (int option in m_puzzleInfo.OptionList)
		{
			ConfigDataYunShanPuzzleOptionInfo configDataYunShanPuzzleOptionInfo = ConfigDataLoader.Instance.GetConfigDataYunShanPuzzleOptionInfo(option);
			if (configDataYunShanPuzzleOptionInfo != null)
			{
				YunShanPuzzleItemUIController yunShanPuzzleItemUIController = m_optionItemPool.Allocate(out var p2);
				if (p2)
				{
					yunShanPuzzleItemUIController.SetButtonClickListener("m_button", OnClickOption);
				}
				yunShanPuzzleItemUIController.UpdateView(configDataYunShanPuzzleOptionInfo);
			}
		}
	}

	private void OnClickOption(UIControllerBase p1)
	{
		YunShanPuzzleItemUIController yunShanPuzzleItemUIController = p1 as YunShanPuzzleItemUIController;
		if (!(yunShanPuzzleItemUIController == null) && yunShanPuzzleItemUIController.Config != null && EventOnChooseOption != null)
		{
			EventOnChooseOption(yunShanPuzzleItemUIController.Config.ID == m_puzzleInfo.SuccessOptionId);
		}
	}
}
