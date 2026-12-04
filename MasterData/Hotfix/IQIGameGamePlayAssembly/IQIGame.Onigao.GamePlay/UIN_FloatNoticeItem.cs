using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_FloatNoticeItem : UIBaseNode
{
	protected class UIB_UIN_FloatNoticeItem
	{
		public ExImage bgQuality { get; protected set; }

		public GameObject item { get; protected set; }

		public ExText name { get; protected set; }

		public ExText count { get; protected set; }

		public CanvasGroup canvasGroup { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("bgQuality", out var value);
			bgQuality = value;
			__binding.TryGetVariableValue<GameObject>("item", out var value2);
			item = value2;
			__binding.TryGetVariableValue<ExText>("name", out var value3);
			name = value3;
			__binding.TryGetVariableValue<ExText>("count", out var value4);
			count = value4;
			__binding.TryGetVariableValue<CanvasGroup>("canvasGroup", out var value5);
			canvasGroup = value5;
		}
	}

	private UIN_OneItem itemUnit;

	private Vector3 startScale = new Vector3(0.9f, 0.5f, 1f);

	private Action onShowAnimationEnd;

	protected UIB_UIN_FloatNoticeItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_FloatNoticeItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		itemUnit = InitChildNode<UIN_OneItem>(ui.item);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		transform?.DOKill();
		if ((bool)transform)
		{
			transform.localScale = Vector3.one;
		}
		if ((bool)ui.canvasGroup)
		{
			ui.canvasGroup.alpha = 1f;
		}
		onShowAnimationEnd = null;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public UniTask Show(int itemCid, int itemNum, Action onShowAnimationEnd)
	{
		this.onShowAnimationEnd = onShowAnimationEnd;
		Show();
		RefreshDisplay(TableCenter.item.Get(itemCid), itemNum);
		return DoShowTween();
	}

	private void RefreshDisplay(CfgItem cfgItem, int itemNum)
	{
		transform.SetAsLastSibling();
		ui.canvasGroup.alpha = 1f;
		itemUnit.Show(cfgItem);
		ui.name.text = cfgItem.Name;
		ui.count.text = " x" + itemNum;
		SetImageSprite(ui.bgQuality, APIUIFloatNoticeItem.GetQualityBgPath(cfgItem.Quality));
	}

	private async UniTask DoShowTween()
	{
		transform.localScale = startScale;
		await DOTween.Sequence().SetLink(gameObject).SetTarget(transform)
			.Append(transform.DOScale(Vector3.one, 0.25f))
			.AppendCallback(() =>
			{
				onShowAnimationEnd?.Invoke();
			})
			.AppendInterval(1.5f)
			.Append(ui.canvasGroup.DOFade(0f, 0.3f))
			.Play()
			.ToUniTask();
	}
}
