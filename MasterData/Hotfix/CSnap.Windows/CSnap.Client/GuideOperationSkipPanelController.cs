using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using Main.Client;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class GuideOperationSkipPanelController : APanelController
{
	private MonoGuideOperationSkipPanelController monoData;

	private List<GameObject> _infoItemList = new List<GameObject>();

	private int currentPage;

	private const string page1Name = "Assets/GameRes/UI/Common/Image/Image2048/Guide/IconGuideSkip/Icon_IconGuideSkip_1.png";

	private const string page2Name = "Assets/GameRes/UI/Common/Image/Image2048/Guide/IconGuideSkip/Icon_IconGuideSkip_2.png";

	private Dictionary<int, List<GuideOperateContent>> pageContent = new Dictionary<int, List<GuideOperateContent>>
	{
		{
			1,
			new List<GuideOperateContent>
			{
				new GuideOperateContent
				{
					Title = 33458,
					Content = 33459
				},
				new GuideOperateContent
				{
					Title = 33460,
					Content = 33461
				},
				new GuideOperateContent
				{
					Title = 33462,
					Content = 33463
				}
			}
		},
		{
			2,
			new List<GuideOperateContent>
			{
				new GuideOperateContent
				{
					Title = 33464,
					Content = 33465
				},
				new GuideOperateContent
				{
					Title = 33466,
					Content = 33467
				},
				new GuideOperateContent
				{
					Title = 33468,
					Content = 33469
				}
			}
		}
	};

	protected override void OnOpen()
	{
		currentPage = 0;
		OnBtnNextClick();
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		world.GetService<IFlowService>("FlowService").PauseFlow(world, EFlowControllerType.Guide, 0);
	}

	protected override void OnClose()
	{
		foreach (GameObject infoItem in _infoItemList)
		{
			Object.Destroy(infoItem);
		}
		_infoItemList.Clear();
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		world.GetService<IFlowService>("FlowService").ResumeFlow(world, EFlowControllerType.Guide, 0);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnBtnDontSkipClick()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("GuideJumpBattlePanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("GuideJumpBattlePanelController");
		}
		CloseUI();
	}

	private void OnBtnNextClick()
	{
		if (currentPage < 0)
		{
			currentPage = 0;
		}
		currentPage++;
		if (currentPage == 1)
		{
			UIUtils.SetImage("Assets/GameRes/UI/Common/Image/Image2048/Guide/IconGuideSkip/Icon_IconGuideSkip_1.png", monoData.rawimgSkipPic);
			LocalizationManager.Instance.TryGetLanguage(33471uL, out var value);
			monoData.txtNext.SetText(string.Format(value, currentPage, pageContent.Count));
		}
		else
		{
			if (currentPage != 2)
			{
				switch (LevelUtils.GetModeIdByIdMS(DSConnectionBlackBoard.GameMapId))
				{
				case 1004u:
					ModelFacade4All.GetModel<ModelLogin>().IsFinishedPrologue = true;
					break;
				case 1002u:
					ModelFacade4All.GetModel<ModelPlayer>().CS_SaveSetting(SETTING_TYPE.SETTING_TUTORIAL, "1");
					break;
				}
				CommonClientEntryBase.QuitGame();
				Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_ExitGameLoading>();
				CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Guide_Skip((int)DSConnectionBlackBoard.GameMapId);
				CloseUI();
				return;
			}
			UIUtils.SetImage("Assets/GameRes/UI/Common/Image/Image2048/Guide/IconGuideSkip/Icon_IconGuideSkip_2.png", monoData.rawimgSkipPic);
			monoData.txtNext.SetTBText(33472);
		}
		monoData.content.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		List<GuideOperateContent> list = pageContent.get_Item(currentPage);
		int num = 0;
		for (int i = 1; i < currentPage; i++)
		{
			num += pageContent.get_Item(i).Count;
		}
		for (int j = 0; j < list.Count; j++)
		{
			GameObject gameObject;
			if (_infoItemList.Count <= j)
			{
				gameObject = AssetFacadeAdapter.InstantiateGameObject("GuideOperationSkipTeachItem", monoData.content);
				_infoItemList.Add(gameObject);
			}
			else
			{
				gameObject = _infoItemList.get_Item(j);
			}
			if (gameObject != null)
			{
				GuideOperateContent contentData = list.get_Item(j);
				gameObject.GetComponent<GuideOperationSkipTeachItem>().OnUpdateCell(contentData, num + j);
				UIUtils.SetActive(gameObject, flag: true);
			}
		}
		if (_infoItemList.Count > list.Count)
		{
			for (int k = list.Count; k < _infoItemList.Count; k++)
			{
				UIUtils.SetActive(_infoItemList.get_Item(k), flag: false);
			}
		}
		monoData.content.GetComponent<StaticLayoutGroup>().RefreshLayout();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGuideOperationSkipPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnDontSkip.onClick.AddListener(OnBtnDontSkipClick);
		monoData.btnNext.onClick.AddListener(OnBtnNextClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnDontSkip.onClick.RemoveListener(OnBtnDontSkipClick);
		monoData.btnNext.onClick.RemoveListener(OnBtnNextClick);
	}
}
