using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BattleUITurnTip : HotBehaviour
{
	public Text RoundCount;

	public CanvasGroup BGCanva;

	public CanvasGroup RoundCanva;

	public List<RectTransform> SelfUI;

	public List<RectTransform> FriendUI;

	public List<RectTransform> EnemyUI;

	public Transform Move;

	private List<RectTransform> _currentUI;

	private bool _skipFriendTurnAnim;

	public static BattleUITurnTip GetTurnTip(Transform parent)
	{
		BattleUITurnTip hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Battle/BattleUI/TurnTipNew", -1, string.Empty).GetHotComponent<BattleUITurnTip>();
		(hotComponent.transform as RectTransform).offsetMax = Vector2.zero;
		(hotComponent.transform as RectTransform).offsetMin = Vector2.zero;
		hotComponent.gameObject.SetActive(value: false);
		hotComponent.Init();
		return hotComponent;
	}

	private void Init()
	{
	}

	public void ShowAnimation()
	{
		if (_skipFriendTurnAnim)
		{
			UnitForcesData curCorpsTurn = RoundManager.inst.CurCorpsTurn;
			if (!UnitForcesManager.Inst.IsPlayerCorps(curCorpsTurn) && UnitForcesManager.Inst.IsPlayerFriend(curCorpsTurn.forces))
			{
				GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.TurnUIAnimationEnd, null);
				return;
			}
		}
		BeforeShow();
		gameObject.SetActive(value: true);
		Sequence sequence = DOTween.Sequence();
		sequence.Append(BGCanva.DOFade(1f, 0.3f));
		sequence.Join(Move.DOLocalMoveX(0f, 0.3f));
		sequence.Append(RoundCanva.DOFade(1f, 0.3f));
		sequence.AppendInterval(0.2f);
		sequence.Append(RoundCanva.DOFade(0f, 0.3f));
		sequence.Join(BGCanva.DOFade(0f, 0.5f).OnComplete(() =>
		{
			Move.DOLocalMoveX(672f, 0.3f);
		}));
		sequence.OnComplete(() =>
		{
			GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.TurnUIAnimationEnd, null);
			AfterShow();
		});
	}

	public void SkipFriendTurnAnim()
	{
		_skipFriendTurnAnim = true;
	}

	private void BeforeShow()
	{
		BattleUI.inst.HideFieldUIAnchor();
		UnitForcesData curCorpsTurn = RoundManager.inst.CurCorpsTurn;
		if (UnitForcesManager.Inst.IsPlayerCorps(curCorpsTurn))
		{
			WMClientLanguage.SetLanguageTexture(SelfUI.get_Item(0).GetComponent<RawImage>(), "Textures/Battle/TurnTip/zd-wfhh.png");
			_currentUI = SelfUI;
		}
		else if (UnitForcesManager.Inst.IsPlayerFriend(curCorpsTurn.forces))
		{
			WMClientLanguage.SetLanguageTexture(FriendUI.get_Item(0).GetComponent<RawImage>(), "Textures/Battle/TurnTip/zd-yjsl.png");
			_currentUI = FriendUI;
		}
		else
		{
			WMClientLanguage.SetLanguageTexture(EnemyUI.get_Item(0).GetComponent<RawImage>(), "Textures/Battle/TurnTip/zd-dfxdb.png");
			_currentUI = EnemyUI;
		}
		for (int i = 0; i < _currentUI.Count; i++)
		{
			_currentUI.get_Item(i).gameObject.SetActive(value: true);
		}
		RoundCount.gameObject.SetActive(value: true);
		RoundCount.text = HotBehaviour.LANG("402").Replace("#", RoundManager.inst.CurRound.ToString());
	}

	private void AfterShow()
	{
		for (int i = 0; i < _currentUI.Count; i++)
		{
			_currentUI.get_Item(i).gameObject.SetActive(value: false);
		}
		RoundCount.gameObject.SetActive(value: false);
		BattleUI.inst.ShowFieldUIAnchor();
	}
}
