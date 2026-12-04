using CfgTable;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChallengeCell : UIBaseNode
{
	protected class UIB_UIN_ChallengeCell
	{
		public ExImage imageBG { get; protected set; }

		public GameObject lockObj { get; protected set; }

		public ExText lockDes { get; protected set; }

		public GameObject choose { get; protected set; }

		public ExText text_RewardDesc { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imageBG", out var value);
			imageBG = value;
			__binding.TryGetVariableValue<GameObject>("lockObj", out var value2);
			lockObj = value2;
			__binding.TryGetVariableValue<ExText>("lockDes", out var value3);
			lockDes = value3;
			__binding.TryGetVariableValue<GameObject>("choose", out var value4);
			choose = value4;
			__binding.TryGetVariableValue<ExText>("text_RewardDesc", out var value5);
			text_RewardDesc = value5;
		}
	}

	private TweenerCore<Vector2, Vector2, VectorOptions> _bgTweener;

	protected UIB_UIN_ChallengeCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChallengeCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		StopBgTween();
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

	public void Show(CfgChallenge cfgChallenge)
	{
		SetImageSprite(ui.imageBG, cfgChallenge.Icon_fullPath);
		int level = GameDataCenter.PlayerData.level;
		ui.text_RewardDesc.text = cfgChallenge.RewardDesc;
		if (level < cfgChallenge.Unlock)
		{
			ui.lockObj.SetActive(value: true);
			ui.lockDes.text = APIUIChallenge.GetLockDes(cfgChallenge.Unlock);
		}
		else
		{
			ui.lockObj.SetActive(value: false);
		}
	}

	public void RefreshChoose(bool isChoose)
	{
		StopBgTween();
		ui.imageBG.rectTransform.anchoredPosition = new Vector2(0f, isChoose ? (-110f) : 0f);
	}

	public void SetSelect(bool isSelect)
	{
		PlayBgTween(isSelect);
	}

	private void PlayBgTween(bool isSelect)
	{
		StopBgTween();
		float endValue = (isSelect ? (-110f) : 0f);
		_bgTweener = ui.imageBG.rectTransform.DOAnchorPosY(endValue, APIUIChallenge.TweenTime).SetEase(Ease.InQuad).SetAutoKill(autoKillOnCompletion: false);
		_bgTweener.Play();
	}

	private void StopBgTween()
	{
		if (_bgTweener != null)
		{
			_bgTweener.Kill();
			_bgTweener = null;
		}
	}
}
