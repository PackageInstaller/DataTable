using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIGuide : UIBaseWindow
{
	protected class UIB_UIGuide
	{
		public ExButton buttonJump { get; protected set; }

		public GameObject clickArea { get; protected set; }

		public GameObject playEffect { get; protected set; }

		public GameObject pictureGuide { get; protected set; }

		public GameObject npcTalk { get; protected set; }

		public ExCanvas rawImageCanvas { get; protected set; }

		public GameObject prefabGuide { get; protected set; }

		public GameObject dragTarget { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("buttonJump", out var value);
			buttonJump = value;
			__binding.TryGetVariableValue<GameObject>("clickArea", out var value2);
			clickArea = value2;
			__binding.TryGetVariableValue<GameObject>("playEffect", out var value3);
			playEffect = value3;
			__binding.TryGetVariableValue<GameObject>("pictureGuide", out var value4);
			pictureGuide = value4;
			__binding.TryGetVariableValue<GameObject>("npcTalk", out var value5);
			npcTalk = value5;
			__binding.TryGetVariableValue<ExCanvas>("rawImageCanvas", out var value6);
			rawImageCanvas = value6;
			__binding.TryGetVariableValue<GameObject>("prefabGuide", out var value7);
			prefabGuide = value7;
			__binding.TryGetVariableValue<GameObject>("dragTarget", out var value8);
			dragTarget = value8;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIGuide",
		layer = EUILayer.Guide,
		businessType = 2
	};

	public const string AtlasGuide = "UIGuide";

	private UIN_GuideClickArea uiN_GuideClickArea;

	private UIN_GuidePlayEffect uiN_GuidePlayEffect;

	private UIN_GuidePicture uiN_GuidePicture;

	private UIN_GuideNpcTalk uiN_GuideNpcTalk;

	private UIN_GuidePrefab uiN_GuidePrefab;

	private UIN_GuideDragTarget uiN_GuideDragTarget;

	private GuideStepClickAreaTemplateData clickAreaTemplateData;

	private GuideStepPictureTemplateData pictureTemplateData;

	private GuideStepPlayEffectTemplateData playEffectTemplateData;

	private List<GuideStepNpcTalkTemplateData> npcTalkTemplateDatas;

	private GuideStepDragTargetTemplateData dragTargetTemplateData;

	private bool showGuidePrefab;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_Guide uD_Guide => _data as UD_Guide;

	protected UIB_UIGuide ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIGuide();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		uiN_GuideClickArea = InitChildNode<UIN_GuideClickArea>(ui.clickArea);
		uiN_GuidePicture = InitChildNode<UIN_GuidePicture>(ui.pictureGuide);
		uiN_GuidePlayEffect = InitChildNode<UIN_GuidePlayEffect>(ui.playEffect);
		uiN_GuideNpcTalk = InitChildNode<UIN_GuideNpcTalk>(ui.npcTalk);
		uiN_GuidePrefab = InitChildNode<UIN_GuidePrefab>(ui.prefabGuide);
		uiN_GuideDragTarget = InitChildNode<UIN_GuideDragTarget>(ui.dragTarget);
	}

	protected override void OnShow(UIBaseData data)
	{
		ui.rawImageCanvas.UpdateSortingOrderByParent();
		if (uD_Guide.guideId > 0 && uD_Guide.guideSubId > 0)
		{
			CfgGuideStep cfgGuideStep = TableCenter.guideStep.Get(uD_Guide.guideSubId);
			clickAreaTemplateData = (string.IsNullOrEmpty(cfgGuideStep.ClickArea) ? null : GuideStepClickAreaTemplateData.NewFromPool().Sync(cfgGuideStep.ClickArea, cfgGuideStep.Id));
			pictureTemplateData = (string.IsNullOrEmpty(cfgGuideStep.ShowPicture) ? null : GuideStepPictureTemplateData.NewFromPool().Sync(cfgGuideStep.ShowPicture, cfgGuideStep.Id));
			playEffectTemplateData = (string.IsNullOrEmpty(cfgGuideStep.PlayEffect) ? null : GuideStepPlayEffectTemplateData.NewFromPool().Sync(cfgGuideStep.PlayEffect, cfgGuideStep.Id));
			dragTargetTemplateData = (string.IsNullOrEmpty(cfgGuideStep.DragTarget) ? null : GuideStepDragTargetTemplateData.NewFromPool().Sync(cfgGuideStep.DragTarget, cfgGuideStep.Id));
			showGuidePrefab = !string.IsNullOrEmpty(cfgGuideStep.ShowPrefab);
			npcTalkTemplateDatas = ListPool<GuideStepNpcTalkTemplateData>.Get();
			for (int i = 0; i < cfgGuideStep.NpcTalk.Count; i++)
			{
				string text = cfgGuideStep.NpcTalk.get_Item(i);
				if (!string.IsNullOrEmpty(text))
				{
					GuideStepNpcTalkTemplateData guideStepNpcTalkTemplateData = GuideStepNpcTalkTemplateData.NewFromPool().Sync(text);
					if (guideStepNpcTalkTemplateData != null)
					{
						npcTalkTemplateDatas.Add(guideStepNpcTalkTemplateData);
					}
				}
			}
			RefreshGuideTemplate();
			bool isSkip = TableCenter.guide.Get(uD_Guide.guideId).IsSkip;
			ui.buttonJump.gameObject.SetActive(isSkip);
		}
		Singleton<GuideModule>.Instance.isGuidePanelOpen = true;
		ManagerCenter.UI.UnlockUIInput(2);
	}

	protected override void OnHide()
	{
		uiN_GuidePlayEffect.Hide();
		Singleton<GuideModule>.Instance.CancelFindTargetObject(GuideStepTemplateType.ClickArea);
		Singleton<GuideModule>.Instance.CancelFindTargetObject(GuideStepTemplateType.ShowPicture);
		Singleton<GuideModule>.Instance.CancelFindTargetObject(GuideStepTemplateType.DragTarget);
		uiN_GuideClickArea?.CancelPendingShow();
		pictureTemplateData?.Put2Pool();
		pictureTemplateData = null;
		clickAreaTemplateData?.Put2Pool();
		clickAreaTemplateData = null;
		playEffectTemplateData?.Put2Pool();
		playEffectTemplateData = null;
		dragTargetTemplateData?.Put2Pool();
		dragTargetTemplateData = null;
		if (npcTalkTemplateDatas != null)
		{
			foreach (GuideStepNpcTalkTemplateData npcTalkTemplateData in npcTalkTemplateDatas)
			{
				npcTalkTemplateData.Put2Pool();
			}
			npcTalkTemplateDatas.Clear();
			ListPool<GuideStepNpcTalkTemplateData>.Put(npcTalkTemplateDatas);
			npcTalkTemplateDatas = null;
		}
		Singleton<GuideModule>.Instance.isGuidePanelOpen = false;
	}

	protected override void AddUGUIListener()
	{
		ui.buttonJump.onClick.AddListener(OnJumpBtnClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void RefreshGuideTemplate()
	{
		if (clickAreaTemplateData != null)
		{
			uiN_GuideClickArea.Show(uD_Guide.guideId, uD_Guide.guideSubId, clickAreaTemplateData).Forget();
		}
		else
		{
			uiN_GuideClickArea.Hide();
		}
		if (pictureTemplateData != null)
		{
			uiN_GuidePicture.Show(uD_Guide.guideId, uD_Guide.guideSubId, pictureTemplateData).Forget();
		}
		else
		{
			uiN_GuidePicture.Hide();
		}
		if (playEffectTemplateData != null)
		{
			uiN_GuidePlayEffect.Show(uD_Guide.guideId, uD_Guide.guideSubId, playEffectTemplateData).Forget();
		}
		else
		{
			uiN_GuidePlayEffect.Hide();
		}
		if (npcTalkTemplateDatas != null && npcTalkTemplateDatas.Count > 0)
		{
			uiN_GuideNpcTalk.Show(uD_Guide.guideId, uD_Guide.guideSubId, npcTalkTemplateDatas).Forget();
		}
		else
		{
			uiN_GuideNpcTalk.Hide();
		}
		if (showGuidePrefab)
		{
			uiN_GuidePrefab.Show(uD_Guide.guideId, uD_Guide.guideSubId).Forget();
		}
		else
		{
			uiN_GuidePrefab.Hide();
		}
		if (dragTargetTemplateData != null)
		{
			uiN_GuideDragTarget.Show(uD_Guide.guideId, uD_Guide.guideSubId, dragTargetTemplateData).Forget();
		}
		else
		{
			uiN_GuideDragTarget.Hide();
		}
	}

	private void OnJumpBtnClick()
	{
		Singleton<GuideModule>.Instance.GuideSubEnd(uD_Guide.guideSubId).Forget();
		base.Close();
	}
}
