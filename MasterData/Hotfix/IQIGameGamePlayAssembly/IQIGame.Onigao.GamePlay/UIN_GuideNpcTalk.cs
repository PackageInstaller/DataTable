using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GuideNpcTalk : UIBaseNode
{
	protected class UIB_UIN_GuideNpcTalk
	{
		public ExImage image { get; protected set; }

		public GameObject npcTalk1 { get; protected set; }

		public GameObject npcTalk2 { get; protected set; }

		public GameObject npcTalk3 { get; protected set; }

		public GameObject npcTalk4 { get; protected set; }

		public GameObject npcTalk5 { get; protected set; }

		public ExCanvas npcTalkCanvas { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image", out var value);
			image = value;
			__binding.TryGetVariableValue<GameObject>("npcTalk1", out var value2);
			npcTalk1 = value2;
			__binding.TryGetVariableValue<GameObject>("npcTalk2", out var value3);
			npcTalk2 = value3;
			__binding.TryGetVariableValue<GameObject>("npcTalk3", out var value4);
			npcTalk3 = value4;
			__binding.TryGetVariableValue<GameObject>("npcTalk4", out var value5);
			npcTalk4 = value5;
			__binding.TryGetVariableValue<GameObject>("npcTalk5", out var value6);
			npcTalk5 = value6;
			__binding.TryGetVariableValue<ExCanvas>("npcTalkCanvas", out var value7);
			npcTalkCanvas = value7;
		}
	}

	private int currentStepIndex;

	private int guideId { get; set; }

	private int guideSubId { get; set; }

	private List<GuideStepNpcTalkTemplateData> templateDatas { get; set; }

	private List<UIN_GuideNpcTalkPos> uiGuideNpcTalkPosList { get; set; }

	protected UIB_UIN_GuideNpcTalk ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GuideNpcTalk();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		uiGuideNpcTalkPosList = new List<UIN_GuideNpcTalkPos>
		{
			InitChildNode<UIN_GuideNpcTalkPos>(ui.npcTalk1),
			InitChildNode<UIN_GuideNpcTalkPos>(ui.npcTalk2),
			InitChildNode<UIN_GuideNpcTalkPos>(ui.npcTalk3),
			InitChildNode<UIN_GuideNpcTalkPos>(ui.npcTalk4),
			InitChildNode<UIN_GuideNpcTalkPos>(ui.npcTalk5)
		};
	}

	protected override void OnShow()
	{
		ui.npcTalkCanvas.UpdateSortingOrderByParent();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		uiGuideNpcTalkPosList.Clear();
	}

	public async UniTask Show(int guideId, int guideSubId, List<GuideStepNpcTalkTemplateData> templateDatas)
	{
		this.guideId = guideId;
		this.guideSubId = guideSubId;
		this.templateDatas = templateDatas;
		Show();
		currentStepIndex = 0;
		await ShowTalkStep();
	}

	private void RefreshNpcTalkBG(GuideStepNpcTalkTemplateData templateData)
	{
		ui.image.SetActive(templateData.showBg);
		if (templateData.showBg)
		{
			ui.image.color = templateData.bgColor;
		}
	}

	private async UniTask ShowTalkStep()
	{
		if (currentStepIndex >= templateDatas.Count)
		{
			base.CloseParentWindow();
			Singleton<GuideModule>.Instance.GuideSubEnd(guideSubId).Forget();
			return;
		}
		GuideStepNpcTalkTemplateData templateData = templateDatas.get_Item(currentStepIndex);
		currentStepIndex++;
		for (int i = 0; i < uiGuideNpcTalkPosList.Count; i++)
		{
			if (i == templateData.showPos - 1)
			{
				RefreshNpcTalkBG(templateData);
				await uiGuideNpcTalkPosList.get_Item(i).Show(templateData);
			}
			else
			{
				uiGuideNpcTalkPosList.get_Item(i).Hide();
			}
		}
		await ShowTalkStep();
	}
}
